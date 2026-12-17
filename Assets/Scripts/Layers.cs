using UnityEngine;

//TODO: [TODO-3D-001] Add a dedicated 3D "Ground" layer mask (separate from "Walls") and audit 2D-only layers.
// Why: In 2D, floors were uncollided background sprites and only vertical obstacles used "Walls". In 3D, gravity requires
// walkable floor/ramp/stair colliders; placing floors on "Walls" will falsely trigger wall-slam/stun/destruction checks in
// BaseEnemy (ping-pong), ChargingEnemy (plunge wall stun), PermanentHitbox, and Crab obstacle casts. Meanwhile, 2D-only layers
// ("SortingWalls", "feet", "onlyParticles" in TagManager) become obsolete once 3D Z-buffer and 3D particle collisions are used.
// Approach: Define a "Ground" layer in TagManager and expose `Layers.Ground` here for mouse-aim plane/ground raycasts and slope
// checks, keeping `Layers.Walls` strictly for vertical blocking geometry, and replicate 2D `PlayerAirborne` collision exclusions
// in ProjectSettings/DynamicsManager.asset (3D Physics Layer Collision Matrix).
// Dependencies: TagManager.asset, DynamicsManager.asset, PlayerInputHandler, PlayerController, BaseEnemy, ChargingEnemy, PermanentHitbox, Crab.
public static class Layers
{
    public static readonly int Player = LayerMask.GetMask("Player");
    public static readonly int Hitboxes = LayerMask.GetMask("Hitboxes");
    public static readonly int Walls = LayerMask.GetMask("Walls");
    public static readonly int Hookable = LayerMask.GetMask("Hookable");

    public static readonly int IgnoreHits = LayerMask.GetMask("IgnoreHits");

    public static readonly int Interactables = LayerMask.GetMask("Interactables");


    public static readonly int RestSpots = LayerMask.GetMask("RestSpots");


    public static readonly int Enemy = LayerMask.GetMask("Enemy");

    public static readonly int Pickup = LayerMask.GetMask("Pickup");


}