using System;
using System.Collections.Generic;
using UnityEngine;
//TODO: [TODO-3D-004] Migrate `Hitbox` from 2D trigger detection (`Collider2D`, `OnTriggerStay2D`, `SpriteRenderer`, `Vector2`)
// to 3D physics (`Collider`, `OnTriggerStay`, optional debug `Renderer`, `Vector3`).
// Why: `Collider2D` and `OnTriggerStay2D` do not interact with 3D `Collider`/`Rigidbody` components, `SpriteRenderer` is a 2D
// visual debug indicator, and `Vector2` damage directions lose the 3D Z axis.
// Approach: Replace `Collider2D hitbox` with a 3D trigger `Collider` (`BoxCollider`, `SphereCollider`, or `CapsuleCollider`),
// replace `SpriteRenderer` with an optional debug `MeshRenderer` (or Gizmo), update `BeginAttack` and `GetHitboxPos` to `Vector3`,
// and switch `OnTriggerStay2D(Collider2D)` to `OnTriggerStay(Collider)` computing flattened XZ `Vector3` knockback directions.
// Dependencies: Hitable, PermanentHitbox, ShockwaveHitbox, PlayerCombat, KnifeWeapon.prefab, Kick.prefab, enemy hitbox prefabs.
public class Hitbox : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] protected Collider2D hitbox;
    public HashSet<Hitable> hitObjects = new HashSet<Hitable>();
    [SerializeField] protected List<Hitable> hitObjectsToIgnore = new List<Hitable>();
    protected DamageData[] currentDamage;
    protected float currentKnockback;
    public Action OnHit;

    public Transform pivot;
    protected virtual void Awake()
    {
        hitbox.enabled = false;
        if (spriteRenderer!=null)
        {
        spriteRenderer.enabled = false;
        }
    }

    public virtual void BeginAttack(Vector2 direction, DamageData[] damage, float knockback)
    {
        hitObjects.Clear();

        hitbox.enabled = true;
        if (spriteRenderer!=null)
        {
        spriteRenderer.enabled = true;
        }
        currentDamage = damage;
        currentKnockback = knockback;
    }

    public void EndAttack()
    {
        hitbox.enabled = false;
                if (spriteRenderer!=null)
        {
        spriteRenderer.enabled = false;
        }
    }
    public Vector2 GetHitboxPos()
    {
        return hitbox.transform.position;
    }

    protected virtual void OnTriggerStay2D(Collider2D other)
    {
        if ((Layers.IgnoreHits & (1 << other.gameObject.layer)) != 0)
            return;
        Hitable hitable = other.GetComponentInParent<Hitable>();


        if (hitable == null ||
            hitObjects.Contains(hitable) ||
            hitObjectsToIgnore.Contains(hitable))
            return;

        hitObjects.Add(hitable);

        Vector2 damageDirection =
            (Vector2)(hitable.transform.position - transform.parent.position);

        hitable.TakeDamage(damageDirection, currentDamage, currentKnockback);
        OnHit?.Invoke();
    }

    public void AddToIgnore(Hitable h)
    {
        hitObjectsToIgnore.Add(h);
    }

}