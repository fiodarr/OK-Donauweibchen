using UnityEngine;

//TODO: [TODO-3D-042] Retire `StairZone` fake-perspective scale triggers when replacing 2D stairs (`stair.prefab`) with 3D stair/ramp geometry.
// Why: `StairZone` exists solely so `CharacterSorting.UpdateScale()` can shrink character sprites (`topScale` to `bottomScale`) to fake depth in a flat 2D plane.
// In full 3D, real stair/ramp colliders change the character's world Y elevation and a perspective camera foreshortens distance naturally.
// Approach: Replace `stair.prefab` 2D trigger zones with 3D sloped ramp/step colliders (on the 3D `Ground` layer). If the `0.7x` stair movement speed modifier
// in `PlayerController` is still desired beyond natural slope physics, either detect ground slope angle via `Physics.Raycast` or use a 3D `BoxCollider` trigger tagged `"Stairs"`.
// Dependencies: CharacterSorting (TODO-3D-041), PlayerController, stair.prefab.
public class StairZone : MonoBehaviour
{
    public Transform topPoint;
    public Transform bottomPoint;

    [Range(0.1f, 2f)]
    public float topScale = 1f;

    [Range(0.1f, 2f)]
    public float bottomScale = 0.7f;
}