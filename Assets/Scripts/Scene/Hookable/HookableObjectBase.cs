using System;
using UnityEngine;

//TODO: [TODO-3D-027] Migrate `HookableObjectBase` positions and `Hook` signature from `Vector2` to `Vector3`.
// Why: `GetPosition()` and `Hook(...)` truncate 3D coordinates to `Vector2`, and `GetVisualPosition()` computes
// `(Vector2)hookableHint.transform.position - new Vector2(0, 1.5f)`, discarding `.z` so target indicators snap to `Z = 0`.
// Approach: Change `Hook`, `GetPosition()`, and `GetVisualPosition()` to `Vector3` (offsetting vertical height via `Vector3.up * 1.5f`),
// and ensure `hookableHint` (`HookableHint.prefab`) replaces `SpriteRenderer` + `Light2D` with a 3D billboarded prompt/VFX + 3D `Light`.
// Dependencies: IHookable, UtilityItem, HookableHint.prefab, baseChest, Planks, TutorialFinalDoor, TutorialFinishDoor, CrabHookPoint.
public abstract class HookableObjectBase : MonoBehaviour, IHookable
{
    [SerializeField] protected GameObject hookableHint;
    [SerializeField] private Transform pivot;
    [SerializeField] private bool reusable = true;
    protected bool alreadyUsed = false;
    public bool IDecideForMyself = false;

    public void ShowHint()
    {
        if (reusable && alreadyUsed)
        {
            return;
        }
        
        if (hookableHint)
            hookableHint.SetActive(true);
    }

    public void HideHint()
    {
        
        if (hookableHint)
            hookableHint.SetActive(false);
    }

    public void FoundObject()
    {
        if (IDecideForMyself)
            return;
        HideHint();
    }

    public void UnfoundObject()
    {
        if (IDecideForMyself)
            return;
        ShowHint();
    }

    public abstract void Hook(
        Vector2 origin,
        Vector2 direction,
        float offset,
        float pullSpeed
    );

    public Vector2 GetPosition()
    {
        if (pivot) {
            return pivot.position;
        }
        return this.transform.position;
    }

    public Vector2 GetVisualPosition()
    {
        if (hookableHint)
        {
            return (Vector2)hookableHint.transform.position - new Vector2(0, 1.5f);
        }
        return this.transform.position;
    }

    public abstract bool AllowedToHook();
}
