using System.Collections;
using UnityEngine;

//TODO: [TODO-3D-043] Generalize `FlashController` from a single 2D `SpriteRenderer` to an array of 3D `Renderer` components (`MeshRenderer` / `SkinnedMeshRenderer`).
// Why: `GetComponentInChildren<SpriteRenderer>()` returns null on 3D models (causing `NullReferenceException` in `SetFlash`), and 3D characters/props frequently
// consist of multiple child `MeshRenderer` or `SkinnedMeshRenderer` sub-meshes. Moreover, `Flashing.shadergraph` (`SpritesFlashy.mat`) currently targets URP 2D `Sprite Lit`.
// Approach: Cache `Renderer[] renderers = GetComponentsInChildren<Renderer>()` in `Awake()` (filtering out `ParticleSystemRenderer` and `TrailRenderer`), loop over
// all valid renderers when applying `MaterialPropertyBlock` `_FlashAmount`, and port `Flashing.shadergraph` from `UniversalSpriteLitSubTarget` to 3D `UniversalLitSubTarget`.
// Dependencies: EntityStatus, ColumnsFlash, CuttableGrass, ChargingEnemy, Drowned, Flashing.shadergraph, SpritesFlashy.mat.
public class FlashController : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock propertyBlock;

    private Coroutine flashCoroutine;

    private static readonly int FlashAmount =
        Shader.PropertyToID("_FlashAmount");

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        propertyBlock = new MaterialPropertyBlock();
    }

    public void SetFlash(float amount)
    {
        spriteRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(FlashAmount, amount);
        spriteRenderer.SetPropertyBlock(propertyBlock);
    }

    public void FlashOnce(float duration, float brightness)
    {
        StartFlash(FlashOnceCoroutine(duration,brightness));
    }

    public void FlashMultiple(int count, float duration, float interval, float brightness)
    {
        StartFlash(FlashMultipleCoroutine(count, duration, interval, brightness));
    }

    private void StartFlash(IEnumerator coroutine)
    {
        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(coroutine);
    }

    private IEnumerator FlashOnceCoroutine(float duration, float brightness)
    {
        SetFlash(brightness);

        yield return new WaitForSeconds(duration);

        SetFlash(0f);
        flashCoroutine = null;
    }

    private IEnumerator FlashMultipleCoroutine(
        int count, float duration, float interval, float brightness)
    {
        for (int i = 0; i < count; i++)
        {
            SetFlash(brightness);

            yield return new WaitForSeconds(duration);

            SetFlash(0f);

            if (i < count - 1)
                yield return new WaitForSeconds(interval);
        }

        flashCoroutine = null;
    }

    private void OnDisable()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }

        SetFlash(0f);
    }
}