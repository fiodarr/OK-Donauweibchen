
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

//TODO: [TODO-3D-037] Migrate `Drowned` player detection, lurching movement, directional animation parameters, and combat overrides from 2D XY to 3D XZ.
// Why: `Physics2D.OverlapCircle` and `Vector2.Distance` only operate in 2D XY, assigning `Vector2` to `Rb.linearVelocity` discards Z movement and overwrites
// 3D vertical gravity velocity, and 4-quadrant `MoveX`/`MoveY` sprite blend trees are unnecessary when a 3D character mesh rotates around Y to face its target.
// Approach: Use `Physics.OverlapSphere` and `Vector3.Distance`, compute horizontal XZ `Vector3 direction`, assign `new Vector3(dir.x * moveSpeed, Rb.linearVelocity.y, dir.z * moveSpeed)`
// while preserving vertical gravity, rotate the 3D Drowned rig around Y (`Quaternion.LookRotation(dir, Vector3.up)`), update `OnTakeDamage` and `Hook` to `Vector3`,
// and ensure 3D walk/attack/recovery clips retain critical animation events (`AllowMove`, `ForbidMove`, `ActivateHitbox`, `DeActivateHitbox`, `GetStuck`, `RecoveryEnd`).
// Dependencies: BaseEnemy, FlashController, Hitbox, Drowned.prefab.
public class Drowned : BaseEnemy
{
    [Header("Detection")]
    [SerializeField] private float detectionRange = 7f;
    [SerializeField] private float loseTargetRange = 10f;
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private FlashController flashController;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;

    [SerializeField] private EventReference stepSound;
    [SerializeField] private EventReference dieSound;
    [SerializeField] private EventReference windUpSound;
    [SerializeField] private EventReference attackSound;
    [SerializeField] private GameObject attackParticles;
    [SerializeField] Transform detectionPivot;

    private Transform target;
    [SerializeField] private Animator animator;
    private Coroutine attackRoutine;
    private Vector2 direction;

    private bool canMove = true;
    private bool recoveryEnded = false;
    private bool hasAttackSlot = false;

    private bool isStuck = false;
    private bool hasHitTarget = false;
    [SerializeField] private AttackData attack;

    private void OnEnable()
    {
        attack.hitbox.OnHit += HandleHit;
    }

    private void OnDisable()
    {
        attack.hitbox.OnHit -= HandleHit;
    }

    private void HandleHit()
    {
        hasHitTarget = true;
    }

    private void Update()
    {
        if (GetState() != EnemyState.Idle)
            return;

        if (GetState() == EnemyState.Pingponged)
            return;

        if (target == null)
        {
            DetectPlayer();
            return;
        }

        if (Vector2.Distance(detectionPivot.position, target.position) > loseTargetRange)
            target = null;
    }

    private void FixedUpdate()
    {
        if (GetState() == EnemyState.Pingponged)
            return;

        if (GetState() != EnemyState.Idle)
        {
            Rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsMoving", false);
            return;
        }

        if (target != null &&
            Vector2.Distance(detectionPivot.position, target.position) < attackRange)
        {
            Rb.linearVelocity = Vector2.zero;

            if (attackRoutine == null)
            {
                if (!EnemyAttackManager.TryAcquire(this))
                    return;

                direction = ((Vector2)target.position - Rb.position).normalized;

                animator.SetFloat("MoveX", direction.x);
                animator.SetFloat("MoveY", direction.y);

                attackRoutine = StartCoroutine(PerformAttack());
            }

            return;
        }

        if (target == null)
        {
            Rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsMoving", false);
            return;
        }

        direction = ((Vector2)target.position - Rb.position).normalized;

        if (!canMove)
        {
            Rb.linearVelocity = direction * moveSpeed;
        }

        animator.SetBool("IsMoving", true);
        animator.SetFloat("MoveX", direction.x);
        animator.SetFloat("MoveY", direction.y);
    }

