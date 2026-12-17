using UnityEngine;

//TODO: [TODO-3D-021] Migrate `IHookable` contract from `Vector2` (`Hook`, `GetPosition`) to `Vector3`.
// Why: `Vector2` drops the 3D Z depth coordinate (and Y elevation) when aiming, validating line-of-sight, and pulling hooked targets in 3D space.
// Approach: Change `Hook(Vector3 origin, Vector3 direction, float offset, float pullSpeed)` and `Vector3 GetPosition()` across `IHookable`
// and all implementing classes (`BaseEnemy`, `HookableObjectBase`, and their subclasses).
// Dependencies: UtilityItem, TargetChooseUtility, BaseEnemy, HookableObjectBase, baseChest, Planks, TutorialFinalDoor, TutorialFinishDoor, CrabHookPoint.
public interface IHookable
{
    public void Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed);
    public Vector2 GetPosition();
    public bool AllowedToHook();
    //public Vector2 GetOffset();
}
