using System;
using System.Collections.Generic;
using UnityEngine;

public class Hitbox : MonoBehaviour
{
    [SerializeField] private Renderer debugRenderer;

    [SerializeField] protected Collider hitbox;
    public HashSet<Hitable> hitObjects = new HashSet<Hitable>();
    [SerializeField] protected List<Hitable> hitObjectsToIgnore = new List<Hitable>();
    protected DamageData[] currentDamage;
    protected float currentKnockback;
    public Action OnHit;

    public Transform pivot;

    protected virtual void Awake()
    {
        hitbox.enabled = false;
        if (debugRenderer != null)
        {
            debugRenderer.enabled = false;
        }
    }

    public virtual void BeginAttack(Vector3 direction, DamageData[] damage, float knockback)
    {
        hitObjects.Clear();

        hitbox.enabled = true;
        if (debugRenderer != null)
        {
            debugRenderer.enabled = true;
        }
        currentDamage = damage;
        currentKnockback = knockback;
    }

    public void EndAttack()
    {
        hitbox.enabled = false;
        if (debugRenderer != null)
        {
            debugRenderer.enabled = false;
        }
    }

    public Vector3 GetHitboxPos()
    {
        return hitbox.transform.position;
    }

    protected virtual void OnTriggerStay(Collider other)
    {
        if ((Layers.IgnoreHits & (1 << other.gameObject.layer)) != 0)
            return;

        Hitable hitable = other.GetComponentInParent<Hitable>();

        if (hitable == null ||
            hitObjects.Contains(hitable) ||
            hitObjectsToIgnore.Contains(hitable))
            return;

        hitObjects.Add(hitable);

        Vector3 damageDirection = hitable.transform.position - transform.parent.position;
        damageDirection.y = 0f;

        if (damageDirection.sqrMagnitude > 0.0001f)
        {
            damageDirection.Normalize();
        }

        hitable.TakeDamage(damageDirection, currentDamage, currentKnockback);
        OnHit?.Invoke();
    }

    public void AddToIgnore(Hitable h)
    {
        hitObjectsToIgnore.Add(h);
    }
}