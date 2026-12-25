using System.Collections;
using UnityEngine;
using FMODUnity;
using UnityEngine.Shaders;
using UnityEngine.UI;

//TODO: [TODO-3D-012] Migrate `PlayerCombat` from 2D physics/orientations (`Rigidbody2D`, `Physics2D.OverlapCircleAll`, `ForceMode2D`,
// Z-axis `Euler(0, 0, angle)`, and 2D `DirX`/`DirY` sprite blend parameters) to 3D XZ combat physics and Y-axis character/hitbox rotation.
// Why: `Physics2D.OverlapCircleAll` in `UpdateNearestEnemy()` will not detect 3D enemy colliders, `ForceMode2D.Impulse` in lunge/dash
// requires `Rigidbody2D`, rotating `attack.hitbox` around Z tilts the hitbox vertically into the floor/air instead of sweeping horizontally
// on the XZ plane, and 3D character models rotate in world yaw rather than selecting 4-quadrant 2D sprite clips via `DirX`/`DirY`.
// Approach: Use 3D `Rigidbody` (`ForceMode.Impulse`) for attack lunges and dashes along `Vector3 currentDirection` (XZ plane), query nearby
// enemies with `Physics.OverlapSphere`, orient `attack.hitbox.transform.rotation = Quaternion.LookRotation(currentDirection, Vector3.up)`,
// and rotate the 3D player visual/root toward `currentDirection` / `AimDirection` during attacks, dashes, and fishing-rod aiming.
// Dependencies: PlayerController, PlayerInputHandler, TargetFinder, Hitbox, AttackData, BaseEnemy, Player.prefab, KnifeWeapon.prefab, Kick.prefab.
public class PlayerCombat : MonoBehaviour
{
    private enum CombatState
    {
        Default,
        Attacking,
        Dashing,
        ChoosingTarget,
        Swinging,
        Pulling,
        Resting,
        ChoosingKickDirection
    }
    private CombatState currentState = CombatState.Default;

    [SerializeField] private PlayerComponents playerComponents;

    [SerializeField] private EventReference dashSound;
    [SerializeField] private EventReference castSound;
    [SerializeField] private EventReference reelSound;

    public ParticleSystem heavyAttackParticles;
    private int attackType = 0;
    private Vector2 currentDirection = Vector2.right;

    [Header("Weapon")]
    [SerializeField] private Weapon equippedWeapon;
    [SerializeField] private Weapon equippedSecondaryWeapon;

    [Header("Utility")]
    [SerializeField] private UtilityItem equippedUtilityItem;
    [SerializeField] private float utilityTimeThreshold = 0.1f;

    [Header("Kick visuals")]
    [SerializeField] private float nearestEnemyDetectionRadius = 5f;
    [SerializeField] private LayerMask enemyLayer;
    private BaseEnemy currentNearestEnemy;

    private Rigidbody2D rb;
    private Coroutine currentUtilityCoroutine;

    [Header("Dash")]
    [SerializeField] private float dashForce;
    [SerializeField] private float dashCooldown;
    [SerializeField] private Image dashCooldownImage;

    [Header("Other")]
    [SerializeField] private Transform playerPivot;

    
    private int availableDashes = 1;
    private int maxDashes = 1;
    private float dashCooldownTimer;

    public bool LockMove => currentState != CombatState.Default || externalActionLock || attackActionMoveLock;
    public bool CanAttack => currentState == CombatState.Default && !externalActionLock;
    private bool externalActionLock, attackActionMoveLock;
    [SerializeField] private Animator animator;

    public bool hasFishingRod = false;

    public bool IsAimingUtility => currentState == CombatState.ChoosingTarget;

    private int comboIndex = 0;
    private float lastAttackTime;

    private void Update()
    {
        UpdateUtility();
        UpdateComboTimer();
        UpdateNearestEnemy();
        UpdateDashCooldown();
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (enemyLayer == 0)
        {
            enemyLayer |= LayerMask.GetMask("Enemy");
        }

        if (dashCooldownImage != null)
        {
            dashCooldownImage.fillAmount = 0f;
        }
    }

