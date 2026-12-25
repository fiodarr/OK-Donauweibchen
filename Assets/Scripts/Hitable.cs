using UnityEngine;

//TODO: [TODO-3D-003] Change `damageDirection` in `TakeDamage` and `OnTakeDamage` from `Vector2` to `Vector3`.
// Why: `Vector2` encodes knockback/hit direction in the 2D XY plane and discards the Z component needed for horizontal XZ-plane
// knockback forces and 3D hit reactions.
// Approach: Update `TakeDamage(Vector3 damageDirection, ...)` and `OnTakeDamage(Vector3 damageDirection, ...)` across `Hitable`
// and every concrete subclass, normalizing on the horizontal XZ plane (`y = 0f`) unless vertical launch is explicitly desired.
// Dependencies: Hitbox, PermanentHitbox, ShockwaveHitbox, PlayerController, BaseEnemy (and subclasses ChargingEnemy, Crab, Drowned, Shrimp), CuttableGrass.
public abstract class Hitable : MonoBehaviour
{
    [SerializeField] float iTime = 0;

    private float lastHitTime = -Mathf.Infinity;
    

    public void TakeDamage(Vector3 damageDirection, DamageData[] damage, float knockback)
    {
        if (Time.time < lastHitTime + iTime)
            return;

        lastHitTime = Time.time;

        OnTakeDamage(damageDirection, damage, knockback);
    }

    protected abstract void OnTakeDamage(Vector3 damageDirection, DamageData[] damage, float knockback);
}