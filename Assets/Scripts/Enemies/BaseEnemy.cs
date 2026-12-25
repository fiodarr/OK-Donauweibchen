
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FMODUnity;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

//TODO: [TODO-3D-033] Migrate `BaseEnemy` from 2D physics/rendering (`Rigidbody2D`, `Collider2D[]`, `OnCollisionStay2D`, `ForceMode2D`,
// `SpriteRenderer` alpha fade, `ShadowCaster2D`, and `Vector2` positions/directions) to 3D physics and 3D `Renderer` visuals.
// Why: `Rigidbody2D`, `Collider2D[]`, `ForceMode2D.Impulse`, and `OnCollisionStay2D` (used for ping-pong wall/enemy ricochet damage) cannot
// interact with 3D level or player colliders; `PullTowards` uses `Vector2.Lerp`, which snaps `transform.position.z` to `0f` when hooked;
// and `SpriteRenderer`/`ShadowCaster2D` do not exist on 3D `MeshRenderer`/`SkinnedMeshRenderer` enemy rigs.
// Approach: Replace `Rigidbody2D` with 3D `Rigidbody` (freeze X/Z rotation, replace `Rb.simulated = true` with `Rb.isKinematic = false` / `detectCollisions = true`),
// replace `Collider2D[] hurtbox` with 3D `Collider[]`, migrate `OnTakeDamage`/`ApplyKnockback`/`Hook`/`PullTowards`/`GetPosition`/`TryDrawKickTrajectory`
// to `Vector3` (keeping knockback and pulls on the XZ plane while preserving ground Y), handle ping-pong impacts in `OnCollisionStay(Collision)`
// against `Layers.Walls` (requiring walkable floors to use a separate `Ground` layer!), and replace `SpriteRenderer`/`ShadowCaster2D` death fade
// with 3D `Renderer.shadowCastingMode` and material alpha/dither/dissolve via `MaterialPropertyBlock`.
// Dependencies: Hitable, IHookable, KickTrajectoryVisual, InputPromptVisual, Layers, ChargingEnemy, Crab, Drowned, Shrimp, enemy prefabs.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EntityStatus))]
public class BaseEnemy : Hitable, IHookable, IIntensityEmitter
{
    public enum EnemyState
    {
        Idle,
        Preparing,
        Attack,
        Vulnerable,
        Hooked,
        Stunned,
        Pingponged,
        Died
    }

    [SerializeField] private InputPromptVisual kickPrompt;
    [SerializeField] private GameObject hitParticlesPrefab;
    [SerializeField] private GameObject deathParticlesPrefab;
    private Vector3 startPosition;
    [SerializeField] private ShadowCaster2D shadowCaster;
    private Quaternion startRotation;
    private EnemyState currentState = EnemyState.Idle;

    protected EntityStatus status;
    [SerializeField] private float knockbackForce = 5f;

    [SerializeField] private float knockbackPingPongMultiplier = 2f;
    [SerializeField] private float knockbackPingPongTime = 1f;
    [SerializeField] private KickTrajectoryVisual kickTrajectory;
    private Vector2 lastKickDirection;

    [SerializeField] private EventReference pingPongSound;

    [SerializeField] protected Collider2D[] hurtbox;
    [SerializeField] private GameObject[] toTurnOffOnDeath;
    
    [SerializeField] private PopupData VulnerablePopup;
    [SerializeField] public Transform pivot;

    protected Rigidbody2D Rb;
    private SpriteRenderer spriteRenderer;

    private Coroutine stunCoroutine = null;
    private Coroutine pingpongCoroutine = null;

    private DamageData pingPongAttack;

    private bool canShowKickPrompt = true;

    public bool IsDead => currentState == EnemyState.Died;
    public event Action OnDirectionChange;

    [SerializeField] private IntensityMonitor.IntensityLevel emittedLevel = IntensityMonitor.IntensityLevel.Low;

    protected virtual void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        status = GetComponent<EntityStatus>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        startPosition = transform.position;
        startRotation = transform.rotation;

