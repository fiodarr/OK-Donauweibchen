using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

//TODO: [TODO-3D-044] Replace URP 2D `Light2D` sources (`List<Light2D> lights`) with 3D `UnityEngine.Light` components for 3D arena column flashes.
// Why: `Light2D` (`UnityEngine.Rendering.Universal.Light2D`) is ignored by URP's 3D `UniversalRendererData` (`3D_Renderer.asset`) and will not illuminate
// 3D column models (`Assets/3DModels/Column1.fbx`) or surrounding 3D arena surfaces.
// Approach: Change `List<Light2D>` to `List<Light>` (using 3D Point or Spot lights positioned on each 3D column), recalibrate `peakLightIntensity` and light
// attenuation range for 3D linear lighting units, and pair with the 3D-migrated `FlashController` (`TODO-3D-043`) for emissive `_FlashAmount` pulsing on column meshes.
// Dependencies: FlashController (TODO-3D-043), Assets/3DModels/Column1.fbx, Assets/Settings/3D_Renderer.asset.
public class ColumnsFlash : MonoBehaviour
{
    [SerializeField] private List<FlashController> columns = new List<FlashController>();
    [SerializeField] private List<Light2D> lights = new List<Light2D>();

    [Header("Column Flash Settings")]
    [SerializeField] private float duration = 0.15f;
    [SerializeField] private float brightness = 1f;

    [Header("Light Smooth Settings")]
    [SerializeField] private float fadeInDuration = 0.05f;
    [SerializeField] private float fadeOutDuration = 0.25f;
    [SerializeField] private float peakLightIntensity = 2f;
    [SerializeField] private AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private Coroutine lightFlashCoroutine;

    private void Awake()
    {
        foreach (Light2D lightSource in lights)
        {
            if (lightSource != null)
            {
                lightSource.intensity = 0f;
                lightSource.enabled = false;
            }
        }
    }

    public void FlashAll()
    {
        foreach (FlashController column in columns)
        {
            if (column != null)
                column.FlashOnce(duration, brightness);
        }

        if (lightFlashCoroutine != null)
            StopCoroutine(lightFlashCoroutine);

        lightFlashCoroutine = StartCoroutine(SmoothFlashLightsRoutine());
    }

    private IEnumerator SmoothFlashLightsRoutine()
    {
        // Enable lights and grab their current intensity (handles overlapping flashes smoothly)
        float startIntensity = 0f;
        foreach (Light2D lightSource in lights)
        {
            if (lightSource != null)
            {
                if (lightSource.enabled)
                    startIntensity = Mathf.Max(startIntensity, lightSource.intensity);

                lightSource.enabled = true;
            }
        }

        // Smooth Fade In
        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = fadeInDuration > 0f ? Mathf.Clamp01(elapsed / fadeInDuration) : 1f;
            float currentIntensity = Mathf.Lerp(startIntensity, peakLightIntensity, fadeCurve.Evaluate(t));

            SetLightsIntensity(currentIntensity);
            yield return null;
        }

        SetLightsIntensity(peakLightIntensity);

        // Smooth Fade Out
        elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = fadeOutDuration > 0f ? Mathf.Clamp01(elapsed / fadeOutDuration) : 1f;
            float currentIntensity = Mathf.Lerp(peakLightIntensity, 0f, fadeCurve.Evaluate(t));

            SetLightsIntensity(currentIntensity);
            yield return null;
        }

        // Turn completely off when finished
        foreach (Light2D lightSource in lights)
        {
            if (lightSource != null)
            {
                lightSource.intensity = 0f;
                lightSource.enabled = false;
            }
        }

        lightFlashCoroutine = null;
    }

    private void SetLightsIntensity(float intensity)
    {
        foreach (Light2D lightSource in lights)
        {
            if (lightSource != null)
                lightSource.intensity = intensity;
        }
    }
}