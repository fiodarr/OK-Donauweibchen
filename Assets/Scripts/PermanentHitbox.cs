using UnityEngine;

//TODO: [TODO-3D-005] Migrate `PermanentHitbox` from `Rigidbody2D`, `Vector2`, and `OnTriggerStay2D(Collider2D)` to 3D `Rigidbody`,
// `Vector3`, and `OnTriggerStay(Collider)`.
// Why: 3D projectiles use 3D `Rigidbody` and `Collider` components, so `GetComponentInParent<Rigidbody2D>()` returns null,
// `OnTriggerStay2D` never fires against 3D targets or walls, and `Vector2` velocity/position tracking strips the Z axis.
// Approach: Cache a 3D `Rigidbody`, track `Vector3 direction` and `Vector3 lastPosition` in `FixedUpdate`, handle collisions in
// `OnTriggerStay(Collider)`, and ensure `destroyOnWallHit` tests `Layers.Walls` while walkable 3D floors use a separate `Ground` layer.
// Dependencies: Hitbox, Hitable, ProjectileMovement, Shrimp, Bubble.prefab, Layers.
public class PermanentHitbox : Hitbox
{
    [Header("Damage")]
    [SerializeField] private DamageData[] manualDamage;
    [SerializeField] private float manualKnockback;

    [Header("Destruction")]
    [SerializeField] private bool destroyOnHit;
    [SerializeField] private bool destroyOnWallHit;
    [SerializeField] private float wallCollisionDelay = 0.1f;

    public Vector2 direction;

    private Rigidbody2D rb;
    private Vector2 lastPosition;
    private float spawnTime;

    protected override void Awake()
    {
        base.Awake();
        hitbox.enabled = true;
        currentDamage = manualDamage;
        currentKnockback = manualKnockback;

        rb = GetComponentInParent<Rigidbody2D>();
        lastPosition = transform.position;
        spawnTime = Time.time;
    }

    private void FixedUpdate()
    {
        Vector2 currentPos = rb != null ? rb.position : (Vector2)transform.position;

        if (rb != null && rb.linearVelocity.sqrMagnitude > 0.001f)
        {
            direction = rb.linearVelocity.normalized;
        }
        else if ((currentPos - lastPosition).sqrMagnitude > 0.0001f)
        {
            direction = (currentPos - lastPosition).normalized;
        }

        lastPosition = currentPos;
    }

    protected override void OnTriggerStay2D(Collider2D other)
    {
        int otherLayer = other.gameObject.layer;

        // Analogous to ChargingEnemy wall collision check
        if (destroyOnWallHit &&
            Time.time - spawnTime >= wallCollisionDelay &&
            ((1 << otherLayer) & Layers.Walls) != 0)
        {
            OnHit?.Invoke();
            Destroy(gameObject);
            return;
        }

        if ((Layers.IgnoreHits & (1 << otherLayer)) != 0)
            return;

        Hitable hitable = other.GetComponentInParent<Hitable>();

        if (hitable == null ||
            hitObjects.Contains(hitable) ||
            hitObjectsToIgnore.Contains(hitable))
            return;

        hitObjects.Add(hitable);

        Vector2 hitDirection = direction.sqrMagnitude > 0.001f
            ? direction
            : ((Vector2)hitable.transform.position - (Vector2)transform.position).normalized;

        hitable.TakeDamage(hitDirection, currentDamage, currentKnockback);
        OnHit?.Invoke();

        // Analogous to ChargingEnemy: cut grass normally, but only stop/destroy on real targets
        bool isGrass = hitable.GetComponent<CuttableGrass>() != null ||
                       hitable.GetComponentInChildren<CuttableGrass>() != null;

        if (destroyOnHit && !isGrass)
        {
            Destroy(gameObject);
        }
    }
}