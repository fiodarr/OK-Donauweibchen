using UnityEngine;

public class Planks: HookableObjectBase
{
    public override void Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed)
    {
        Destroy(this.gameObject);
    }

    public override bool AllowedToHook()
    {
        return true;
    }
}
