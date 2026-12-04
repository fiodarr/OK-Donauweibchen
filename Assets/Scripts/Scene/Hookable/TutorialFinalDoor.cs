using UnityEngine;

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
