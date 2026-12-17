using UnityEngine;

//TODO: [TODO-3D-015] Migrate `VerticalSlash.DoSlash` from 2D `Vector2`, `spriteRenderer.flipX`, and local XY offset to 3D `Vector3` XZ orientation.
// Why: Casting `direction.normalized * directionOffset` from `Vector2` to `Vector3` offsets the slash vertically in Y instead of forward in XZ,
// and `spriteRenderer.flipX` only mirrors a 2D sprite.
// Approach: Change signature to `DoSlash(Vector3 direction)`, position the slash along the horizontal XZ attack vector, and orient the 3D slash
// mesh/particle effect via `Quaternion.LookRotation`.
// Dependencies: Slash, AttackData, KnifeWeapon.prefab.
public class VerticalSlash : Slash
{
    [SerializeField] private float directionOffset = 0.5f;

    public override void DoSlash(Vector2 direction)
    {
        spriteRenderer.flipX = direction.x > 0;

        transform.localPosition = (Vector3)(direction.normalized * directionOffset);

        base.DoSlash(direction);
    }
}