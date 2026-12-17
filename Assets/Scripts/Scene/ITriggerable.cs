using UnityEngine;

//TODO: [TODO-3D-053] Change `ITriggerable.Trigger` parameter from `Collider2D` to 3D `Collider`.
// Why: 3D scene event triggers pass a `UnityEngine.Collider` from `OnTriggerEnter`, making `Collider2D` incompatible with 3D scripted scene events.
// Approach: Update interface signature to `public void Trigger(Collider other);`.
// Dependencies: TriggerableObject (TODO-3D-054), EventTrigger (TODO-3D-055), FallingShip (TODO-3D-056).
public interface ITriggerable
{
    public void Trigger(Collider2D other);
}