    private IEnumerator PerformAttack()
    {
        hasHitTarget = false;
        isStuck = false;
        recoveryEnded = false;

        RuntimeManager.PlayOneShot(windUpSound, transform.position);
        Debug.Log("Attack start");

        SetState(EnemyState.Attack);
        animator.SetBool("IsInWindUp", true);

        yield return new WaitForSeconds(1f);

        if (target != null)
            direction = ((Vector2)target.position - Rb.position).normalized;

        animator.SetFloat("MoveX", direction.x);
        animator.SetFloat("MoveY", direction.y);

        animator.SetBool("IsInWindUp", false);
        RuntimeManager.PlayOneShot(attackSound, transform.position);

        yield return new WaitUntil(() => isStuck == true);

        ReleaseAttackSlot();

        if (!hasHitTarget)
        {
            animator.SetBool("IsStuck", true);
            SetState(EnemyState.Vulnerable);
            status.AddDamageModifier(GlobalModifiers.Instance.Get("Vulnerable"));
            flashController.FlashMultiple(5, 0.3f, 0.3f, 0.5f);
            yield return new WaitForSeconds(3f);
        }

        animator.SetBool("IsStuck", false);

        yield return new WaitUntil(() => recoveryEnded == true);

        status.RemoveDamageModifier(GlobalModifiers.Instance.Get("Vulnerable"));
        SetState(EnemyState.Idle);

        yield return new WaitForSeconds(1f);

        attackRoutine = null;
    }

    private void DetectPlayer()
    {
        Collider2D player = Physics2D.OverlapCircle(
            detectionPivot.position,
            detectionRange,
            Layers.Player
        );

        if (player != null)
            target = player.transform;
    }

    private void ReleaseAttackSlot()
    {
        if (!hasAttackSlot)
            return;

        EnemyAttackManager.Release(this);
        hasAttackSlot = false;
    }

    protected override void OnTakeDamage(Vector2 damageDirection, DamageData[] damage, float knockback)
    {
        animator.SetTrigger("hit");
        base.OnTakeDamage(damageDirection, damage, knockback);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 pivotPosition = detectionPivot != null
            ? detectionPivot.position
            : transform.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(pivotPosition, detectionRange);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(pivotPosition, loseTargetRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(pivotPosition, attackRange);
    }

    public void AllowMove()
    {
        canMove = true;
    }

    public void ActivateHitbox()
    {
        attack.hitbox.BeginAttack(
            direction,
            attack.damage,
            attack.knockback
        );

        Instantiate(attackParticles, attack.hitbox.GetHitboxPos(), Quaternion.identity);
    }

    public void DeActivateHitbox()
    {
        attack.hitbox.EndAttack();
    }

    public void RecoveryEnd()
    {
        recoveryEnded = true;
        isStuck = false;
    }

    public void GetStuck()
    {
        isStuck = true;
    }

    public void ForbidMove()
    {
        canMove = false;
        RuntimeManager.PlayOneShot(stepSound, transform.position);
    }

    public override void Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed)
    {
        if (GetState() != EnemyState.Attack)
            StartCoroutine(HookRoutine(origin, direction, offset, pullSpeed));
    }

    protected override void Die()
    {
        RuntimeManager.PlayOneShot(dieSound, transform.position);
        attack.hitbox.EndAttack();
        StopAllCoroutines();
        base.Die();
        animator.SetBool("IsDead", true);
        ReleaseAttackSlot();
    }

    protected override void OnPullStart()
    {
        animator.SetBool("IsHooked", true);
    }

    protected override void OnPullEnd()
    {
        animator.SetBool("IsHooked", false);
        base.OnPullEnd();
    }

    public override void Respawn()
    {
        StopAllCoroutines();

        attack.hitbox.EndAttack();
        ReleaseAttackSlot();

        base.Respawn();

        target = null;
        attackRoutine = null;

        canMove = true;
        recoveryEnded = false;
        hasAttackSlot = false;

        isStuck = false;
        hasHitTarget = false;
        direction = Vector2.zero;

        animator.Rebind();
        animator.Update(0f);

        animator.SetBool("IsDead", false);
        animator.SetBool("IsMoving", false);
        animator.SetBool("IsInWindUp", false);
        animator.SetBool("IsStuck", false);
        animator.SetBool("IsHooked", false);
    }
}
