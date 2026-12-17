using FMODUnity;
using System.Collections;
using UnityEngine;

//TODO: [TODO-3D-038] Migrate `Shrimp` ranged detection, target-facing rotation, projectile spawn orientation, and `OnTakeDamage` from 2D XY to 3D XZ.
// Why: `Physics2D.OverlapCircle` and `Vector2.Distance` miss 3D player colliders and Z depth, and `Shoot()` computes a 2D XY `shootDirection` rotated around Z
// (`Quaternion.Euler(0f, 0f, angle)`), which launches projectiles in the vertical XY plane instead of toward the player in 3D space.
// Approach: Replace `Physics2D.OverlapCircle` with `Physics.OverlapSphere` and `Vector2.Distance` with `Vector3.Distance`, rotate the 3D Shrimp model around Y
// toward `target`, orient spawned projectiles in `Shoot()` with `Quaternion.LookRotation(shootDirection3D, Vector3.up)` (aimed at player chest/pivot height),
// and update `OnTakeDamage` signature to `Vector3`.
// Dependencies: BaseEnemy, ProjectileMovement (TODO-3D-039), PermanentHitbox (TODO-3D-005), Shimp.prefab, Bubble.prefab.
public class Shrimp : BaseEnemy
{
    private static readonly int Dead = Animator.StringToHash("IsDead");
    private static readonly int Attack = Animator.StringToHash("attack");
    private static readonly int Hit = Animator.StringToHash("Hit");

    [Header("Detection")]
    [SerializeField] private float detectionRange = 7f;
    [SerializeField] private float loseTargetRange = 10f;
    [SerializeField] private float attackRange = 5f;

    [Header("Attack")]
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectileSpawnPoint;

    [Header("References")]
    [SerializeField] private Animator animator;

    [SerializeField] private EventReference attackSound;
    [SerializeField] private EventReference getHitSound;
    [SerializeField] private EventReference dieSound;

    private Transform target;
    private Vector2 direction;
    private Coroutine attackRoutine;
    private bool canAttack = true;

    private void Update()
    {
        
        if (GetState() != EnemyState.Idle)
            return;

        if (target == null)
        {
            DetectPlayer();
            return;
        }

        if (Vector2.Distance(transform.position, target.position) > loseTargetRange)
            target = null;
    }

    private void FixedUpdate()
    {
        if (GetState() != EnemyState.Idle)
            return;

        if (target == null)
            return;

        direction = ((Vector2)target.position - Rb.position).normalized;

        //animator.SetFloat("MoveX", direction.x);
        //animator.SetFloat("MoveY", direction.y);

        if (Vector2.Distance(transform.position, target.position) <= attackRange &&
            canAttack && attackRoutine == null)
        {
            attackRoutine = StartCoroutine(PerformAttack());
        }
    }

    private IEnumerator PerformAttack()
    {
        canAttack = false;
        SetState(EnemyState.Attack);

        //animator.SetBool("IsAttacking", true);


        Shoot();

        //animator.SetBool("IsAttacking", false);
        SetState(EnemyState.Idle);

        yield return new WaitForSeconds(attackCooldown);

        canAttack = true;
        attackRoutine = null;
    }

    private void DetectPlayer()
    {
        Collider2D player = Physics2D.OverlapCircle(
            transform.position,
            detectionRange,
            Layers.Player
        );

        if (player != null)
            target = player.transform;
    }

    private void Shoot()
    {
        if (projectilePrefab == null || projectileSpawnPoint == null || target == null)
            return;

        Vector2 shootDirection =
            ((Vector2)target.position - (Vector2)projectileSpawnPoint.position).normalized;

        RuntimeManager.PlayOneShot(attackSound, transform.position);
        animator.SetTrigger(Attack);
        
        GameObject projectile = Instantiate(
            projectilePrefab,
            projectileSpawnPoint.position,
            Quaternion.identity
        );

        float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
        projectile.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        projectile.GetComponent<PermanentHitbox>().AddToIgnore(this);
    }

    protected override void OnTakeDamage(Vector2 damageDirection, DamageData[] damage, float knockback)
    {
        base.OnTakeDamage(damageDirection, damage, knockback);
        
        RuntimeManager.PlayOneShot(getHitSound);
        if (GetState() != EnemyState.Attack)
        {
            animator.SetTrigger(Hit);
        }

    }

    protected override void Die()
    {
        StopAllCoroutines();
        base.Die();
        RuntimeManager.PlayOneShot(dieSound, transform.position);
        animator.SetBool(Dead, true);
    }

    public override void Respawn()
    {
        //animator.SetBool("IsDead", false);
        //animator.Rebind();
        //animator.Update(0f);
        canAttack = true;
        attackRoutine = null;
        target = null;
        base.Respawn();
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 pivotPosition = transform.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(pivotPosition, detectionRange);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(pivotPosition, loseTargetRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(pivotPosition, attackRange);
    }
    
    
}