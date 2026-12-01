using UnityEngine;

public class TutorialFinishDoor: HookableObjectBase
{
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
    }

    public override bool AllowedToHook()
    {
        return !isUnlocked;
    }
}
