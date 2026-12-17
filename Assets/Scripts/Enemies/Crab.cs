using System;
using System.Collections;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.Events;
//TODO: [TODO-3D-035] Migrate `Crab` boss AI detection, obstacle-avoidance casts, jump/chase movement, facing orientation, and back-angle checks from 2D XY to 3D XZ.
// Why: `Physics2D.OverlapCircle` and the five `Physics2D.CircleCast` obstacle-avoidance queries in `GetMovementDirection` (+ gizmos) only detect 2D colliders;
// `CharacterSorting` X-flipping and 4-quadrant `(Mathf.Sign(x), Mathf.Sign(y))` `DirY` quantization are designed for 2D diagonal sprites rather than a 3D boss rig;
// `hookPointInitialX`/`hookPointInitialY` omit `localPosition.z`; and `MoveTowardsTarget`/`JumpAttack` overwrite velocity in 2D XY without vertical 3D jump arc or gravity preservation.
// Approach: Remove `CharacterSorting`, cache full `Vector3 hookPointInitialLocalPos`, replace `Physics2D.OverlapCircle` with `Physics.OverlapSphere`, and replace
// `Physics2D.CircleCast` + 2D `RotateDirection` with horizontal 3D `Physics.SphereCast` elevated slightly above floor height + `Quaternion.AngleAxis(angle, Vector3.up)`
// (preserving exact boss steering without rewriting AI, or optionally adopt `NavMeshAgent`); smoothly rotate the 3D Crab around Y (`transform.forward`) and test
// `IsPointBehind(Vector3 point)` via `Vector3.Dot(transform.forward, toPointXZ) < 0f`; migrate `JumpAttack`/`MoveTowardsTarget` and `OnTakeDamage` to 3D `Vector3` XZ
// (adding an optional vertical Y arc during jumps); and preserve all `CrabAnimationEvents` callbacks on the 3D animation clips.
// Dependencies: BaseEnemy, CrabHookPoint, CrabAnimationEvents, ShockwaveHitbox, Crab.prefab, Layers.Walls.
public class Crab : BaseEnemy
{
    [Header("Detection")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float loseTargetRange = 15f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private Transform detectionPivot;
    [SerializeField] private UnityEvent onArmorStageEntered;
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;

    [Header("Wall Avoidance")]
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float wallCheckRadius = 0.35f;
    [SerializeField] private float wallCheckDistance = 1.2f;
    [SerializeField] private float wallAvoidanceAngle = 50f;
    [SerializeField] private float wallClearDelay = 0.2f;

    private bool isAvoidingWall;
    private int avoidanceSide;
    private float clearPathTimer;

    [Header("Attack")]
    [SerializeField] private Animator animator;
    [SerializeField] private AttackData attack, jumpAttack, shockwaveAttack;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private GameObject attackParticles, shockwaveParticles;

    [Header("Jump")]
    [SerializeField] private float jumpSpeed = 5f;
    [SerializeField] private float farJumpDistance = 5f;
    [SerializeField] private float farJumpSpeedMultiplier = 1.75f;

    [Header("Attack Switching")]
    [SerializeField] private float attackSwitchInterval = 2f;
    [SerializeField, Range(0f, 1f)] private float jumpSwitchChance = 0.35f;

    [Header("Armor Phases")]
    [SerializeField] private CrabHookPoint hookPoint;
    private float hookPointInitialX, hookPointInitialY;

    public EntityStatus EntityStatus => status;

    [SerializeField] private EventReference attackWindUpSound;
    [SerializeField] private EventReference attackSound;
    [SerializeField] private EventReference jumpWindUpSound;
    [SerializeField] private EventReference jumpSound;
    [SerializeField] private EventReference smashWindUpSound;
    [SerializeField] private EventReference smashSound;
    [SerializeField] private EventReference dieSound;
    [SerializeField] private EventReference walkSound;
    [SerializeField] private EventReference roarSound;
    [SerializeField] private Transform arenaCenter;

    private float oneChunkHp;

    private bool hasMovedToArenaCenter;
    private bool isShockwaveSequence;

    private Transform target;
    private Vector2 direction;
    private Vector2 facingDirection;

    private bool canAttack = true;
    private bool windUpEnded, jumpEnded;
    private bool isJumpMoving;

    private int armorPhase;
    public int ArmorPhase => armorPhase;

    private CharacterSorting characterSorting;
    private Coroutine attackCoroutine;

    private float nextAttackSwitchTime;

    public bool HasArmor => status.GetArmor() > 0;
    public bool IsHookable = false;

    public event Action OnArmorPhaseChange;
    public event Action OnArmorChange;
    public event Action<int, Vector2> OnFacingDirectionChange;
    public event Action OnCrabDeath;
    public event Action OnCrabRespawn;

    private enum AttackType
    {
        Normal,
        Jump,
        Shockwave
    }

    private AttackType selectedAttack;
    private bool hasSelectedAttack;

    public Transform GetTarget()
    {
        return target;
    }

    protected override void Awake()
    {
        base.Awake();

        hookPointInitialX = hookPoint.transform.localPosition.x;
        hookPointInitialY = hookPoint.transform.localPosition.y;
        characterSorting = GetComponent<CharacterSorting>();
    }

    protected override void Start()
    {
        base.Start();

        status.SetHealthThresholds(0.666f, 0.333f);
    }

    private void Update()
    {
        if (GetState() != EnemyState.Idle)
            return;

        if (target == null)
        {
            DetectPlayer();
            return;
        }

        if (Vector2.Distance(detectionPivot.position, target.position) > loseTargetRange)
        {
            target = null;
            hasSelectedAttack = false;
        }
    }

    private void CheckArmorPhase()
    {
        float hpPercent = status.GetHealth() / status.GetMaxHealth();

        if (armorPhase == 0 && hpPercent <= 0.666f)
        {
            status.SetArmor(999999);
            armorPhase = 1;
            OnArmorChange?.Invoke();
            onArmorStageEntered?.Invoke();
        }
        else if (armorPhase == 1 && hpPercent <= 0.333f)
        {
            status.SetArmor(999999);
            armorPhase = 2;
            OnArmorChange?.Invoke();
            onArmorStageEntered?.Invoke();
        }
    }

    private void FixedUpdate()
    {
        if (isShockwaveSequence)
        {
            Rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsMoving", false);
            return;
        }

        if (isJumpMoving)
            return;

        if (GetState() != EnemyState.Idle)
        {
            Rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsMoving", false);
            return;
        }

        if (target == null)
        {
            Rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsMoving", false);
            return;
        }

        if (!hasSelectedAttack)
            SelectNextAttack();

        // Immediately jump to the arena center when armor activates.
        if (HasArmor && !hasMovedToArenaCenter)
        {
            if (canAttack && attackCoroutine == null)
            {
                Rb.linearVelocity = Vector2.zero;
                animator.SetBool("IsMoving", false);

                attackCoroutine = StartCoroutine(JumpAttack());
            }

            return;
        }

        direction = ((Vector2)target.position - Rb.position).normalized;

        float distance = Vector2.Distance(Rb.position, target.position);

        // While chasing with a normal attack, periodically try switching to Jump.
        if (!HasArmor &&
            selectedAttack == AttackType.Normal &&
            distance > attackRange &&
            Time.time >= nextAttackSwitchTime)
        {
            if (Random.value < jumpSwitchChance)
            {
                selectedAttack = AttackType.Jump;
            }
            else
            {
                nextAttackSwitchTime = Time.time + attackSwitchInterval;
            }
        }

        float currentAttackRange = attackRange;

        if (selectedAttack == AttackType.Jump)
        {
            currentAttackRange = attackRange * 2f;
        }

        if (selectedAttack == AttackType.Shockwave)
        {
            currentAttackRange = attackRange * 5f;
        }

        if (distance <= currentAttackRange)
        {
            Rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsMoving", false);

            if (canAttack && attackCoroutine == null)
            {
                switch (selectedAttack)
                {
                    case AttackType.Normal:
                        attackCoroutine = StartCoroutine(Attack());
                        break;

                    case AttackType.Jump:
                        attackCoroutine = StartCoroutine(JumpAttack());
                        break;

                    case AttackType.Shockwave:
                        attackCoroutine = StartCoroutine(SmashAttack());
                        break;
                }
            }

            return;
        }

        Vector2 movementDirection = GetMovementDirection(direction);
        RefreshDirection(movementDirection);

        Rb.linearVelocity = movementDirection * moveSpeed;
        animator.SetBool("IsMoving", true);
    }

    private Vector2 GetMovementDirection(Vector2 desiredDirection)
    {
        RaycastHit2D forwardHit = Physics2D.CircleCast(
            Rb.position,
            wallCheckRadius,
            desiredDirection,
            wallCheckDistance,
            obstacleLayer
        );

        // If the direct path is clear, keep the chosen side briefly.
        // This prevents switching between direct movement and avoidance every frame.
        if (forwardHit.collider == null)
        {
            if (!isAvoidingWall)
                return desiredDirection;

            clearPathTimer += Time.fixedDeltaTime;

            if (clearPathTimer >= wallClearDelay)
            {
                isAvoidingWall = false;
                avoidanceSide = 0;
                clearPathTimer = 0f;
                return desiredDirection;
            }

            return RotateDirection(desiredDirection, avoidanceSide * wallAvoidanceAngle);
        }

        clearPathTimer = 0f;

        Vector2 leftDirection = RotateDirection(desiredDirection, wallAvoidanceAngle);
        Vector2 rightDirection = RotateDirection(desiredDirection, -wallAvoidanceAngle);

        // Choose a side only once when entering obstacle avoidance.
        if (!isAvoidingWall)
        {
            RaycastHit2D leftHit = Physics2D.CircleCast(
                Rb.position,
                wallCheckRadius,
                leftDirection,
                wallCheckDistance,
                obstacleLayer
            );

            RaycastHit2D rightHit = Physics2D.CircleCast(
                Rb.position,
                wallCheckRadius,
                rightDirection,
                wallCheckDistance,
                obstacleLayer
            );

            bool leftBlocked = leftHit.collider != null;
            bool rightBlocked = rightHit.collider != null;

            if (!leftBlocked && rightBlocked)
                avoidanceSide = 1;
            else if (!rightBlocked && leftBlocked)
                avoidanceSide = -1;
            else if (leftBlocked && rightBlocked)
                avoidanceSide = leftHit.distance >= rightHit.distance ? 1 : -1;
            else
            {
                float leftScore = Vector2.Dot(leftDirection, forwardHit.normal);
                float rightScore = Vector2.Dot(rightDirection, forwardHit.normal);
                avoidanceSide = leftScore >= rightScore ? 1 : -1;
            }

            isAvoidingWall = true;
        }
        else
        {
            // Keep the selected side. Switch only if that side is blocked
            // and the opposite side is completely clear.
            Vector2 currentDirection = RotateDirection(
                desiredDirection,
                avoidanceSide * wallAvoidanceAngle
            );

            Vector2 oppositeDirection = RotateDirection(
                desiredDirection,
                -avoidanceSide * wallAvoidanceAngle
            );

            bool currentBlocked = Physics2D.CircleCast(
                Rb.position,
                wallCheckRadius,
                currentDirection,
                wallCheckDistance,
                obstacleLayer
            ).collider != null;

            bool oppositeBlocked = Physics2D.CircleCast(
                Rb.position,
                wallCheckRadius,
                oppositeDirection,
                wallCheckDistance,
                obstacleLayer
            ).collider != null;

            if (currentBlocked && !oppositeBlocked)
                avoidanceSide *= -1;
        }

        return RotateDirection(desiredDirection, avoidanceSide * wallAvoidanceAngle);
    }

    private Vector2 RotateDirection(Vector2 direction, float angle)
    {
        float radians = angle * Mathf.Deg2Rad;
        float sin = Mathf.Sin(radians);
        float cos = Mathf.Cos(radians);

        return new Vector2(
            direction.x * cos - direction.y * sin,
            direction.x * sin + direction.y * cos
        ).normalized;
    }

    private void SelectNextAttack()
    {
        if (status.GetArmor() > 0)
        {
            if (!hasMovedToArenaCenter)
                selectedAttack = AttackType.Jump;
            else
                selectedAttack = AttackType.Shockwave;
        }
        else
        {
            hasMovedToArenaCenter = false;

            selectedAttack = Random.Range(0, 2) == 0
                ? AttackType.Normal
                : AttackType.Jump;

            nextAttackSwitchTime = Time.time + attackSwitchInterval;
        }

        hasSelectedAttack = true;
    }

    private void RefreshDirection(Vector2 direction)
    {
        facingDirection = new Vector2(
            Mathf.Sign(direction.x),
            Mathf.Sign(direction.y)
        ).normalized;

        animator.SetFloat("DirY", facingDirection.y);

        if (characterSorting != null)
            characterSorting.SetFacingDirection(facingDirection.x);

        OnFacingDirectionChange?.Invoke(armorPhase, facingDirection);
    }

    public bool IsPointBehind(Vector2 point)
    {
        Vector2 directionToPoint = (point - (Vector2)transform.position).normalized;

        float dot = Vector2.Dot(facingDirection, directionToPoint);

        return dot < -0f;
    }

    private void DetectPlayer()
    {
        Collider2D player = Physics2D.OverlapCircle(
            detectionPivot.position,
            detectionRange,
            Layers.Player
        );

        if (player != null)
        {
            target = player.transform;
            hasSelectedAttack = false;
        }
    }

    private IEnumerator Attack()
    {
        canAttack = false;
        windUpEnded = false;

        SetState(EnemyState.Preparing);

        Rb.linearVelocity = Vector2.zero;
        animator.SetBool("IsMoving", false);

        if (target != null)
        {
            direction = ((Vector2)target.position - Rb.position).normalized;
            RefreshDirection(direction);
        }

        animator.SetTrigger("Attack");
        RuntimeManager.PlayOneShot(attackWindUpSound, transform.position);

        yield return new WaitUntil(() =>
            windUpEnded || GetState() != EnemyState.Preparing
        );

        if (GetState() != EnemyState.Preparing)
        {
            attackCoroutine = null;
            hasSelectedAttack = false;
            yield break;
        }

        windUpEnded = false;

        SetState(EnemyState.Attack);

        yield return new WaitUntil(() =>
            GetState() != EnemyState.Attack
        );

        yield return new WaitForSeconds(attack.recoveryTime);

        canAttack = true;
        attackCoroutine = null;
        hasSelectedAttack = false;

        if (GetState() == EnemyState.Idle)
            yield break;
    }

    private IEnumerator JumpAttack()
    {
        canAttack = false;
        windUpEnded = false;
        jumpEnded = false;

        SetState(EnemyState.Preparing);

        Rb.linearVelocity = Vector2.zero;
        animator.SetBool("IsMoving", false);

        Vector2 jumpTarget = status.GetArmor() > 0 && !hasMovedToArenaCenter
            ? (Vector2)arenaCenter.position
            : (Vector2)target.position;

        direction = (jumpTarget - Rb.position).normalized;
        RefreshDirection(direction);

        animator.SetTrigger("Jump");
        RuntimeManager.PlayOneShot(jumpWindUpSound, transform.position);

        yield return new WaitUntil(() =>
            windUpEnded || GetState() != EnemyState.Preparing
        );

        if (GetState() != EnemyState.Preparing)
        {
            attackCoroutine = null;
            hasSelectedAttack = false;
            yield break;
        }

        foreach (var hb in hurtbox)
        {
            hb.enabled = false;
        }

        windUpEnded = false;

        isJumpMoving = true;
        Coroutine movement = StartCoroutine(MoveTowardsTarget(jumpTarget));

        yield return new WaitUntil(() => jumpEnded);

        isJumpMoving = false;
        StopCoroutine(movement);

        foreach (var hb in hurtbox)
        {
            hb.enabled = true;
        }

        if (status.GetArmor() > 0)
            hasMovedToArenaCenter = true;

        SetState(EnemyState.Attack);

        yield return new WaitUntil(() =>
            GetState() != EnemyState.Attack
        );

        yield return new WaitForSeconds(jumpAttack.recoveryTime);

        canAttack = true;
        attackCoroutine = null;
        hasSelectedAttack = false;

        if (GetState() == EnemyState.Idle)
            yield break;
    }

    private IEnumerator SmashAttack()
    {
        canAttack = false;
        isShockwaveSequence = true;
        windUpEnded = false;

        SetState(EnemyState.Preparing);

        Rb.linearVelocity = Vector2.zero;
        animator.SetBool("IsMoving", false);

        if (target != null)
        {
            direction = ((Vector2)target.position - Rb.position).normalized;
            RefreshDirection(direction);
        }

        for (int i = 0; i < 3; i++)
        {
            if (status.GetArmor() <= 0)
                break;

            windUpEnded = false;
            RuntimeManager.PlayOneShot(smashWindUpSound, transform.position);

            SetState(EnemyState.Preparing);
            animator.SetTrigger("Smash");

            yield return new WaitUntil(() =>
                windUpEnded || GetState() != EnemyState.Preparing
            );

            if (GetState() != EnemyState.Preparing)
                break;

            windUpEnded = false;

            SetState(EnemyState.Attack);

            yield return new WaitUntil(() =>
                GetState() != EnemyState.Attack
            );
        }

        if (HasArmor) IsHookable = true;
        hookPoint.UpdateSprite(armorPhase, facingDirection);

        Rb.linearVelocity = Vector2.zero;

        if (status.GetArmor() > 0)
            yield return new WaitForSeconds(shockwaveAttack.recoveryTime);

        isShockwaveSequence = false;
        canAttack = true;
        attackCoroutine = null;
        hasSelectedAttack = false;

        if (GetState() != EnemyState.Idle)
            yield break;
    }

    private IEnumerator MoveTowardsTarget(Vector2 tg)
    {
        while (!jumpEnded)
        {
            if (HasArmor && !hasMovedToArenaCenter)
                tg = arenaCenter.position;

            Vector2 toTarget = tg - Rb.position;
            float distance = toTarget.magnitude;

            if (distance <= 0.15f)
            {
                Rb.linearVelocity = Vector2.zero;
                yield return new WaitForFixedUpdate();
                continue;
            }

            direction = toTarget.normalized;

            float currentJumpSpeed = jumpSpeed;

            if (distance > farJumpDistance)
                currentJumpSpeed *= farJumpSpeedMultiplier;

            Rb.linearVelocity = direction * currentJumpSpeed;

            yield return new WaitForFixedUpdate();
        }

        Rb.linearVelocity = Vector2.zero;
    }

    public void WindUpEnded()
    {
        if (GetState() == EnemyState.Preparing)
            windUpEnded = true;
    }

    public void JumpEnded()
    {
        if (GetState() == EnemyState.Preparing)
            jumpEnded = true;
    }

    public void StartShockwave()
    {
        shockwaveAttack.hitbox.BeginAttack(
            direction,
            shockwaveAttack.damage,
            shockwaveAttack.knockback
        );

        if (shockwaveParticles != null)
        {
            Instantiate(
                shockwaveParticles,
                shockwaveAttack.hitbox.transform.position,
                Quaternion.identity
            );
        }
        RuntimeManager.PlayOneShot(smashSound, transform.position);
        CameraShake.Instance.Shake(0.2f, 0.2f);
        GamepadVibration.Instance.Vibrate(0.2f, 0.2f);
    }

    public void ActivateHitbox()
    {
        attack.hitbox.BeginAttack(
            direction,
            attack.damage,
            attack.knockback
        );

        if (attackParticles != null)
        {
            Instantiate(
                attackParticles,
                attack.hitbox.GetHitboxPos(),
                Quaternion.identity
            );
        }
        RuntimeManager.PlayOneShot(attackSound, transform.position);
        CameraShake.Instance.Shake(0.05f, 0.05f);
        GamepadVibration.Instance.Vibrate(0.05f, 0.05f);
    }

    public void RemoveArmour()
    {
        Debug.Log("RemoveArmour");
        IsHookable = false;
        status.SetArmor(0);
        OnArmorChange?.Invoke();
        OnArmorPhaseChange?.Invoke();
    }

    public void StepSound()
    {
        RuntimeManager.PlayOneShot(walkSound, transform.position);
    }

    public void ActivateJumpHitbox()
    {
        jumpAttack.hitbox.BeginAttack(
            direction,
            jumpAttack.damage,
            jumpAttack.knockback
        );

        if (attackParticles != null)
        {
            Instantiate(
                attackParticles,
                jumpAttack.hitbox.GetHitboxPos(),
                Quaternion.identity
            );
        }
        RuntimeManager.PlayOneShot(jumpSound, transform.position);
        CameraShake.Instance.Shake(0.1f, 0.1f);
        GamepadVibration.Instance.Vibrate(0.1f, 0.1f);
    }

    public void DeactivateHitbox()
    {
        attack.hitbox.EndAttack();
    }

    public void DeactivateJumpHitbox()
    {
        jumpAttack.hitbox.EndAttack();
    }

    public void AttackEnd()
    {
        attack.hitbox.EndAttack();
        jumpAttack.hitbox.EndAttack();
        // ShockwaveHitbox manages its own lifetime via cloned Expand() coroutines

        if (GetState() == EnemyState.Attack)
            SetState(EnemyState.Idle);
    }

    private void StopAllShockwaves()
    {
        shockwaveAttack.hitbox.EndAttack();

        if (shockwaveAttack.hitbox is ShockwaveHitbox sw)
            sw.CancelAllActiveWaves();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Vector2 position = Application.isPlaying && Rb != null
            ? Rb.position
            : (Vector2)transform.position;

        Gizmos.DrawLine(
            position,
            position + facingDirection * 5f
        );
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 pivot = detectionPivot != null
            ? detectionPivot.position
            : transform.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(pivot, detectionRange);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(pivot, loseTargetRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(pivot, attackRange);

        Vector2 castOrigin = transform.position;
        Vector2 desiredDirection = direction.sqrMagnitude > 0.001f
            ? direction.normalized
            : (Vector2)transform.right;

        float angleRadians = wallAvoidanceAngle * Mathf.Deg2Rad;
        float sin = Mathf.Sin(angleRadians);
        float cos = Mathf.Cos(angleRadians);

        Vector2 leftDirection = new Vector2(
            desiredDirection.x * cos - desiredDirection.y * sin,
            desiredDirection.x * sin + desiredDirection.y * cos
        );

        Vector2 rightDirection = new Vector2(
            desiredDirection.x * cos + desiredDirection.y * sin,
            -desiredDirection.x * sin + desiredDirection.y * cos
        );

        Vector2[] castDirections = { desiredDirection, leftDirection, rightDirection };

        for (int i = 0; i < castDirections.Length; i++)
        {
            Vector2 castDirection = castDirections[i];

            RaycastHit2D hit = Physics2D.CircleCast(
                castOrigin,
                wallCheckRadius,
                castDirection,
                wallCheckDistance,
                obstacleLayer
            );

            float castLength = hit.collider != null
                ? hit.distance
                : wallCheckDistance;

            Vector2 castEnd = castOrigin + castDirection * castLength;
            Vector2 perpendicular = new Vector2(-castDirection.y, castDirection.x) * wallCheckRadius;

            if (i == 0)
                Gizmos.color = hit.collider != null ? Color.red : Color.green;
            else if (i == 1)
                Gizmos.color = hit.collider != null ? new Color(1f, 0.4f, 0.4f) : Color.cyan;
            else
                Gizmos.color = hit.collider != null ? new Color(1f, 0.4f, 0.4f) : Color.magenta;

            Gizmos.DrawWireSphere(castOrigin, wallCheckRadius);
            Gizmos.DrawWireSphere(castEnd, wallCheckRadius);
            Gizmos.DrawLine(castOrigin + perpendicular, castEnd + perpendicular);
            Gizmos.DrawLine(castOrigin - perpendicular, castEnd - perpendicular);
            Gizmos.DrawLine(castOrigin, castEnd);

            if (hit.collider != null)
            {
                Gizmos.DrawSphere(hit.point, 0.06f);
                Gizmos.DrawLine(hit.point, hit.point + hit.normal * 0.35f);
            }
        }

        if (isAvoidingWall && avoidanceSide != 0)
        {
            Vector2 selectedDirection = avoidanceSide > 0
                ? leftDirection
                : rightDirection;

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(
                castOrigin,
                castOrigin + selectedDirection * wallCheckDistance
            );
        }
    }

    public override bool AllowedToHook()
    {
        return false;
    }

    protected override void OnTakeDamage(Vector2 damageDirection, DamageData[] damage, float knockback)
    {
        float healthBefore = status.GetHealth();

        base.OnTakeDamage(damageDirection, damage, knockback);

        float healthAfter = status.GetHealth();

        CheckArmorPhase();

        if ((healthBefore > status.GetMaxHealth() * 0.666f &&
             healthAfter <= status.GetMaxHealth() * 0.666f) ||
            (healthBefore > status.GetMaxHealth() * 0.333f &&
             healthAfter <= status.GetMaxHealth() * 0.333f))
        {
            animator.SetTrigger("Hit");
            RuntimeManager.PlayOneShot(roarSound, transform.position);
            CameraShake.Instance.Shake(0.3f, 0.1f);
            GamepadVibration.Instance.Vibrate(0.3f, 0.3f);
            if (attackCoroutine != null)
            {
                StopCoroutine(attackCoroutine);
                attackCoroutine = null;
            }

            attack.hitbox.EndAttack();
            jumpAttack.hitbox.EndAttack();
            StopAllShockwaves();

            canAttack = true;
            isJumpMoving = false;
            isShockwaveSequence = false;

            SetState(EnemyState.Idle);
        }
    }

    protected override void Die()
    {
        RuntimeManager.PlayOneShot(dieSound, transform.position);
        attack.hitbox.EndAttack();
        jumpAttack.hitbox.EndAttack();
        StopAllShockwaves();
        StopAllCoroutines();
        base.Die();
        EventInstance music = EnvironmentDirector.Instance.GetCurrentMusic();
        music.setParameterByName("FinishCrab", 1);
        OnCrabDeath?.Invoke();
        animator.SetBool("IsDead", true);
    }

    public override void Respawn()
    {
        // Stop any attack or movement coroutine left from before death.
        StopAllCoroutines();

        // Make sure none of the Crab's hitboxes remain active.
        attack.hitbox.EndAttack();
        jumpAttack.hitbox.EndAttack();
        StopAllShockwaves();

        // Reset shared enemy state: position, health, colliders, alpha, etc.
        base.Respawn();

        // Reset Crab-specific state.
        target = null;
        direction = Vector2.zero;
        facingDirection = Vector2.zero;

        isAvoidingWall = false;
        avoidanceSide = 0;
        clearPathTimer = 0f;

        armorPhase = 0;
        hasMovedToArenaCenter = false;

        canAttack = true;
        windUpEnded = false;
        jumpEnded = false;
        isJumpMoving = false;
        isShockwaveSequence = false;

        hasSelectedAttack = false;
        selectedAttack = AttackType.Normal;
        attackCoroutine = null;

        // Restore the hook point's original position.
        Vector3 hookPosition = hookPoint.transform.localPosition;
        hookPosition.x = hookPointInitialX;
        hookPosition.y = hookPointInitialY;
        hookPoint.transform.localPosition = hookPosition;

        // Reset the Animator, including its death animation/state.
        animator.Rebind();
        animator.Update(0f);

        animator.SetBool("IsDead", false);
        animator.SetBool("IsMoving", false);

        // Notify anything listening to armor phase changes, e.g. the health bar.
        attack.hitbox.EndAttack();
        jumpAttack.hitbox.EndAttack();
        StopAllShockwaves();

        status.SetArmor(0);

        OnArmorPhaseChange?.Invoke();
        OnArmorChange?.Invoke();
        OnCrabRespawn?.Invoke();
    }
}