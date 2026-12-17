using UnityEngine;

//TODO: [TODO-3D-039] Migrate `ProjectileMovement` from `Rigidbody2D` (`transform.right`) to 3D `Rigidbody` (`transform.forward`).
// Why: `Rigidbody2D` is incompatible with 3D physics colliders, and 3D projectiles oriented via `Quaternion.LookRotation` in `Shrimp.Shoot()` face along `+Z` (`transform.forward`), not `+X` (`transform.right`).
// Approach: Change `[RequireComponent(typeof(Rigidbody2D))]` to `[RequireComponent(typeof(Rigidbody))]`, configure the 3D `Rigidbody` with `useGravity = false`,
// and set `rb.linearVelocity = transform.forward * speed` in `Start()`.
// Dependencies: Shrimp.Shoot (TODO-3D-038), PermanentHitbox (TODO-3D-005), Bubble.prefab.
[RequireComponent(typeof(Rigidbody2D))]
public class ProjectileMovement : MonoBehaviour
{
    [SerializeField] private float speed = 8f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Vector2 direction = transform.right;
        rb.linearVelocity = direction * speed;
    }
}