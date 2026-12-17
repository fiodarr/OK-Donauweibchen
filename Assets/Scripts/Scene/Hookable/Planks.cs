using System;
using FMODUnity;
using UnityEngine;

//TODO: [TODO-3D-030] Update `Hook` override signature from `Vector2` to `Vector3` to match 3D `HookableObjectBase` / `IHookable`.
// Why: `Vector2` parameters are part of the 2D `IHookable` contract being migrated to 3D `Vector3`; `Planks.prefab` also requires 3D `Collider` and 3D mesh break visuals.
// Approach: Change signature to `Hook(Vector3 origin, Vector3 direction, float offset, float pullSpeed)` and disable 3D blocking `Collider` when broken.
// Dependencies: HookableObjectBase, IHookable, Planks.prefab.
public class Planks: HookableObjectBase, IPopupCancelObject
{
    public event Action CancelPopup;
    [SerializeField] private Animator animator;
    [SerializeField] private EventReference breakSound;
    bool isBroken = false;


    public override void Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed)
    {
        animator.SetTrigger("Hooked");
        isBroken = true;
        alreadyUsed = true;
        
        RuntimeManager.PlayOneShot(breakSound, transform.position);
        RuntimeManager.PlayOneShot("event:/Fisherman/Attacks/Kick", transform.position);
        
        CameraShake.Instance.Shake(0.1f, 0.1f);
        GamepadVibration.Instance.Vibrate(0.1f, 0.1f);
        CancelPopup?.Invoke();
    }

    public override bool AllowedToHook()
    {
        return !isBroken;
    }
}
