using UnityEngine;

namespace Scene.ScriptedObjects
{
    //TODO: [TODO-3D-054] Change `TriggerableObject.Trigger` signature from `Collider2D` to 3D `Collider` to match `ITriggerable`.
    // Why: `Collider2D` cannot be supplied by 3D `OnTriggerEnter(Collider)` trigger volumes.
    // Approach: Update abstract signature to `public abstract void Trigger(Collider other);`.
    // Dependencies: ITriggerable (TODO-3D-053), EventTrigger (TODO-3D-055), FallingShip (TODO-3D-056).
    public abstract class TriggerableObject: MonoBehaviour, ITriggerable
    {
        public abstract void Trigger(Collider2D other);
    }
}