    private void OnEnable()
    {
        playerComponents.inputHandler.AttackPressed += TryAttack;
        playerComponents.inputHandler.SecondaryAttackPressed += TrySecondaryAttack;
        playerComponents.inputHandler.UtilityPressed += TryStartUtility;
        playerComponents.inputHandler.UtilityReleased += TryFinishUtility;
        playerComponents.inputHandler.Dash += Dash;
        playerComponents.controller.OnDamaged += InterruptUtility;
        playerComponents.status.StartedRest += Rest;
        playerComponents.status.FinishedRest += FinishRest;
    }

    private void OnDisable()
    {
        playerComponents.inputHandler.AttackPressed -= TryAttack;
        playerComponents.inputHandler.SecondaryAttackPressed -= TrySecondaryAttack;
        playerComponents.inputHandler.UtilityPressed -= TryStartUtility;
        playerComponents.inputHandler.UtilityReleased -= TryFinishUtility;
        playerComponents.inputHandler.Dash -= Dash;
        playerComponents.controller.OnDamaged -= InterruptUtility;
        playerComponents.status.StartedRest -= Rest;
        playerComponents.status.FinishedRest -= FinishRest;
    }

    private void UpdateNearestEnemy()
    {
        if (currentState == CombatState.Attacking)
        {
            currentNearestEnemy?.HideKickTrajectory();
            currentNearestEnemy = null;
            return;
        }

        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            playerPivot.position,
            nearestEnemyDetectionRadius,
            enemyLayer
        );

        BaseEnemy nearestEnemy = null;
        float closestDistance = float.MaxValue;

        foreach (Collider2D enemyCollider in enemies)
        {
            BaseEnemy enemy = enemyCollider.GetComponentInParent<BaseEnemy>();

            if (enemy == null)
                continue;

            float distance = ((Vector2)enemy.transform.position - (Vector2)playerPivot.position).sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        if (currentNearestEnemy != nearestEnemy)
        {
            currentNearestEnemy?.HideKickTrajectory();
            currentNearestEnemy = nearestEnemy;
        }

        currentNearestEnemy?.TryDrawKickTrajectory(playerPivot.position);
    }

    private void ResetCombo()
    {
        comboIndex = 0;
        //attackActionMoveLock = false;
    }

    private void TryAttack()
    {
        animator.SetInteger("attackType", 0);
        attackType = 0;
        if (!CanAttack || !equippedWeapon || !playerComponents.status.isActiveAndEnabled)
            return;
        if (comboIndex > 0)
        {
            AttackData previousAttack = equippedWeapon.GetAttack(comboIndex - 1);

            if (previousAttack == null ||
                Time.time - lastAttackTime > previousAttack.comboTime)
            {
                ResetCombo();
            }
        }

        StartCoroutine(PerformAttack(equippedWeapon));
    }

    private void TrySecondaryAttack()
    {
        animator.SetInteger("attackType", 1);
        attackType = 1;
        if (!CanAttack || !equippedSecondaryWeapon)
            return;
        if (comboIndex > 0)
        {
            AttackData previousAttack = equippedSecondaryWeapon.GetAttack(comboIndex - 1);

            if (previousAttack == null ||
                Time.time - lastAttackTime > previousAttack.comboTime)
            {
                ResetCombo();
            }
        }

        StartCoroutine(PerformAttack(equippedSecondaryWeapon));
    }

