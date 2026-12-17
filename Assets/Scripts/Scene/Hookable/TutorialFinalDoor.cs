using UnityEngine;

//TODO: [TODO-3D-031] Update `Hook` override signature from `Vector2` to `Vector3` to match 3D `HookableObjectBase` / `IHookable`.
// Why: `IHookable.Hook` is migrating to 3D `Vector3` coordinates and the final arena door requires a 3D hookable `Collider` and 3D door model.
// Approach: Update signature to `Hook(Vector3 origin, Vector3 direction, float offset, float pullSpeed)`.
// Dependencies: HookableObjectBase, IHookable, Crab, ToBeContinuedScreen.
public class TutorialFinalDoor: HookableObjectBase
{
    [SerializeField] private Crab crab;
    [SerializeField] private ToBeContinuedScreen toBeContinued;
    private bool canBeHooked = false;
    
    private void Start()
    {
        crab.OnCrabDeath += () =>
        {
            canBeHooked = true;
            hookableHint.SetActive(true);
        };
    }
    
    public override void Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed)
    {
        toBeContinued.StartAnimation();
    }

    public override bool AllowedToHook()
    { 
        return canBeHooked;
    }
}
