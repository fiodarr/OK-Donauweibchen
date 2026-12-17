using Scene.ScriptedObjects;
using UnityEngine;
using UnityEngine.Events;

//TODO: [TODO-3D-055] Migrate `OnTriggerEnter2D(Collider2D)` to 3D `OnTriggerEnter(Collider)`.
// Why: `OnTriggerEnter2D` will not fire against 3D colliders, preventing `TriggerableObject` set-pieces (such as `FallingShip`) from activating.
// Approach: Replace the 2D trigger collider with a 3D `BoxCollider` (`isTrigger = true`) and implement `OnTriggerEnter(Collider collision)` forwarding to `objectToTrigger.Trigger(collision)`.
// Dependencies: ITriggerable (TODO-3D-053), TriggerableObject (TODO-3D-054), FallingShip (TODO-3D-056).
public class EventTrigger: MonoBehaviour
{
    [SerializeField] private TriggerableObject objectToTrigger;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        objectToTrigger.Trigger(collision);
    }
}
