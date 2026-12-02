using System;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class PlayerStatus : EntityStatus
{
    public bool movementLocked;
    private PlayerComponents playerComponents;
    [SerializeField] private EventReference dieSnapshot;
    [SerializeField] private EventReference dieSound;
    [SerializeField] private EventReference dieBubbles;
    private EventInstance deathSnap;


    public event Action StartedRest;
    public event Action FinishedRest;

    private void Awake()
    {
        playerComponents = GetComponent<PlayerComponents>();
    }

    private void OnEnable()
    {
        OnDeath.AddListener(Die);
    }

    private void OnDisable()
    {
        OnDeath.RemoveListener(Die);
    }
    protected override void FlashOnTakeDamage()
    {
        if (flashController != null)
        {

        }
        playerComponents.lantern.Blink();
        CameraShake.Instance.Shake(0.1f,0.1f);
        HitStopManager.Instance.Stop(0.1f, 0f);
    }

    public void Rest()
    {
        ResetStatus();
        movementLocked = true;
        StartedRest?.Invoke();
    }

    public void FinishRest()
    {
        movementLocked = false;
        FinishedRest?.Invoke();
    }

    public void Die()
    {
        RuntimeManager.PlayOneShot(dieSound);
        RuntimeManager.PlayOneShot(dieBubbles);
        deathSnap = RuntimeManager.CreateInstance(dieSnapshot);
        deathSnap.start();
        movementLocked = true;
        playerComponents.lantern.FadeOut();
        Invoke(nameof(Respawn), 3f);
    }

    private void Respawn()
    {
        deathSnap.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        deathSnap.release();
        movementLocked = false;
        RestSpotManager.Instance.RespawnPlayer();
    }
}
