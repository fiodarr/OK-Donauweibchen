using System.Collections.Generic;
using UnityEngine;

//TODO: [TODO-3D-024] Migrate `TargetChooseUtility` from 2D trigger callbacks and line-of-sight raycasts (`OnTriggerEnter2D`/`Exit2D`,
// `Physics2D.Raycast`, `Vector2`) to 3D physics (`OnTriggerEnter`/`Exit`, `Physics.Raycast`, `Vector3`).
// Why: `OnTriggerEnter2D`/`OnTriggerExit2D` will not detect 3D hookable colliders entering the aiming cone, `Vector2.Distance` ignores Z,
// and `Physics2D.Raycast` will not detect 3D wall obstacles.
// Approach: Replace the 2D polygon trigger colliders on `UtilityItem.prefab` (`DefaultTrigger`, `SmartTrigger`) with 3D convex wedge/cone
// `MeshCollider` triggers, use `OnTriggerEnter(Collider)` / `OnTriggerExit(Collider)` (resolving `GetComponentInParent<IHookable>()`), and
// cast `Physics.Raycast` between elevated 3D pivot positions against `Layers.Walls` so 3D floor colliders do not block hook line-of-sight.
// Dependencies: IHookable, UtilityItem, Layers.Walls, UtilityItem.prefab.
public class TargetChooseUtility : MonoBehaviour
{
    private HashSet<IHookable> hookables = new HashSet<IHookable>();

    private int wallLayerMask;

    private void Awake()
    {
        wallLayerMask = LayerMask.GetMask("Walls");
    }

    public IHookable GetTarget(Transform pivot)
    {
        return GetClosestTarget(pivot);
    }

    public IHookable GetClosestTarget(Transform pivot)
    {
        if (hookables.Count == 0)
            return null;

        IHookable closest = null;
        float closestDistance = float.MaxValue;

        foreach (IHookable h in hookables)
        {
            if (h == null)
                continue;
            if (!h.AllowedToHook())
                continue;
            
            Vector2 targetPosition = h.GetPosition();

            float distance = Vector2.Distance(
                pivot.position,
                targetPosition
            );

            if (distance < closestDistance && CanHookTarget(pivot, targetPosition))
            {
                closestDistance = distance;
                closest = h;
            }
        }

        return closest;
    }

    private bool CanHookTarget(
        Transform pivot,
        Vector2 targetPosition)
    {
        Vector2 direction =
            targetPosition - (Vector2)pivot.position;

        float distance = direction.magnitude;

        if (distance <= 0.001f)
            return true;

        RaycastHit2D hit = Physics2D.Raycast(
            pivot.position,
            direction.normalized,
            distance,
            wallLayerMask
        );

        return hit.collider == null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IHookable h))
        {
            hookables.Add(h);
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IHookable h))
        {
            hookables.Remove(h);
        }
    }
}