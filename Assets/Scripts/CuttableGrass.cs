
using FMODUnity;
using UnityEngine;

//TODO: [TODO-3D-045] Migrate `CuttableGrass` from 2D `SpriteRenderer` sprite swapping (`originalSprite`/`cutSprite`) and `Vector2` `OnTakeDamage` to 3D meshes.
// Why: 2D `SpriteRenderer` grass/seaweed cards and `SeaWeedLit.shadergraph` (`UniversalSpriteLitSubTarget`) do not receive 3D URP lighting properly or provide
// volumetric 3D foliage, and `OnTakeDamage(Vector2, ...)` must match the 3D `Hitable` `Vector3` signature.
// Approach: Replace `SpriteRenderer` + `cutSprite` with uncut/cut 3D `GameObject` child meshes (or `MeshFilter.sharedMesh` swap) using a 3D `UniversalLitSubTarget`
// version of `SeaWeedLit.shadergraph` (preserving vertex sway and `_FlashAmount`), attach a 3D trigger `Collider`, update `OnTakeDamage` to `Vector3`, and switch
// `cutParticles` (`cutGrass1..3.prefab`) `CollisionModule` from 2D to 3D world collision.
// Dependencies: Hitable (TODO-3D-003), FlashController (TODO-3D-043), RestSpotManager, SeaWeedLit.shadergraph, CutableGrass1..5.prefab, cutGrass1..3.prefab.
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
