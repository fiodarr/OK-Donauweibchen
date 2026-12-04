
using FMODUnity;
using UnityEngine;

public class CuttableGrass : Hitable
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite cutSprite;
    [SerializeField] private ParticleSystem cutParticles;
    [SerializeField] private FlashController flashController;

    [Header("Flash")]
    [SerializeField] private float flashDuration = 0.1f;
    [SerializeField] private float flashBrightness = 1f;

    [SerializeField] private EventReference cutSound;

    private Sprite originalSprite;
    private bool isCut;

    private void Awake()
    {
        if (spriteRenderer != null)
            originalSprite = spriteRenderer.sprite;
    }

    private void OnEnable()
    {
        if (RestSpotManager.Instance != null)
            RestSpotManager.Instance.RegisterGrass(this);
    }

    private void OnDisable()
    {
        if (RestSpotManager.Instance != null)
            RestSpotManager.Instance.UnregisterGrass(this);
    }

    protected override void OnTakeDamage(
        Vector2 damageDirection,
        DamageData[] damage,
        float knockback)
    {
        Cut();
    }

    public void Cut()
    {
        if (isCut)
            return;

        isCut = true;

        RuntimeManager.PlayOneShot(cutSound, transform.position);

        if (spriteRenderer != null && cutSprite != null)
            spriteRenderer.sprite = cutSprite;

        if (cutParticles != null)
            Instantiate(cutParticles, transform.position, Quaternion.identity);

        if (flashController != null)
            flashController.FlashOnce(flashDuration, flashBrightness);
    }

    public void ResetGrass()
    {
        isCut = false;

        if (spriteRenderer != null)
            spriteRenderer.sprite = originalSprite;

        if (flashController != null)
            flashController.SetFlash(0f);
    }
}
