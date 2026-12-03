using System;
using UnityEngine;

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
