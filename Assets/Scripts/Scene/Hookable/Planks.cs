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
    }

    public override bool AllowedToHook()
    {
        return !isBroken;
    }
}
