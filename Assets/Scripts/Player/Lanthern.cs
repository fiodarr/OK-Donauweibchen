
using System;
using System.Collections;
using FMODUnity;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Lantern : MonoBehaviour
{
    [Header("Lantern Settings")]
    [SerializeField] private int maxCharges = 3;
    [SerializeField] private float healAmount = 40f;
    [SerializeField] private float healStartDelay = 0.3f;
    [SerializeField] private float healEndDelay = 0.5f;

    //TODO: [TODO-3D-019] Replace URP 2D `Light2D` (`lanternLight` and `globalLight`) with 3D `UnityEngine.Light` and 3D ambient/directional lighting controls.
    // Why: `Light2D` only functions under URP's `Renderer2DData` pipeline and produces zero illumination on 3D meshes under `UniversalRendererData` (`3D_Renderer.asset`).
    // Approach: Change `lanternLight` to a 3D Point `Light` attached to the 3D lantern model (with range, shadows, and intensity recalibrated for 3D linear lighting),
    // and replace `globalLight` (currently a `Global Light 2D` child on `Player.prefab`) with a reference to the scene's 3D `Directional Light` and/or
    // `RenderSettings.ambientIntensity` / URP Volume post-exposure so health-based world dimming is preserved in 3D.
    // Dependencies: Player.prefab, PickUpLantern.prefab, Sprite Light 2D.controller, Assets/Settings/3D.asset, Assets/Settings/3D_Renderer.asset.
    [Header("Light")]
    [SerializeField] private Light2D lanternLight;
    [SerializeField] private Light2D globalLight;
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private float globalFadeDuration = 3f;

    [Header("Hit Blink")]
    [SerializeField] private int blinkCount = 1;
    [SerializeField] private float blinkInterval = 0.08f;
    [SerializeField] private float blinkFadeDuration = 0.08f;

    [SerializeField] private EventReference healSound;

    [SerializeField] private GameObject visuals;
    [SerializeField] private GameObject ui;
    [SerializeField] private Animator animator;

    private int currentCharges;
    private float originalIntensity;
    private float originalGlobalIntensity;

    private float targetLanternIntensity;
    private float targetGlobalIntensity;

    private Coroutine fadeCoroutine;
    private Coroutine blinkCoroutine;
    private Coroutine flashCoroutine;

    private PlayerComponents playerComponents;
    private bool isHealing;
    
    private bool pickedUp = false;

    public int CurrentCharges => currentCharges;
    public int MaxCharges => maxCharges;

    public event Action<int, int> OnChargesChanged;

    private void Awake()
    {
        playerComponents = GetComponentInParent<PlayerComponents>();

        currentCharges = maxCharges;

        if (lanternLight != null)
            originalIntensity = lanternLight.intensity;

        if (globalLight != null)
            originalGlobalIntensity = globalLight.intensity;

        UpdateLightLevels();
    }

    private void OnEnable()
    {
        if (playerComponents != null)
        {
            playerComponents.inputHandler.Heal += Use;
            playerComponents.status.OnHealthChanged += HandleHealthChanged;

            UpdateLightLevels();
        }
    }

    private void OnDisable()
    {
        if (playerComponents != null)
        {
            playerComponents.inputHandler.Heal -= Use;
            playerComponents.status.OnHealthChanged -= HandleHealthChanged;
        }
    }

    private void HandleHealthChanged(float currentHealth, float maxHealth)
    {
        UpdateLightLevels();
    }

    private void UpdateLightLevels()
    {
        float healthRatio = playerComponents != null
            ? Mathf.Clamp01(playerComponents.status.GetHealth() /
                            playerComponents.status.GetMaxHealth())
            : 1f;

        float chargeRatio = maxCharges > 0
            ? Mathf.Clamp01((float)currentCharges / maxCharges)
            : 0f;

        healthRatio += 0.2f;
        chargeRatio += 0.1f;

        healthRatio = Mathf.Clamp01(healthRatio);
        chargeRatio = Mathf.Clamp01(chargeRatio);

        targetGlobalIntensity = originalGlobalIntensity * healthRatio;
        targetLanternIntensity = originalIntensity * chargeRatio;

        if (flashCoroutine != null)
            return;

        StopBlink();

        if (lanternLight != null)
            lanternLight.intensity = targetLanternIntensity;

        if (globalLight != null)
            globalLight.intensity = targetGlobalIntensity;
    }

    public void Use()
    {
        if (isHealing || currentCharges <= 0 || !pickedUp)
            return;

        PlayerStatus status = playerComponents.status;

        if (status.IsDead || status.GetHealth() >= status.GetMaxHealth())
            return;

        isHealing = true;
        status.movementLocked = true;
        animator.SetTrigger("Heal");

        StartCoroutine(HealRoutine());
    }

    private IEnumerator HealRoutine()
    {
        RuntimeManager.PlayOneShot(healSound);

        yield return new WaitForSeconds(healStartDelay);

        PlayerStatus status = playerComponents.status;

        if (!status.IsDead && status.GetHealth() < status.GetMaxHealth())
        {
            status.Heal(healAmount);

            currentCharges--;
            OnChargesChanged?.Invoke(currentCharges, maxCharges);

            UpdateLightLevels();
        }

        yield return new WaitForSeconds(healEndDelay);

        status.movementLocked = false;
        isHealing = false;
    }

    public void Refill()
    {
        currentCharges = maxCharges;
        OnChargesChanged?.Invoke(currentCharges, maxCharges);
        UpdateLightLevels();
    }

    public void Blink()
    {
        if (blinkCoroutine != null)
            return;

        blinkCoroutine = StartCoroutine(BlinkRoutine());
    }

    private IEnumerator BlinkRoutine()
    {
        for (int i = 0; i < blinkCount; i++)
        {
            float elapsed = 0f;

            float startLantern = lanternLight != null ? lanternLight.intensity : 0f;
            float startGlobal = globalLight != null ? globalLight.intensity : 0f;

            while (elapsed < blinkFadeDuration)
            {
                elapsed += Time.deltaTime;

                float t = Mathf.SmoothStep(0f, 1f,
                    Mathf.Clamp01(elapsed / blinkFadeDuration));

                if (lanternLight != null)
                    lanternLight.intensity = Mathf.Lerp(startLantern, targetLanternIntensity * 0.3f, t);

                if (globalLight != null)
                    globalLight.intensity = Mathf.Lerp(startGlobal, targetGlobalIntensity * 0.6f, t);

                yield return null;
            }

            elapsed = 0f;

            while (elapsed < blinkFadeDuration)
            {
                elapsed += Time.deltaTime;

                float t = Mathf.SmoothStep(0f, 1f,
                    Mathf.Clamp01(elapsed / blinkFadeDuration));

                if (lanternLight != null)
                    lanternLight.intensity = Mathf.Lerp(targetLanternIntensity * 0.3f, targetLanternIntensity, t);

                if (globalLight != null)
                    globalLight.intensity = Mathf.Lerp(targetGlobalIntensity * 0.6f, targetGlobalIntensity, t);

                yield return null;
            }
        }

        if (lanternLight != null)
            lanternLight.intensity = targetLanternIntensity;

        if (globalLight != null)
            globalLight.intensity = targetGlobalIntensity;

        blinkCoroutine = null;
    }

    public void FadeOut()
    {
        StopBlink();

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeLight());
    }

    private IEnumerator FadeLight()
    {
        float elapsed = 0f;

        float startLantern = lanternLight != null ? lanternLight.intensity : 0f;
        float startGlobal = globalLight != null ? globalLight.intensity : 0f;

        float duration = Mathf.Max(fadeDuration, globalFadeDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            if (lanternLight != null)
            {
                float t = fadeDuration > 0f
                    ? Mathf.Clamp01(elapsed / fadeDuration) : 1f;

                lanternLight.intensity = Mathf.Lerp(startLantern, 0f, t);
            }

            if (globalLight != null)
            {
                float t = globalFadeDuration > 0f
                    ? Mathf.Clamp01(elapsed / globalFadeDuration) : 1f;

                globalLight.intensity = Mathf.Lerp(startGlobal, 0f, t);
            }

            yield return null;
        }

        if (lanternLight != null)
            lanternLight.intensity = 0f;

        if (globalLight != null)
            globalLight.intensity = 0f;

        fadeCoroutine = null;
    }

    public void RestoreLight()
    {
        StopBlink();
        Refill();

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        UpdateLightLevels();
    }

    private void StopBlink()
    {
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }
    }

    public void PickUp()
    {
        lanternLight.enabled = true;
        visuals.SetActive(true);
        ui.SetActive(true);
        UpdateLightLevels();
        pickedUp = true;
    }

    public void IncreaseMaxCharges(int amount)
    {
        maxCharges += amount;
        currentCharges += amount;

        OnChargesChanged?.Invoke(currentCharges, maxCharges);
        UpdateLightLevels();
    }

    public void DecreaseMaxCharges(int amount)
    {
        maxCharges = Mathf.Max(0, maxCharges - amount);
        currentCharges = Mathf.Min(currentCharges, maxCharges);

        OnChargesChanged?.Invoke(currentCharges, maxCharges);
        UpdateLightLevels();
    }

    public void Flash()
    {
        StopBlink();

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        float normal = targetLanternIntensity;
        float bright = normal * 1.5f;
        float elapsed = 0f;

        while (elapsed < blinkFadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f,
                Mathf.Clamp01(elapsed / blinkFadeDuration));

            lanternLight.intensity = Mathf.Lerp(normal, bright, t);
            yield return null;
        }

        lanternLight.intensity = bright;

        yield return new WaitForSeconds(0.2f);

        UpdateLightLevels();
        normal = targetLanternIntensity;
        elapsed = 0f;

        while (elapsed < blinkFadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f,
                Mathf.Clamp01(elapsed / blinkFadeDuration));

            lanternLight.intensity = Mathf.Lerp(bright, normal, t);
            yield return null;
        }

        lanternLight.intensity = normal;
        flashCoroutine = null;
    }
}
