using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShockwaveHitbox : Hitbox
{
    [Header("Wall Detection")]
    [SerializeField] private Transform attackOrigin;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float linecastHeightOffset = 0.3f;

    [Header("Expansion")]
    [SerializeField] private float expansionDuration = 1f;
    [SerializeField] private float maxRadius = 5f;
    [SerializeField] private float fixedWaveHeight = 1f;

    private readonly List<ShockwaveHitbox> activeClones = new List<ShockwaveHitbox>();

    private ShockwaveHitbox ownerTemplate;
    private Coroutine expansionCoroutine;
    private bool isClone;

    protected override void Awake()
    {
        base.Awake();
        transform.localScale = Vector3.zero;
    }

    public override void BeginAttack(Vector3 direction, DamageData[] damage, float knockback)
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

            transform.localScale = new Vector3(diameter, fixedWaveHeight, diameter);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localScale = new Vector3(maxRadius * 2f, fixedWaveHeight, maxRadius * 2f);

        EndAttack();
        expansionCoroutine = null;

        if (isClone)
            Destroy(gameObject);
    }

    protected override void OnTriggerStay(Collider other)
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

        Vector3 heightOffset = Vector3.up * linecastHeightOffset;
        Vector3 origin = (attackOrigin != null ? attackOrigin.position : transform.position) + heightOffset;
        Vector3 targetPoint = other.ClosestPoint(origin);

        if (Physics.Linecast(origin, targetPoint, obstacleLayer))
            return;

        base.OnTriggerStay(other);
    }

    private void OnDestroy()
    {
        if (isClone && ownerTemplate != null)
            ownerTemplate.activeClones.Remove(this);
    }
}