    private IEnumerator PerformAttack(Weapon weapon)
    {
        attackActionMoveLock = true;
        animator.SetFloat("attackIndex", comboIndex);
        animator.SetBool("IsAttacking", true);
        currentState = CombatState.Attacking;

        AttackData attack = weapon.GetAttack(comboIndex);

        if (attack == null)
        {
            currentState = CombatState.Default;
            yield break;
        }

        if (!attack.chargeSound.IsNull)
        {
            RuntimeManager.PlayOneShot(attack.chargeSound);
        }
        GamepadVibration.Instance.Vibrate(attack.vibrationVelocity, attack.vibrationLength);
        yield return new WaitForSeconds(attack.chargeTime);
        RuntimeManager.PlayOneShot(attack.attackSound);

        currentDirection = playerComponents.inputHandler.LookDirection;
        Vector2 autolockDirection = TargetFinder.GetDirectionToClosestByAngle(
            playerPivot.position,
            attack.autolockDistance,
            currentDirection,
            ~0,
            true
        );

        animator.SetFloat("DirX", currentDirection.x);
        animator.SetFloat("DirY", currentDirection.y);

        if (autolockDirection != Vector2.zero) currentDirection = autolockDirection;

        // Launch player
        rb.AddForce(
            currentDirection * attack.launchForce,
            ForceMode2D.Impulse
        );

        // Rotate hitbox
        float angle = Mathf.Atan2(
            currentDirection.y,
            currentDirection.x
        ) * Mathf.Rad2Deg;

        attack.hitbox.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        float verticalAngleLimit = 10f;

        // Execute attack
        attack.hitbox.BeginAttack(currentDirection, attack.damage, attack.knockback);
        attack.slash.Invoke(currentDirection);
        if (attack.heavy)
        {
            Instantiate(
                heavyAttackParticles,
                attack.hitbox.pivot.position,
                Quaternion.identity
            );
        }
        yield return new WaitForSeconds(attack.activeTime);

        attack.hitbox.EndAttack();

        yield return new WaitForSeconds(attack.recoveryTime);

        lastAttackTime = Time.time;

        // Advance combo
        comboIndex++;

        if (comboIndex >= weapon.attacks.Length)
        {
            ResetCombo();
            animator.SetBool("IsAttacking", false);
        }

        currentState = CombatState.Default;
        attackActionMoveLock = false;
    }

    private void Dash()
    {
        if (currentState != CombatState.Default || availableDashes <= 0)
            return;

        StartCoroutine(PerformDash());
    }

    private IEnumerator PerformDash()
    {
        RuntimeManager.PlayOneShot(dashSound);
        animator.SetTrigger("Dash");

        availableDashes--;

        currentDirection = playerComponents.inputHandler.LastNotNullMoveInput;

        currentState = CombatState.Dashing;

        rb.AddForce(currentDirection * dashForce, ForceMode2D.Impulse);

        yield return new WaitForSeconds(0.3f);

        currentState = CombatState.Default;
    }

    private void UpdateDashCooldown()
    {
        if (availableDashes < maxDashes)
        {
            dashCooldownTimer += Time.deltaTime;

            if (dashCooldownTimer >= dashCooldown)
            {
                // Was the cooldown indicator showing?
                bool wasCooldownVisible = availableDashes == 0;

                dashCooldownTimer = 0f;
                availableDashes = Mathf.Min(availableDashes + 1, maxDashes);

                // Play only when the displayed cooldown finishes.
                
            }
        }
        else
        {
            dashCooldownTimer = 0f;
        }

        if (dashCooldownImage != null)
        {
            dashCooldownImage.fillAmount = availableDashes == 0 && dashCooldown > 0f
                ? 1f - Mathf.Clamp01(dashCooldownTimer / dashCooldown)
                : 0f;
        }
    }

    private void TryStartUtility()
    {
        if (currentState != CombatState.Default
            || !equippedUtilityItem
            || !equippedUtilityItem.isActiveAndEnabled
            || equippedUtilityItem.IsOnCooldown)
        {
            return;
        }
        Debug.Log("TryStartUtility");
        UpdateUtility();
        currentState = CombatState.ChoosingTarget;
        animator.SetBool("IsAimingFish", true);
        GameManager.Instance.SetAimingSlowMotion(true);
    }

    private void TryFinishUtility()
    {
        if (currentState != CombatState.ChoosingTarget)
        {
            return;
        }

        GameManager.Instance.SetAimingSlowMotion(false);
        bool isSmart = playerComponents.inputHandler.FishingRodTimePressed >= utilityTimeThreshold;

        currentUtilityCoroutine = StartCoroutine(Swing(isSmart));
    }

