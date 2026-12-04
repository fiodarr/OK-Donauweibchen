using System;
using FMODUnity;
using UnityEngine;
using Random = UnityEngine.Random;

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