        pingPongAttack = new DamageData()
        {
            amount = status.GetMaxHealth() * 0.4f + 1,
            tag = AttackDataTag.Default,
            type = DamageType.Physical
        };
    }

    private void SpawnParticles(GameObject prefab)
    {
        if (prefab == null) return;

        Instantiate(prefab, transform.position, Quaternion.identity);
    }

    protected virtual void Start()
    {
        RestSpotManager.Instance.enemies.Add(this);
    }

    protected override void OnTakeDamage(Vector3 damageDirection, DamageData[] damage, float knockback)
    {
        float healthBefore = status.GetHealth();

        status.TakeDamage(damage);
        SpawnParticles(hitParticlesPrefab);

        if (status.GetHealth() <= 0)
            Die();

        bool isPingPong = false;

        if (currentState == EnemyState.Stunned
            && damage.Any(d => d.tag == AttackDataTag.PingPongTrigger))
        {
            RuntimeManager.PlayOneShot(pingPongSound);
            StartPingPong(knockbackPingPongTime);
            isPingPong = true;
        }

        ApplyKnockback(isPingPong ? damageDirection.normalized : lastKickDirection, knockback);
    }

    private void ApplyKnockback(Vector2 direction, float amount)
    {
        Rb.AddForce(
            direction * knockbackForce * amount
            * (currentState == EnemyState.Pingponged ? knockbackPingPongMultiplier : 1),
            ForceMode2D.Impulse);
    }

    protected virtual void Die()
    {
        SetState(EnemyState.Died);

        StopAllCoroutines();
        HideKickVisuals();

        HitStopManager.Instance.Stop(0.35f, 0f);
        CameraShake.Instance.Shake(0.02f, 0.04f);
        GamepadVibration.Instance.Vibrate(2, 0.05f);

        Rb.linearVelocity = Vector2.zero;
        Rb.angularVelocity = 0f;

        foreach (Collider2D col in hurtbox)
        {
            col.enabled = false;
        }

        foreach (GameObject obj in toTurnOffOnDeath)
        {
            obj.SetActive(false);
        }

        StartCoroutine(FadeOut());
        SpawnParticles(deathParticlesPrefab);
    }

    public virtual void Respawn()
    {
        StopAllCoroutines();

        transform.position = startPosition;
        transform.rotation = startRotation;

        Rb.linearVelocity = Vector2.zero;
        Rb.angularVelocity = 0f;

        Rb.simulated = true;

        foreach (Collider2D col in hurtbox)
        {
            col.enabled = true;
        }

        foreach (GameObject obj in toTurnOffOnDeath)
        {
            obj.SetActive(true);
        }

        status.ResetStatus();

        //dont touch if you dont know what youre doing ദ്ദി( • ᴗ - ) ✧
        currentState = EnemyState.Idle;

        Color color = spriteRenderer.color;
        color.a = 1f;
        spriteRenderer.color = color;

        if (shadowCaster != null)
        {
            shadowCaster.enabled = true;
        }
    }

    public virtual void Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed)
    {
        StartCoroutine(HookRoutine(origin, direction, offset, pullSpeed));
    }

    protected virtual IEnumerator HookRoutine(Vector2 origin, Vector2 direction, float offset, float pullSpeed)
    {
        SetState(EnemyState.Hooked);

        Vector2 destination = origin + direction.normalized * offset;
        float distance = Vector2.Distance(transform.position, destination);
        float pullDuration = distance / pullSpeed;

        OnPullStart();

        yield return PullTowards(origin + direction.normalized * offset, pullDuration);
        OnDirectionChange?.Invoke();
        
        stunCoroutine = StartCoroutine(StunRoutine(2f));
        yield return stunCoroutine;

        Debug.Log("STUN ENDED");
        OnPullEnd();
    }

    private IEnumerator StunRoutine(float duration)
    {
        SetState(EnemyState.Stunned);

        yield return new WaitForSeconds(duration);

        SetState(EnemyState.Idle);
        OnPullEnd();
        stunCoroutine = null;
    }

    private IEnumerator PullTowards(Vector2 destination, float duration = 0.15f)
    {
        Vector2 startPosition = transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            this.transform.position = Vector2.Lerp(startPosition, destination, t);
            yield return null;
        }

        this.transform.position = destination;
    }

    public Vector2 GetPosition()
    {
        return Rb.position;
    }

    public virtual bool AllowedToHook()
    {
        return true;
    }

    public virtual void Stun(float duration)
    {
        throw new NotImplementedException();
    }

    public virtual void Stun()
    {
        SetState(EnemyState.Stunned);
    }

    public virtual void DeStun()
    {
        SetState(EnemyState.Idle);
    }

    protected virtual void ResetConditions()
    {
        StopAllCoroutines();
        SetState(EnemyState.Idle);
    }

    protected void SetState(EnemyState state)
    {
        if (currentState == EnemyState.Died)
        {
            return;
        }

        if (VulnerablePopup && state == EnemyState.Vulnerable)
            PopupManager.Instance.TriggerPopup(VulnerablePopup);

        UpdateKickPrompt(state);

        currentState = state;

        Debug.Log(currentState);
    }

    private void UpdateKickPrompt(EnemyState state)
    {
        if (kickPrompt == null || kickTrajectory == null)
            return;

        if (currentState == EnemyState.Stunned && state != EnemyState.Stunned)
        {
            kickPrompt.Hide();
        }

        if (state == EnemyState.Stunned && canShowKickPrompt)
        {
            kickPrompt.Show();
        }
    }

    public virtual void TryDrawKickTrajectory(Vector2 origin)
    {
        if (kickPrompt == null || kickTrajectory == null)
            return;

        if (currentState != EnemyState.Stunned || !canShowKickPrompt)
        {
            kickTrajectory.Hide();
            return;
        }

        Vector2 enemyPosition = pivot? pivot.position : Rb.position;

        Vector2 kickDirection = (enemyPosition - origin).normalized;
        Vector2 trajectoryOrigin = enemyPosition - kickDirection * 0.5f;

        lastKickDirection = kickDirection;

        if (!kickPrompt.IsShown)
        {
            kickPrompt.Show();
        }

        kickTrajectory.Draw(
            trajectoryOrigin,
            kickDirection,
            5f
        );
    }

    public void HideKickTrajectory()
    {
        if (kickTrajectory != null)
        {
            kickTrajectory.Hide();
            kickPrompt.Hide();
        }
    }

    protected virtual void OnPullStart()
    {
    }

    protected virtual void OnPullEnd()
    {
        canShowKickPrompt = true;
    }

    private IEnumerator FadeOut()
    {
        float duration = 2f;
        float elapsed = 0f;

        Color originalColor = spriteRenderer.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            Color color = originalColor;
            color.a = 1f - Mathf.Clamp01(elapsed / duration);

            spriteRenderer.color = color;

            yield return null;
        }

        Color finalColor = originalColor;
        finalColor.a = 0f;
        spriteRenderer.color = finalColor;

        if (shadowCaster != null)
        {
            shadowCaster.enabled = false;
        }
    }

    protected virtual void StartPingPong(float duration)
    {
        if (stunCoroutine != null)
        {
            StopCoroutine(stunCoroutine);
            stunCoroutine = null;
        }

        kickTrajectory.Hide();
        pingpongCoroutine = StartCoroutine(PingPongRoutine(duration));
    }

    private IEnumerator PingPongRoutine(float duration)
    {
        Debug.Log("StartPingPong");

        SetState(EnemyState.Pingponged);

        yield return new WaitForSeconds(duration);

        pingpongCoroutine = null;

        SetState(EnemyState.Idle);
        OnPullEnd();

        Debug.Log("EndPingPong");
    }

    public IntensityMonitor.IntensityLevel GetIntensity()
    {
        return emittedLevel;
    }

    protected virtual void OnCollisionStay2D(Collision2D collision)
    {
        if (currentState != EnemyState.Pingponged) return;

        Vector2 direction;

        if (((1 << collision.gameObject.layer) & Layers.Walls) != 0)
        {
            direction = collision.contacts[0].normal;
            this.TakeDamage(direction, new[] { pingPongAttack }, 15f);
            StopPingPong(0.5f);
            return;
        }

        if (!collision.gameObject.TryGetComponent(out Hitable hittable)) return;
        if (hittable.gameObject.layer == Layers.IgnoreHits || hittable.gameObject.TryGetComponent(out PlayerController playerController)) return;

        direction = (transform.position - collision.transform.position).normalized;
        this.TakeDamage(direction, new[] { pingPongAttack }, 10f);
        hittable.TakeDamage(-direction, new[] { pingPongAttack }, 10f);
        StopPingPong(0.1f);
    }

    private void StopPingPong(float recoveryStunTime = 0f)
    {
        if (pingpongCoroutine != null)
        {
            StopCoroutine(pingpongCoroutine);
        }

        if (recoveryStunTime > 0f)
        {
            StartCoroutine(PingPongEndRoutine(recoveryStunTime));
            stunCoroutine = StartCoroutine(StunRoutine(recoveryStunTime));
        }
        else
        {
            currentState = EnemyState.Idle;
            OnPullEnd();
        }
    }

    private IEnumerator PingPongEndRoutine(float recoveryStunTime)
    {
        canShowKickPrompt = false;

        yield return new WaitForSeconds(recoveryStunTime);

        canShowKickPrompt = true;
    }

    public EnemyState GetState()
    {
        return currentState;
    }

    private void HideKickVisuals()
    {
        if (kickTrajectory != null)
            kickTrajectory.Hide();
    }
}
