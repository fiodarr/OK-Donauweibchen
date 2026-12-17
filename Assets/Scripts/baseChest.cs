using System;
using FMODUnity;
using UnityEngine;
using Random = UnityEngine.Random;

//TODO: [TODO-3D-028] Update `Hook` override to `Vector3` and fix `SpawnLoot()` to scatter items on the 3D horizontal XZ plane instead of 2D XY.
// Why: In `SpawnLoot()`, `(Vector2)transform.position + offset1` zeroes the spawned loot's Z coordinate (`z = 0f`) and randomizes Y (vertical height)
// instead of Z, causing pearls to spawn at the wrong world depth and float/sink vertically.
// Approach: Update `Hook(Vector3 origin, Vector3 direction, ...)` and compute `Vector3 offset = new Vector3(Random.Range(-0.3f, 0.3f), 0f, Random.Range(-0.3f, 0.3f))`
// added to `transform.position` (optionally with upward pop impulse on 3D `Rigidbody` loot). Pair with 3D chest model, 3D `Collider`, and `SpawnLoot` animation event.
// Dependencies: HookableObjectBase, IHookable, BasePearl, chest.prefab.
public class baseChest : HookableObjectBase, IPopupCancelObject
{
    public event Action CancelPopup;
    [SerializeField] GameObject[] loot;
    [SerializeField] Animator animator;

    [SerializeField] GameObject particles;
    [SerializeField] private EventReference openSound;

    bool isOpen = false;


    public override bool AllowedToHook()
    {
        return !isOpen;
    }

    public override void Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed)
    {
        if (!isOpen)
        {
            animator.SetTrigger("open");
            RuntimeManager.PlayOneShot(openSound, transform.position);
            isOpen = true;
            alreadyUsed = true;
            CancelPopup?.Invoke();
        }
    }

    public void SpawnLoot()
    {
        foreach (var item in loot)
        {
            Vector2 offset1 = new Vector2(
                Random.Range(-0.3f, 0.3f),
                Random.Range(-0.3f, 0.3f)
            );

            Instantiate(item, (Vector2)transform.position + offset1, Quaternion.identity);

        }
        CameraShake.Instance.Shake(0.1f, 0.1f);
        GamepadVibration.Instance.Vibrate(0.1f, 0.1f);
        Instantiate(particles, transform.position,Quaternion.identity);
    }
}