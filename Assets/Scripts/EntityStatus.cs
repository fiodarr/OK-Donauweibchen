using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class EntityStatus : MonoBehaviour
{
    [SerializeField] float maxHealth;
    [SerializeField] float maxArmor;
    private HashSet<Modifier> damageModifiers = new HashSet<Modifier>();
    private HashSet<Modifier> healModifiers = new HashSet<Modifier>();
    protected FlashController flashController;
    [SerializeField] float armorReduction;
    [SerializeField] float currentHealth;
    [SerializeField] float currentArmor;
    private float[] healthThresholds;
    private int currentThresholdIndex;
    protected bool isDead;
    public bool IsDead => isDead;

    public event Action<float,float> OnHealthChanged;

    public UnityEvent OnDeath;

    void Start()
    {
        currentHealth = maxHealth;
        //currentArmor = maxArmor;
        flashController = GetComponent<FlashController>();
        OnHealthChanged?.Invoke(currentHealth,maxHealth);
    }
    
    public float GetHealth()
    {
        return currentHealth;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }
    
    public void SetHealthThresholds(params float[] percentages)
    {
        healthThresholds = percentages
            .Select(p => maxHealth * p)
            .OrderByDescending(h => h)
            .ToArray();

        currentThresholdIndex = 0;
    }

    protected virtual void FlashOnTakeDamage()
    {
        if (flashController != null)
        {
            flashController.FlashOnce(0.1f,1);
        }
    }

    public virtual void TakeDamage(DamageData[] damages)
    {
        if (isDead) return;

        if (damages.All(d => d.tag != AttackDataTag.PingPongTrigger))
            FlashOnTakeDamage();

        foreach (DamageData originalDamage in damages)
        {
            DamageData damage = new DamageData(originalDamage);

            foreach (Modifier m in damageModifiers)
            {
                damage = m.Apply(damage);
            }

            switch (damage.type)
            {
                case DamageType.Armor:
                    currentArmor = Mathf.Max(0, currentArmor - damage.amount);
                    break;

                case DamageType.Physical:
                    if (currentArmor > 0)
                    {
                        damage.amount -= damage.amount * armorReduction;
                    }

                    damage.amount = Mathf.Max(0, damage.amount);

                    float minimumHealth = 0f;

                    if (healthThresholds != null &&
                        currentThresholdIndex < healthThresholds.Length)
                    {
                        minimumHealth = healthThresholds[currentThresholdIndex];
                    }

                    currentHealth = Mathf.Max(
                        minimumHealth,
                        currentHealth - damage.amount
                    );

                    if (currentThresholdIndex < (healthThresholds?.Length ?? 0) &&
                        currentHealth <= healthThresholds[currentThresholdIndex])
                    {
                        currentThresholdIndex++;
                    }

                    OnHealthChanged?.Invoke(currentHealth, maxHealth);
                    break;
            }

            if (healthThresholds != null &&
                currentThresholdIndex > 0 &&
                currentThresholdIndex <= healthThresholds.Length &&
                currentHealth <= healthThresholds[currentThresholdIndex - 1])
            {
                break;
            }
        }

        if (currentHealth <= 0 && !isDead)
        {
            isDead = true;
            OnDeath?.Invoke();
        }
    }

    public void Heal(float heal)
    {
        if (healModifiers.Count != 0)
        {
            foreach (Modifier m in healModifiers)
            {
                heal = m.Apply(heal);
            }
        }

        if (heal <= 0)
            return;

        currentHealth = Mathf.Min(currentHealth + heal, maxHealth);
        OnHealthChanged?.Invoke(currentHealth,maxHealth);
    }
    public void AddDamageModifier(Modifier modifier)
    {
        damageModifiers.Add(modifier);
    }
    public void RemoveDamageModifier(Modifier modifier)
    {
        damageModifiers.Remove(modifier);
    }
    public void AddHealModifier(Modifier modifier)
    {
        healModifiers.Add(modifier);
    }

    public void ResetStatus()
    {
        currentHealth = maxHealth;
        currentArmor = maxArmor;
        OnHealthChanged?.Invoke(currentHealth,maxHealth);

        damageModifiers.Clear();
        healModifiers.Clear();

        isDead = false;
        currentThresholdIndex = 0;
    }

    public float GetArmor()
    {
        return currentArmor;
    }

    public void SetArmor(float amount)
    {
        currentArmor = Mathf.Max(0, amount);
    }
}
