using FMODUnity;
using UnityEngine;

public class Planks: HookableObjectBase
{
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
    }

    public override bool AllowedToHook()
    {
        return !isBroken;
    }
}
