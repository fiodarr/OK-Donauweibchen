using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int pearlsCount;

    public event Action<int> OnPearlsChanged;
    public event Action<int> OnUpgradePointsChanged;

    [SerializeField] private float attractionRadius = 4f;
    [SerializeField] private float scanInterval = 0.1f;

    //TODO: [TODO-3D-017] Replace `List<Collider2D>`, `ContactFilter2D`, and `Physics2D.OverlapCircle` in `DetectPearls()` with 3D `Physics.OverlapSphereNonAlloc`.
    // Why: `Physics2D.OverlapCircle` and `ContactFilter2D` only scan 2D physics colliders and will never find 3D `BasePearl` pickups.
    // Approach: Preallocate a `Collider[]` buffer and call `Physics.OverlapSphereNonAlloc(transform.position, attractionRadius, nearbyColliders, Layers.Pickup, QueryTriggerInteraction.Collide)`.
    // Dependencies: BasePearl, Pearl.prefab, Layers.Pickup.
    private readonly List<Collider2D> nearbyColliders = new();
    private ContactFilter2D pearlFilter;
    private float scanTimer;
    
    private int upgradePointsCount;

    private void Awake()
    {
        pearlFilter = new ContactFilter2D();
        pearlFilter.SetLayerMask(Layers.Pickup);
        pearlFilter.useTriggers = true;
    }

    private void Update()
    {
        scanTimer += Time.deltaTime;

        if (scanTimer < scanInterval)
            return;

        scanTimer = 0f;
        DetectPearls();
    }

    private void DetectPearls()
    {
        nearbyColliders.Clear();

        Physics2D.OverlapCircle(
            transform.position,
            attractionRadius,
            pearlFilter,
            nearbyColliders
        );

        foreach (Collider2D col in nearbyColliders)
        {
            BasePearl pearl = col.GetComponentInParent<BasePearl>();

            if (pearl != null)
                pearl.Attract(transform, this);
        }
    }

    public int GetPearls()
    {
        return pearlsCount;
    }

    public void SetPearls(int count)
    {
        pearlsCount = Mathf.Max(0, count);
        OnPearlsChanged?.Invoke(pearlsCount);
    }

    public void ChangePearls(int change)
    {
        pearlsCount = Mathf.Max(0, pearlsCount + change);
        OnPearlsChanged?.Invoke(pearlsCount);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attractionRadius);
    }

    public bool TryUseUpgradePoints(int count)
    {
        int newCount = upgradePointsCount - count;
        if (newCount < 0)
        {
            return false;
        }
        upgradePointsCount = newCount;
        OnUpgradePointsChanged?.Invoke(upgradePointsCount);
        return true;
    }
    
    public void GiveUpgradePoints(int count)
    {
        upgradePointsCount += count;
    }

    public int GetUpgradePoints()
    {
        return upgradePointsCount;
    }
    
}