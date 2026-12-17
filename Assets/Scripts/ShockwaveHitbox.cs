using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//TODO: [TODO-3D-006] Adapt `ShockwaveHitbox` expansion geometry and wall-occlusion linecast from 2D XY to 3D XZ physics.
// Why: `Expand()` scales `localScale` as `(diameter, diameter, 1f)` (a vertical XY disc instead of a horizontal 3D ground ring/cylinder),
// while `OnTriggerStay2D` and `Physics2D.Linecast` only operate on 2D colliders in the XY plane.
// Approach: Update `BeginAttack` to `Vector3`, scale the expanding 3D trigger collider (e.g., cylinder/sphere/capsule on XZ) as
// `new Vector3(diameter, fixedWaveHeight, diameter)`, migrate `OnTriggerStay2D(Collider2D)` to `OnTriggerStay(Collider)`, and use
// `Physics.Linecast(origin, targetPoint, obstacleLayer)` elevated slightly above floor height (`+0.3f * Vector3.up`) so floor meshes
// do not falsely occlude the shockwave.
// Dependencies: Hitbox, Crab.StartShockwave, Crab.prefab, Layers.Walls.
public class ShockwaveHitbox : Hitbox
{
    [Header("Wall Detection")]
    [SerializeField] private Transform attackOrigin;
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Expansion")]
    [SerializeField] private float expansionDuration = 1f;
    [SerializeField] private float maxRadius = 5f;

    private readonly List<ShockwaveHitbox> activeClones = new List<ShockwaveHitbox>();

    private ShockwaveHitbox ownerTemplate;
    private Coroutine expansionCoroutine;
    private bool isClone;

    protected override void Awake()
    {
        base.Awake();
        transform.localScale = Vector3.zero;
    }

    public override void BeginAttack(Vector2 direction, DamageData[] damage, float knockback)
    {
        // Keep the original hitbox dormant as a clean template and spawn a clone for EVERY wave (1, 2, and 3).
        if (!isClone)
        {
            GameObject cloneObject = Instantiate(
                gameObject,
                transform.position,
                transform.rotation,
                transform.parent
            );

            ShockwaveHitbox clone = cloneObject.GetComponent<ShockwaveHitbox>();
            clone.isClone = true;
            clone.ownerTemplate = this;
            clone.attackOrigin = attackOrigin;

            activeClones.Add(clone);
            clone.BeginAttack(direction, damage, knockback);
            return;
        }

        base.BeginAttack(direction, damage, knockback);

        if (expansionCoroutine != null)
            StopCoroutine(expansionCoroutine);

        expansionCoroutine = StartCoroutine(Expand());
    }

    public void CancelAllActiveWaves()
    {
        for (int i = activeClones.Count - 1; i >= 0; i--)
        {
            if (activeClones[i] != null)
                Destroy(activeClones[i].gameObject);
        }

        activeClones.Clear();
    }

    private IEnumerator Expand()
    {
        float elapsed = 0f;
        transform.localScale = Vector3.zero;

        while (elapsed < expansionDuration)
        {
            float t = elapsed / expansionDuration;
            float diameter = maxRadius * 2f * t;

            transform.localScale = new Vector3(diameter, diameter, 1f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localScale = new Vector3(maxRadius * 2f, maxRadius * 2f, 1f);

        EndAttack();
        expansionCoroutine = null;

        if (isClone)
            Destroy(gameObject);
    }

    protected override void OnTriggerStay2D(Collider2D other)
    {
        if ((Layers.IgnoreHits & (1 << other.gameObject.layer)) != 0)
            return;

        if ((obstacleLayer.value & (1 << other.gameObject.layer)) != 0)
            return;

        Hitable hitable = other.GetComponentInParent<Hitable>();

        if (hitable == null ||
            hitObjects.Contains(hitable) ||
            hitObjectsToIgnore.Contains(hitable))
            return;

        Vector2 origin = attackOrigin != null
            ? (Vector2)attackOrigin.position
            : (Vector2)transform.position;

        Vector2 targetPoint = other.ClosestPoint(origin);

        RaycastHit2D hit = Physics2D.Linecast(
            origin,
            targetPoint,
            obstacleLayer
        );

        if (hit.collider != null)
            return;

        base.OnTriggerStay2D(other);
    }

    private void OnDestroy()
    {
        if (isClone && ownerTemplate != null)
            ownerTemplate.activeClones.Remove(this);
    }
}