    private void UpdateComboTimer()
    {
        AttackData previousAttack = equippedWeapon.GetAttack(comboIndex - 1);
        if (attackType == 1)
        {
            previousAttack = equippedSecondaryWeapon.GetAttack(comboIndex - 1);
        }

        if (previousAttack == null)
            return;

        if (Time.time - lastAttackTime > previousAttack.comboTime)
        {
            animator.SetBool("IsAttacking", false);
            animator.SetFloat("attackIndex", 0);
            //ResetCombo();
        }
    }

    private IEnumerator Swing(bool isSmart)
    {
        RuntimeManager.PlayOneShot(castSound);
        animator.SetTrigger("cast");
        currentState = CombatState.Swinging;
        yield return new WaitForSeconds(equippedUtilityItem.swingTime);
        equippedUtilityItem.Hook(isSmart);
        equippedUtilityItem.HideChosenTargetSprite();
        currentUtilityCoroutine = StartCoroutine(PullAnimation());
    }

    private IEnumerator PullAnimation()
    {
        animator.SetBool("IsAimingFish", false);
        animator.SetTrigger("pull");
        currentState = CombatState.Pulling;
        RuntimeManager.PlayOneShot(reelSound);
        yield return new WaitForSeconds(equippedUtilityItem.pullTime);
        currentState = CombatState.Default;
        currentUtilityCoroutine = null;
        animator.SetTrigger("endPull");
    }

    private void UpdateUtility()
    {
        if (currentState != CombatState.ChoosingTarget && currentState != CombatState.Swinging) return;
        bool isSmart = playerComponents.inputHandler.FishingRodTimePressed >= utilityTimeThreshold;
        equippedUtilityItem.UpdateChosenTargetSpritePosition(isSmart);

        if (currentState != CombatState.ChoosingTarget) return;
        if (playerComponents.inputHandler.AimDirection.sqrMagnitude > 0.0001f)
        {
            equippedUtilityItem.UpdateLookupDirection(playerComponents.inputHandler.AimDirection);
            animator.SetFloat("DirX", playerComponents.inputHandler.AimDirection.x);
            animator.SetFloat("DirY", playerComponents.inputHandler.AimDirection.y);
        }
    }

    private void InterruptUtility()
    {
        GameManager.Instance.SetAimingSlowMotion(false);
        equippedUtilityItem.HideChosenTargetSprite();
        animator.SetBool("IsAimingFish", false);
        if (currentUtilityCoroutine != null)
        {
            StopCoroutine(currentUtilityCoroutine);
            currentUtilityCoroutine = null;
            //animator.SetTrigger("endPull");
            animator.ResetTrigger("cast");
            animator.ResetTrigger("pull");
            animator.SetTrigger("endPull");
        }

        if (currentState == CombatState.Pulling
            || currentState == CombatState.Swinging
            || currentState == CombatState.ChoosingTarget)
        {
            currentState = CombatState.Default;
        }
    }

    public void SetExternalActionLock(bool locked)
    {
        externalActionLock = locked;
    }

    public void PickUpFishingRod()
    {
        hasFishingRod = true;
        this.equippedUtilityItem.gameObject.SetActive(true);
    }

    private void Rest()
    {
        currentState = CombatState.Resting;
        animator.SetTrigger("rest");
        animator.SetBool("IsMoving", false);
    }

    private void FinishRest()
    {
        attackActionMoveLock = false;
        animator.SetTrigger("restEnd");
        animator.ResetTrigger("rest");
        StartCoroutine(WaitForRestUp());
    }

    private IEnumerator WaitForRestUp()
    {
        yield return new WaitUntil(() =>
            animator.GetCurrentAnimatorStateInfo(0).IsName("restUp")
        );

        yield return new WaitUntil(() =>
            animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.5f
        );

        currentState = CombatState.Default;
        animator.ResetTrigger("restEnd");
    }

    public void UpgradeDash()
    {
        maxDashes = 2;
        availableDashes = Mathf.Min(availableDashes + 1, maxDashes);
    }

    public void CancelUpgradeDash()
    {
        maxDashes = 1;
        availableDashes = Mathf.Min(availableDashes, maxDashes);
    }
}