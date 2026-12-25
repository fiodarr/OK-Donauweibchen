
using System;
using System.Collections;
using System.Linq;
using FMODUnity;
using FMOD.Studio;
using UnityEngine;

//TODO: [TODO-3D-034] Migrate `ChargingEnemy` detection, line-of-sight, sinusoidal charge movement, wall-stun collision, and facing rotation from 2D XY to 3D XZ.
// Why: `Physics2D.OverlapCircle` and `Physics2D.Linecast` miss 3D player/wall colliders; 2D `Vector2` movement and `new Vector2(-direction.y, direction.x)`
// swim in the vertical XY plane instead of across the 3D XZ ground plane; `OnCollisionStay2D` never triggers on 3D walls; `CharacterSorting` negative X-scale
// flipping inverts 3D mesh normals; and `RotateBubbles` uses Z-axis `Euler(0, 0, angle)` instead of 3D orientation.
// Approach: Remove `CharacterSorting`, detect the player with `Physics.OverlapSphere` and elevated `Physics.Linecast(..., Layers.Walls)`, compute retreat and
// `Plunge(Vector3 targetPosition)` motion on the XZ plane with `Vector3 perpendicular = Vector3.Cross(Vector3.up, directionXZ)` via 3D `Rb.MovePosition`,
// detect wall stuns in `OnCollisionStay(Collision)` against `Layers.Walls`, rotate the 3D mesh smoothly around Y (`Quaternion.LookRotation(directionXZ, Vector3.up)`),
// orient `bubbles` in 3D, update `OnTakeDamage`/`Hook` signatures to `Vector3`, and preserve the `WindUpEnded` animation event on 3D wind-up clips.
// Dependencies: BaseEnemy, Bass, BassScripted, FlashController, Layers, Bass.prefab.
public class ChargingEnemy : BaseEnemy
{
    [Header("Detection")]
    [SerializeField] private float detectionRange = 7f;

    [Header("Prepare")]
    [SerializeField] private float prepareTime = 0.5f;

    [Header("Wall Collision")]
    [SerializeField] private float wallCollisionDelay = 0.1f;

    [SerializeField] private ParticleSystem bubbles;

    [SerializeField] private EventReference agroSound;
    [SerializeField] private EventReference chaseSound;
    [SerializeField] private EventReference biteSound;
    [SerializeField] private EventReference dieSound;

    [Header("Plunge")]
    [SerializeField] private float plungeSpeed = 12f;

    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float curveAmplitude = 1f;
    [SerializeField] private float curveFrequency = 3f;
    [SerializeField] private AttackData attack;

    [Header("Recovery")]
    [SerializeField] private float recoverTime = 3f;

    protected bool hitSolid;
    private bool canHitWall;
    private bool windUpEnded;

    private Transform target;

    private Animator animator;
    private FlashController flash;
    private CharacterSorting characterSorting;

    private Coroutine attackCoroutine;
    private EventInstance chaseInstance;

    private bool hasAttackSlot;

    protected override void Awake()
    {
        base.Awake();
        bubbles.Stop();
        animator = GetComponent<Animator>();
        flash = GetComponent<FlashController>();
        characterSorting = GetComponent<CharacterSorting>();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.CurrentState != GameState.Gameplay) return;
        if (GetState() == EnemyState.Died) return;
        if (GetState() == EnemyState.Pingponged) return;
        if (GetState() == EnemyState.Stunned) return;
        if (GetState() != EnemyState.Idle) return;

        Collider2D player = Physics2D.OverlapCircle(
            transform.position,
            detectionRange,
            Layers.Player
        );

        if (player == null)
        {
            animator.SetBool("IsMoving", false);
            return;
        }

        RaycastHit2D wallHit = Physics2D.Linecast(
            transform.position,
            player.transform.position,
            Layers.Walls
        );

        if (wallHit.collider != null)
        {
            animator.SetBool("IsMoving", false);
            return;
        }

        target = player.transform;

        float distance = Vector2.Distance(Rb.position, target.position);

        if (distance > 4f || hitSolid)
        {
            animator.SetBool("IsMoving", false);

            if (attackCoroutine == null)
                attackCoroutine = StartCoroutine(Attack());

            return;
        }

        animator.SetBool("IsMoving", true);

