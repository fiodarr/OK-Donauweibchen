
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
    [SerializeField] private GameObject healWhenLowHpPrompt;
    
    private EventInstance deathSnap;


    public event Action StartedRest;
    public event Action FinishedRest;

    private void Awake()
    {
        OnHealthChanged += (f, f1) =>
        {
            if (f / f1 < 0.3 && playerComponents.lantern.CurrentCharges > 0)
            {
                healWhenLowHpPrompt.SetActive(true);
            }
            else
            {
                healWhenLowHpPrompt.SetActive(false);
            }
        };
        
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
        healWhenLowHpPrompt.SetActive(false);
        playerComponents.animator.SetBool("IsDead", true);
        RuntimeManager.PlayOneShot(dieSound);
        RuntimeManager.PlayOneShot(dieBubbles);
        deathSnap = RuntimeManager.CreateInstance(dieSnapshot);
        deathSnap.start();
        movementLocked = true;
        playerComponents.combat.SetExternalActionLock(true);
        playerComponents.lantern.FadeOut();

    }

    public void Respawn()
    {
        deathSnap.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        deathSnap.release();
        movementLocked = false;
        RestSpotManager.Instance.RespawnPlayer();
        playerComponents.animator.SetBool("IsDead", false);
        playerComponents.combat.SetExternalActionLock(false);
    }
}
