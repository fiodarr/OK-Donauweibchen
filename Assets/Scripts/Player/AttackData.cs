using FMODUnity;
using System;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class AttackData
{
    [Header("Attack")]
    public DamageData[] damage;
    public float knockback = 5f;
    public float launchForce = 5f;
    public float autolockDistance = 5f;
    
    [Header("Sound")]
    public EventReference attackSound;
    public EventReference chargeSound;

    [Header("Vibration")]

    public float vibrationVelocity;
    public float vibrationLength;

    [Header("Timing")]
    public float chargeTime = 0f;
    public float activeTime = 0.15f;
    public float recoveryTime = 0.25f;
    public float comboTime = 0.5f;

    [Header("Hitbox")]
    public Hitbox hitbox;
    public Transform slashPivot;

    //TODO: [TODO-3D-013] Change `slash` event payload from `UnityEvent<Vector2>` to `UnityEvent<Vector3>`.
    // Why: `Vector2` strips the Z component of 3D XZ-plane attack directions before notifying `Slash` / `VerticalSlash` visual handlers.
    // Approach: Update to `UnityEvent<Vector3>` and rebind serialized slash listeners on weapon prefabs (`KnifeWeapon.prefab`, `Kick.prefab`).
    // Dependencies: PlayerCombat.PerformAttack, Slash, VerticalSlash, KnifeWeapon.prefab.
    public UnityEvent<Vector2> slash;

    public bool heavy;

    [Header("Tag")] 
    public AttackDataTag tag;
}