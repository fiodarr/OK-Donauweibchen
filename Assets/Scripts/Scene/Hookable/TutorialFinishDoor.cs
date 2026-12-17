using System;
using UnityEngine;

//TODO: [TODO-3D-032] Update `Hook` override signature from `Vector2` to `Vector3` to match 3D `HookableObjectBase` / `IHookable`.
// Why: `IHookable.Hook` is migrating to 3D `Vector3` coordinates and `FinishDoorObject.prefab` requires 3D `Collider` and 3D closed/open door meshes.
// Approach: Update signature to `Hook(Vector3 origin, Vector3 direction, float offset, float pullSpeed)`.
// Dependencies: HookableObjectBase, IHookable, FinishDoor, FinishDoorObject.prefab.
public class TutorialFinishDoor: HookableObjectBase, IPopupCancelObject
{
    public event Action CancelPopup;
    [SerializeField] private FinishDoor doorObject;

    [SerializeField] private GameObject closed,open;
    private bool isUnlocked = false;


    public override void Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed)
    {
        Debug.Log("TryUnlock");
        if (isUnlocked) return;
        doorObject.Disappear();
        closed.SetActive(false);
        open.SetActive(true);
        isUnlocked = true;
        alreadyUsed = true;
        CancelPopup?.Invoke();
    }

    public override bool AllowedToHook()
    {
        return !isUnlocked;
    }
}