        Vector2 direction = (Rb.position - (Vector2)target.position).normalized;

        RefreshDirection(direction);

        Vector2 perpendicular = new Vector2(-direction.y, direction.x);

        Vector2 movement = direction * moveSpeed * Time.fixedDeltaTime;
        float curve = Mathf.Sin(Time.time * curveFrequency)
                      * curveAmplitude * Time.fixedDeltaTime;

        Rb.MovePosition(Rb.position + movement + perpendicular * curve);
    }

    protected override void OnTakeDamage(
        Vector3 damageDirection,
        DamageData[] damage,
        float knockback)
    {
        if (GetState() == EnemyState.Preparing)
        {
            windUpEnded = false;

            if (attackCoroutine != null)
            {
                StopCoroutine(attackCoroutine);
                attackCoroutine = null;
            }

            animator.SetBool("IsAttacking", false);
            ReleaseAttackSlot();

            SetState(EnemyState.Idle);
        }

        if (GetState() != EnemyState.Attack)
        {
            animator.SetTrigger("Hit");
        }

        base.OnTakeDamage(damageDirection, damage, knockback);
    }

    private IEnumerator Attack()
    {
        animator.SetBool("IsMoving", false);

        SetState(EnemyState.Preparing);

        windUpEnded = false;
        hasAttackSlot = false;

        Vector2 direction = ((Vector2)target.position - Rb.position).normalized;
        RefreshDirection(direction);

        animator.SetTrigger("WindUpStart");

        if (GetState() != EnemyState.Preparing)
        {
            attackCoroutine = null;
            yield break;
        }

        RuntimeManager.PlayOneShot(agroSound, transform.position);

        yield return new WaitUntil(() =>
            windUpEnded || GetState() != EnemyState.Preparing
        );

        if (GetState() != EnemyState.Preparing)
        {
            ReleaseAttackSlot();
            attackCoroutine = null;
            yield break;
        }

        windUpEnded = false;

        chaseInstance = RuntimeManager.CreateInstance(chaseSound);
        RuntimeManager.AttachInstanceToGameObject(chaseInstance, gameObject);
        chaseInstance.start();

        animator.SetTrigger("AttackStart");
        bubbles.Play();

        yield return StartCoroutine(Plunge(target.position));

        if (chaseInstance.isValid())
            chaseInstance.setParameterByName("HitSmth", 1);

        ReleaseAttackSlot();
        StopChargeEffects();

        if (GetState() != EnemyState.Vulnerable)
        {
            RuntimeManager.PlayOneShot(biteSound, transform.position);
            SetState(EnemyState.Idle);
        }
        else
        {
            yield return new WaitForSeconds(recoverTime);

            SetState(EnemyState.Idle);
            animator.SetBool("IsStunned", false);

            status.RemoveDamageModifier(
                GlobalModifiers.Instance.Get("Vulnerable")
            );
        }

        attackCoroutine = null;
    }

    private void StopChargeEffects()
    {
        bubbles.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        if (chaseInstance.isValid())
        {
            chaseInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            chaseInstance.release();
            chaseInstance = default;
        }
    }

    private void ReleaseAttackSlot()
    {
        if (!hasAttackSlot)
            return;

        EnemyAttackManager.Release(this);
        hasAttackSlot = false;
    }

    protected IEnumerator Plunge(Vector2 targetPosition)
    {
        SetState(EnemyState.Attack);

        hitSolid = false;
        canHitWall = false;

        Vector2 direction = (targetPosition - Rb.position).normalized;
        Vector2 perpendicular = new Vector2(-direction.y, direction.x);

        RefreshDirection(direction);

        float time = 0f;

        animator.SetBool("IsAttacking", true);

        attack.hitbox.BeginAttack(
            (Vector2)transform.position - targetPosition,
            attack.damage,
            attack.knockback
        );

        while (!hitSolid && !attack.hitbox.hitObjects.Any(h =>
            h != null &&
            h.GetComponent<CuttableGrass>() == null &&
            h.GetComponentInChildren<CuttableGrass>() == null))
        {
            time += Time.fixedDeltaTime;

            if (!canHitWall && time >= wallCollisionDelay)
                canHitWall = true;

            Vector2 movement = direction * plungeSpeed * Time.fixedDeltaTime;

            float curve = Mathf.Sin(time * curveFrequency) *
                          curveAmplitude * Time.fixedDeltaTime;

            if (GetState() != EnemyState.Stunned && GetState() != EnemyState.Pingponged)
                Rb.MovePosition(Rb.position + movement + perpendicular * curve);

            yield return new WaitForFixedUpdate();
        }

        Debug.Log("I hit smth!");

        canHitWall = false;

        attack.hitbox.EndAttack();
        animator.SetBool("IsAttacking", false);
    }

    protected override void OnCollisionStay2D(Collision2D collision)
    {
        base.OnCollisionStay2D(collision);

        if (!canHitWall || hitSolid || GetState() != EnemyState.Attack)
            return;

        int collisionLayer = collision.collider.gameObject.layer;

        if (((1 << collisionLayer) & Layers.Walls) == 0)
            return;

        hitSolid = true;
        canHitWall = false;

        Rb.linearVelocity = Vector2.zero;

        SetState(EnemyState.Vulnerable);
        status.AddDamageModifier(GlobalModifiers.Instance.Get("Vulnerable"));

        flash.FlashMultiple(7, 0.15f, 0.25f, 0.6f);
        animator.SetTrigger("Hit");
        animator.SetBool("IsMoving", false);
    }

    public void WindUpEnded()
    {
        if (GetState() == EnemyState.Preparing)
            windUpEnded = true;
    }

    private void RefreshDirection(Vector2 direction)
    {
        animator.SetFloat("VerticalDirection", direction.y);

        if (characterSorting != null)
            characterSorting.SetFacingDirection(direction.x);

        RotateBubbles(direction);
    }

    private void RotateBubbles(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.001f) return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);

        bubbles.transform.rotation = targetRotation;
    }

    public override void Hook(
        Vector2 origin,
        Vector2 direction,
        float offset,
        float pullSpeed)
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        StopChargeEffects();

        hitSolid = false;
        canHitWall = false;
        windUpEnded = false;
        target = null;

        ReleaseAttackSlot();

        animator.SetTrigger("Hit");
        animator.SetBool("IsStunned", true);

        base.Hook(origin, direction, offset, pullSpeed);
    }

    protected override IEnumerator HookRoutine(
        Vector2 origin,
        Vector2 direction,
        float offset,
        float pullSpeed)
    {
        yield return base.HookRoutine(origin, direction, offset, pullSpeed);

        animator.SetBool("IsStunned", false);
    }

    protected override void Die()
    {
        RuntimeManager.PlayOneShot(dieSound, transform.position);

        StopChargeEffects();

        attack.hitbox.EndAttack();
        canHitWall = false;

        StopAllCoroutines();

        ReleaseAttackSlot();

        base.Die();

        animator.SetBool("Died", true);
    }

    public override void Respawn()
    {
        StopAllCoroutines();
        StopChargeEffects();

        animator.Rebind();
        animator.Update(0f);
        attack.hitbox.EndAttack();

        EnemyAttackManager.Release(this);

        base.Respawn();

        hitSolid = false;
        canHitWall = false;
        windUpEnded = false;
        target = null;
        attackCoroutine = null;

        ReleaseAttackSlot();
        hasAttackSlot = false;

        animator.Rebind();
        animator.Update(0f);

        animator.SetBool("IsMoving", false);
        animator.SetBool("Died", false);
    }

    protected override void ResetConditions()
    {
        animator.SetBool("IsMoving", false);
        animator.SetTrigger("Hit");

        base.ResetConditions();
    }

    public override void Stun()
    {
        animator.SetTrigger("Hit");
        animator.SetBool("IsStunned", true);

        ResetConditions();
        SetState(EnemyState.Stunned);
    }

    public void Unstun()
    {
        animator.SetBool("IsStunned", false);

        ResetConditions();
        SetState(EnemyState.Idle);
    }

    protected IEnumerator RecoverFromCharge()
    {
        if (GetState() == EnemyState.Vulnerable)
        {
            yield return new WaitForSeconds(recoverTime);

            if (IsDead)
                yield break;

            animator.SetBool("IsStunned", false);

            status.RemoveDamageModifier(
                GlobalModifiers.Instance.Get("Vulnerable")
            );
        }

        if (!IsDead)
            SetState(EnemyState.Idle);
    }
}
