using System;
using UnityEngine;

//TODO: [TODO-3D-049] Migrate `OnTriggerEnter2D(Collider2D)` to 3D `OnTriggerEnter(Collider)`.
// Why: `OnTriggerEnter2D` is not invoked by 3D physics colliders, so scripted enemy ambushes (`BassScripted`) will never trigger.
// Approach: Replace the 2D trigger collider with a 3D `BoxCollider` (`isTrigger = true`), change callback to `OnTriggerEnter(Collider other)`, and use
// `other.GetComponentInParent<PlayerController>()` so child colliders on the 3D player hierarchy are handled reliably.
// Dependencies: BassScripted, PlayerController.
public class ScriptedEnemyActionTrigger: MonoBehaviour
{
    [SerializeField] private bool IsOneTime = true;
    public event Action OnTriggerActivated;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other.name + " tried to enter here");
        if (!other.gameObject.TryGetComponent(out PlayerController player)) return;
        Debug.Log("player entered trigger");
        OnTriggerActivated?.Invoke();
        if (IsOneTime)
        {
            Destroy(this.gameObject);
        }
    }
}
