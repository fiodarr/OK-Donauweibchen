
using System;
using System.Collections;
using UnityEngine;

public class CrabHealthBar : MonoBehaviour
{
    [SerializeField] public Crab crab;
    [SerializeField] private HealthChunk[] healthChunks;
    [SerializeField] private float depletionSpeed = 0.03f;

    private float oneChunkHp;
    private EntityStatus crabEntityStatus;
    private Coroutine healthUpdateCoroutine;

    private void Start()
    {
        crabEntityStatus = crab.EntityStatus;
        crabEntityStatus.OnHealthChanged += UpdateHealthBar;
        crab.OnCrabDeath += () => {gameObject.SetActive(false);};
        crab.OnCrabRespawn += () => {gameObject.SetActive(false);};
        crab.OnArmorPhaseChange += UpdateArmorPhase;

        oneChunkHp = crabEntityStatus.GetMaxHealth() / healthChunks.Length;

        SetupChunks(oneChunkHp);

        UpdateHealthBar(
            crabEntityStatus.GetHealth(),
            crabEntityStatus.GetMaxHealth()
        );
    }

    private void UpdateHealthBar(float newHp, float maxHp)
    {
        if (healthUpdateCoroutine != null)
            StopCoroutine(healthUpdateCoroutine);

        healthUpdateCoroutine = StartCoroutine(
            AnimateHealthBar(newHp)
        );
    }



    private IEnumerator AnimateHealthBar(float newHp)
    {
        float[] targetValues = new float[healthChunks.Length];
        float[] startValues = new float[healthChunks.Length];

        for (int i = 0; i < healthChunks.Length; i++)
        {
            startValues[i] = healthChunks[i].GetCurrentValue();

            targetValues[i] = Mathf.Clamp(
                newHp - oneChunkHp * (healthChunks.Length - i - 1),
                0,
                oneChunkHp
            );

            healthChunks[i].SetCurrentValue(targetValues[i]);
        }

        float elapsed = 0f;
        float duration = depletionSpeed;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = t * t;

            for (int i = 0; i < healthChunks.Length; i++)
            {
                float value = Mathf.Lerp(
                    startValues[i],
                    targetValues[i],
                    t
                );

                healthChunks[i].SetAnimatedValue(value);
            }

            yield return null;
        }

        for (int i = 0; i < healthChunks.Length; i++)
        {
            healthChunks[i].SetAnimatedValue(targetValues[i]);
        }

        healthUpdateCoroutine = null;
    }



    private void UpdateArmorPhase()
    {
        int armorPhase = crab.ArmorPhase;

        for (int i = 0; i < healthChunks.Length; i++)
        {
            if (i <= armorPhase)
                RemoveArmorOfChunk(i);
            else
                AddArmorOfChunk(i);
        }
    }

    public void SetupChunks(float chunkMaxValue)
    {
        foreach (HealthChunk chunk in healthChunks)
        {
            chunk.SetMaxValue(chunkMaxValue);
        }
    }

    public void SetNewHpToChunk(float newChunkHp, int chunk)
    {
        newChunkHp = Math.Clamp(
            newChunkHp,
            0,
            healthChunks[chunk].GetMaxValue()
        );

        healthChunks[chunk].SetCurrentValue(newChunkHp);
    }

    public void RemoveArmorOfChunk(int chunk)
    {
        healthChunks[chunk].RemoveArmor();
    }

    private void AddArmorOfChunk(int chunk)
    {
        healthChunks[chunk].AddArmor();
    }

    private void OnDestroy()
    {
        if (crabEntityStatus != null)
            crabEntityStatus.OnHealthChanged -= UpdateHealthBar;

        if (crab != null)
            crab.OnArmorPhaseChange -= UpdateArmorPhase;
    }
}
