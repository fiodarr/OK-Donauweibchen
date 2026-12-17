# 2D-to-3D Migration — Source Code TODO Documentation

This document catalogs every `//TODO: [TODO-3D-XXX]` annotation added across the **OK-Donauweibchen** codebase during the 2D-to-3D migration analysis.

- **Total Source-Code TODOs:** `67` (`TODO-3D-001` through `TODO-3D-067`) across `49` source files (`48` C# scripts + `1` custom HLSL shader).
- **Untouched Scripts:** `90` project C# scripts (plus auto-generated `Assets/Input/InputActions.cs`) require **no source-code changes** for 3D and were intentionally left free of `//TODO:` annotations.
- **Coordinate System Convention:** In the existing 2D game, the ground plane is **XY** (`+X` right, `+Y` north/up-screen, `Z = 0`). In the target **Full 3D** implementation, the horizontal ground plane is **XZ** (`+X` right, `+Z` forward, `+Y` vertical elevation/gravity).
- **Companion Document:** See `Docs/Migration_Plan_2D_to_3D.md` for the phased execution roadmap, non-code asset/prefab/shader/project-setting migrations, team decisions required, and verification criteria.

---

## Summary Index of Source-Code TODOs

| ID | File | Class / Shader | Subsystem | Priority |
|---|---|---|---|---|
| `TODO-3D-001` | `Assets/Scripts/Layers.cs` | `Layers` | Physics & Layers | High |
| `TODO-3D-002` | `Assets/Scripts/StaticUtilities/TargetFinder.cs` | `TargetFinder` | Spatial Queries | High |
| `TODO-3D-003` | `Assets/Scripts/Hitable.cs` | `Hitable` | Combat Core | High |
| `TODO-3D-004` | `Assets/Scripts/Hitbox.cs` | `Hitbox` | Combat Core | High |
| `TODO-3D-005` | `Assets/Scripts/PermanentHitbox.cs` | `PermanentHitbox` | Combat Core / Projectiles | High |
| `TODO-3D-006` | `Assets/Scripts/ShockwaveHitbox.cs` | `ShockwaveHitbox` | Combat Core / Boss | High |
| `TODO-3D-007` | `Assets/Scripts/CameraController.cs` | `CameraController` | Camera | High |
| `TODO-3D-008` | `Assets/Scripts/CameraShake.cs` | `CameraShake` | Camera | Medium |
| `TODO-3D-009` | `Assets/Scripts/Player/PlayerInputHandler.cs` | `PlayerInputHandler` | Input & Aiming | High |
| `TODO-3D-010` | `Assets/Scripts/Player/PlayerController.cs` | `PlayerController` (Movement/Physics) | Player Movement | High |
| `TODO-3D-011` | `Assets/Scripts/Player/PlayerController.cs` | `PlayerController` (CliffJump/Damage) | Player Movement | Medium |
| `TODO-3D-012` | `Assets/Scripts/Player/PlayerCombat.cs` | `PlayerCombat` | Player Combat | High |
| `TODO-3D-013` | `Assets/Scripts/Player/AttackData.cs` | `AttackData` | Player Combat | Medium |
| `TODO-3D-014` | `Assets/Scripts/Player/Slash.cs` | `Slash` | Combat VFX | Medium |
| `TODO-3D-015` | `Assets/Scripts/VerticalSlash.cs` | `VerticalSlash` | Combat VFX | Medium |
| `TODO-3D-016` | `Assets/Scripts/Player/PlayerInteractor.cs` | `PlayerInteractor` | Interaction | High |
| `TODO-3D-017` | `Assets/Scripts/Player/PlayerInventory.cs` | `PlayerInventory` | Pickups & Loot | Medium |
| `TODO-3D-018` | `Assets/Scripts/Player/BasePearl.cs` | `BasePearl` | Pickups & Loot | Medium |
| `TODO-3D-019` | `Assets/Scripts/Player/Lanthern.cs` | `Lantern` | Lighting & Healing | High |
| `TODO-3D-020` | `Assets/Scripts/LanternPendulum.cs` | `LanternPendulum` | Procedural Visuals | Low |
| `TODO-3D-021` | `Assets/Scripts/Player/IHookable.cs` | `IHookable` | Fishing Rod / Hook | High |
| `TODO-3D-022` | `Assets/Scripts/Player/UtilityItem.cs` | `UtilityItem` | Fishing Rod / Hook | High |
| `TODO-3D-023` | `Assets/Scripts/Player/UtilityItemData.cs` | `UtilityItemData` | Fishing Rod / Hook | Low |
| `TODO-3D-024` | `Assets/Scripts/Player/Utility/TargeChooseUtility.cs` | `TargetChooseUtility` | Fishing Rod / Hook | High |
| `TODO-3D-025` | `Assets/Scripts/Player/Utility/FishingRodAimEffect.cs` | `FishingRodAimEffect` | Fishing Rod Aim Visual | Medium |
| `TODO-3D-026` | `Assets/ShaderGraphs/NewUnlitUniversalRFishingRodAimOverlay.shader` | `Custom/NewUnlitUniversalRFishingRodAimOverlay` | Fishing Rod Aim Shader | Medium |
| `TODO-3D-027` | `Assets/Scripts/Scene/Hookable/HookableObjectBase.cs` | `HookableObjectBase` | Hookable Props | High |
| `TODO-3D-028` | `Assets/Scripts/baseChest.cs` | `baseChest` | Hookable Props & Loot | Medium |
| `TODO-3D-029` | `Assets/Scripts/DropLootOnEvent.cs` | `DropLootOnEvent` | Pickups & Loot | Medium |
| `TODO-3D-030` | `Assets/Scripts/Scene/Hookable/Planks.cs` | `Planks` | Hookable Props | Medium |
| `TODO-3D-031` | `Assets/Scripts/Scene/Hookable/TutorialFinalDoor.cs` | `TutorialFinalDoor` | Hookable Props | Medium |
| `TODO-3D-032` | `Assets/Scripts/Scene/Hookable/TutorialFinishDoor.cs` | `TutorialFinishDoor` | Hookable Props | Medium |
| `TODO-3D-033` | `Assets/Scripts/Enemies/BaseEnemy.cs` | `BaseEnemy` | Enemy Core | High |
| `TODO-3D-034` | `Assets/Scripts/Enemies/ChargingEnemy.cs` | `ChargingEnemy` (`Bass`, `BassScripted`) | Enemy AI | High |
| `TODO-3D-035` | `Assets/Scripts/Enemies/Crab.cs` | `Crab` | Boss AI | High |
| `TODO-3D-036` | `Assets/Scripts/Enemies/CrabHookPoint.cs` | `CrabHookPoint` | Boss Mechanics | High |
| `TODO-3D-037` | `Assets/Scripts/Enemies/Drowned.cs` | `Drowned` | Enemy AI | High |
| `TODO-3D-038` | `Assets/Scripts/Enemies/Shrimp.cs` | `Shrimp` | Enemy AI | High |
| `TODO-3D-039` | `Assets/Scripts/Enemies/ProjectileMovement.cs` | `ProjectileMovement` | Projectiles | High |
| `TODO-3D-040` | `Assets/Scripts/Enemies/KickTrajectoryVisual.cs` | `KickTrajectoryVisual` | Combat Visuals | Low |
| `TODO-3D-041` | `Assets/Scripts/CharacterSorting.cs` | `CharacterSorting` | 2D Sorting (Retire) | High |
| `TODO-3D-042` | `Assets/Scripts/StairZone.cs` | `StairZone` | 2D Scaling (Retire) | Low |
| `TODO-3D-043` | `Assets/Scripts/FlashController.cs` | `FlashController` | Rendering & Materials | High |
| `TODO-3D-044` | `Assets/Scripts/ColumnsFlash.cs` | `ColumnsFlash` | Lighting & VFX | Medium |
| `TODO-3D-045` | `Assets/Scripts/CuttableGrass.cs` | `CuttableGrass` | Environment Props | Low |
| `TODO-3D-046` | `Assets/Scripts/Scene/ScriptedObjects/UpgradePointObtainedNotification.cs` | `UpgradePointObtainedNotification` | Lighting & UI | Low |
| `TODO-3D-047` | `Assets/Scripts/RestSpots/RestSpotManager.cs` | `RestSpotManager` | Checkpoints & Respawn | High |
| `TODO-3D-048` | `Assets/Scripts/Enemies/CrabStuff/CrabHpBarTrigger.cs` | `CrabHpBarTrigger` | Scene Triggers | Medium |
| `TODO-3D-049` | `Assets/Scripts/Enemies/Scripted/ScriptedEnemyActionTrigger.cs` | `ScriptedEnemyActionTrigger` | Scene Triggers | Medium |
| `TODO-3D-050` | `Assets/Scripts/Scene/ComicAppearTrigger.cs` | `ComicAppearTrigger` | Scene Triggers | Medium |
| `TODO-3D-051` | `Assets/Scripts/Scene/CrabHealthbarTrigger.cs` | `CrabHealthbarTrigger` | Scene Triggers | Medium |
| `TODO-3D-052` | `Assets/Scripts/Scene/DialogueTrigger.cs` | `DialogueTrigger` | Scene Triggers | Medium |
| `TODO-3D-053` | `Assets/Scripts/Scene/ITriggerable.cs` | `ITriggerable` | Scene Triggers | Medium |
| `TODO-3D-054` | `Assets/Scripts/Scene/ScriptedObjects/TriggerableObject.cs` | `TriggerableObject` | Scene Triggers | Medium |
| `TODO-3D-055` | `Assets/Scripts/Scene/EventTrigger.cs` | `EventTrigger` | Scene Triggers | Medium |
| `TODO-3D-056` | `Assets/Scripts/Scene/ScriptedObjects/FallingShip.cs` | `FallingShip` | Scripted Set-Pieces | Medium |
| `TODO-3D-057` | `Assets/Scripts/Scene/MusicChangeTrigger.cs` | `MusicChangeTrigger` | Audio Triggers | Medium |
| `TODO-3D-058` | `Assets/Scripts/Scene/ParameterChangeTrigger.cs` | `ParameterChangeTrigger` | Audio Triggers | Medium |
| `TODO-3D-059` | `Assets/Scripts/Scene/Intensity/IntensityMonitor.cs` | `IntensityMonitor` | Dynamic Music Audio | Medium |
| `TODO-3D-060` | `Assets/Scripts/Scene/Popups/PopupTriggers/CollisionPopupTrigger.cs` | `CollisionPopupTrigger` | Tutorial Triggers | Medium |
| `TODO-3D-061` | `Assets/Scripts/Scene/Popups/PopupTriggers/ConditionalRodCollisionPopupTrigger.cs` | `ConditionalRodCollisionPopupTrigger` | Tutorial Triggers | Medium |
| `TODO-3D-062` | `Assets/Scripts/Menus/Dialogue/TrigerDialogueActivator.cs` | `TrigerDialogueActivator` | Scene Triggers | Medium |
| `TODO-3D-063` | `Assets/Scripts/Player/Prompts/InputPromptVisual.cs` | `InputPromptVisual` | World-Space UI | Medium |
| `TODO-3D-064` | `Assets/Scripts/Menus/Upgrades/UpgradeMenu.cs` | `UpgradeMenu` | World-Space / HUD UI | Medium |
| `TODO-3D-065` | `Assets/Scripts/Menus/Upgrades/DescriptionBox.cs` | `DescriptionBox` | World-Space / HUD UI | Medium |
| `TODO-3D-066` | `Assets/Scripts/Menus/ComicPanel.cs` | `ComicPanel` | UI Audio | Low |
| `TODO-3D-067` | `Assets/Scripts/Menus/ToBeContinuedScreen.cs` | `ToBeContinuedScreen` | UI Audio | Low |

---

## Detailed TODO Entries

### Subsystem 1: Physics Layers & Static Spatial Queries

---

#### `TODO-3D-001` — Separate 3D Walkable Ground Layer from Obstacle Walls & Audit 2D Layers
- **ID:** `TODO-3D-001`
- **Location:** `Assets/Scripts/Layers.cs` (`Layers` static class); related settings in `ProjectSettings/TagManager.asset` and `ProjectSettings/DynamicsManager.asset`.
- **Current implementation:** `Layers` exposes cached `LayerMask.GetMask(...)` bitmasks (`Player`, `Hitboxes`, `Walls`, `Hookable`, `IgnoreHits`, `Interactables`, `RestSpots`, `Enemy`, `Pickup`). In 2D, floor/ground sprites had no colliders at all—only vertical perimeter boundaries used `Walls` (Layer 7). `TagManager.asset` also defines 2D-specific layers `PlayerAirborne` (14), `SortingWalls` (16), `HookableWalls` (17), `feet` (18), and `onlyParticles` (19). Meanwhile, `ProjectSettings/Physics2DSettings.asset` disables collisions between `PlayerAirborne` and `Default`/`Walls`/`Enemy`/`Hitboxes`, whereas `ProjectSettings/DynamicsManager.asset` (3D Physics) currently has an all-ones collision matrix (`0xffffffff...`) where every layer collides with every layer.
- **Required changes:**
  1. *(Strictly Necessary)* Introduce a dedicated `"Ground"` layer in `TagManager.asset` (e.g., Layer 20, or repurpose an unused slot) and expose `public static readonly int Ground = LayerMask.GetMask("Ground");` in `Layers.cs` so 3D walkable floors, stairs, ramps, and arena terrain (`VeryBadGrayArena.fbx`) are **not** placed on `Layers.Walls`. If 3D floors are placed on `Layers.Walls`, `BaseEnemy.OnCollisionStay` (ping-pong wall damage), `ChargingEnemy.OnCollisionStay` (plunge wall stun), `PermanentHitbox.OnTriggerStay` (`destroyOnWallHit`), and `Crab.GetMovementDirection` (`SphereCast` obstacle checks) will all immediately treat the floor beneath characters as a wall collision.
  2. *(Strictly Necessary)* Configure the 3D Layer Collision Matrix in `ProjectSettings/DynamicsManager.asset` to mirror the 2D exclusions (specifically `PlayerAirborne` not colliding with `Walls`, `Enemy`, `Hitboxes`, and `IgnoreHits` / trigger-only layers not physically blocking rigidbodies).
  3. *(Optional Cleanup)* Retire 2D-only layers (`SortingWalls`, `feet`, `onlyParticles`) once 2D prefabs and embedded particle `EdgeCollider2D` helpers are migrated.
- **Possible approaches:**
  - **Approach A (Recommended):** Add Layer 20 `"Ground"` in `TagManager.asset`, expose `Layers.Ground` (and `Layers.WalkableOrObstacles = Layers.Ground | Layers.Walls` if needed), keep `"Walls"` strictly for vertical blocking geometry/props/pillars, and configure `DynamicsManager.asset` before testing 3D rigidbodies.
  - **Approach B (Surface-normal filtering):** Place all static level meshes on one layer and filter wall impacts by contact normal (`Mathf.Abs(contact.normal.y) < 0.35f`). More fragile for raycasts/linecasts (`TargetChooseUtility`, `ShockwaveHitbox`, `FishingRodAimEffect`) where separating `Ground` and `Walls` by layer is cleaner and faster.
- **Dependencies:** `ProjectSettings/TagManager.asset`, `ProjectSettings/DynamicsManager.asset`, `PlayerInputHandler` (`TODO-3D-009`), `PlayerController` (`TODO-3D-010`, `TODO-3D-011`), `PermanentHitbox` (`TODO-3D-005`), `BaseEnemy` (`TODO-3D-033`), `ChargingEnemy` (`TODO-3D-034`), `Crab` (`TODO-3D-035`).
- **Priority:** **High**

---

#### `TODO-3D-002` — Migrate `TargetFinder` Spatial Queries from 2D XY Circles to 3D XZ Spheres
- **ID:** `TODO-3D-002`
- **Location:** `Assets/Scripts/StaticUtilities/TargetFinder.cs` (`TargetFinder` — `FindClosestInCircleByDistance<T>`, `FindClosestInCircleByAngle<T>`, `GetDirectionToClosestByDistance<T>`, `GetDirectionToClosestByAngle<T>`, `GetDirectionToClosestByAngle`).
- **Current implementation:** Uses `Physics2D.OverlapCircleAll(origin, radius, layerMask)` returning `Collider2D[]`, checks `col.TryGetComponent(out T component)`, and computes 2D XY planar vectors `(Vector2)col.transform.position - origin`, `Vector2.Dot`, and `Vector2.Angle` to find melee autolock targets within a 180-degree forward half-circle.
- **Required changes:**
  - *(Strictly Necessary)* Replace `Physics2D.OverlapCircleAll` and `Collider2D` with 3D `Physics.OverlapSphere` (or `Physics.OverlapSphereNonAlloc` with a static reusable `Collider[]` buffer to eliminate per-attack GC allocations).
  - *(Strictly Necessary)* Change `Vector2 origin`, `Vector2 forwardDirection` / `forwardDir`, and `Vector2` return types to `Vector3`. Project `vectorToTarget` and `forwardDirection` onto the horizontal `XZ` plane (`v.y = 0f`) before `Vector3.Dot` / `Vector3.Angle` comparisons so minor vertical elevation differences on stairs or slopes do not skew autolock angles or launch the player into the ground/air.
  - *(Strictly Necessary)* Use `col.GetComponentInParent<T>()` (deduplicating per entity) instead of `col.TryGetComponent(out T)` because 3D enemy rigs commonly place hurtbox/physics colliders on child GameObjects rather than solely on the root `BaseEnemy` object.
- **Possible approaches:**
  - **Approach A (Recommended — NonAlloc 3D Sphere + XZ Projection):** Maintain a `private static readonly Collider[] HitBuffer = new Collider[64];`, call `Physics.OverlapSphereNonAlloc(origin, radius, HitBuffer, layerMask, QueryTriggerInteraction.Ignore)`, resolve `GetComponentInParent<T>()`, and evaluate planar XZ distance/angle. Rename methods (or keep names for compatibility) returning normalized `Vector3` on XZ.
  - **Approach B (3D Cone/Height Cap):** Add a vertical height tolerance (`Mathf.Abs(targetPos.y - origin.y) <= maxElevationDelta`) inside the loop so melee autolock does not snap to enemies standing on a cliff ledge directly above or below the player. *(Recommended addition once multi-elevation 3D rooms exist.)*
- **Dependencies:** `PlayerCombat.PerformAttack` (`TODO-3D-012`), `BaseEnemy` (`pivot` and `GetPosition()` in `TODO-3D-033`), 3D enemy prefabs (`Bass.prefab`, `Crab.prefab`, `Drowned.prefab`, `Shimp.prefab`).
- **Priority:** **High**

---

### Subsystem 2: Combat Core — Hitable & Hitboxes

---

#### `TODO-3D-003` — Migrate `Hitable` Damage Direction Contract from `Vector2` to `Vector3`
- **ID:** `TODO-3D-003`
- **Location:** `Assets/Scripts/Hitable.cs` (`Hitable.TakeDamage`, `Hitable.OnTakeDamage`).
- **Current implementation:** Abstract base class for all damageable entities (`PlayerController`, `BaseEnemy` and its subclasses, `CuttableGrass`). `TakeDamage(Vector2 damageDirection, DamageData[] damage, float knockback)` enforces invulnerability frames (`iTime`) and delegates to `protected abstract void OnTakeDamage(Vector2 damageDirection, DamageData[] damage, float knockback)`.
- **Required changes:**
  - *(Strictly Necessary)* Update `Vector2 damageDirection` to `Vector3 damageDirection` in both `TakeDamage` and `OnTakeDamage`, and update all overriding subclasses (`PlayerController`, `BaseEnemy`, `ChargingEnemy`, `Crab`, `Drowned`, `Shrimp`, `CuttableGrass`) and callers (`Hitbox`, `PermanentHitbox`, `BaseEnemy.OnCollisionStay`).
- **Possible approaches:**
  - **Approach A (Recommended):** Direct signature change to `Vector3 damageDirection`. Callers flatten `damageDirection.y = 0f` before normalizing so knockback impulses push cleanly along the horizontal 3D `XZ` ground plane without lifting characters off the floor or driving them into ground colliders.
- **Dependencies:** `Hitbox` (`TODO-3D-004`), `PermanentHitbox` (`TODO-3D-005`), `ShockwaveHitbox` (`TODO-3D-006`), `PlayerController` (`TODO-3D-011`), `BaseEnemy` (`TODO-3D-033`), `ChargingEnemy` (`TODO-3D-034`), `Crab` (`TODO-3D-035`), `Drowned` (`TODO-3D-037`), `Shrimp` (`TODO-3D-038`), `CuttableGrass` (`TODO-3D-045`).
- **Priority:** **High**

---

#### `TODO-3D-004` — Migrate `Hitbox` Trigger Detection and Visuals from 2D to 3D
- **ID:** `TODO-3D-004`
- **Location:** `Assets/Scripts/Hitbox.cs` (`Hitbox` fields `spriteRenderer`, `hitbox`; methods `Awake`, `BeginAttack`, `EndAttack`, `GetHitboxPos`, `OnTriggerStay2D`); prefabs `Assets/Prefabs/Weapons/KnifeWeapon.prefab`, `Assets/Prefabs/Weapons/Kick.prefab`, `Assets/Prefabs/Enemies/hitbox 1.prefab`, `Assets/Prefabs/Enemies/Crab.prefab`, `Assets/Prefabs/Enemies/Bass.prefab`, `Assets/Prefabs/Enemies/Drowned.prefab`.
- **Current implementation:** Holds `[SerializeField] protected Collider2D hitbox` and optional `[SerializeField] private SpriteRenderer spriteRenderer` (toggled during active attack frames). `BeginAttack(Vector2 direction, ...)` enables the 2D collider, and `OnTriggerStay2D(Collider2D other)` checks `Layers.IgnoreHits`, finds `other.GetComponentInParent<Hitable>()`, tracks hit targets in `HashSet<Hitable> hitObjects`, computes `Vector2 damageDirection = (Vector2)(hitable.transform.position - transform.parent.position)`, and invokes `hitable.TakeDamage(...)`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `Collider2D hitbox` with 3D `Collider hitbox` (`BoxCollider`, `SphereCollider`, or `CapsuleCollider` with `isTrigger = true`).Note: in Unity 3D physics, for `OnTriggerStay(Collider)` to fire between a trigger `Hitbox` and a target `Collider`, at least one of the two colliding objects (either the target character/grass or the hitbox hierarchy) must have a 3D `Rigidbody` (kinematic `Rigidbody` on `CuttableGrass` or on the weapon/hitbox parent ensures hits against static props like grass always register!).
  - *(Strictly Necessary)* Update `BeginAttack(Vector3 direction, ...)`, `Vector3 GetHitboxPos()`, and replace `OnTriggerStay2D(Collider2D other)` with `OnTriggerStay(Collider other)` computing `Vector3 damageDirection = hitable.transform.position - (transform.parent != null ? transform.parent.position : transform.position)` with `damageDirection.y = 0f`.
  - *(Optional Debug Improvement)* Replace `SpriteRenderer spriteRenderer` with `Renderer debugRenderer` (`MeshRenderer`) or `OnDrawGizmos` wireframe rendering for editor hitbox debugging.
- **Possible approaches:**
  - **Approach A (Recommended — Trigger `Collider` + Kinematic `Rigidbody`):** Keep the trigger-based `OnTriggerStay(Collider)` architecture (preserving `PermanentHitbox` and `ShockwaveHitbox` inheritance without rewriting combat timing) and attach a kinematic 3D `Rigidbody` (`isKinematic = true, useGravity = false`) on hitbox prefabs (just as `KnifeWeapon.prefab`, `Kick.prefab`, and `hitbox 1.prefab` currently have kinematic `Rigidbody2D`s!) so trigger callbacks fire even against non-rigidbody `Hitable` props like `CuttableGrass`.
  - **Approach B (OverlapBox/OverlapSphere active polling):** Poll `Physics.OverlapBoxNonAlloc` in `FixedUpdate` while active. Avoids kinematic trigger rigidbodies on weapons, at the cost of rewriting `ShockwaveHitbox` and `PermanentHitbox` polymorphic trigger overrides.
- **Dependencies:** `Hitable` (`TODO-3D-003`), `PermanentHitbox` (`TODO-3D-005`), `ShockwaveHitbox` (`TODO-3D-006`), `PlayerCombat` (`TODO-3D-012`), weapon & enemy prefabs.
- **Priority:** **High**

---

#### `TODO-3D-005` — Migrate `PermanentHitbox` Projectile Collision & Velocity Tracking to 3D
- **ID:** `TODO-3D-005`
- **Location:** `Assets/Scripts/PermanentHitbox.cs` (`PermanentHitbox` fields `direction`, `rb`, `lastPosition`; methods `Awake`, `FixedUpdate`, `OnTriggerStay2D`); prefab `Assets/Prefabs/Bubble.prefab`.
- **Current implementation:** Subclass of `Hitbox` that stays active from `Awake()`, caches `Rigidbody2D rb = GetComponentInParent<Rigidbody2D>()`, updates `Vector2 direction` from `rb.linearVelocity` or position delta in `FixedUpdate()`, and overrides `OnTriggerStay2D(Collider2D other)` to destroy itself on `Layers.Walls` (after `wallCollisionDelay`) or on non-`CuttableGrass` `Hitable` targets (`destroyOnHit`).
- **Required changes:**
  - *(Strictly Necessary)* Change `public Vector2 direction` and `private Vector2 lastPosition` to `Vector3`, replace `Rigidbody2D rb` with 3D `Rigidbody rb = GetComponentInParent<Rigidbody>()`, and migrate `OnTriggerStay2D(Collider2D other)` to `OnTriggerStay(Collider other)`.
  - *(Strictly Necessary)* Flatten `hitDirection.y = 0f` before passing to `hitable.TakeDamage(...)` if horizontal knockback is expected, and ensure 3D walkable floors use `Layers.Ground` rather than `Layers.Walls` so low-flying projectiles do not self-destruct against the floor.
- **Possible approaches:**
  - **Approach A (Recommended):** Direct 3D `Rigidbody` + `OnTriggerStay(Collider)` migration on `PermanentHitbox`, paired with a 3D `SphereCollider` (`isTrigger = true`) and 3D `Rigidbody` (`useGravity = false`) on `Bubble.prefab`.
  - **Approach B (Fast-projectile tunneling guard):** If projectile speeds increase in 3D, set `rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative` or add a short `Physics.SphereCast` between `lastPosition` and `currentPos` in `FixedUpdate`.
- **Dependencies:** `Hitbox` (`TODO-3D-004`), `Hitable` (`TODO-3D-003`), `ProjectileMovement` (`TODO-3D-039`), `Shrimp` (`TODO-3D-038`), `Layers` (`TODO-3D-001`), `Assets/Prefabs/Bubble.prefab`.
- **Priority:** **High**

---

#### `TODO-3D-006` — Migrate `ShockwaveHitbox` Expansion Axis and Wall Occlusion Linecast to 3D XZ
- **ID:** `TODO-3D-006`
- **Location:** `Assets/Scripts/ShockwaveHitbox.cs` (`BeginAttack`, `Expand`, `OnTriggerStay2D`); prefab `Assets/Prefabs/Enemies/Crab.prefab`.
- **Current implementation:** Used by `Crab`'s armored 3-wave smash attack. Spawns clones of itself, scales `transform.localScale = new Vector3(diameter, diameter, 1f)` over `expansionDuration` up to `maxRadius * 2f`, and in `OnTriggerStay2D(Collider2D other)` casts `Physics2D.Linecast(origin, other.ClosestPoint(origin), obstacleLayer)` so arena columns block the shockwave shadow.
- **Required changes:**
  - *(Strictly Necessary)* Update `BeginAttack` signature to `Vector3 direction`.
  - *(Strictly Necessary)* Change `Expand()` scale from `new Vector3(diameter, diameter, 1f)` (an upright 2D XY disc) to `new Vector3(diameter, waveHeight, diameter)` where X and Z expand across the 3D arena floor while Y maintains a fixed vertical thickness (e.g., `waveHeight = 1.5f`, or use a 3D `CapsuleCollider`/`BoxCollider`/custom cylinder `MeshCollider` trigger—note that Unity's `SphereCollider` scales by `max(x, y, z)`, which would turn into a giant dome unless a convex cylinder `MeshCollider` or `Physics.OverlapSphere` + height band check is used!).
  - *(Strictly Necessary)* Migrate `OnTriggerStay2D(Collider2D)` to `OnTriggerStay(Collider)` and `Physics2D.Linecast` to `Physics.Linecast(origin3D, targetPoint3D, obstacleLayer, QueryTriggerInteraction.Ignore)`, lifting `origin3D.y` and `targetPoint3D.y` slightly above floor elevation (e.g., `+0.5f` from arena floor) so uneven floor geometry never blocks the linecast while 3D columns (`Column1.fbx` on `obstacleLayer` / `Layers.Walls`) cleanly block the shockwave.
- **Possible approaches:**
  - **Approach A (Recommended — Convex Cylinder Trigger MeshCollider + `OnTriggerStay`):** Assign Unity's built-in Cylinder mesh to a convex `MeshCollider` (`isTrigger = true`) on the shockwave hitbox object and scale `(diameter, waveHeight, diameter)`. Preserves existing `Hitbox` trigger architecture and prevents hitting targets jumping high above the wave (or optionally jumping over waves in the future).
  - **Approach B (Hollow Ring vs Filled Disc):** Note that in 2D `CircleCollider2D` was a filled disc (safe because once a player is hit or behind a column, `hitObjects` deduplicates). If the team ever adds a vertical player jump in 3D, checking `planarDist >= innerRadius && planarDist <= outerRadius` inside `OnTriggerStay` turns the shockwave into a true expanding ring without extra colliders.
- **Dependencies:** `Hitbox` (`TODO-3D-004`), `Crab.StartShockwave` (`TODO-3D-035`), `Assets/Prefabs/Enemies/Crab.prefab`, `Assets/3DModels/Column1.fbx`.
- **Priority:** **High**

---

### Subsystem 3: Camera & Screen Shake

---

#### `TODO-3D-007` — Migrate `CameraController` from 2D XY Tracking to 3D Rig Positioning
- **ID:** `TODO-3D-007`
- **Location:** `Assets/Scripts/CameraController.cs` (`Update`, `SetPosition`); scenes `Assets/Scenes/FinalTutorial.unity`, `Assets/Scenes/3DKiryu.unity`.
- **Current implementation:** Tracks `(target.position.x, target.position.y) + moveOffset` (where `moveOffset = MoveInput * directionOffset` in 2D XY), keeps `transform.position.z` unchanged (`new Vector3(targetPosition.x, targetPosition.y, transform.position.z)`), smoothly lerps `transform.position` in `Update()`, and exposes `SetPosition(Vector2 pos)` for instant snapping on player respawn.
- **Required changes:**
  - *(Strictly Necessary)* Define a 3D camera offset vector (`[SerializeField] private Vector3 cameraOffset = new Vector3(0f, 12f, -10f);` or derive initial offset/pitch in `Start()`) and follow `target.position` across all three axes `(X, Y, Z)`.
  - *(Strictly Necessary)* Project `MoveInput` onto the camera's horizontal `XZ` basis (`Vector3 camForward = transform.forward; camForward.y = 0f; camForward.Normalize(); Vector3 camRight = transform.right; camRight.y = 0f; camRight.Normalize(); Vector3 lookAhead = (camRight * moveInput.x + camForward * moveInput.y) * directionOffset;`) so pressing `W` shifts the camera forward in 3D depth (`+Z` relative to camera yaw) rather than straight up into the sky (`+Y`).
  - *(Strictly Necessary)* Update `SetPosition(Vector2 pos)` to `SetPosition(Vector3 worldTargetPos)` setting `transform.position = worldTargetPos + cameraOffset;` so respawning at a 3D `RestSpot` (`RestSpotManager.RespawnPlayer`) snaps X, Y, and Z cleanly.
  - *(Team Decision / Optional)* Move follow smoothing to `LateUpdate()` (or `FixedUpdate()` if `Rigidbody.interpolation` is off, `LateUpdate()` with `RigidbodyInterpolation.Interpolate` on `Player`) to eliminate 3D physics-vs-render camera jitter.
- **Possible approaches:**
  - **Approach A (Recommended — Fixed-Angle 3D Rig Preserving Current Gameplay):** Keep `CameraController` lightweight with serialized `Vector3 cameraOffset` and fixed Euler pitch/yaw (e.g., `45°–55°` pitch, `60°` or `35°–45°` telephoto FOV to preserve the claustrophobic top-down framing of the 2D game), `RigidbodyInterpolation.Interpolate` on `Player`, and `LateUpdate` exponential damping (`1f - Mathf.Exp(-followSpeed * Time.deltaTime)`).
  - **Approach B (Unity Cinemachine 3.x):** Introduce `com.unity.cinemachine` for camera damping, arena framing zones (e.g., zooming out in the Crab boss arena), and 3D camera collision/occlusion handling if tall 3D walls can come between the camera and player. *(Note: Even with Approach A, tall southern 3D walls will either need low cutaways or a dither/fade-out shader when occluding the player.)*
- **Dependencies:** `CameraShake` (`TODO-3D-008`), `PlayerController` (`TODO-3D-010`), `PlayerInputHandler` (`TODO-3D-009`), `RestSpotManager.RespawnPlayer` (`TODO-3D-047`), `FishingRodAimEffect` (`TODO-3D-025`).
- **Priority:** **High**

---

#### `TODO-3D-008` — Adapt `CameraShake` to 3D Camera-Local Space Without Rig Drift
- **ID:** `TODO-3D-008`
- **Location:** `Assets/Scripts/CameraShake.cs` (`LateUpdate`, `ShakeRoutine`); `Main Camera` GameObject in gameplay scenes.
- **Current implementation:** Generates `shakeOffset = new Vector3(x, y, 0f)` in world XY space and adds `transform.position += shakeOffset;` every `LateUpdate()` without subtracting the previous frame's offset (relying on `CameraController.Update()`'s `Vector3.Lerp` to pull the camera back toward the target).
- **Required changes:**
  - *(Strictly Necessary)* Compute the shake perturbation along the 3D camera's local screen plane (`transform.right * x + transform.up * y`) rather than world `(x, y, 0f)`, so screen shake stays perpendicular to the view ray regardless of 3D camera pitch and yaw.
  - *(Recommended Stability Fix)* Separate the rig follow position from the transient shake offset (either by shaking `localPosition` on a child `Camera` under a parent `CameraRig` driven by `CameraController`, or by subtracting the previous frame's `appliedShakeOffset` before `CameraController` updates and re-applying in `LateUpdate`). This prevents shake impulses from fighting 3D `CameraController` damping or drifting when `Time.timeScale == 0` (e.g., during `HitStopManager.Stop`!).
- **Possible approaches:**
  - **Approach A (Recommended — Parent Rig / Child Camera Hierarchy):** Place `CameraController` on `CameraRig` root and `Camera` + `CameraShake` on a child `Main Camera`, setting `transform.localPosition = new Vector3(x, y, 0f)` directly inside `CameraShake.LateUpdate()`. Zero drift, works identically during `HitStopManager` (`Time.timeScale = 0`), and automatically shakes along the camera's local X/Y axes!
  - **Approach B (Single GameObject Delta Tracking):** Store `lastAppliedOffset`, subtract it at the start of `CameraController`, and add `transform.right * x + transform.up * y` at the end of `LateUpdate`.
- **Dependencies:** `CameraController` (`TODO-3D-007`), `HitStopManager`, `Main Camera` scene setup.
- **Priority:** **Medium**

---

### Subsystem 4: Player Input, Movement, Combat, Inventory, Pickups & Visuals

---

#### `TODO-3D-009` — Convert `PlayerInputHandler` `LookDirection` & `AimDirection` to 3D World-XZ Vectors
- **ID:** `TODO-3D-009`
- **Location:** `Assets/Scripts/Player/PlayerInputHandler.cs` (`AimDirection` and `LookDirection` properties, `lastLookDirection`).
- **Current implementation:**
  - On `KeyboardMouse`, `LookDirection` projects `transform.position` via `Camera.main.WorldToScreenPoint(transform.position)` and returns `(MousePosition - playerScreenPosition).normalized` as a `Vector2`.
  - On `Controller` / `XboxController`, `LookDirection` returns `MoveInput.normalized` and `AimDirection` returns `RightStickInput.normalized` as raw 2D stick vectors.
- **Required changes:**
  - *(Strictly Necessary)* Change `LookDirection`, `AimDirection`, and `lastLookDirection` from 2D screen-space `Vector2` to 3D world-space horizontal `Vector3` (`y = 0`, normalized on `XZ`).
  - **Why this is critical:** Under an angled 3D perspective camera (e.g., pitched `45°` down), a circle on the 3D `XZ` ground plane projects to a compressed ellipse on screen (`100 px` vertically on screen covers much more world Z distance than `100 px` horizontally covers world X distance!), and if the camera has any horizontal yaw angle, screen X/Y axes are rotated relative to world X/Z. Using `(MousePosition - playerScreenPosition).normalized` directly as `(worldX, 0, worldZ)` causes melee slashes and the fishing-rod aim cone to miss the mouse cursor by up to `15°–30°` at diagonal angles!
  - *(Strictly Necessary)* On Gamepad (`Controller` / `XboxController`), rotate both `MoveInput` (in `LookDirection`) and `RightStickInput` (in `AimDirection`) by the active camera's horizontal `XZ` basis (`camRightXZ * stick.x + camForwardXZ * stick.y`) so pushing the right stick "up-right" aims toward the top-right of the 3D screen, matching `PlayerController` movement.
- **Possible approaches:**
  - **Approach A (Recommended — Mathematical Horizontal Plane Intersection at Player Pivot Height):**
    ```csharp
    Ray mouseRay = Camera.main.ScreenPointToRay(MousePosition);
    Plane aimPlane = new Plane(Vector3.up, playerPivotPosition);
    if (aimPlane.Raycast(mouseRay, out float enter))
    {
        Vector3 hitPoint = mouseRay.GetPoint(enter);
        Vector3 dir = hitPoint - playerPivotPosition;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.0001f) lookDirection = dir.normalized;
    }
    ```
    Fast (`O(1)` math, zero physics overhead), never snags on tall foreground walls or pits, and guarantees the aim ray passes directly through the cursor at the player's combat height even when standing on elevated 3D stairs or cliffs!
  - **Approach B (Physics Ground Raycast with Plane Fallback):** `Physics.Raycast(mouseRay, out RaycastHit hit, 200f, Layers.Ground)` with fallback to `Plane(Vector3.up, transform.position)`. Useful only if aiming up/down steep hills requires terrain-elevation cursor snapping, but slightly erratic when the cursor hovers over tall walls, pits, or off-map void.
- **Dependencies:** `PlayerCombat` (`TODO-3D-012`), `PlayerController` (`TODO-3D-010`), `UtilityItem` (`TODO-3D-022`), `FishingRodAimEffect` (`TODO-3D-025`), `CameraController` (`TODO-3D-007`).
- **Priority:** **High**

---

#### `TODO-3D-010` — Migrate `PlayerController` Physics, Camera-Relative Movement & Facing Rotation to 3D
- **ID:** `TODO-3D-010`
- **Location:** `Assets/Scripts/Player/PlayerController.cs` (`[RequireComponent]`, `rb`, `solidCollider`, `FacingDirection`, `Awake`, `RefreshAimDirection`, `FixedUpdate`, `OnTriggerEnter2D`, `OnTriggerExit2D`); prefab `Assets/Prefabs/Player.prefab`; animator `Assets/Sprites/Character/Fisherman - walk/Walk left down/Visuals.controller`.
- **Current implementation:**
  - Requires `Rigidbody2D`, caches `Collider2D solidCollider`, and executes `solidCollider.forceSendLayers -= Layers.Enemy` (a `Collider2D`-only Unity API).
  - Contains a partially started WIP edit in `FixedUpdate` (lines 90–108):
    ```csharp
    Vector2 movement = playerComponents.inputHandler.MoveInput.normalized;
    Vector2 cameraForward = mainCamera.transform.forward;
    Vector2 cameraRight = mainCamera.transform.right;
    cameraForward.y = 0; cameraForward.Normalize();
    cameraRight.y = 0; cameraRight.Normalize();
    movement = cameraForward * movement.x + cameraRight * movement.y;
    rb.linearVelocity = movement * moveSpeed * (isOnStairs ? 0.7f : 1f);
    ```
    This WIP code has three bugs: (1) assigning `Vector3` `mainCamera.transform.forward` to a `Vector2` variable immediately discards `.z`, and setting `.y = 0` leaves only `.x`; (2) `cameraForward * movement.x + cameraRight * movement.y` swaps W/S (`movement.y`) with A/D (`movement.x`); and (3) it still drives a 2D `Rigidbody2D` in XY and feeds `DirX`/`DirY` into 4-quadrant 2D sprite blend trees.
  - Uses `OnTriggerEnter2D` / `OnTriggerExit2D` checking `CompareTag("Stairs")` to toggle `isOnStairs`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `[RequireComponent(typeof(Rigidbody2D))]`, `Rigidbody2D rb`, and `Collider2D solidCollider` with 3D `Rigidbody` + `CapsuleCollider` on `Player.prefab` (remove the 2D `feet` child collider), freeze `RigidbodyConstraints.FreezeRotationX | FreezeRotationZ | FreezeRotationY` (controlling Y rotation in code), enable `RigidbodyInterpolation.Interpolate`, and replace `solidCollider.forceSendLayers` with 3D `solidCollider.excludeLayers` or `DynamicsManager` layer matrix configuration.
  - *(Strictly Necessary)* Fix camera-relative movement in `FixedUpdate` using `Vector3`:
    ```csharp
    Vector2 moveInput = Vector2.ClampMagnitude(playerComponents.inputHandler.MoveInput, 1f);
    Vector3 camForward = mainCamera.transform.forward;
    Vector3 camRight = mainCamera.transform.right;
    camForward.y = 0f; camForward.Normalize();
    camRight.y = 0f; camRight.Normalize();
    Vector3 moveDir = (camForward * moveInput.y + camRight * moveInput.x);
    float speed = moveSpeed * (isOnStairs ? 0.7f : 1f);
    rb.linearVelocity = new Vector3(moveDir.x * speed, rb.linearVelocity.y, moveDir.z * speed);
    ```
    Note how preserving `rb.linearVelocity.y` allows 3D gravity and stair/ramp traversal to work without stalling!
  - *(Strictly Necessary)* Change `FacingDirection` to `Vector3` and rotate the 3D character mesh (`visualRoot`, or root `transform`—see FMOD `StudioListener` note in Migration Plan!) smoothly around the Y axis (`Quaternion.Slerp` / `Quaternion.RotateTowards` toward `Quaternion.LookRotation(FacingDirection, Vector3.up)`) instead of setting 2D sprite blend parameters `DirX`/`DirY`.
  - *(Strictly Necessary)* Migrate `OnTriggerEnter2D` / `OnTriggerExit2D` (`"Stairs"`) to 3D `OnTriggerEnter(Collider)` / `OnTriggerExit(Collider)` (or handle slopes/stairs via 3D ground raycast normal check).
- **Possible approaches:**
  - **Approach A (Recommended — 3D `Rigidbody` + `CapsuleCollider`):** Preserves physics compatibility with all existing impulse-based mechanics (`PlayerCombat` attack lunge `rb.AddForce`, dash `rb.AddForce`, damage knockback `rb.AddForce`, and `OnTriggerEnter` callbacks) with minimal refactoring. Add a zero-friction `PhysicsMaterial` to the capsule sides and ground/slope check so the player doesn't stick to 3D walls or slide uncontrollably down stairs.
  - **Approach B (Unity `CharacterController`):** Built-in `stepOffset` and `slopeLimit` make 3D stairs effortless, **however** `CharacterController` has no physics `AddForce` velocity, requiring manual velocity decay simulation for attack lunges, dashes, and damage knockback in `PlayerCombat` and `PlayerController`. Approach A is much closer to the current codebase architecture.
- **Dependencies:** `Player.prefab`, `PlayerCombat` (`TODO-3D-012`), `PlayerInputHandler` (`TODO-3D-009`), `CharacterSorting` (`TODO-3D-041`), `StairZone` (`TODO-3D-042`), `Layers` (`TODO-3D-001`), FMOD `StudioListener` on `Player.prefab`.
- **Priority:** **High**

---

#### `TODO-3D-011` — Migrate `PlayerController` Cliff Jump Trajectory & Damage Knockback to 3D
- **ID:** `TODO-3D-011`
- **Location:** `Assets/Scripts/Player/PlayerController.cs` (`jumpStart`, `jumpDestination`, `TryStartCliffJump`, `UpdateCliffJump`, `OnTakeDamage`).
- **Current implementation:** `TryStartCliffJump(Vector2 destination, ...)` switches `gameObject.layer` to `"PlayerAirborne"`, interpolates `rb.MovePosition(Vector2.Lerp(jumpStart, jumpDestination, movementT))` in 2D XY, and fakes a jump arc by lifting `visualRoot.localPosition = visualStartPosition + Vector3.up * height`. `OnTakeDamage(Vector2 damageDirection, ...)` applies `rb.AddForce(knockbackDirection * knockback, ForceMode2D.Impulse)`.
- **Required changes:**
  - *(Strictly Necessary)* Change `jumpStart`, `jumpDestination`, and `TryStartCliffJump(Vector3 destination, ...)` to `Vector3`. Note that `JumpOffObject.Interact` already passes `destinationPoint.transform.position` (`Vector3`), which was previously truncated to `Vector2`!
  - *(Strictly Necessary)* In `TryStartCliffJump` / `UpdateCliffJump`, temporarily disable gravity (`rb.useGravity = false` or `rb.isKinematic = true`), interpolate the true 3D position including elevation drop (`Vector3 basePos = Vector3.Lerp(jumpStart, jumpDestination, movementT); rb.MovePosition(basePos + Vector3.up * (heightCurve.Evaluate(t) * jumpVisualHeight));`), rotate the character toward `(jumpDestination - jumpStart)` on XZ, and restore `rb.useGravity = true` and `originalLayer` upon landing (`t >= 1f`). Ensure `ProjectSettings/DynamicsManager.asset` disables collisions between `"PlayerAirborne"` and `"Walls"`/`"Enemy"`/`"Hitboxes"` so the player clears the cliff edge collider smoothly.
  - *(Strictly Necessary)* Update `OnTakeDamage` signature to `Vector3 damageDirection` (matching `Hitable` `TODO-3D-003`), flatten `knockbackDirection.y = 0f`, and use `rb.AddForce(knockbackDirection * knockback, ForceMode.Impulse)`.
- **Possible approaches:**
  - **Approach A (Recommended — True 3D `rb.MovePosition` Parabolic Arc):** Move the entire 3D `Rigidbody` along the 3D curve (keeping `visualRoot.localPosition` untouched at `Vector3.zero`), so 3D camera tracking, shadows, and lantern point lights naturally follow the player's real 3D arc over the cliff edge.
- **Dependencies:** `JumpOffObject` (`Assets/Scripts/Scene/Interactive/JumpOffObject.cs`), `Assets/Prefabs/Scene/Interactive/JumpOffCliff.prefab`, `Hitable` (`TODO-3D-003`), `ProjectSettings/DynamicsManager.asset` (`TODO-3D-001`).
- **Priority:** **Medium**

---

#### `TODO-3D-012` — Migrate `PlayerCombat` Attacks, Autolock, Dash, Kick Detection & Hitbox Rotation to 3D XZ
- **ID:** `TODO-3D-012`
- **Location:** `Assets/Scripts/Player/PlayerCombat.cs` (`currentDirection`, `rb`, `Awake`, `UpdateNearestEnemy`, `PerformAttack`, `PerformDash`, `UpdateUtility`); prefabs `Assets/Prefabs/Player.prefab`, `Assets/Prefabs/Weapons/KnifeWeapon.prefab`, `Assets/Prefabs/Weapons/Kick.prefab`.
- **Current implementation:**
  - Caches `Rigidbody2D rb` and tracks `Vector2 currentDirection = Vector2.right`.
  - `UpdateNearestEnemy()` queries `Physics2D.OverlapCircleAll(playerPivot.position, nearestEnemyDetectionRadius, enemyLayer)` (`Collider2D[]`) and calls `currentNearestEnemy?.TryDrawKickTrajectory(playerPivot.position)`.
  - `PerformAttack()` reads `playerComponents.inputHandler.LookDirection` (`Vector2`), queries `TargetFinder.GetDirectionToClosestByAngle(...)`, sets 2D sprite blend parameters `DirX`/`DirY`, lunges with `rb.AddForce(currentDirection * attack.launchForce, ForceMode2D.Impulse)`, and rotates the hitbox around the Z axis (`attack.hitbox.transform.rotation = Quaternion.Euler(0f, 0f, angle)`).
  - `PerformDash()` reads `LastNotNullMoveInput` (which is raw 2D WASD/stick input, NOT camera-relative!) and applies `rb.AddForce(currentDirection * dashForce, ForceMode2D.Impulse)`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `Rigidbody2D rb` with 3D `Rigidbody rb`, and change `currentDirection` from `Vector2` to `Vector3` (`Vector3.forward`).
  - *(Strictly Necessary)* In `UpdateNearestEnemy()`, replace `Physics2D.OverlapCircleAll` (`Collider2D[]`) with `Physics.OverlapSphereNonAlloc` (`Collider[]`) and `Vector3` XZ planar squared distance (`(enemyPosXZ - pivotPosXZ).sqrMagnitude`).
  - *(Strictly Necessary)* In `PerformAttack()`, pass `enemyLayer` (not `~0`, which in 3D could match non-enemy objects if `BaseEnemy` checks vary) to 3D `TargetFinder.GetDirectionToClosestByAngle`, zero out horizontal velocity before applying `rb.AddForce(currentDirection * attack.launchForce, ForceMode.Impulse)` so lunges feel crisp in 3D, orient the hitbox around the **Y axis** via `attack.hitbox.transform.rotation = Quaternion.LookRotation(currentDirection, Vector3.up)`, and rotate the 3D player visual/root to face `currentDirection` instead of setting `DirX`/`DirY`.
  - *(Strictly Necessary)* In `PerformDash()`, convert `LastNotNullMoveInput` into camera-relative world `XZ` direction (via `PlayerController.FacingDirection` or camera horizontal basis, NOT raw `(input.x, 0, input.y)`!) and apply `rb.AddForce(dashDirXZ * dashForce, ForceMode.Impulse)`.
  - *(Strictly Necessary)* In `UpdateUtility()`, rotate the 3D player visual/root toward `playerComponents.inputHandler.AimDirection` on XZ while aiming the fishing rod instead of setting `DirX`/`DirY`.
- **Possible approaches:**
  - **Approach A (Recommended — Physics Impulse on 3D `Rigidbody`):** Keep `ForceMode.Impulse` on the 3D `Rigidbody` (tuning `linearDamping` / drag on `Player.prefab`'s 3D `Rigidbody` to match the 2D `Rigidbody2D.linearDamping` deceleration curve during the `0.3s` dash and attack lunge).
  - **Approach B (Curve-driven Kinematic/Velocity Dash):** Drive `rb.linearVelocity = dashDir * dashSpeedCurve.Evaluate(t)` over `0.3s` for deterministic dash distance unaffected by slope friction.
- **Dependencies:** `PlayerController` (`TODO-3D-010`), `PlayerInputHandler` (`TODO-3D-009`), `TargetFinder` (`TODO-3D-002`), `Hitbox` (`TODO-3D-004`), `AttackData` (`TODO-3D-013`), `BaseEnemy` (`TODO-3D-033`), `UtilityItem` (`TODO-3D-022`).
- **Priority:** **High**

---

#### `TODO-3D-013` — Update `AttackData.slash` Event Payload from `Vector2` to `Vector3`
- **ID:** `TODO-3D-013`
- **Location:** `Assets/Scripts/Player/AttackData.cs` (`public UnityEvent<Vector2> slash;`); prefabs `Assets/Prefabs/Weapons/KnifeWeapon.prefab`, `Assets/Prefabs/Weapons/Kick.prefab`.
- **Current implementation:** Serializable `AttackData` invokes `UnityEvent<Vector2> slash` in `PlayerCombat.PerformAttack` (`attack.slash.Invoke(currentDirection)`), which is wired in the Inspector on `KnifeWeapon.prefab` to `Slash.DoSlash(Vector2)` and `VerticalSlash.DoSlash(Vector2)`.
- **Required changes:**
  - *(Strictly Necessary)* Change `public UnityEvent<Vector2> slash;` to `public UnityEvent<Vector3> slash;`, and after updating `Slash.DoSlash(Vector3)` / `VerticalSlash.DoSlash(Vector3)`, verify and re-bind the serialized `UnityEvent` callbacks in `KnifeWeapon.prefab` (Unity invalidates persistent dynamic-argument `UnityEvent` bindings when the generic parameter type changes from `Vector2` to `Vector3`).
- **Possible approaches:**
  - **Approach A (Recommended):** Direct update to `UnityEvent<Vector3>` + prefab Inspector re-bind on `KnifeWeapon.prefab`'s 3 combo `AttackData` entries.
- **Dependencies:** `PlayerCombat` (`TODO-3D-012`), `Slash` (`TODO-3D-014`), `VerticalSlash` (`TODO-3D-015`), `Assets/Prefabs/Weapons/KnifeWeapon.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-014` — Migrate `Slash` from 2D `SpriteRenderer` & `sortingOrder` to 3D Slash VFX
- **ID:** `TODO-3D-014`
- **Location:** `Assets/Scripts/Player/Slash.cs` (`spriteRenderer`, `frontOrder`, `backOrder`, `DoSlash`, `ShowSlash`); prefab `Assets/Prefabs/Weapons/KnifeWeapon.prefab`.
- **Current implementation:** Toggles a 2D `SpriteRenderer`, triggers an `Animator` (`"Slash"`), and sets `spriteRenderer.sortingOrder = direction.y > 0 ? backOrder : frontOrder` so upward 2D slashes draw behind the player sprite while downward slashes draw in front.
- **Required changes:**
  - *(Strictly Necessary)* Update `DoSlash(Vector2 direction)` to `DoSlash(Vector3 direction)` and remove `sortingOrder` (`frontOrder`/`backOrder`), which has no effect relative to opaque 3D character `SkinnedMeshRenderer`s that write to the hardware Z-buffer.
  - *(Strictly Necessary)* Replace the 2D `SpriteRenderer` slash card with a 3D slash representation (an angled 3D crescent `MeshRenderer` quad/mesh with an unlit/additive URP slash shader, a 3D `ParticleSystem` arc, or a weapon-bone `TrailRenderer`) oriented on the horizontal/diagonal 3D swing plane via `transform.rotation = Quaternion.LookRotation(direction, Vector3.up) * slashPlaneTilt`.
- **Possible approaches:**
  - **Approach A (Recommended — Oriented 3D Mesh Arc / Particle System):** Keep the `Slash` component API (`DoSlash(Vector3)`), rotate the slash pivot via `Quaternion.LookRotation(directionXZ, Vector3.up)` (with an optional bank angle per combo index, e.g., `+15°`, `-15°`, `90°` vertical cleave for combo hit 3), and play a 3D curved-mesh `ParticleSystem` or animated UV-scroll `MeshRenderer`.
  - **Approach B (Weapon Socket `TrailRenderer`):** Attach `Assets/Prefabs/Trail.prefab` (or a custom `TrailRenderer`) to the 3D knife bone in the player's skeletal rig and emit during active attack frames.
- **Dependencies:** `AttackData` (`TODO-3D-013`), `VerticalSlash` (`TODO-3D-015`), `PlayerCombat` (`TODO-3D-012`), `Assets/Prefabs/Weapons/KnifeWeapon.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-015` — Migrate `VerticalSlash` to 3D `Vector3` XZ Offset and Orientation
- **ID:** `TODO-3D-015`
- **Location:** `Assets/Scripts/VerticalSlash.cs` (`DoSlash`); prefab `Assets/Prefabs/Weapons/KnifeWeapon.prefab` (combo finisher `VerticalSlash` child).
- **Current implementation:** Subclass of `Slash` used for the heavy vertical cleave attack. Flips `spriteRenderer.flipX = direction.x > 0`, sets `transform.localPosition = (Vector3)(direction.normalized * directionOffset)` (offsetting in local X and Y!), and calls `base.DoSlash(direction)`.
- **Required changes:**
  - *(Strictly Necessary)* Update override signature to `public override void DoSlash(Vector3 direction)`. Position the effect forward on the horizontal 3D `XZ` plane (`Vector3 dirXZ = new Vector3(direction.x, 0f, direction.z).normalized; transform.position = transform.parent.position + dirXZ * directionOffset + Vector3.up * verticalHeightOffset;`) and orient the 3D vertical cleave mesh/particle plane perpendicular to the ground along `dirXZ` (`Quaternion.LookRotation(dirXZ, Vector3.up)`), removing `spriteRenderer.flipX`.
- **Possible approaches:**
  - **Approach A (Recommended):** Orient a vertical 3D crescent slash mesh or 3D particle burst along `Quaternion.LookRotation(dirXZ, Vector3.up)` so the heavy cleave visually slices downward into the 3D floor along the exact attack vector.
- **Dependencies:** `Slash` (`TODO-3D-014`), `AttackData` (`TODO-3D-013`), `Assets/Prefabs/Weapons/KnifeWeapon.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-016` — Migrate `PlayerInteractor` Proximity Detection from 2D Circles to 3D Spheres
- **ID:** `TODO-3D-016`
- **Location:** `Assets/Scripts/Player/PlayerInteractor.cs` (`DetectInteractable`, `Interact`).
- **Current implementation:** Calls `Physics2D.OverlapCircle(transform.position, detectionRadius, Layers.Interactables | Layers.RestSpots)` returning a single `Collider2D`, checks `hit.GetComponent<InteractiveBase>()`, fades prompt alpha based on `Vector2.Distance(transform.position, hit.transform.position)`, and triggers `detectedInteractable.Interact(this.gameObject)` when `Vector2.Distance < interactionRadius`. Also note a subtle cleanup bug in current code: when `hit == null` (the player walks completely outside `detectionRadius`!), `DetectInteractable()` currently does **not** hide or clear `detectedInteractable`!
- **Required changes:**
  - *(Strictly Necessary)* Replace `Physics2D.OverlapCircle` with 3D `Physics.OverlapSphereNonAlloc(transform.position, detectionRadius, hitBuffer, Layers.Interactables | Layers.RestSpots, QueryTriggerInteraction.Collide)`, iterate through all hits to find the **closest** `InteractiveBase` (using `GetComponentInParent<InteractiveBase>()`), and replace `Vector2.Distance` with `Vector3.Distance`.
  - *(Recommended Bug Fix During Migration)* When zero `InteractiveBase` colliders are within `detectionRadius`, call `detectedInteractable.HidePrompt(); detectedInteractable = null;` so world-space prompts never get stuck visible after walking away.
- **Possible approaches:**
  - **Approach A (Recommended — NonAlloc 3D Sphere + Closest Selection):** Preallocate `private readonly Collider[] hitBuffer = new Collider[16];`, pick the nearest valid `InteractiveBase` by 3D distance, and update prompt alpha smoothly.
- **Dependencies:** `InteractiveBase`, `InputPromptVisual` (`TODO-3D-063`), `RestSpot`, `JumpOffObject`, `PickUpFishingRod`, `PickUpLantern`, `RestSpot.prefab`, `JumpOffCliff.prefab`, `PickUpFishingRod.prefab`, `PickUpLantern.prefab`.
- **Priority:** **High**

---

#### `TODO-3D-017` — Migrate `PlayerInventory` Pearl Magnet Scan to 3D `Physics.OverlapSphereNonAlloc`
- **ID:** `TODO-3D-017`
- **Location:** `Assets/Scripts/Player/PlayerInventory.cs` (`nearbyColliders`, `pearlFilter`, `Awake`, `DetectPearls`).
- **Current implementation:** Uses `List<Collider2D> nearbyColliders`, `ContactFilter2D pearlFilter` (`Layers.Pickup`, `useTriggers = true`), and calls `Physics2D.OverlapCircle(transform.position, attractionRadius, pearlFilter, nearbyColliders)` every `scanInterval` (`0.1s`) to trigger `pearl.Attract(transform, this)`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `List<Collider2D>` and `ContactFilter2D` with `private readonly Collider[] nearbyColliders = new Collider[32];` and call `int count = Physics.OverlapSphereNonAlloc(transform.position, attractionRadius, nearbyColliders, Layers.Pickup, QueryTriggerInteraction.Collide);`, iterating `0 .. count - 1`.
- **Possible approaches:**
  - **Approach A (Recommended):** Direct `Physics.OverlapSphereNonAlloc` replacement (preserving the `0.1s` throttled scan timer and zero-allocation design). Pass `playerPivot` (chest height) or `transform` to `pearl.Attract(...)`.
- **Dependencies:** `BasePearl` (`TODO-3D-018`), `Assets/Prefabs/Pearl.prefab`, `Layers.Pickup`.
- **Priority:** **Medium**

---

#### `TODO-3D-018` — Fix `BasePearl` Z-Zeroing `Vector2.MoveTowards` Bug & Migrate Collider to 3D
- **ID:** `TODO-3D-018`
- **Location:** `Assets/Scripts/Player/BasePearl.cs` (`Attract`, `AttractionRoutine`); prefab `Assets/Prefabs/Pearl.prefab`.
- **Current implementation:** On `Attract`, disables `Collider2D` (`TryGetComponent(out Collider2D pearlCollider)`), then in `AttractionRoutine()` computes `Vector2.Distance` and moves via `transform.position = Vector2.MoveTowards(transform.position, target.position, currentSpeed * Time.deltaTime);`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `Collider2D` with 3D `Collider` (`SphereCollider` on `Pearl.prefab`, removing `SortingGroup` and `SpriteRenderer` in favor of a 3D pearl mesh + URP Lit/Fresnel material). If 3D pearls have a `Rigidbody` for physical bounce when dropped from chests/enemies, set `rb.isKinematic = true` when `Attract()` begins so gravity doesn't fight attraction.
  - *(Strictly Necessary)* Replace `Vector2.Distance` with `Vector3.Distance` and `Vector2.MoveTowards` with `Vector3.MoveTowards(transform.position, target.position + Vector3.up * collectHeightOffset, currentSpeed * Time.deltaTime)`. In C#, assigning the `Vector2` result of `Vector2.MoveTowards` to `transform.position` (`Vector3`) implicitly sets `z = 0f`, which would teleport attracted pearls across the map to `Z = 0` on frame 1 in 3D!
- **Possible approaches:**
  - **Approach A (Recommended — Kinematic Trigger `SphereCollider`):** Keep pearls lightweight as trigger `SphereCollider`s spawned on the ground plane (or with a brief scripted hop curve) and pulled smoothly in 3D with `Vector3.MoveTowards`.
  - **Approach B (3D `Rigidbody` Loot Pop & Bounce):** Add a small 3D `Rigidbody` + physical `SphereCollider` (colliding only with `Layers.Ground | Layers.Walls`) so pearls pop out of chests and bounce on the 3D floor before `Attract` switches `rb.isKinematic = true`.
- **Dependencies:** `PlayerInventory` (`TODO-3D-017`), `baseChest.SpawnLoot` (`TODO-3D-028`), `DropLootOnEvent.SpawnLoot` (`TODO-3D-029`), `Assets/Prefabs/Pearl.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-019` — Migrate `Lantern` Lighting from URP 2D `Light2D` to 3D `Light` & Ambient Control
- **ID:** `TODO-3D-019`
- **Location:** `Assets/Scripts/Player/Lanthern.cs` (`Lantern` — `lanternLight`, `globalLight`, `Awake`, `UpdateLightLevels`, `BlinkRoutine`, `FadeLight`, `PickUp`, `FlashRoutine`); prefabs `Assets/Prefabs/Player.prefab`, `Assets/Prefabs/Scene/Interactive/PickUpLantern.prefab`; controller `Assets/Sprites/Sprite Light 2D.controller`.
- **Current implementation:** Controls two `UnityEngine.Rendering.Universal.Light2D` references on `Player.prefab`:
  1. `lanternLight` (a 2D point/sprite light on child `lanthern/Sprite Light 2D`, whose intensity scales with remaining heal charges and blinks/flashes on damage or heal).
  2. `globalLight` (a `Global Light 2D` child directly inside `Player.prefab`!, whose intensity scales with player HP percentage and fades to `0` upon player death).
- **Required changes:**
  - *(Strictly Necessary)* Replace `Light2D lanternLight` with a 3D `UnityEngine.Light` (`LightType.Point`, warm underwater lantern color, soft shadows optional, calibrated `range` and linear `intensity`) attached to the 3D lantern mesh socket on `Player.prefab` (and similarly replace `Light2D` on `PickUpLantern.prefab`). Remove `using UnityEngine.Rendering.Universal;` if no longer needed.
  - *(Strictly Necessary)* Replace `Light2D globalLight` with 3D world-illumination control. Under URP's 3D `UniversalRendererData` (`Assets/Settings/3D_Renderer.asset`), `Light2D` has zero effect on 3D meshes. Driving a 3D `Directional Light` (`Light`) + `RenderSettings.ambientIntensity` (or a URP `Volume` `ColorAdjustments.postExposure` / `Vignette` parameter) preserves the core atmospheric mechanic where low player health dims the underwater world and death plunges the scene into darkness.
  - *(Strictly Necessary)* Check `Sprite Light 2D.controller` (`Assets/Sprites/Player/lantern/lantern.clip`), which currently animates 2D sprite/Light2D properties, and adapt any subtle lantern flicker to either animate the 3D `Light` or layer multiplicatively without fighting `Lantern.cs` intensity assignments.
- **Possible approaches:**
  - **Approach A (Recommended — 3D Point Light + Scene Directional Light / Ambient Multiplier):** Change `lanternLight` to `Light` (Point) and `globalLight` to `Light` (referencing the scene's main `Directional Light` or a dedicated fill `Light` rig) while also scaling `RenderSettings.ambientIntensity = originalAmbientIntensity * healthRatio` inside `UpdateLightLevels()`, `BlinkRoutine()`, and `FadeLight()` so unlit/shadowed sides of 3D meshes also dim to black on death.
  - **Approach B (3D Point Light + URP Volume Post-Exposure/Fog):** Pair the 3D Point `Light` on the lantern with a URP `Volume` profile adjustment (closing in 3D exponential underwater `RenderSettings.fogDensity` or darkening `postExposure` as health drops) for strong 3D depth atmosphere.
- **Dependencies:** `Assets/Prefabs/Player.prefab`, `Assets/Prefabs/Scene/Interactive/PickUpLantern.prefab`, `Assets/Settings/3D.asset`, `Assets/Settings/3D_Renderer.asset`, `QualitySettings.asset` (must point to `3D.asset`!).
- **Priority:** **High**

---

#### `TODO-3D-020` — Generalize `LanternPendulum` from 1D Z-Axis Swing to 2-Axis 3D Spherical Swing
- **ID:** `TODO-3D-020`
- **Location:** `Assets/Scripts/LanternPendulum.cs` (`previousPosition`, `previousVelocity`, `smoothedAcceleration`, `angle`, `angularVelocity`, `Start`, `LateUpdate`); prefab `Assets/Prefabs/Player.prefab`.
- **Current implementation:** Tracks `pivot.position` as a `Vector2` (XY only), differentiates twice to get 2D `smoothedAcceleration`, computes a single angle from `-smoothedAcceleration.x` (`Mathf.Atan2(-smoothedAcceleration.x * accelerationInfluence, gravity)`), integrates a 1D spring-damper, and rotates `pivot.localRotation = initialRotation * Quaternion.Euler(0f, 0f, angle)`.
- **Required changes:**
  - *(Strictly Necessary for 3D Lantern Visuals)* Track `Vector3` world position, velocity, and acceleration of `pivot.position` (capturing both `X` and `Z` horizontal accelerations as well as `Y` cliff-jump acceleration).
  - *(Strictly Necessary)* Transform `smoothedAcceleration` into the lantern parent's local coordinate frame (`Vector3 localAccel = pivot.parent != null ? pivot.parent.InverseTransformDirection(smoothedAcceleration) : smoothedAcceleration;`) because in 3D the player character rotates `360°` around Y! Then simulate two orthogonal spring-damper angles (`Vector2 angles` / `Vector2 angularVelocities` for local pitch around X driven by `localAccel.z` and local roll around Z driven by `-localAccel.x`), clamping vector magnitude `Vector2.ClampMagnitude(angles, maxAngle)` and applying `initialRotation * Quaternion.Euler(angles.x, 0f, angles.y)`.
- **Possible approaches:**
  - **Approach A (Recommended — Analytic 2-Axis Local-Space Spring-Damper):** Direct `Vector3` extension of the existing analytic spring-damper in `LateUpdate`. Zero physics instability, deterministic `maxAngle` clamping, unaffected by character collider overlaps, and ~20 lines of math.
  - **Approach B (3D `Rigidbody` + `ConfigurableJoint`):** Use Unity 3D physics joints on the lantern mesh. Generally overkill and prone to jitter during teleport respawns (`RestSpotManager.RespawnPlayer`) or high-impulse dashes unless reset carefully.
- **Dependencies:** `PlayerController` (`TODO-3D-010`), `Lantern` (`TODO-3D-019`), `Assets/Prefabs/Player.prefab` (3D fisherman hand/lantern socket hierarchy).
- **Priority:** **Low**

---

### Subsystem 5: Fishing Rod / Hook Utility & Aim Cone

---

#### `TODO-3D-021` — Migrate `IHookable` Interface Signatures from `Vector2` to `Vector3`
- **ID:** `TODO-3D-021`
- **Location:** `Assets/Scripts/Player/IHookable.cs` (`Hook`, `GetPosition`).
- **Current implementation:** Defines `void Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed);`, `Vector2 GetPosition();`, and `bool AllowedToHook();`. Implemented by `BaseEnemy` (and overridden by `ChargingEnemy`, `Drowned`) and `HookableObjectBase` (and overridden by `baseChest`, `Planks`, `TutorialFinalDoor`, `TutorialFinishDoor`, `CrabHookPoint`).
- **Required changes:**
  - *(Strictly Necessary)* Update interface methods to `void Hook(Vector3 origin, Vector3 direction, float offset, float pullSpeed);` and `Vector3 GetPosition();` across `IHookable` and every implementer/caller.
- **Possible approaches:**
  - **Approach A (Recommended):** Atomic signature refactor across `IHookable`, `HookableObjectBase`, `BaseEnemy`, `UtilityItem`, and `TargetChooseUtility` in a single compile unit (Rider's Change Signature refactoring handles all overrides cleanly).
- **Dependencies:** `UtilityItem` (`TODO-3D-022`), `TargetChooseUtility` (`TODO-3D-024`), `HookableObjectBase` (`TODO-3D-027`), `baseChest` (`TODO-3D-028`), `Planks` (`TODO-3D-030`), `TutorialFinalDoor` (`TODO-3D-031`), `TutorialFinishDoor` (`TODO-3D-032`), `BaseEnemy` (`TODO-3D-033`), `ChargingEnemy` (`TODO-3D-034`), `CrabHookPoint` (`TODO-3D-036`), `Drowned` (`TODO-3D-037`).
- **Priority:** **High**

---

#### `TODO-3D-022` — Migrate `UtilityItem` Aim Cone Rotation, Hook Pulls & Target Reticle to 3D XZ
- **ID:** `TODO-3D-022`
- **Location:** `Assets/Scripts/Player/UtilityItem.cs` (`UpdateLookupDirection`, `HookDefault`, `HookSmart`, `UpdateChosenTargetSpritePosition`); prefab `Assets/Prefabs/Weapons/UtilityItem.prefab`.
- **Current implementation:**
  - `UpdateLookupDirection(Vector2 direction)` rotates the `UtilityItem` transform around the Z axis (`Quaternion.Euler(0f, 0f, angle)`), swinging its child 2D trigger cones (`DefaultTrigger`, `SmartTrigger`) in the XY plane.
  - `HookDefault` / `HookSmart` compute `Vector2 direction = target.GetPosition() - (Vector2)this.transform.position;` and call `target.Hook(...)`.
  - `UpdateChosenTargetSpritePosition(bool isSmart)` computes `Vector2 position` and sets `chosenTargetSprite.transform.position = position + new Vector2(0, 1.5f);`, which implicitly sets `.z = 0f`!
- **Required changes:**
  - *(Strictly Necessary)* Change `UpdateLookupDirection(Vector3 direction)` to flatten `direction.y = 0f` and orient the aiming cone around the **Y axis**: `if (direction.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);`.
  - *(Strictly Necessary)* Update `HookDefault` and `HookSmart` to compute `Vector3 direction = target.GetPosition() - transform.position;` (flattening `direction.y = 0f` for horizontal ground pulls, or preserving 3D coordinates while keeping pulled enemies grounded).
  - *(Strictly Necessary)* Fix `UpdateChosenTargetSpritePosition`: use `Vector3 position = focusedObject ? focusedObject.GetVisualPosition() : target.GetPosition();` and set `chosenTargetSprite.transform.position = position + Vector3.up * 1.5f;` so the indicator appears directly above the target in 3D space (not snapped to `Z = 0`!), and ensure `chosenTargetSprite` billboards toward `Camera.main` or uses a 3D target reticle mesh.
- **Possible approaches:**
  - **Approach A (Recommended):** Migrate `UtilityItem` to `Vector3` XZ yaw rotation (`Quaternion.LookRotation`) so child 3D wedge trigger colliders on `UtilityItem.prefab` (`DefaultTrigger` wide cone, `SmartTrigger` narrow precision cone) sweep horizontally across the 3D ground plane.
- **Dependencies:** `IHookable` (`TODO-3D-021`), `TargetChooseUtility` (`TODO-3D-024`), `HookableObjectBase` (`TODO-3D-027`), `PlayerCombat` (`TODO-3D-012`), `PlayerInputHandler` (`TODO-3D-009`), `Assets/Prefabs/Weapons/UtilityItem.prefab`.
- **Priority:** **High**

---

#### `TODO-3D-023` — Migrate or Retire `UtilityItemData.lookupTriangleArea` (`Collider2D`)
- **ID:** `TODO-3D-023`
- **Location:** `Assets/Scripts/Player/UtilityItemData.cs` (`UtilityItemData.lookupTriangleArea`).
- **Current implementation:** Serializable class holding `TargetPriority priority` and `public Collider2D lookupTriangleArea;`. Currently unreferenced by active scripts (superseded by `TargetChooseUtility` trigger objects on `UtilityItem.prefab`).
- **Required changes:**
  - *(Optional Cleanup / Strictly Necessary if Re-used)* Replace `Collider2D lookupTriangleArea` with 3D `Collider lookupConeArea`, or delete `UtilityItemData.cs` if the team confirms it is dead prototype code.
- **Possible approaches:**
  - **Approach A (Recommended):** Confirm unused status across scenes/prefabs and remove `UtilityItemData.cs`, or update field type to `Collider` to eliminate all `Physics2D` references from the assembly.
- **Dependencies:** `UtilityItem` (`TODO-3D-022`), `TargetChooseUtility` (`TODO-3D-024`).
- **Priority:** **Low**

---

#### `TODO-3D-024` — Migrate `TargetChooseUtility` Trigger Cones & Wall Line-of-Sight Raycast to 3D
- **ID:** `TODO-3D-024`
- **Location:** `Assets/Scripts/Player/Utility/TargeChooseUtility.cs` (`TargetChooseUtility` — `GetClosestTarget`, `CanHookTarget`, `OnTriggerEnter2D`, `OnTriggerExit2D`); prefab `Assets/Prefabs/Weapons/UtilityItem.prefab` (`DefaultTrigger`, `SmartTrigger`).
- **Current implementation:** Tracks `HashSet<IHookable> hookables` entering/exiting a 2D polygon cone trigger via `OnTriggerEnter2D(Collider2D)` / `OnTriggerExit2D(Collider2D)`. `GetClosestTarget(Transform pivot)` picks the closest allowed `IHookable` by `Vector2.Distance` that passes `CanHookTarget`, which casts `Physics2D.Raycast(pivot.position, direction.normalized, distance, wallLayerMask)`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `OnTriggerEnter2D` / `OnTriggerExit2D` (`Collider2D`) with `OnTriggerEnter(Collider)` / `OnTriggerExit(Collider)` using `collision.GetComponentInParent<IHookable>()` (note: also prune destroyed/disabled/null entries from `hookables` in `GetClosestTarget`, as Unity does not invoke `OnTriggerExit` when a GameObject is disabled or `Destroy()`ed mid-overlap, e.g., `CrabHookPoint` or dying enemies!).
  - *(Strictly Necessary)* Replace `Vector2` positions/distances and `Physics2D.Raycast` in `CanHookTarget` with `Vector3` and `Physics.Raycast(rayOrigin, direction.normalized, distance, wallLayerMask, QueryTriggerInteraction.Ignore)`, ensuring `rayOrigin` and `targetPosition` are sampled at chest/hook elevation (`+0.5f..1.0f` above floor Y) so floor/stair meshes never obstruct line-of-sight while 3D walls (`Layers.Walls`) do.
  - *(Strictly Necessary — Prefab)* On `Assets/Prefabs/Weapons/UtilityItem.prefab`, replace the 2D `PolygonCollider2D`s on `DefaultTrigger` and `SmartTrigger` (and `Rigidbody2D`) with 3D convex wedge/prism `MeshCollider` triggers (tall enough along Y, e.g. `height = 3m`, to catch enemies on slightly higher/lower stairs) and a kinematic 3D `Rigidbody`.
- **Possible approaches:**
  - **Approach A (Recommended — 3D Convex Wedge `MeshCollider` Triggers):** Preserves the exact two-zone (`DefaultTrigger` vs `SmartTrigger`) design and Inspector shape visibility.
  - **Approach B (Pure Math `Physics.OverlapSphere` + Cone Angle Filter):** Eliminate trigger colliders on `UtilityItem.prefab` altogether and query `Physics.OverlapSphereNonAlloc(pivot.position, coneRange, buffer, Layers.Hookable | Layers.Enemy)` filtered by `Vector3.Angle(aimDirXZ, toTargetXZ) <= halfConeAngle` and `Physics.Raycast` wall check! Note: Approach B is immune to `OnTriggerExit`-on-disable edge cases and automatically stays synchronized with `FishingRodAimEffect`'s `coneAngle` and `coneRange`!
- **Dependencies:** `IHookable` (`TODO-3D-021`), `UtilityItem` (`TODO-3D-022`), `FishingRodAimEffect` (`TODO-3D-025`), `Layers.Walls` (`TODO-3D-001`), `Assets/Prefabs/Weapons/UtilityItem.prefab`.
- **Priority:** **High**

---

#### `TODO-3D-025` — Redesign or Adapt `FishingRodAimEffect` Wall-Occlusion Cone for 3D Perspective
- **ID:** `TODO-3D-025`
- **Location:** `Assets/Scripts/Player/Utility/FishingRodAimEffect.cs` (`nearbyWalls`, `UpdateShader`, `GetAimDirectionOnScreen`, `UpdateVisibilityMask`); prefab `Assets/Prefabs/Overlay/FishingRodAim.prefab` / `Assets/Prefabs/UI/Canvas.prefab`.
- **Current implementation:** When `playerCombat.IsAimingUtility` is true, fades in a full-screen UI `RawImage` (`FishingRodAimMaterial.mat` using `Custom/NewUnlitUniversalRFishingRodAimOverlay`) that darkens the screen outside a bright aiming cone occluded by walls:
  1. Queries `Physics2D.OverlapCircleNonAlloc(player.position, coneRange, nearbyWalls, wallLayer)` and casts each collider to `PolygonCollider2D` (`polygon.GetPath`) to aim extra shadow-edge rays at 2D wall vertices.
  2. Rotates `aimDirectionWorld` around **Z** (`Quaternion.Euler(0f, 0f, angle)`) and casts `Physics2D.Raycast` in XY.
  3. Stores hit points in `List<Vector2> visibilityPolygon` (stripping `.z`), projects them via `gameplayCamera.WorldToScreenPoint`, and CPU-scanline-rasterizes an anti-aliased polygon into a `Texture2D` (`_VisibilityMask`).
  4. Computes `float pixelsPerUnit = Screen.height / (2f * gameplayCamera.orthographicSize);` and passes `_RangePixels = coneRange * overlayPixelsPerUnit` and `_ConeAngle` to the UI shader.
- **Required changes:**
  - *(Strictly Necessary)* All four assumptions break in 3D:
    1. `Physics2D.OverlapCircleNonAlloc`, `PolygonCollider2D`, and `Physics2D.Raycast` will not detect 3D `BoxCollider`/`MeshCollider` walls.
    2. Rotating around Z sweeps rays vertically instead of horizontally around `Vector3.up` on the `XZ` ground plane.
    3. Storing endpoints as `Vector2` strips the world Z coordinate before `gameplayCamera.WorldToScreenPoint`, projecting nonsense screen coordinates!
    4. `gameplayCamera.orthographicSize` is invalid on a perspective 3D camera (`FinalTutorial.unity` and `3DKiryu.unity` both use `orthographic: 0, field of view: 60`), AND under any angled 3D view (even orthographic isometric!), a circle of radius `coneRange` on the `XZ` ground plane projects to a foreshortened **ellipse** on screen, not a uniform pixel-radius circle (`_RangePixels`)!
- **Possible approaches:**
  - **Approach A (Recommended for 3D URP — Depth-Reconstructed Full-Screen/UI Shader + 1D Polar Occlusion Texture):**
    1. Enable `m_RequireDepthTexture: 1` on `Assets/Settings/3D.asset`.
    2. Cast `rayCount` (e.g., `128`) horizontal 3D `Physics.Raycast`s around `Vector3.up` (`Quaternion.AngleAxis(angle, Vector3.up) * aimDirXZ`) at chest/hook height against `wallLayer`, storing each ray's hit distance (`0..coneRange`) into a tiny `128x1` 1D `RFloat`/`RHalf` texture (eliminating the entire 250-line CPU scanline polygon rasterizer and `PolygonCollider2D` vertex loop!).
    3. In the fragment shader (`TODO-3D-026`), reconstruct each pixel's 3D world position from `_CameraDepthTexture` (or intersect the camera view ray with the horizontal plane `y = playerPivot.y`), compute planar `XZ` distance and angle from `playerPivot` in **true 3D world space**, and compare against `coneRange`, `coneAngle`, and the 1D ray-distance texture! This produces crisp, perspective-accurate ground cones that wrap naturally over 3D floors and stop cleanly at 3D walls and columns!
  - **Approach B (3D World-Space Dynamic Fan Mesh + Stencil Mask):** Build a 3D `Mesh` triangle fan on the `XZ` plane from the 3D `Physics.Raycast` endpoints (`playerPos` + `rayEndpoints`), write a stencil bit where the 3D cone is visible, and draw a full-screen dark quad where stencil != 1. Very fast and zero CPU texture uploads, though uneven 3D stairs/floors require either slight vertical extrusion or URP `DecalProjector`.
  - **Approach C (Minimal Adaptation of Existing CPU Scanline UI Overlay):** Replace `Physics2D.Raycast` with 3D `Physics.Raycast` around `Vector3.up` on XZ, store `List<Vector3> visibilityPolygon` (preserving `.z` for `WorldToScreenPoint`!), extract XZ bounding-box corners from `BoxCollider.bounds` (or increase `rayCount` to `180` without `PolygonCollider2D`), and remove `coneMask * rangeMask` from `NewUnlitUniversalRFishingRodAimOverlay.shader` so the projected 3D polygon mask `_VisibilityMask` itself defines the foreshortened 3D cone arc and range!
- **Dependencies:** `NewUnlitUniversalRFishingRodAimOverlay.shader` (`TODO-3D-026`), `PlayerInputHandler` (`TODO-3D-009`), `PlayerCombat` (`TODO-3D-012`), `Assets/Settings/3D.asset`, `Layers.Walls` (`TODO-3D-001`).
- **Priority:** **Medium**
- **Team Decision Needed:** Confirm whether the 3D aiming visual should remain a **full-screen darkening spotlight cone** (Approach A or C) or transition to a **3D ground-projected decal/mesh indicator** on the seafloor (Approach B).

---

#### `TODO-3D-026` — Adapt `NewUnlitUniversalRFishingRodAimOverlay.shader` for 3D Perspective Projection
- **ID:** `TODO-3D-026`
- **Location:** `Assets/ShaderGraphs/NewUnlitUniversalRFishingRodAimOverlay.shader` (`Properties`, `frag`); material `Assets/Materials/FishingRodAimMaterial.mat`.
- **Current implementation:** Custom URP UI HLSL shader applied to `FishingRodAimEffect`'s full-screen `RawImage`. Converts `input.uv` into screen pixels (`pixelPosition = input.uv * _OverlaySizePixels.xy`), evaluates 2D screen-space angular alignment `dot(aimDirection, directionToPixel)` against `_ConeAngle`, evaluates 2D screen-space circular pixel radius `distanceFromPlayer` against `_RangePixels`, and multiplies `reveal = coneMask * rangeMask * visibility` (where `visibility` samples `_VisibilityMask`).
- **Required changes:**
  - *(Strictly Necessary)* Under an angled 3D perspective camera, `coneMask` (2D screen angle) and `rangeMask` (uniform 2D screen-pixel circle `_RangePixels`) distort the cone shape relative to 3D world `XZ` space (making vertical aim range on screen represent far more world meters than horizontal aim range, and skewing the cone half-angle).
- **Possible approaches:**
  - **Approach A (Recommended — World-XZ Reconstruction in Fragment Shader):** Pass `_PlayerWorldPos`, `_WorldAimDirXZ`, `_ConeRangeWorld`, and `_InvViewProjMatrix` (or camera ray corners) to the shader, sample `_CameraDepthTexture` (or intersect the view ray with `y = _PlayerWorldPos.y`), evaluate `coneMask` and `rangeMask` in **true 3D world XZ meters**, and sample a 1D polar wall-distance texture for `visibility`.
  - **Approach B (Delegate Foreshortening to `_VisibilityMask`):** If keeping `FishingRodAimEffect`'s CPU polygon rasterizer (Approach C in `TODO-3D-025`), project the 3D `XZ` arc endpoints via `WorldToScreenPoint` into `_VisibilityMask` and apply a slight Gaussian/box blur or SDF feathering in the shader instead of multiplying by circular screen-pixel `rangeMask` and `coneMask`.
- **Dependencies:** `FishingRodAimEffect` (`TODO-3D-025`), `Assets/Materials/FishingRodAimMaterial.mat`, `Assets/Settings/3D.asset` (`m_RequireDepthTexture: 1` if sampling scene depth).
- **Priority:** **Medium**

---

#### `TODO-3D-027` — Migrate `HookableObjectBase` Position & Hook Methods from `Vector2` to `Vector3`
- **ID:** `TODO-3D-027`
- **Location:** `Assets/Scripts/Scene/Hookable/HookableObjectBase.cs` (`Hook`, `GetPosition`, `GetVisualPosition`); prefab `Assets/Prefabs/Scene/HookableHint.prefab`.
- **Current implementation:** Abstract base class implementing `IHookable` for interactive world props (`baseChest`, `Planks`, `TutorialFinalDoor`, `TutorialFinishDoor`, `CrabHookPoint`). Exposes `abstract void Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed)`, `Vector2 GetPosition()`, and `Vector2 GetVisualPosition()`, where `GetVisualPosition()` returns `(Vector2)hookableHint.transform.position - new Vector2(0, 1.5f)`.
- **Required changes:**
  - *(Strictly Necessary)* Change `Hook`, `GetPosition()`, and `GetVisualPosition()` to `Vector3` (`hookableHint.transform.position - Vector3.up * 1.5f`), preserving `.z` so `UtilityItem.UpdateChosenTargetSpritePosition` (`TODO-3D-022`) places the lock-on reticle above the actual 3D prop rather than at `Z = 0`.
  - *(Strictly Necessary — Prefab)* Migrate `Assets/Prefabs/Scene/HookableHint.prefab` (currently `SpriteRenderer` + `Light2D`) to a 3D camera-billboarded icon/mesh + 3D Point `Light` (or emissive URP material).
- **Possible approaches:**
  - **Approach A (Recommended):** Update all three methods to `Vector3` simultaneously with `IHookable` (`TODO-3D-021`) and all five concrete `HookableObjectBase` subclasses (`TODO-3D-028`, `TODO-3D-030`, `TODO-3D-031`, `TODO-3D-032`, `TODO-3D-036`).
- **Dependencies:** `IHookable` (`TODO-3D-021`), `UtilityItem` (`TODO-3D-022`), `Assets/Prefabs/Scene/HookableHint.prefab`, `baseChest`, `Planks`, `TutorialFinalDoor`, `TutorialFinishDoor`, `CrabHookPoint`.
- **Priority:** **High**

---

### Subsystem 6: Hookable Props & Loot Spawners

---

#### `TODO-3D-028` — Update `baseChest` Hook Signature & Fix `SpawnLoot()` Z-Zeroing XY Scatter
- **ID:** `TODO-3D-028`
- **Location:** `Assets/Scripts/baseChest.cs` (`Hook`, `SpawnLoot`); prefab `Assets/Prefabs/chest.prefab`; animation `Assets/Sprites/Chest/chestanim/chestOpen.anim`.
- **Current implementation:** Overrides `Hook(Vector2 origin, Vector2 direction, ...)` to trigger `"open"` on `animator`. `SpawnLoot()` (invoked via Animation Event on `chestOpen.anim`) loops over `GameObject[] loot`, generates `Vector2 offset1 = new Vector2(Random.Range(-0.3f, 0.3f), Random.Range(-0.3f, 0.3f))`, and calls `Instantiate(item, (Vector2)transform.position + offset1, Quaternion.identity);`.
- **Required changes:**
  - *(Strictly Necessary)* Update `Hook` override signature to `Vector3 origin, Vector3 direction`.
  - *(Strictly Necessary)* Fix `SpawnLoot()`: casting `(Vector2)transform.position` discards `transform.position.z` (spawning pearls at `Z = 0` far from the chest!) and `offset1.y` scatters pearls vertically into the floor/air instead of horizontally. Replace with:
    ```csharp
    Vector3 offset = new Vector3(Random.Range(-0.3f, 0.3f), 0.2f, Random.Range(-0.3f, 0.3f));
    Instantiate(item, transform.position + offset, Quaternion.identity);
    ```
  - *(Strictly Necessary — Prefab & Animation)* Replace `Rigidbody2D`, `Collider2D`, `SpriteRenderer`, and `SortingGroup` on `Assets/Prefabs/chest.prefab` with a 3D chest model (animated lid rig), 3D physical `BoxCollider` (plus `Layers.Hookable` collider), and re-author the `SpawnLoot` Animation Event on the 3D chest-open animation clip.
- **Possible approaches:**
  - **Approach A (Recommended):** Horizontal `XZ` scatter around a forward `Transform lootSpawnPoint` in front of the 3D chest lid so pearls never spawn trapped inside the chest's solid 3D `BoxCollider`.
- **Dependencies:** `HookableObjectBase` (`TODO-3D-027`), `IHookable` (`TODO-3D-021`), `BasePearl` (`TODO-3D-018`), `Assets/Prefabs/chest.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-029` — Fix `DropLootOnEvent.SpawnLoot` to Scatter on Horizontal 3D XZ Plane
- **ID:** `TODO-3D-029`
- **Location:** `Assets/Scripts/DropLootOnEvent.cs` (`SpawnLoot`).
- **Current implementation:** Bound to `EntityStatus.OnDeath` on enemy prefabs to drop pearls. Copies `Vector3 spawnPosition = SpawnPoint.position;` and adds random offsets to `spawnPosition.x` and `spawnPosition.y` (`[-RandomOffset, RandomOffset]`), leaving `spawnPosition.z` unchanged.
- **Required changes:**
  - *(Strictly Necessary)* Replace the `spawnPosition.y += Random.Range(-RandomOffset, RandomOffset);` perturbation with `spawnPosition.z += Random.Range(-RandomOffset, RandomOffset);` (optionally adding a small fixed vertical clearance `+ 0.15f` to `spawnPosition.y`) so loot scatters across the 3D ground floor instead of floating vertically in mid-air or spawning beneath the floor mesh.
- **Possible approaches:**
  - **Approach A (Recommended):** Sample a uniform disc on the XZ plane (`Vector2 randCircle = Random.insideUnitCircle * RandomOffset; spawnPosition += new Vector3(randCircle.x, 0.15f, randCircle.y);`).
- **Dependencies:** `BasePearl` (`TODO-3D-018`), `Assets/Prefabs/Pearl.prefab`, `EntityStatus.OnDeath` on enemy prefabs.
- **Priority:** **Medium**

---

#### `TODO-3D-030` — Update `Planks.Hook` Override Signature to `Vector3`
- **ID:** `TODO-3D-030`
- **Location:** `Assets/Scripts/Scene/Hookable/Planks.cs` (`Hook`); prefab `Assets/Prefabs/Scene/Planks.prefab`.
- **Current implementation:** Overrides `Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed)` to trigger `"Hooked"` on `animator`, play break SFX, shake camera, and cancel tutorial popup. `Planks.prefab` uses `Rigidbody2D`, `Collider2D`, `SpriteRenderer`, and `SortingGroup`.
- **Required changes:**
  - *(Strictly Necessary)* Update `Hook` override parameters from `Vector2` to `Vector3` to match `HookableObjectBase` / `IHookable`.
  - *(Strictly Necessary — Prefab)* Replace 2D components on `Planks.prefab` with a 3D wooden barricade mesh/rig, 3D blocking `BoxCollider` (disabled on break or via 3D animation), and 3D `Hookable` collider.
- **Possible approaches:**
  - **Approach A (Recommended):** Explicit `[SerializeField] private Collider blockingCollider;` disabled inside `Hook(...)` alongside triggering the 3D break animation (or 3D fractured plank rigidbodies) so physics blocking release isn't brittle if the 3D animation clip gets retimed.
- **Dependencies:** `HookableObjectBase` (`TODO-3D-027`), `IHookable` (`TODO-3D-021`), `Assets/Prefabs/Scene/Planks.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-031` — Update `TutorialFinalDoor.Hook` Override Signature to `Vector3`
- **ID:** `TODO-3D-031`
- **Location:** `Assets/Scripts/Scene/Hookable/TutorialFinalDoor.cs` (`Hook`).
- **Current implementation:** Enables hooking after `crab.OnCrabDeath`, and overrides `Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed)` to call `toBeContinued.StartAnimation()`.
- **Required changes:**
  - *(Strictly Necessary)* Update `Hook` override signature from `Vector2` to `Vector3` and attach a 3D `Collider` on layer `Hookable` to the 3D boss-arena exit door GameObject.
- **Possible approaches:**
  - **Approach A (Recommended):** Direct signature update to `Vector3` alongside `HookableObjectBase` (`TODO-3D-027`).
- **Dependencies:** `HookableObjectBase` (`TODO-3D-027`), `IHookable` (`TODO-3D-021`), `Crab` (`TODO-3D-035`), `ToBeContinuedScreen` (`TODO-3D-067`).
- **Priority:** **Medium**

---

#### `TODO-3D-032` — Update `TutorialFinishDoor.Hook` Override Signature to `Vector3`
- **ID:** `TODO-3D-032`
- **Location:** `Assets/Scripts/Scene/Hookable/TutorialFinishDoor.cs` (`Hook`); prefab `Assets/Prefabs/Scene/Interactive/FinishDoorObject.prefab`.
- **Current implementation:** Overrides `Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed)` to hide `FinishDoor doorObject`, swap `closed` / `open` visual GameObjects, and cancel the open-door tutorial popup. `FinishDoorObject.prefab` currently uses `Rigidbody2D`, `Collider2D`, and `SpriteRenderer`.
- **Required changes:**
  - *(Strictly Necessary)* Update `Hook` override signature from `Vector2` to `Vector3`, and replace 2D physics/sprite components on `FinishDoorObject.prefab` with 3D closed/open door meshes and 3D `BoxCollider`s (blocking wall collider on `doorObject` + hookable collider on the pull-ring/door).
- **Possible approaches:**
  - **Approach A (Recommended):** Direct `Vector3` signature update; preserve existing `closed.SetActive(false); open.SetActive(true); doorObject.Disappear();` hierarchy pattern with 3D door meshes.
- **Dependencies:** `HookableObjectBase` (`TODO-3D-027`), `IHookable` (`TODO-3D-021`), `FinishDoor`, `Assets/Prefabs/Scene/Interactive/FinishDoorObject.prefab`.
- **Priority:** **Medium**

---

### Subsystem 7: Enemies, Boss (`Crab`) & Projectiles

---

#### `TODO-3D-033` — Migrate `BaseEnemy` Core Physics, Hook Pulls, Ping-Pong Collisions & Death Fade to 3D
- **ID:** `TODO-3D-033`
- **Location:** `Assets/Scripts/Enemies/BaseEnemy.cs` (class attributes/fields `shadowCaster`, `lastKickDirection`, `hurtbox`, `Rb`, `spriteRenderer`; methods `Awake`, `OnTakeDamage`, `ApplyKnockback`, `Die`, `Respawn`, `Hook`, `HookRoutine`, `PullTowards`, `GetPosition`, `TryDrawKickTrajectory`, `FadeOut`, `OnCollisionStay2D`); prefabs `Assets/Prefabs/Enemies/Bass.prefab`, `Crab.prefab`, `Drowned.prefab`, `Shimp.prefab`.
- **Current implementation:**
  - `[RequireComponent(typeof(Rigidbody2D))]`; caches `Rigidbody2D Rb`, `SpriteRenderer spriteRenderer`, `ShadowCaster2D shadowCaster`, and `Collider2D[] hurtbox`.
  - Applies knockback via `Rb.AddForce(..., ForceMode2D.Impulse)`.
  - On `Die()`, zeros `Rb.linearVelocity` and `Rb.angularVelocity` (`float`), disables `Collider2D[] hurtbox`, and runs `FadeOut()` which fades `spriteRenderer.color.a` from `1` to `0` over `2s` before disabling `shadowCaster`. `Respawn()` restores `Rb.simulated = true`, `spriteRenderer.color.a = 1f`, and `shadowCaster.enabled = true`.
  - Implements `IHookable`: `PullTowards(Vector2 destination, ...)` interpolates `this.transform.position = Vector2.Lerp(startPosition, destination, t)` (snapping `z = 0f`!).
  - Implements **Ping-Pong ricochet combat** in `OnCollisionStay2D(Collision2D collision)`: when `currentState == EnemyState.Pingponged`, colliding with `Layers.Walls` deals `pingPongAttack` (`40% maxHP + 1`) to self along `collision.contacts[0].normal` and stuns for `0.5s`; colliding with another `Hitable` enemy deals `pingPongAttack` to both enemies and stuns for `0.1s`!
- **Required changes:**
  - *(Strictly Necessary — 3D Physics)* Replace `[RequireComponent(typeof(Rigidbody2D))]` and `Rigidbody2D Rb` with `[RequireComponent(typeof(Rigidbody))]` and 3D `Rigidbody Rb` (`RigidbodyConstraints.FreezeRotationX | FreezeRotationZ | FreezeRotationY`, `RigidbodyInterpolation.Interpolate`). Replace `Collider2D[] hurtbox` with 3D `Collider[] hurtbox`. In `Die()`/`Respawn()`, note that 3D `Rb.angularVelocity` is `Vector3.zero` (not `0f`), and 3D `Rigidbody` uses `Rb.isKinematic` / `Rb.detectCollisions` rather than `Rb.simulated`.
  - *(Strictly Necessary — Vector3 Coordinates)* Update `lastKickDirection`, `OnTakeDamage`, `ApplyKnockback` (`ForceMode.Impulse`), `Hook`, `HookRoutine`, `PullTowards`, `GetPosition` (`return Rb.position;`), and `TryDrawKickTrajectory(Vector3 origin)` to `Vector3`. In `PullTowards(Vector3 destination, ...)`, preserve the enemy's ground Y elevation (`destination.y = transform.position.y`, or sample ground height) and use `Rb.MovePosition(Vector3.Lerp(startPosition, destination, t))` instead of `Vector2.Lerp`!
  - *(Strictly Necessary — 3D Ping-Pong Collisions)* Migrate `OnCollisionStay2D(Collision2D)` to `OnCollisionStay(Collision collision)`. Flatten `Vector3 direction = collision.GetContact(0).normal; direction.y = 0f; direction.Normalize();` when bouncing off `Layers.Walls` (this is why walkable 3D floors **must** be on `Layers.Ground` rather than `Layers.Walls`—see `TODO-3D-001`!). Also fix line 433's bug during migration: `hittable.gameObject.layer == Layers.IgnoreHits` compares a layer index (`0..31`) against a bitmask (`1 << 10`); use `((1 << hittable.gameObject.layer) & Layers.IgnoreHits) != 0` and `collision.collider.GetComponentInParent<Hitable>()`.
  - *(Strictly Necessary — 3D Death Fade & Shadows)* Remove `ShadowCaster2D` and `SpriteRenderer`. Cache `Renderer[] meshRenderers = GetComponentsInChildren<Renderer>()` (excluding `ParticleSystemRenderer`), toggle `renderer.shadowCastingMode = ShadowCastingMode.Off` / `ShadowCastingMode.On` on death/respawn, and drive death fade/dissolve via a `MaterialPropertyBlock` property (e.g., `_Alpha` / `_DissolveAmount` on the 3D character URP shader, as opaque URP Lit materials do not fade via `color.a` unless using dithering clip or surface transparency).
- **Possible approaches:**
  - **Approach A (Recommended — Dithered Alpha Clip / Dissolve Property in 3D Character Shader):** Add an `_AlphaClip` dither or `_Dissolve` float property (`0..1`) to the 3D URP Lit enemy shader (alongside `_FlashAmount` for `FlashController`!) so enemies remain in the fast **Opaque** render queue (writing proper 3D depth and shadows!) while dissolving/fading out cleanly over `2s` on death via `MaterialPropertyBlock`.
  - **Approach B (Ragdoll / Sink Into Floor):** Animate dead 3D enemies sinking below the seafloor after `1.5s` before disabling renderers.
- **Dependencies:** `Hitable` (`TODO-3D-003`), `IHookable` (`TODO-3D-021`), `Layers` (`TODO-3D-001`), `FlashController` (`TODO-3D-043`), `KickTrajectoryVisual` (`TODO-3D-040`), `InputPromptVisual` (`TODO-3D-063`), `ChargingEnemy` (`TODO-3D-034`), `Crab` (`TODO-3D-035`), `Drowned` (`TODO-3D-037`), `Shrimp` (`TODO-3D-038`).
- **Priority:** **High**

---

#### `TODO-3D-034` — Migrate `ChargingEnemy` (`Bass`, `BassScripted`) AI, Sinusoidal Swim & Wall Stun to 3D XZ
- **ID:** `TODO-3D-034`
- **Location:** `Assets/Scripts/Enemies/ChargingEnemy.cs` (`characterSorting`, `FixedUpdate`, `OnTakeDamage`, `Attack`, `Plunge`, `OnCollisionStay2D`, `RefreshDirection`, `RotateBubbles`, `Hook`, `HookRoutine`); subclasses `Assets/Scripts/Enemies/Bass.cs`, `Assets/Scripts/Enemies/Scripted/BassScripted.cs`; prefab `Assets/Prefabs/Enemies/Bass.prefab`; animations `WindUpRD.anim`, `WindUpRU.anim`.
- **Current implementation:**
  - In `FixedUpdate()`, detects the player via `Physics2D.OverlapCircle(transform.position, detectionRange, Layers.Player)` and checks line-of-sight via `Physics2D.Linecast(transform.position, player.transform.position, Layers.Walls)`.
  - When `distance <= 4f`, swims away from the player in 2D XY with a perpendicular sine wave (`Vector2 perpendicular = new Vector2(-direction.y, direction.x)`). When `distance > 4f`, enters `Attack()` -> waits for `WindUpEnded()` Animation Event -> executes `Plunge(Vector2 targetPosition)` along a sinusoidal 2D trajectory until hitting a non-grass `Hitable` or triggering `OnCollisionStay2D(Collision2D)` against `Layers.Walls` (which puts the Bass into `EnemyState.Vulnerable` for `recoverTime = 3s`).
  - `RefreshDirection(Vector2)` sets `animator.SetFloat("VerticalDirection", direction.y)`, calls `characterSorting.SetFacingDirection(direction.x)`, and rotates `bubbles` around Z (`Quaternion.Euler(0f, 0f, angle)`).
- **Required changes:**
  - *(Strictly Necessary)* Remove `CharacterSorting`. Replace `Physics2D.OverlapCircle` with `Physics.OverlapSphere` and `Physics2D.Linecast` with `Physics.Linecast(eyeOrigin, playerCenter, Layers.Walls, QueryTriggerInteraction.Ignore)`.
  - *(Strictly Necessary)* Convert `FixedUpdate` retreat and `Plunge(Vector3 targetPosition)` (note: `BassScripted` passes `scriptedChargePoint.position`, which will now preserve its full 3D `XZ` target without changing `BassScripted.cs`!) to horizontal `XZ` `Vector3`:
    ```csharp
    Vector3 toTarget = targetPosition - Rb.position;
    toTarget.y = 0f;
    Vector3 direction = toTarget.normalized;
    Vector3 perpendicular = Vector3.Cross(Vector3.up, direction);
    ```
    Move via `Rb.MovePosition(Rb.position + movement + perpendicular * curve)` while preserving `Rb.position.y`.
  - *(Strictly Necessary)* Migrate `OnCollisionStay2D(Collision2D)` to `OnCollisionStay(Collision collision)` checking `Layers.Walls`, update `OnTakeDamage` and `Hook`/`HookRoutine` signatures to `Vector3`, orient the 3D Bass mesh via `Quaternion.LookRotation(direction, Vector3.up)` in `RefreshDirection`, orient `bubbles` trail opposite to swim direction (`Quaternion.LookRotation(-direction, Vector3.up)`), and ensure the 3D wind-up animation clip fires the `WindUpEnded` Animation Event!
- **Possible approaches:**
  - **Approach A (Recommended — Grounded/Fixed-Height XZ Swimming):** Keep Bass swimming at chest/waist height above the 3D floor on the horizontal `XZ` plane (`Rb.useGravity = true` with an invisible ground capsule collider, or hovering at `groundY + swimHoverHeight`), ensuring melee attacks and hooks reliably connect on uneven 3D terrain.
- **Dependencies:** `BaseEnemy` (`TODO-3D-033`), `Bass`, `BassScripted`, `CharacterSorting` (`TODO-3D-041`), `FlashController` (`TODO-3D-043`), `Layers.Walls` (`TODO-3D-001`), `Assets/Prefabs/Enemies/Bass.prefab`.
- **Priority:** **High**

---

#### `TODO-3D-035` — Migrate `Crab` Boss AI, SphereCast Obstacle Avoidance, Jumps & Back-Armor Detection to 3D XZ
- **ID:** `TODO-3D-035`
- **Location:** `Assets/Scripts/Enemies/Crab.cs` (`hookPointInitialX`/`Y`, `direction`, `facingDirection`, `characterSorting`, `OnFacingDirectionChange`, `Awake`, `Update`, `FixedUpdate`, `GetMovementDirection`, `RotateDirection`, `RefreshDirection`, `IsPointBehind`, `DetectPlayer`, `Attack`, `JumpAttack`, `SmashAttack`, `MoveTowardsTarget`, `OnDrawGizmos`, `OnDrawGizmosSelected`, `OnTakeDamage`, `Respawn`); prefab `Assets/Prefabs/Enemies/Crab.prefab`.
- **Current implementation:**
  - 999-line multi-phase boss controller. Detects player via `Physics2D.OverlapCircle(detectionPivot.position, detectionRange, Layers.Player)` and tracks distances with `Vector2.Distance`.
  - Steers around arena pillars using five `Physics2D.CircleCast(Rb.position, wallCheckRadius, dir, wallCheckDistance, obstacleLayer)` calls in `GetMovementDirection` (plus gizmo casts) and 2D vector rotation `RotateDirection(Vector2, float)`.
  - Quantizes facing into 4 diagonal 2D quadrants (`facingDirection = new Vector2(Mathf.Sign(direction.x), Mathf.Sign(direction.y)).normalized`), sets `animator.SetFloat("DirY", facingDirection.y)` and `characterSorting.SetFacingDirection(facingDirection.x)`, and checks `IsPointBehind(Vector2 point)` via `Vector2.Dot(facingDirection, directionToPoint) < 0f` to decide whether the player is behind the Crab to rip off its armor with the fishing rod!
  - At `66.6%` and `33.3%` HP, activates `999999` armor, jumps to `arenaCenter.position` (`JumpAttack` -> `MoveTowardsTarget`), executes three `SmashAttack` shockwaves (`ShockwaveHitbox`), and exposes `CrabHookPoint` (`IsHookable = true`).
  - `Awake`/`Respawn` cache and restore only `hookPointInitialX` and `hookPointInitialY`.
- **Required changes:**
  - *(Strictly Necessary)* Remove `CharacterSorting`; cache full `Vector3 hookPointInitialLocalPos = hookPoint.transform.localPosition;` for `Respawn()`.
  - *(Strictly Necessary)* Replace `Physics2D.OverlapCircle` in `DetectPlayer()` with `Physics.OverlapSphere`, and replace all `Vector2.Distance` checks with horizontal `XZ` (or 3D) `Vector3.Distance`.
  - *(Strictly Necessary)* Migrate `GetMovementDirection` (and `OnDrawGizmosSelected`) from `Physics2D.CircleCast` + 2D `RotateDirection` to horizontal 3D `Physics.SphereCast(Rb.position + Vector3.up * castElevation, wallCheckRadius, dirXZ, out RaycastHit hit, wallCheckDistance, obstacleLayer, QueryTriggerInteraction.Ignore)` and `Quaternion.AngleAxis(angle, Vector3.up) * dirXZ`. Elevating the SphereCast origin by `castElevation` (e.g., `0.5m` above feet) prevents the sphere from grazing the 3D arena floor while reliably detecting 3D columns (`Column1.fbx`) and arena walls!
  - *(Strictly Necessary)* Replace 4-quadrant 2D sprite sign quantization in `RefreshDirection` with smooth 3D Y-axis rotation (`facingDirection = dirXZ.normalized; transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(facingDirection, Vector3.up), turnSpeed * Time.fixedDeltaTime);`), update `OnFacingDirectionChange` event to `Action<int, Vector3>`, and update `IsPointBehind(Vector3 point)` to project `point - transform.position` onto `XZ` and test `Vector3.Dot(transform.forward, directionToPointXZ) < 0f`! (Also note: smooth 3D rotation rate `turnSpeed` makes positioning behind the Crab to hook its back armor much fairer and more readable in 3D than instant quadrant snapping!)
  - *(Strictly Necessary)* Update `JumpAttack` and `MoveTowardsTarget(Vector3 tg)` to drive horizontal `XZ` velocity while preserving `Rb.linearVelocity.y` (or animating a true 3D vertical jump parabola along Y between wind-up and `JumpEnded`), update `OnTakeDamage` signature to `Vector3`, and re-author all `CrabAnimationEvents` (`WindUpEnded`, `ActivateHitbox`, `DeactivateHitbox`, `ActivateJumpHitbox`, `DeactivateJumpHitbox`, `JumpEnded`, `StartShockwave`, `StepSound`, `AttackEnd`) on the 3D Crab animation clips.
- **Possible approaches:**
  - **Approach A (Recommended — Direct 3D `Physics.SphereCast` Migration):** Preserves 100% of the Crab's tested state machine, side-persistence obstacle avoidance, jump/smash pacing, and `Rigidbody` physics interactions without rewriting the boss around a new navigation system.
  - **Approach B (Optional Improvement — Unity `NavMeshAgent` for Chase State):** Bake a 3D `NavMeshSurface` on the boss arena (`VeryBadGrayArena.fbx`) and use `NavMesh.CalculatePath` during the chase state while keeping `Rigidbody` control for `JumpAttack`, knockback, and `SmashAttack`. Only necessary if future boss arenas have complex multi-room mazes where local 2-ray `SphereCast` avoidance could get cornered.
- **Dependencies:** `BaseEnemy` (`TODO-3D-033`), `CrabHookPoint` (`TODO-3D-036`), `ShockwaveHitbox` (`TODO-3D-006`), `CrabAnimationEvents`, `CharacterSorting` (`TODO-3D-041`), `Assets/Prefabs/Enemies/Crab.prefab`.
- **Priority:** **High**

---

#### `TODO-3D-036` — Migrate `CrabHookPoint` from 4-Sprite 2D Armor Sorting to 3D Back-Mounted Armor Mesh
- **ID:** `TODO-3D-036`
- **Location:** `Assets/Scripts/Enemies/CrabHookPoint.cs` (`armor`, `normalSouth`, `normalNorth`, `brokenSouth`, `brokenNorth`, `UpdateSprite`, `UpdateHintFacing`, `Hook`, `AllowedToHook`); prefab `Assets/Prefabs/Enemies/Crab.prefab`.
- **Current implementation:** Subscribes to `crab.OnFacingDirectionChange` (`Action<int, Vector2>`) and swaps `SpriteRenderer armor` between `normalSouth`/`brokenSouth` (`sortingOrder = 4`) when `directionOfLook.y > 0` (facing away/up-screen so back armor is visible in front) and `normalNorth`/`brokenNorth` (`sortingOrder = 2`) when `directionOfLook.y <= 0`, while counter-flipping `hookableHint.transform.localScale.x`. Overrides `Hook(Vector2 ...)` and checks `crab.IsPointBehind(origin)`.
- **Required changes:**
  - *(Strictly Necessary)* Update `Hook(Vector3 origin, Vector3 direction, ...)` and `crab.IsPointBehind(Vector3)` calls to `Vector3` (also guard `crab.GetTarget() != null` in `AllowedToHook()` to prevent `NullReferenceException` if queried before aggro).
  - *(Strictly Necessary)* Replace 2D `SpriteRenderer armor` + North/South sprite & `sortingOrder` switching with a 3D back-shell armor mesh (or `GameObject intactArmorMesh` / `GameObject vulnerableArmorMesh` + emissive crack material) attached directly to the rear socket/bone of the 3D Crab model! Because the 3D Crab rotates around Y in 3D space and renders with the Z-buffer, its back armor naturally faces away from the Crab's front and is occluded by the Crab's body from the front without any North/South sprite swaps!
  - *(Strictly Necessary)* Remove negative X-scale flipping (`UpdateHintFacing`) and let `hookableHint` (`HookableHint.prefab`) billboard toward `Camera.main`.
- **Possible approaches:**
  - **Approach A (Recommended — Child Socket on 3D Crab Spine/Carapace Bone):** Place `CrabHookPoint` (with a 3D `SphereCollider`/`BoxCollider` on layer `Hookable`) on the rear carapace of the 3D Crab rig, toggling intact vs glowing-cracked 3D armor visuals when `crab.IsHookable` changes.
- **Dependencies:** `Crab` (`TODO-3D-035`), `HookableObjectBase` (`TODO-3D-027`), `IHookable` (`TODO-3D-021`), `Assets/Prefabs/Scene/HookableHint.prefab`, `Assets/Prefabs/Enemies/Crab.prefab`.
- **Priority:** **High**

---

#### `TODO-3D-037` — Migrate `Drowned` Detection, Lurch Movement & Directional Blend Trees to 3D XZ
- **ID:** `TODO-3D-037`
- **Location:** `Assets/Scripts/Enemies/Drowned.cs` (`direction`, `Update`, `FixedUpdate`, `PerformAttack`, `DetectPlayer`, `OnTakeDamage`, `Hook`); prefab `Assets/Prefabs/Enemies/Drowned.prefab`; animations `MoveRD.anim`, `Attack*.anim`, `Recovery*.anim`.
- **Current implementation:** Detects player with `Physics2D.OverlapCircle(detectionPivot.position, detectionRange, Layers.Player)`, checks `Vector2.Distance` against `loseTargetRange` and `attackRange`, sets `Rb.linearVelocity = direction * moveSpeed` during lurch windows (`!canMove`, toggled by `AllowMove`/`ForbidMove` Animation Events on `MoveRD.anim`), drives 4-quadrant 2D blend-tree floats `MoveX`/`MoveY`, and waits in `PerformAttack()` for `GetStuck()` and `RecoveryEnd()` Animation Events.
- **Required changes:**
  - *(Strictly Necessary)* Change `Vector2 direction` to `Vector3` (projected onto `XZ`), replace `Physics2D.OverlapCircle` with `Physics.OverlapSphere`, and replace `Vector2.Distance` with `Vector3.Distance`.
  - *(Strictly Necessary)* Preserve 3D vertical gravity when moving or stopping (`Rb.linearVelocity = new Vector3(0f, Rb.linearVelocity.y, 0f)` when stopped; `new Vector3(direction.x * moveSpeed, Rb.linearVelocity.y, direction.z * moveSpeed)` when lurching).
  - *(Strictly Necessary)* Rotate the 3D Drowned character around Y (`Quaternion.RotateTowards` toward `Quaternion.LookRotation(direction, Vector3.up)`) and rotate `attack.hitbox` with the character instead of driving 2D directional `MoveX`/`MoveY` sprite blend trees.
  - *(Strictly Necessary)* Update `OnTakeDamage` and `Hook` overrides to `Vector3`, and **preserve all six Animation Events** (`AllowMove`, `ForbidMove`, `ActivateHitbox`, `DeActivateHitbox`, `GetStuck`, `RecoveryEnd`) on the new 3D Drowned walk, attack, and recovery animation clips (missing `GetStuck` or `RecoveryEnd` will hang `PerformAttack()` indefinitely!).
- **Possible approaches:**
  - **Approach A (Recommended):** Direct 3D XZ physics + Y-rotation migration preserving the signature lurching walk rhythm and stuck-weapon vulnerability window.
- **Dependencies:** `BaseEnemy` (`TODO-3D-033`), `Hitbox` (`TODO-3D-004`), `FlashController` (`TODO-3D-043`), `Assets/Prefabs/Enemies/Drowned.prefab`.
- **Priority:** **High**

---

#### `TODO-3D-038` — Migrate `Shrimp` Ranged AI & Projectile Spawn Orientation to 3D
- **ID:** `TODO-3D-038`
- **Location:** `Assets/Scripts/Enemies/Shrimp.cs` (`direction`, `Update`, `FixedUpdate`, `DetectPlayer`, `Shoot`, `OnTakeDamage`); prefabs `Assets/Prefabs/Enemies/Shimp.prefab`, `Assets/Prefabs/Bubble.prefab`.
- **Current implementation:** Detects player with `Physics2D.OverlapCircle`, checks `Vector2.Distance`, and in `Shoot()` computes `Vector2 shootDirection = ((Vector2)target.position - (Vector2)projectileSpawnPoint.position).normalized;`, instantiates `projectilePrefab` (`Bubble.prefab`), and sets `projectile.transform.rotation = Quaternion.Euler(0f, 0f, angle)`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `Physics2D.OverlapCircle` with `Physics.OverlapSphere`, `Vector2.Distance` with `Vector3.Distance`, and `Vector2 direction` with `Vector3`.
  - *(Strictly Necessary)* In `FixedUpdate()`, smoothly rotate the 3D Shrimp model around Y (`Quaternion.LookRotation(directionXZ, Vector3.up)`) so the 3D model and its `projectileSpawnPoint` mouth/claw socket face the player!
  - *(Strictly Necessary)* In `Shoot()`, compute 3D `Vector3 targetPoint = target.position + Vector3.up * targetChestHeightOffset;` (or keep horizontal XZ `shootDirection = new Vector3(target.position.x - projectileSpawnPoint.position.x, 0f, target.position.z - projectileSpawnPoint.position.z).normalized;` so bubble projectiles always travel parallel to the ground at hittable chest height!) and set `projectile.transform.rotation = Quaternion.LookRotation(shootDirection, Vector3.up);`.
  - *(Strictly Necessary)* Update `OnTakeDamage` override signature to `Vector3`.
- **Possible approaches:**
  - **Approach A (Recommended — Horizontal XZ Projectile Aim at Chest Height, Optional 3D Pitch on Stairs):** Spawn `Bubble.prefab` at chest height (`~0.8m–1.0m` above floor) aimed toward `(target.position + Vector3.up * 0.9f) - projectileSpawnPoint.position` so projectiles hit the player both on flat arenas and on 3D stairs/ramps!
- **Dependencies:** `BaseEnemy` (`TODO-3D-033`), `ProjectileMovement` (`TODO-3D-039`), `PermanentHitbox` (`TODO-3D-005`), `Assets/Prefabs/Enemies/Shimp.prefab`, `Assets/Prefabs/Bubble.prefab`.
- **Priority:** **High**

---

#### `TODO-3D-039` — Migrate `ProjectileMovement` from `Rigidbody2D` (`transform.right`) to 3D `Rigidbody` (`transform.forward`)
- **ID:** `TODO-3D-039`
- **Location:** `Assets/Scripts/Enemies/ProjectileMovement.cs` (`[RequireComponent]`, `rb`, `Awake`, `Start`); prefab `Assets/Prefabs/Bubble.prefab`.
- **Current implementation:** `[RequireComponent(typeof(Rigidbody2D))]`; in `Start()`, assigns `Vector2 direction = transform.right; rb.linearVelocity = direction * speed;`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `[RequireComponent(typeof(Rigidbody2D))]` and `Rigidbody2D rb` with `[RequireComponent(typeof(Rigidbody))]` and 3D `Rigidbody rb` (`rb.useGravity = false;`), and in `Start()` set `rb.linearVelocity = transform.forward * speed;` (matching `Quaternion.LookRotation(shootDirection, Vector3.up)` in `Shrimp.Shoot` `TODO-3D-038`, where `+Z` is forward in Unity 3D!).
  - *(Strictly Necessary — Prefab)* On `Assets/Prefabs/Bubble.prefab`, replace `Rigidbody2D`, `Collider2D`, `SpriteRenderer`, `SortingGroup`, and `Light2D` with a 3D `Rigidbody` (`useGravity = false`), 3D trigger `SphereCollider`, 3D translucent bubble sphere `MeshRenderer` (or 3D particle), and optional 3D Point `Light`.
- **Possible approaches:**
  - **Approach A (Recommended):** Standard 3D `Rigidbody` (`useGravity = false`) with `transform.forward * speed`.
- **Dependencies:** `Shrimp.Shoot` (`TODO-3D-038`), `PermanentHitbox` (`TODO-3D-005`), `CharacterSorting` (`TODO-3D-041` — remove from `Bubble.prefab`), `Assets/Prefabs/Bubble.prefab`.
- **Priority:** **High**

---

#### `TODO-3D-040` — Migrate `KickTrajectoryVisual` to 3D XZ Raycasting & Ground-Aligned Markers
- **ID:** `TODO-3D-040`
- **Location:** `Assets/Scripts/Enemies/KickTrajectoryVisual.cs` (`circlePrefab`, `impactPrefab`, `Draw`); prefabs `Assets/Prefabs/Enemies/Prompts/KickTrajectoryVisual.prefab`, `TrajectoryCircleVisual.prefab`, `TrajectoryImpactVisual.prefab`.
- **Current implementation:** Instantiates a pool of `SpriteRenderer` dotted-line circles (`TrajectoryCircleVisual.prefab`) and an impact indicator (`TrajectoryImpactVisual.prefab`). `Draw(Vector2 origin, Vector2 direction, float maxDistance)` currently exits immediately at line 35 (`return; //TODO: investigate offset by 90 fkng degree`), and below that casts `Physics2D.Raycast(origin, direction, maxDistance, obstacleLayers)` and places `SpriteRenderer` transforms at `origin + direction * currentDistance` (in 2D XY, setting `z = 0`).
- **Required changes:**
  - *(Strictly Necessary if Re-enabled in 3D)* Change `Draw(Vector2 origin, Vector2 direction, float maxDistance)` to `Draw(Vector3 origin, Vector3 direction, float maxDistance)` on the horizontal `XZ` plane, cast `Physics.Raycast(rayOrigin, dirXZ, out RaycastHit hit, maxDistance, obstacleLayers, QueryTriggerInteraction.Ignore)` at waist height (`~0.5m` above floor), and position markers along `origin + dirXZ * currentDistance` lifted slightly above the 3D floor (`+ 0.05f * Vector3.up` to prevent Z-fighting).
  - *(Strictly Necessary — Visuals)* Replace upright XY `SpriteRenderer` prefabs with flat ground-aligned 3D quad `MeshRenderer`s (`Quaternion.Euler(90f, 0f, 0f)` in local space with an unlit transparent URP material), URP `DecalProjector`s (which wrap cleanly over uneven 3D terrain/stairs!), or a ground-parallel `LineRenderer`, then remove the early `return;` once verified.
- **Possible approaches:**
  - **Approach A (Recommended — Ground-Aligned 3D Quads or `LineRenderer`):** Simple flat quads (`Euler(90, 0, 0)`) or a single textured dotted `LineRenderer` (`alignment = LineAlignment.TransformZ` rotated flat on XZ) + impact ring quad oriented along `hit.normal` on walls! Much cleaner and fewer draw calls than 30 individual `SpriteRenderer` GameObjects.
- **Dependencies:** `BaseEnemy.TryDrawKickTrajectory` (`TODO-3D-033`), `PlayerCombat.UpdateNearestEnemy` (`TODO-3D-012`), `KickTrajectoryVisual.prefab`.
- **Priority:** **Low** *(currently disabled via early `return;` in 2D build; re-enable once 3D kick ping-pong physics are active)*.

---

### Subsystem 8: Rendering, 2D Sorting/Scaling Retirement, Lighting & Environment Props

---

#### `TODO-3D-041` — Retire `CharacterSorting` 2D Depth Sorting, Fake Stair Scaling & Negative X-Scale Flipping
- **ID:** `TODO-3D-041`
- **Location:** `Assets/Scripts/CharacterSorting.cs` (entire class); attached to `Player.prefab`, `Bass.prefab`, `Crab.prefab`, `Bubble.prefab` (and `SortingGroup` on `Drowned.prefab`, `Shimp.prefab`, `Pearl.prefab`, `chest.prefab`, `Planks.prefab`, `CutableGrass1..5.prefab`, `weed.prefab`, particle prefabs).
- **Current implementation:**
  1. Dynamically sets `sortingGroup.sortingOrder = -Mathf.RoundToInt(feetPoint.position.y * precision)` every `LateUpdate()` for 2D top-down painter's algorithm sorting.
  2. Uses `OnTriggerEnter2D` / `OnTriggerExit2D` on triggers tagged `"Wall"` (on layer `SortingWalls`) to swap `sortingGroup.sortingLayerName` between `"BehindWalls"` and `"AboveWalls"`.
  3. Interpolates `currentScale` between `StairZone.topScale` (`1.0`) and `StairZone.bottomScale` (`0.7`) to fake perspective shrinking when walking "down" 2D stairs.
  4. Mirrors `visualRoot.localScale.x` by `xSign` (`-1` or `+1`) via `SetFacingDirection(float direction)` to flip 2D sprites left/right.
- **Required changes:**
  - *(Strictly Necessary)* Remove `CharacterSorting` and `SortingGroup` components from all migrated 3D prefabs, remove references to `characterSorting` in `ChargingEnemy` (`TODO-3D-034`) and `Crab` (`TODO-3D-035`), and delete or archive `CharacterSorting.cs` once all 2D test scenes are retired.
  - **Why keeping `CharacterSorting` on 3D models is harmful:** Applying negative `localScale.x` (`xSign = -1`) to a 3D mesh flips its determinant negative, which can invert backface culling/lighting tangents, mirrors asymmetric character designs (e.g., Fisherman holding knife in right hand and lantern in left hand suddenly swaps hands!), and breaks 3D physics colliders if any child colliders live under `visualRoot`. In 3D, Z-buffer depth testing, real Y elevation + perspective projection, and Y-axis rotation replace every feature of `CharacterSorting`.
- **Possible approaches:**
  - **Approach A (Recommended):** Strip `CharacterSorting` and `SortingGroup` prefab-by-prefab as each entity's 2D sprite hierarchy is replaced with its 3D model, then delete `CharacterSorting.cs` and the `"SortingWalls"` layer in the final cleanup phase.
- **Dependencies:** `StairZone` (`TODO-3D-042`), `PlayerController` (`TODO-3D-010`), `ChargingEnemy` (`TODO-3D-034`), `Crab` (`TODO-3D-035`), all character/prop/particle prefabs.
- **Priority:** **High**

---

#### `TODO-3D-042` — Retire `StairZone` Fake-Perspective Scale Triggers
- **ID:** `TODO-3D-042`
- **Location:** `Assets/Scripts/StairZone.cs` (entire class); prefab `Assets/Prefabs/stair.prefab`.
- **Current implementation:** Holds `Transform topPoint`, `Transform bottomPoint`, `topScale = 1f`, and `bottomScale = 0.7f` on a 2D trigger (`stair.prefab`) read by `CharacterSorting.UpdateScale()`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `stair.prefab` 2D fake-scale triggers with actual 3D stair/ramp meshes and sloped `BoxCollider`/`MeshCollider`s (on `Layers.Ground`) connecting lower and upper 3D platforms, and retire `StairZone.cs` together with `CharacterSorting.cs`.
  - *(Gameplay Preservation Note)* Note that `PlayerController` also checks `other.CompareTag("Stairs")` in `OnTriggerEnter2D`/`Exit2D` to multiply movement speed by `0.7f` (`TODO-3D-010`). If that `0.7x` stair slowdown is still desired in 3D beyond natural incline traversal, either wrap 3D stairs in a 3D trigger `BoxCollider` tagged `"Stairs"` or derive speed reduction from the 3D ground surface slope normal (`Vector3.Angle(groundNormal, Vector3.up)`).
- **Possible approaches:**
  - **Approach A (Recommended — Smooth Sloped Ramp Colliders Over Visual 3D Steps):** Build visual 3D stair steps (`MeshRenderer`) covered by an invisible smooth sloped `BoxCollider` ramp on `Layers.Ground`. Standard industry practice for 3D action games—prevents `Rigidbody` `CapsuleCollider`s from snagging or bouncing on individual stair risers!
- **Dependencies:** `CharacterSorting` (`TODO-3D-041`), `PlayerController` (`TODO-3D-010`), `Assets/Prefabs/stair.prefab`.
- **Priority:** **Low**

---

#### `TODO-3D-043` — Generalize `FlashController` from Single `SpriteRenderer` to Multi-Mesh 3D `Renderer[]`
- **ID:** `TODO-3D-043`
- **Location:** `Assets/Scripts/FlashController.cs` (`spriteRenderer`, `Awake`, `SetFlash`); shader `Assets/ShaderGraphs/Flashing.shadergraph`; material `Assets/Materials/SpritesFlashy.mat`.
- **Current implementation:** Caches `spriteRenderer = GetComponentInChildren<SpriteRenderer>()` in `Awake()` and calls `spriteRenderer.GetPropertyBlock(propertyBlock); propertyBlock.SetFloat(FlashAmount, amount); spriteRenderer.SetPropertyBlock(propertyBlock);` (`_FlashAmount`) without null-checking `spriteRenderer` in `SetFlash`!
- **Required changes:**
  - *(Strictly Necessary — Code)* Replace `SpriteRenderer spriteRenderer` with `private Renderer[] renderers;`. In `Awake()`, collect all child `MeshRenderer` and `SkinnedMeshRenderer` components (filtering out `ParticleSystemRenderer`, `TrailRenderer`, and world-space `TMPro` text renderers so damage flashes don't turn blood particles or button prompts solid white!), null-guard safely, and apply `MaterialPropertyBlock` `_FlashAmount` across every renderer in `SetFlash(float amount)`.
  - *(Strictly Necessary — ShaderGraph)* `Assets/ShaderGraphs/Flashing.shadergraph` currently uses `UniversalSpriteLitSubTarget` (URP 2D Sprite Lit), which receives **no 3D lighting or shadows** under `Assets/Settings/3D_Renderer.asset` (`UniversalRendererData`). Create a 3D URP Lit ShaderGraph (e.g., `Flashing3DLit.shadergraph` using `UniversalLitSubTarget`) that blends BaseColor/Emission toward white by `_FlashAmount` (and optionally includes `_Dissolve` / dithered `_Alpha` for `BaseEnemy.FadeOut` `TODO-3D-033`!).
- **Possible approaches:**
  - **Approach A (Recommended — Explicit Optional `[SerializeField] private Renderer[] targetRenderers` with Auto-Fallback):** Allow artists to assign specific body meshes in the Inspector if desired, and if empty in `Awake()`, auto-populate `GetComponentsInChildren<Renderer>(true).Where(r => r is MeshRenderer or SkinnedMeshRenderer && !r.TryGetComponent<TMP_Text>(out _)).ToArray()`.
- **Dependencies:** `EntityStatus`, `ColumnsFlash` (`TODO-3D-044`), `CuttableGrass` (`TODO-3D-045`), `ChargingEnemy` (`TODO-3D-034`), `Drowned` (`TODO-3D-037`), `Assets/ShaderGraphs/Flashing.shadergraph`, `Assets/Materials/SpritesFlashy.mat`.
- **Priority:** **High** *(without this fix, hitting any 3D enemy or column throws `NullReferenceException` in `FlashController.SetFlash`!)*.

---

#### `TODO-3D-044` — Migrate `ColumnsFlash` from URP 2D `Light2D` to 3D `Light` Sources
- **ID:** `TODO-3D-044`
- **Location:** `Assets/Scripts/ColumnsFlash.cs` (`lights`, `Awake`, `SmoothFlashLightsRoutine`, `SetLightsIntensity`); 3D asset `Assets/3DModels/Column1.fbx`.
- **Current implementation:** Holds `[SerializeField] private List<FlashController> columns` and `[SerializeField] private List<Light2D> lights` (`UnityEngine.Rendering.Universal.Light2D`). `FlashAll()` triggers `column.FlashOnce(duration, brightness)` on each `FlashController` and runs `SmoothFlashLightsRoutine()` fading each `Light2D` from current intensity up to `peakLightIntensity` (`2f`) over `fadeInDuration` (`0.05s`) and back down to `0f` (and `enabled = false`) over `fadeOutDuration` (`0.25s`).
- **Required changes:**
  - *(Strictly Necessary)* Replace `List<Light2D> lights` (and `Light2D` loop variables in `Awake`, `SmoothFlashLightsRoutine`, and `SetLightsIntensity`) with 3D `UnityEngine.Light` (`List<Light> lights`), and remove `using UnityEngine.Rendering.Universal;`.
  - *(Strictly Necessary — 3D Asset & URP Setup)* Attach 3D Point `Light`s (or Spot `Light`s) and `FlashController` components to the 3D arena column prefabs built from `Assets/3DModels/Column1.fbx`. Recalibrate `peakLightIntensity` for 3D linear light falloff (`GraphicsSettings.m_LightsUseLinearIntensity: 1`), and verify `m_AdditionalLightsPerObjectLimit` in `Assets/Settings/3D.asset` (currently `4` per object under Forward rendering; switching `3D_Renderer.asset` `m_RenderingMode` from `Forward` (`0`) to **`Forward+` (`2`)** is strongly recommended if more than 4 columns flash simultaneously on the arena floor mesh!).
- **Possible approaches:**
  - **Approach A (Recommended — 3D `Light` + `Forward+` Rendering in `3D_Renderer.asset`):** Direct `Light2D` -> `Light` replacement in `ColumnsFlash.cs`, paired with enabling **Forward+** in `Assets/Settings/3D_Renderer.asset` so all flashing arena columns + the player's lantern Point Light can illuminate the 3D arena floor simultaneously without per-object 4-light popping/culling!
- **Dependencies:** `FlashController` (`TODO-3D-043`), `Assets/3DModels/Column1.fbx`, `Assets/Settings/3D.asset`, `Assets/Settings/3D_Renderer.asset`.
- **Priority:** **Medium**

---

#### `TODO-3D-045` — Migrate `CuttableGrass` from 2D Sprite Swap to 3D Uncut/Cut Foliage Meshes
- **ID:** `TODO-3D-045`
- **Location:** `Assets/Scripts/CuttableGrass.cs` (`spriteRenderer`, `cutSprite`, `originalSprite`, `Awake`, `OnTakeDamage`, `Cut`, `ResetGrass`); prefabs `Assets/Prefabs/CutableGrass1.prefab`–`CutableGrass5.prefab`, `cutGrass1.prefab`–`cutGrass3.prefab`; shader `Assets/ShaderGraphs/SeaWeedLit.shadergraph`.
- **Current implementation:** Subclass of `Hitable`. Caches `originalSprite = spriteRenderer.sprite`, swaps `spriteRenderer.sprite = cutSprite` when hit (`OnTakeDamage(Vector2, ...)` -> `Cut()`), spawns `ParticleSystem cutParticles`, triggers `flashController.FlashOnce(...)`, and restores `originalSprite` when `RestSpotManager` calls `ResetGrass()`. Prefabs `CutableGrass1..5.prefab` currently use `Rigidbody2D`, `Collider2D`, `SpriteRenderer`, and `SortingGroup`, with material `cutableGrass.mat` (`SeaWeedLit.shadergraph`, `UniversalSpriteLitSubTarget`).
- **Required changes:**
  - *(Strictly Necessary)* Update `OnTakeDamage` signature from `Vector2 damageDirection` to `Vector3 damageDirection` (`TODO-3D-003`).
  - *(Strictly Necessary)* Replace `SpriteRenderer` + `Sprite cutSprite` with 3D mesh state swapping: e.g., `[SerializeField] private GameObject uncutVisuals; [SerializeField] private GameObject cutVisuals;` (or `MeshFilter` + `Mesh cutMesh`), toggling `uncutVisuals.SetActive(false); cutVisuals.SetActive(true);` in `Cut()` and reversing in `ResetGrass()`, while also disabling the 3D `Collider` once cut (`isCut = true`) and re-enabling in `ResetGrass()`.
  - *(Strictly Necessary — Shader, Prefabs & Particles)* Port `SeaWeedLit.shadergraph` from `UniversalSpriteLitSubTarget` to 3D `UniversalLitSubTarget` (preserving vertex underwater wave sway and `_FlashAmount`), replace 2D physics/sorting on `CutableGrass1..5.prefab` with a 3D trigger `CapsuleCollider`/`BoxCollider` (on `Layers.Hitboxes` or `Default`), and switch `CollisionModule` on `cutGrass1..3.prefab` from 2D (`collisionMode: 1`) to 3D (`collisionMode: 0`).
- **Possible approaches:**
  - **Approach A (Recommended — Uncut/Cut Child 3D Mesh GameObjects):** Toggling `uncutMeshObject` and `cutStumpMeshObject` allows artists to use multi-material or crossed-card 3D kelp/seaweed clusters without being restricted to a single `MeshFilter`.
- **Dependencies:** `Hitable` (`TODO-3D-003`), `FlashController` (`TODO-3D-043`), `RestSpotManager`, `Assets/ShaderGraphs/SeaWeedLit.shadergraph`, `CutableGrass1..5.prefab`, `cutGrass1..3.prefab`.
- **Priority:** **Low**

---

#### `TODO-3D-046` — Replace `Light2D` in `UpgradePointObtainedNotification` with 3D `Light` or HUD Glow
- **ID:** `TODO-3D-046`
- **Location:** `Assets/Scripts/Scene/ScriptedObjects/UpgradePointObtainedNotification.cs` (`[SerializeField] private Light2D light`, `Animation`); prefab `Assets/Prefabs/Overlay/MusicChangeTrigger.prefab`.
- **Current implementation:** Coroutine `Animation()` enables `Light2D light` and `GameObject notificationObject`, plays `upgradePointObtainedSound`, ramps `light.intensity` from `0f` to `5f` over `fadeDuration`, then back from `5f` to `0f`, and disables both objects.
- **Required changes:**
  - *(Strictly Necessary)* Replace `UnityEngine.Rendering.Universal.Light2D light` (note: also rename field from `light` to `notificationLight` to avoid hiding inherited `Component.light` obsolete property warning!) with either a 3D `UnityEngine.Light` (Point Light) if keeping a 3D world-space glow around the player/shrine, or a UI `CanvasGroup.alpha` / `Image` glow if `notificationObject` is purely a screen-space HUD banner.
- **Possible approaches:**
  - **Approach A (Recommended):** Replace `Light2D` with a 3D Point `Light` (if positioned in world space at the dialogue shrine) or `CanvasGroup` alpha fade (if purely HUD notification), removing `UnityEngine.Rendering.Universal`.
- **Dependencies:** `DialogueWithUpgradePointTrigger`, `Assets/Prefabs/Overlay/MusicChangeTrigger.prefab`, `Assets/Settings/3D_Renderer.asset`.
- **Priority:** **Low**

---

### Subsystem 9: Rest Spots, Scene Triggers, World-Space UI & Audio Integration

---

#### `TODO-3D-047` — Fix `RestSpotManager.RespawnPlayer` Vertical `+ Vector3.up` Spawn Offset & 3D Camera Snap
- **ID:** `TODO-3D-047`
- **Location:** `Assets/Scripts/RestSpots/RestSpotManager.cs` (`RespawnPlayer`); class `Assets/Scripts/RestSpots/RestSpot.cs`; prefab `Assets/Prefabs/RestSpot.prefab`.
- **Current implementation:** `RespawnPlayer()` teleports the player to `lastRestSpot.transform.position + Vector3.up;` and calls `playerComponents.cameraController.SetPosition(lastRestSpot.transform.position);`.
- **Required changes:**
  - *(Strictly Necessary)* In 2D XY, `+ Vector3.up` (`(0, +1, 0)`) placed the respawned player 1 unit "north" beside the rest spot on the ground plane. In 3D, `Vector3.up` is **vertical height (`+Y`)**, so `lastRestSpot.transform.position + Vector3.up` drops the player 1 meter in mid-air directly onto the top of the 3D rest-spot prop collider! Replace with a dedicated `Transform spawnPoint` on `RestSpot` (or horizontal `XZ` offset such as `lastRestSpot.transform.position + lastRestSpot.transform.forward * 1.5f`).
  - *(Strictly Necessary)* Zero out the player's 3D `Rigidbody.linearVelocity` and `angularVelocity` on respawn (preventing residual death knockback from sliding the respawned player), and pass the full `Vector3` spawn position into `playerComponents.cameraController.SetPosition(Vector3)` (`TODO-3D-007`).
- **Possible approaches:**
  - **Approach A (Recommended — Serialized `Transform spawnPoint` on `RestSpot`):** Add `[SerializeField] public Transform spawnPoint;` on `RestSpot` (falling back to `transform.position + transform.forward * 1.5f` if null) so level designers can orient exact safe 3D respawn positions and facing directions per checkpoint!
- **Dependencies:** `RestSpot`, `Assets/Prefabs/RestSpot.prefab`, `CameraController` (`TODO-3D-007`), `PlayerController` (`TODO-3D-010`).
- **Priority:** **High**

---

#### `TODO-3D-048` — Migrate `CrabHpBarTrigger` from `OnTriggerEnter2D` to 3D `OnTriggerEnter`
- **ID:** `TODO-3D-048`
- **Location:** `Assets/Scripts/Enemies/CrabStuff/CrabHpBarTrigger.cs` (`OnTriggerEnter2D`); prefab `Assets/Prefabs/Overlay/BossHealthBarTrigger.prefab` / `BossHealthBarTrigger Variant.prefab`.
- **Current implementation:** Implements `OnTriggerEnter2D(Collider2D other)` checking `other.tag == "Player" && !crabHealthBar.crab.IsDead` to activate `CrabHealthBar`, update checkpoint via `RestSpotManager.Instance.SetRestSpot(newRestSpot)`, and activate the arena gate `blockingObject`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `OnTriggerEnter2D(Collider2D other)` with `OnTriggerEnter(Collider other)` (using `other.CompareTag("Player")`), replace the `Collider2D` on `BossHealthBarTrigger.prefab` with a 3D `BoxCollider` (`isTrigger = true`) tall enough to span the 3D arena entrance, and ensure `blockingObject` uses a 3D `BoxCollider` on `Layers.Walls` so the player cannot walk out of the 3D boss arena during the fight.
  - *(Optional Cleanup)* Consolidate `CrabHpBarTrigger` and the nearly identical `CrabHealthbarTrigger` (`TODO-3D-051`) into one component (making `newRestSpot` optional via `if (newRestSpot != null)`).
- **Possible approaches:**
  - **Approach A (Recommended):** Direct `OnTriggerEnter(Collider)` migration + 3D `BoxCollider` trigger volume; optionally merge `CrabHealthbarTrigger` into `CrabHpBarTrigger`.
- **Dependencies:** `CrabHealthBar`, `Crab` (`TODO-3D-035`), `RestSpotManager`, `CrabHealthbarTrigger` (`TODO-3D-051`), `BossHealthBarTrigger.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-049` — Migrate `ScriptedEnemyActionTrigger` from `OnTriggerEnter2D` to 3D `OnTriggerEnter`
- **ID:** `TODO-3D-049`
- **Location:** `Assets/Scripts/Enemies/Scripted/ScriptedEnemyActionTrigger.cs` (`OnTriggerEnter2D`).
- **Current implementation:** Implements `OnTriggerEnter2D(Collider2D other)` checking `other.gameObject.TryGetComponent(out PlayerController player)` to fire `OnTriggerActivated` (subscribed to by `BassScripted`) and optionally destroy itself (`IsOneTime`).
- **Required changes:**
  - *(Strictly Necessary)* Replace `OnTriggerEnter2D(Collider2D other)` with `OnTriggerEnter(Collider other)`, check `other.GetComponentInParent<PlayerController>() != null` (safe for multi-collider 3D player setups), and replace the 2D trigger collider in tutorial scenes with a 3D `BoxCollider` (`isTrigger = true`).
- **Possible approaches:**
  - **Approach A (Recommended):** Standard 3D `BoxCollider` (`isTrigger = true`) + `OnTriggerEnter(Collider)` with `GetComponentInParent<PlayerController>()`.
- **Dependencies:** `BassScripted`, `ChargingEnemy` (`TODO-3D-034`), `PlayerController` (`TODO-3D-010`).
- **Priority:** **Medium**

---

#### `TODO-3D-050` — Migrate `ComicAppearTrigger` from `OnTriggerEnter2D` to 3D `OnTriggerEnter`
- **ID:** `TODO-3D-050`
- **Location:** `Assets/Scripts/Scene/ComicAppearTrigger.cs` (`OnTriggerEnter2D`); prefab `Assets/Prefabs/Overlay/BossFightComic.prefab`.
- **Current implementation:** Implements `OnTriggerEnter2D(Collider2D collision)` checking `!isUsed && collision.tag == "Player"` to start `comicSequence.Play()`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `OnTriggerEnter2D(Collider2D collision)` with `OnTriggerEnter(Collider collision)` (using `collision.CompareTag("Player")`) and replace the 2D trigger collider with a 3D `BoxCollider` (`isTrigger = true`).
- **Possible approaches:**
  - **Approach A (Recommended):** Direct `OnTriggerEnter(Collider)` + 3D `BoxCollider` trigger migration.
- **Dependencies:** `ComicSequence`, `PlayerController` (`TODO-3D-010`), `BossFightComic.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-051` — Migrate `CrabHealthbarTrigger` from `OnTriggerEnter2D` to 3D `OnTriggerEnter`
- **ID:** `TODO-3D-051`
- **Location:** `Assets/Scripts/Scene/CrabHealthbarTrigger.cs` (`OnTriggerEnter2D`); prefab `Assets/Prefabs/Overlay/BossHealthBarTrigger.prefab`.
- **Current implementation:** Implements `OnTriggerEnter2D(Collider2D other)` checking `other.tag == "Player"` to enable `CrabHealthBar` and `blockingObject` (duplicate of `CrabHpBarTrigger` without `newRestSpot`).
- **Required changes:**
  - *(Strictly Necessary)* Replace `OnTriggerEnter2D(Collider2D other)` with `OnTriggerEnter(Collider other)` (using `other.CompareTag("Player")` and null-checking `blockingObject`), backed by a 3D `BoxCollider` trigger, and ensure `blockingObject` has a 3D wall `Collider`.
  - *(Optional Cleanup)* Merge with `CrabHpBarTrigger` (`TODO-3D-048`) to remove duplicate boss-arena trigger scripts.
- **Possible approaches:**
  - **Approach A (Recommended):** Migrate to `OnTriggerEnter(Collider)` now so existing prefab references keep working, then optionally unify with `CrabHpBarTrigger`.
- **Dependencies:** `CrabHealthBar`, `Crab` (`TODO-3D-035`), `CrabHpBarTrigger` (`TODO-3D-048`), `BossHealthBarTrigger.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-052` — Migrate `DialogueTrigger` from `OnTriggerEnter2D` to 3D `OnTriggerEnter`
- **ID:** `TODO-3D-052`
- **Location:** `Assets/Scripts/Scene/DialogueTrigger.cs` (`OnTriggerEnter2D`); subclass `Assets/Scripts/Scene/DialogueWithUpgradePointTrigger.cs`; prefab `Assets/Prefabs/Overlay/MusicChangeTrigger.prefab`.
- **Current implementation:** Base trigger class implementing `OnTriggerEnter2D(Collider2D other)` (`!isUsed && other.tag == "Player"`) to launch `DialogueManager.Instance.StartDialogue(dialogue)` and invoke virtual `SpecialAction()` (overridden by `DialogueWithUpgradePointTrigger` to award an upgrade point after dialogue ends; note also that base `DialogueTrigger.SpecialAction()` currently throws `NotImplementedException()`, so standalone `DialogueTrigger` instances require `SpecialAction()` to be a virtual no-op `{}` if used directly!).
- **Required changes:**
  - *(Strictly Necessary)* Replace `OnTriggerEnter2D(Collider2D other)` with `OnTriggerEnter(Collider other)` (`other.CompareTag("Player")`) and replace 2D trigger colliders on dialogue trigger GameObjects/prefabs with 3D `BoxCollider` (`isTrigger = true`) volumes.
  - *(Recommended Defensive Fix)* Change `protected virtual void SpecialAction()` body from `throw new NotImplementedException();` to `{ }` so non-subclassed `DialogueTrigger` zones do not throw at runtime.
- **Possible approaches:**
  - **Approach A (Recommended):** Direct `OnTriggerEnter(Collider)` migration + empty virtual `SpecialAction()` default.
- **Dependencies:** `DialogueManager`, `DialogueWithUpgradePointTrigger`, `UpgradePointObtainedNotification` (`TODO-3D-046`), `Assets/Prefabs/Overlay/MusicChangeTrigger.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-053` — Migrate `ITriggerable` Interface Parameter from `Collider2D` to 3D `Collider`
- **ID:** `TODO-3D-053`
- **Location:** `Assets/Scripts/Scene/ITriggerable.cs` (`Trigger`).
- **Current implementation:** Declares `public void Trigger(Collider2D other);`.
- **Required changes:**
  - *(Strictly Necessary)* Change signature to `public void Trigger(Collider other);` to accept 3D trigger collider events from `EventTrigger` (`TODO-3D-055`).
- **Possible approaches:**
  - **Approach A (Recommended):** Update `ITriggerable`, `TriggerableObject` (`TODO-3D-054`), `EventTrigger` (`TODO-3D-055`), and `FallingShip` (`TODO-3D-056`) together.
  - **Approach B (Physics-Agnostic `GameObject` Parameter):** Change signature to `Trigger(GameObject activator)` so `ITriggerable` never depends on physics dimension types again.
- **Dependencies:** `TriggerableObject` (`TODO-3D-054`), `EventTrigger` (`TODO-3D-055`), `FallingShip` (`TODO-3D-056`).
- **Priority:** **Medium**

---

#### `TODO-3D-054` — Migrate `TriggerableObject` Abstract Parameter from `Collider2D` to 3D `Collider`
- **ID:** `TODO-3D-054`
- **Location:** `Assets/Scripts/Scene/ScriptedObjects/TriggerableObject.cs` (`Scene.ScriptedObjects.TriggerableObject.Trigger`).
- **Current implementation:** Abstract MonoBehaviour implementing `ITriggerable` with `public abstract void Trigger(Collider2D other);`.
- **Required changes:**
  - *(Strictly Necessary)* Change signature to `public abstract void Trigger(Collider other);` (or `GameObject activator` if adopting physics-agnostic Approach B in `TODO-3D-053`).
- **Possible approaches:**
  - **Approach A (Recommended):** Update to `Collider other` in lockstep with `ITriggerable`, `EventTrigger`, and `FallingShip`.
- **Dependencies:** `ITriggerable` (`TODO-3D-053`), `EventTrigger` (`TODO-3D-055`), `FallingShip` (`TODO-3D-056`).
- **Priority:** **Medium**

---

#### `TODO-3D-055` — Migrate `EventTrigger` from `OnTriggerEnter2D` to 3D `OnTriggerEnter`
- **ID:** `TODO-3D-055`
- **Location:** `Assets/Scripts/Scene/EventTrigger.cs` (`OnTriggerEnter2D`).
- **Current implementation:** Forwards `OnTriggerEnter2D(Collider2D collision)` directly to `objectToTrigger.Trigger(collision);`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `OnTriggerEnter2D(Collider2D collision)` with `OnTriggerEnter(Collider collision)` (filtering for `collision.CompareTag("Player")` if only the player should trigger scripted set-pieces like `FallingShip`!) and replace the trigger object's `Collider2D` with a 3D `BoxCollider` (`isTrigger = true`).
- **Possible approaches:**
  - **Approach A (Recommended):** Direct `OnTriggerEnter(Collider)` migration + player tag filter (`[SerializeField] private bool playerOnly = true;`) so stray enemy colliders or pearls cannot accidentally drop the `FallingShip` early.
- **Dependencies:** `ITriggerable` (`TODO-3D-053`), `TriggerableObject` (`TODO-3D-054`), `FallingShip` (`TODO-3D-056`).
- **Priority:** **Medium**

---

#### `TODO-3D-056` — Migrate `FallingShip.Trigger` to 3D `Collider` & 3D Ship Set-Piece Assets
- **ID:** `TODO-3D-056`
- **Location:** `Assets/Scripts/Scene/ScriptedObjects/FallingShip.cs` (`Trigger`); prefab `Assets/Prefabs/Scene/FallingShip.prefab`; controller `Assets/Sprites/Boat Fall Animation/FallingBoat.controller`.
- **Current implementation:** Overrides `Trigger(Collider2D other)` to play `"StartedFall"` on `Animator anim`, update checkpoint via `RestSpotManager.Instance.SetRestSpot(newRestSpot)`, and play `boatFallSound` after `soundDelay = 3f`. `FallingShip.prefab` uses `SpriteRenderer`, `Collider2D`, and a 2D sprite frame sequence (`FallingBoat.controller`).
- **Required changes:**
  - *(Strictly Necessary — Code)* Update signature to `public override void Trigger(Collider other)` (and check `if (!other.CompareTag("Player")) return;` so only the player triggers the ship crash).
  - *(Strictly Necessary — Prefab & Visuals)* Replace the 2D `SpriteRenderer`, `Collider2D`, and 2D sprite-swap animation on `FallingShip.prefab` with a 3D sunken-ship mesh, a 3D transform/skeletal descent animation along the vertical **+Y to ground Y** axis (with dust/bubble 3D particle bursts on impact!), and a 3D blocking `BoxCollider`/`MeshCollider` on `Layers.Walls` once landed so it physically blocks backtracking just as in 2D.
- **Possible approaches:**
  - **Approach A (Recommended):** Keep `FallingShip.cs` Animator-driven (`"StartedFall"` trigger), authoring a 3D `AnimationClip` (or Unity `Timeline`) that drops the 3D ship model from above the underwater canopy into the 3D corridor and enables its 3D wall collider + camera shake on impact.
- **Dependencies:** `TriggerableObject` (`TODO-3D-054`), `EventTrigger` (`TODO-3D-055`), `RestSpotManager`, `Assets/Prefabs/Scene/FallingShip.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-057` — Migrate `MusicChangeTrigger` from `OnTriggerEnter2D` to 3D `OnTriggerEnter`
- **ID:** `TODO-3D-057`
- **Location:** `Assets/Scripts/Scene/MusicChangeTrigger.cs` (`OnTriggerEnter2D`); prefabs `Assets/Prefabs/Scene/MusicTriggers/MusicChangeTrigger.prefab`, `Assets/Prefabs/Overlay/MusicChangeTrigger.prefab`.
- **Current implementation:** Implements `OnTriggerEnter2D(Collider2D collision)` checking `collision.gameObject.CompareTag("Player")` to fade out the current FMOD music instance and start `EventReference music` on `EnvironmentDirector.Instance`. Both music trigger prefabs currently attach `Rigidbody2D` and `Collider2D`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `OnTriggerEnter2D(Collider2D collision)` with `OnTriggerEnter(Collider collision)` and replace `Rigidbody2D` + `Collider2D` on both `MusicChangeTrigger.prefab` assets with a 3D `BoxCollider` (`isTrigger = true`; no `Rigidbody` needed on static triggers since `Player` has a 3D `Rigidbody`).
- **Possible approaches:**
  - **Approach A (Recommended):** Direct `OnTriggerEnter(Collider)` + 3D `BoxCollider` trigger volume spanning corridor width and height.
- **Dependencies:** `EnvironmentDirector`, `PlayerController` (`TODO-3D-010`), `MusicChangeTrigger.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-058` — Migrate `ParameterChangeTrigger` from `OnTriggerEnter2D` to 3D `OnTriggerEnter`
- **ID:** `TODO-3D-058`
- **Location:** `Assets/Scripts/Scene/ParameterChangeTrigger.cs` (`OnTriggerEnter2D`); prefab `Assets/Prefabs/Scene/MusicTriggers/MusicParameterChangeTrigger.prefab`.
- **Current implementation:** Implements `OnTriggerEnter2D(Collider2D other)` checking `other.CompareTag("Player")` to call `currentMusic.setParameterByName(parameter, value)` on `EnvironmentDirector.Instance.GetCurrentMusic()`. Prefab uses `Rigidbody2D` + `Collider2D`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `OnTriggerEnter2D(Collider2D other)` with `OnTriggerEnter(Collider other)` and replace `Rigidbody2D` + `Collider2D` on `MusicParameterChangeTrigger.prefab` with a 3D `BoxCollider` (`isTrigger = true`).
- **Possible approaches:**
  - **Approach A (Recommended):** Direct `OnTriggerEnter(Collider)` + 3D `BoxCollider` trigger migration.
- **Dependencies:** `EnvironmentDirector`, `PlayerController` (`TODO-3D-010`), `MusicParameterChangeTrigger.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-059` — Migrate `IntensityMonitor` Dynamic Combat-Music Detection to 3D Triggers
- **ID:** `TODO-3D-059`
- **Location:** `Assets/Scripts/Scene/Intensity/IntensityMonitor.cs` (`Intensity`, `OnTriggerEnter2D`, `OnTriggerExit2D`); prefabs `Assets/Prefabs/Player.prefab` (`IntensityMonitor` child), `Assets/Prefabs/Scene/Intensity/ArenaIntensityEmitter.prefab`.
- **Current implementation:** Attached to the `IntensityMonitor` child GameObject (Layer 10 `IgnoreHits`) on `Player.prefab` with a large 2D circle trigger collider. Uses `OnTriggerEnter2D(Collider2D)` and `OnTriggerExit2D(Collider2D)` (`other.TryGetComponent(out IIntensityEmitter intensityEmitter)`) to track nearby live `BaseEnemy` instances and `ArenaStaticIntensityEmitter` zones (`ArenaIntensityEmitter.prefab`), driving FMOD's `"Intensity"` music parameter via `EnvironmentDirector`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `OnTriggerEnter2D(Collider2D)` / `OnTriggerExit2D(Collider2D)` with `OnTriggerEnter(Collider)` / `OnTriggerExit(Collider)`, resolving `other.GetComponentInParent<IIntensityEmitter>()` (since 3D enemy colliders may live on child objects; use reference counting or check `BaseEnemy.IsDead` inside `Intensity` getter and prune destroyed/null Unity objects from `emitters`!).
  - *(Strictly Necessary — Prefabs)* Replace the `CircleCollider2D` on `Player.prefab -> IntensityMonitor` with a 3D `SphereCollider` (`isTrigger = true`, matching the 2D detection radius), and replace `Rigidbody2D` + `Collider2D` on `ArenaIntensityEmitter.prefab` with a kinematic 3D `Rigidbody` (or rely on `Player`'s `Rigidbody`) + 3D `BoxCollider`/`SphereCollider` (`isTrigger = true`). Also ensure `DynamicsManager.asset` does **not** disable collisions between `IgnoreHits` (Layer 10) and `Enemy` (Layer 13) / `Default` (Layer 0), otherwise `IntensityMonitor` won't receive trigger events!
- **Possible approaches:**
  - **Approach A (Recommended — 3D `SphereCollider` Trigger + Null/Dead Emitter Filtering):** Keep the reactive trigger design, use `GetComponentInParent<IIntensityEmitter>()`, and ignore emitters where `(emitter as BaseEnemy)?.IsDead == true` inside the `Intensity` property so killed enemies immediately drop combat music intensity even after their hurtbox colliders are disabled in `BaseEnemy.Die()`! *(Bonus bug fix: in 2D, disabling `hurtbox` in `Die()` vs `FadeOut` could occasionally leave dead emitters registered if `OnTriggerExit` didn't fire cleanly.)*
- **Dependencies:** `EnvironmentDirector`, `IIntensityEmitter`, `BaseEnemy` (`TODO-3D-033`), `ArenaStaticIntensityEmitter`, `Assets/Prefabs/Player.prefab`, `Assets/Prefabs/Scene/Intensity/ArenaIntensityEmitter.prefab`, `ProjectSettings/DynamicsManager.asset` (`TODO-3D-001`).
- **Priority:** **Medium**

---

#### `TODO-3D-060` — Migrate `CollisionPopupTrigger` Tutorial Volumes to 3D `OnTriggerEnter`
- **ID:** `TODO-3D-060`
- **Location:** `Assets/Scripts/Scene/Popups/PopupTriggers/CollisionPopupTrigger.cs` (`OnTriggerEnter2D`); prefabs `Assets/Prefabs/Scene/Popups/Triggers/ArmoredPopupTrigger.prefab`, `EnemyPopupTrigger.prefab`, `FishingRodPopupTrigger.prefab`, `LanternPopupTrigger.prefab`.
- **Current implementation:** Subclass of `PopupTrigger` calling `ShowPopup()` inside `OnTriggerEnter2D(Collider2D other)` when `other.gameObject.CompareTag("Player")`.
- **Required changes:**
  - *(Strictly Necessary)* Replace `OnTriggerEnter2D(Collider2D other)` with `OnTriggerEnter(Collider other)` and replace `Collider2D` on all four popup trigger prefabs with 3D `BoxCollider` (`isTrigger = true`) volumes.
- **Possible approaches:**
  - **Approach A (Recommended):** Direct `OnTriggerEnter(Collider)` + 3D `BoxCollider` trigger migration across all tutorial popup trigger prefabs.
- **Dependencies:** `PopupTrigger`, `PopupManager`, `PlayerController` (`TODO-3D-010`), `Assets/Prefabs/Scene/Popups/Triggers/*.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-061` — Migrate `ConditionalRodCollisionPopupTrigger` to 3D `OnTriggerEnter`
- **ID:** `TODO-3D-061`
- **Location:** `Assets/Scripts/Scene/Popups/PopupTriggers/ConditionalRodCollisionPopupTrigger.cs` (`OnTriggerEnter2D`); prefabs `Assets/Prefabs/Scene/Popups/Triggers/OpenDoorPopuptrigger.prefab` / `FishingRodPopupTrigger.prefab`.
- **Current implementation:** Subclass of `PopupTrigger` calling `ShowPopup()` in `OnTriggerEnter2D(Collider2D other)` when `other.gameObject.CompareTag("Player")` and `playerCombat.hasFishingRod` is true.
- **Required changes:**
  - *(Strictly Necessary)* Replace `OnTriggerEnter2D(Collider2D other)` with `OnTriggerEnter(Collider other)` and replace 2D trigger colliders on instances/prefabs with 3D `BoxCollider` (`isTrigger = true`) volumes.
- **Possible approaches:**
  - **Approach A (Recommended):** Direct `OnTriggerEnter(Collider)` + 3D `BoxCollider` trigger migration.
- **Dependencies:** `PopupTrigger`, `PopupManager`, `PlayerCombat` (`TODO-3D-012`).
- **Priority:** **Medium**

---

#### `TODO-3D-062` — Migrate `TrigerDialogueActivator` End-Game Trigger to 3D `OnTriggerEnter`
- **ID:** `TODO-3D-062`
- **Location:** `Assets/Scripts/Menus/Dialogue/TrigerDialogueActivator.cs` (`OnTriggerEnter2D`); prefab `Assets/Prefabs/Overlay/EndGameDoor.prefab`.
- **Current implementation:** Implements `OnTriggerEnter2D(Collider2D collision)` checking `collision.CompareTag("Player")` to start `dialogueManager.StartDialogue(textAsset)` and transition to `toBeContinuedObject` (`GameState.Paused`) on completion.
- **Required changes:**
  - *(Strictly Necessary)* Replace `OnTriggerEnter2D(Collider2D collision)` with `OnTriggerEnter(Collider collision)` (plus a one-time `isUsed` guard so re-entering cannot double-subscribe `EndGame`) and replace `Collider2D` on `EndGameDoor.prefab` with a 3D `BoxCollider` (`isTrigger = true`).
- **Possible approaches:**
  - **Approach A (Recommended):** Direct `OnTriggerEnter(Collider)` + 3D `BoxCollider` trigger migration.
- **Dependencies:** `DialogueManager`, `GameManager`, `Assets/Prefabs/Overlay/EndGameDoor.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-063` — Replace 2D X-Flip Compensation in `InputPromptVisual` with 3D Camera Billboarding
- **ID:** `TODO-3D-063`
- **Location:** `Assets/Scripts/Player/Prompts/InputPromptVisual.cs` (`UpdateFlip`, `LateUpdate`); prefabs `Assets/Prefabs/Enemies/Prompts/KickPromptCanvas.prefab`, `Assets/Prefabs/Scene/Interactive/InteractPromptCanvas.prefab`, `Assets/Prefabs/RestSpot.prefab`.
- **Current implementation:** Drives floating world-space button prompts (`E` / `Cross` / `A` to interact, `Space` / `L2` / `LT` to kick stunned enemies). `UpdateFlip()` walks up `transform.parent` multiplying `-1f` into `localScale.x` whenever a parent has `localScale.x < 0` (which happened in 2D when `CharacterSorting` mirrored an enemy sprite). Both prompt prefabs are World-Space Canvases (`m_RenderMode: 2`) using 2D `SortingLayer` `worldui` (`793565911`).
- **Required changes:**
  - *(Strictly Necessary)* In 3D, parent enemies (`BaseEnemy` subclasses) rotate `0°..360°` around the **Y axis** rather than flipping `localScale.x` negative! Without camera billboarding, a child `KickPromptCanvas` rotates edge-on or backwards (`180°` reversed!) whenever a stunned 3D enemy faces away from or sideways to the camera, and an un-rotated `InteractPromptCanvas` in the XY plane appears tilted relative to the angled 3D camera.
  - *(Strictly Necessary)* Add a `LateUpdate()` method (when `isShown` is true) setting `transform.rotation = mainCamera.transform.rotation;` (caching `Camera.main`) and remove `UpdateFlip()` once `CharacterSorting` negative X-scaling is retired (`TODO-3D-041`).
  - *(Recommended Rendering Fix)* Because 2D `SortingLayer` `worldui` does not override the 3D Z-buffer of opaque 3D walls/characters, either position prompts cleanly above the 3D collider top (`+Vector3.up * promptHeight`) or assign a UI overlay material (`unity_GUIZTestMode = Always`) so button prompts never clip inside 3D enemy meshes! *(Note: Apply the same billboarding component to `Player.prefab -> HealWhenLowPrompt` and `RestSpot.prefab -> EndRestPromptCanvas`.)*
- **Possible approaches:**
  - **Approach A (Recommended — Camera-Aligned World-Space Billboard in `LateUpdate`):** `transform.rotation = mainCamera.transform.rotation;` keeps world-space diegetic sizing while guaranteeing crisp, upright readability from any 3D camera pitch/yaw.
  - **Approach B (Screen-Space HUD Floating Tracker):** Move prompts onto the main Screen-Space Overlay HUD Canvas and update `rectTransform.position = mainCamera.WorldToScreenPoint(worldAnchor.position)` each `LateUpdate`. Guarantees zero 3D geometry clipping and constant pixel crispness regardless of 3D perspective distance.
- **Dependencies:** `BaseEnemy` (`TODO-3D-033`), `InteractiveBase`, `RestSpot`, `CharacterSorting` (`TODO-3D-041`), `KickPromptCanvas.prefab`, `InteractPromptCanvas.prefab`, `RestSpot.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-064` — Migrate `UpgradeMenu` from XY World-Space `TMPro.TextMeshPro` to 3D-Safe Screen-Space or Billboarded UI
- **ID:** `TODO-3D-064`
- **Location:** `Assets/Scripts/Menus/Upgrades/UpgradeMenu.cs` (`feedbackText`, `nameAndPriceText`, `numberOfUpgradePointsText`); prefab `Assets/Prefabs/Menus/UpgradeMenu/UpgradeMenu.prefab`.
- **Current implementation:** `UpgradeMenu.prefab` is a World-Space Canvas (`m_RenderMode: 2`) placed in the 2D XY world next to a `RestSpot`, combining `UnityEngine.UI.Image` (`UpgradeBox`) with **six** 3D world-space `TMPro.TextMeshPro` (`MeshRenderer`) text objects (`NumberOfUpgradePoints`, `NameAndPriceText`, `FeedbackText`, `DescriptionBox`, `OpenMenuHint`, `CloseMenuHint`, `ToggleDescriptionHint`) sorted via 2D `SortingLayer` `worldui` (`793565911`). `UpgradeMenu.cs` explicitly types `feedbackText`, `nameAndPriceText`, and `numberOfUpgradePointsText` as `TMPro.TextMeshPro` (the 3D mesh subclass, **not** `TMP_Text` or `TextMeshProUGUI`).
- **Required changes:**
  - *(Strictly Necessary)* Under a 3D angled perspective camera and 3D environment meshes, an XY-plane World-Space `UpgradeMenu` with `TextMeshPro` `MeshRenderer`s tilts away from the camera, distorts in perspective depending on where the `RestSpot` sits in the room, and clips straight into 3D walls, rocks, or floor colliders (because 3D opaque meshes write to the depth buffer and ignore 2D `SortingLayer` `worldui`!).
  - *(Strictly Necessary)* Change the serialized field types `feedbackText`, `nameAndPriceText`, and `numberOfUpgradePointsText` from `TextMeshPro` to the base class `TMP_Text` (which seamlessly accepts `TextMeshProUGUI` on a Canvas as well as `TextMeshPro`), and migrate `UpgradeMenu.prefab` to either Screen-Space UI or a properly billboarded World-Space Canvas.
- **Possible approaches:**
  - **Approach A (Recommended — Screen-Space Overlay Menu Consistent with `PowerupMenu` & `DialogueObject`):** Convert `UpgradeMenu.prefab` from `RenderMode.WorldSpace` to `RenderMode.ScreenSpaceOverlay` (or child panel under `Canvas.prefab`), replace the `TMPro.TextMeshPro` components with `TextMeshProUGUI` (`TMP_Text`), and keep only `InteractPromptCanvas` in 3D world space at the `RestSpot`. Completely eliminates 3D wall-clipping and perspective readability issues across every checkpoint in the game!
  - **Approach B (Diegetic 3D Billboarded World-Space Canvas):** Keep `UpgradeMenu` floating above the 3D `RestSpot`, switch all child text to `TextMeshProUGUI` (`TMP_Text`) inside the `Canvas`, billboard the root `UpgradeMenu` transform to `Camera.main.transform.rotation` in `LateUpdate`, and use an overlay UI shader (`ZTest Always`) so 3D rocks/walls never slice through the menu.
- **Dependencies:** `DescriptionBox` (`TODO-3D-065`), `RestSpot`, `RestSpotManager`, `Assets/Prefabs/Menus/UpgradeMenu/UpgradeMenu.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-065` — Change `DescriptionBox.description` from World-Space `TextMeshPro` to `TMP_Text`
- **ID:** `TODO-3D-065`
- **Location:** `Assets/Scripts/Menus/Upgrades/DescriptionBox.cs` (`[SerializeField] private TextMeshPro description;`); prefab `Assets/Prefabs/Menus/UpgradeMenu/UpgradeMenu.prefab`.
- **Current implementation:** References a world-space 3D `TMPro.TextMeshPro` (`MeshRenderer`) component on the `DescriptionBox` child of `UpgradeMenu.prefab`.
- **Required changes:**
  - *(Strictly Necessary)* Change `[SerializeField] private TextMeshPro description;` to `[SerializeField] private TMP_Text description;` (and replace the prefab's `TextMeshPro` `MeshRenderer` component with `TextMeshProUGUI`) as part of the `UpgradeMenu` 3D UI migration (`TODO-3D-064`).
- **Possible approaches:**
  - **Approach A (Recommended):** Use `TMP_Text` base type so `DescriptionBox` works cleanly inside a Screen-Space or billboarded `Canvas`.
- **Dependencies:** `UpgradeMenu` (`TODO-3D-064`), `Assets/Prefabs/Menus/UpgradeMenu/UpgradeMenu.prefab`.
- **Priority:** **Medium**

---

#### `TODO-3D-066` — Fix `ComicPanel` Passing Screen-Space UI `transform.position` to FMOD `PlayOneShot`
- **ID:** `TODO-3D-066`
- **Location:** `Assets/Scripts/Menus/ComicPanel.cs` (`OnEnable`, line 24); prefabs `Assets/Prefabs/Overlay/IntroComic.prefab`, `Assets/Prefabs/Overlay/BossFightComic.prefab`.
- **Current implementation:** Calls `RuntimeManager.PlayOneShot(soundOfAppearance, transform.position);` when a comic panel UI `Image` enables.
- **Required changes:**
  - *(Recommended / Strictly Necessary for Spatialized FMOD Events)* On a Screen-Space Overlay UI Canvas, `RectTransform.position` is in screen pixel coordinates (e.g., `(960, 540, 0)`), whereas the FMOD `StudioListener` (`Player.prefab` / `Main Camera`) sits at 3D world coordinates (e.g., `(-24, 0, -19)`). Any FMOD event in `Comics.bank` or shared SFX banks configured with a 3D Spatializer will play hundreds of meters away (muted or hard-panned to one ear). Replace with the 2D non-positional overload `RuntimeManager.PlayOneShot(soundOfAppearance);`.
- **Possible approaches:**
  - **Approach A (Recommended):** `RuntimeManager.PlayOneShot(soundOfAppearance);` (1-argument overload).
- **Dependencies:** `ComicSequence`, FMOD `StudioListener`, `IntroComic.prefab`, `BossFightComic.prefab`.
- **Priority:** **Low**

---

#### `TODO-3D-067` — Fix `ToBeContinuedScreen` Passing Screen-Space UI `transform.position` to FMOD `PlayOneShot`
- **ID:** `TODO-3D-067`
- **Location:** `Assets/Scripts/Menus/ToBeContinuedScreen.cs` (`StartAnimation`, line 12); prefabs `Assets/Prefabs/Menus/ToBeContinued.prefab`, `Assets/Prefabs/Overlay/ToBeContinued.prefab`.
- **Current implementation:** Calls `RuntimeManager.PlayOneShot(doorOpenSound, transform.position);` when the final arena door is hooked (`TutorialFinalDoor.Hook`). Unlike comic SFX, `doorOpenSound` is an in-world environmental sound event likely carrying a 3D Spatializer in FMOD! Because `ToBeContinued` is a child of the Screen-Space HUD `Canvas`, `transform.position` is in screen-pixel space (`~960, 540, 0`), hundreds of units from the player's 3D world position.
- **Required changes:**
  - *(Strictly Necessary if `doorOpenSound` is 3D Spatialized)* Change `RuntimeManager.PlayOneShot(doorOpenSound, transform.position);` to `RuntimeManager.PlayOneShot(doorOpenSound);` (non-positional 2D playback) or play it at the 3D `TutorialFinalDoor`'s world transform position.
- **Possible approaches:**
  - **Approach A (Recommended):** Use `RuntimeManager.PlayOneShot(doorOpenSound);` inside `ToBeContinuedScreen` so the end-screen transition sound always plays at full, centered volume.
- **Dependencies:** `TutorialFinalDoor` (`TODO-3D-031`), FMOD `StudioListener`, `ToBeContinued.prefab`.
- **Priority:** **Low**

---

## Companion Non-Script Asset & Project Configuration Checklist

Because Unity YAML/JSON asset files (`.asset`, `.shadergraph`, `.mat`, `.prefab`, `.anim`) strip or cannot hold C# `//TODO:` comments safely across Unity Editor re-serializations, the following **non-script asset modifications** discovered during the codebase audit are tracked here and scheduled in detail in `Docs/Migration_Plan_2D_to_3D.md`:

| Asset Category | Affected Project Files | Required 3D Action | Priority |
|---|---|---|---|
| **URP Quality Pipeline Override** | `ProjectSettings/QualitySettings.asset` (all 6 tiers: `Very Low`–`Ultra`), `ProjectSettings/GraphicsSettings.asset`, `Assets/Settings/3D.asset` | `GraphicsSettings.asset` points to `3D.asset` (`ca84bd7c...`), **but** all 6 tiers in `QualitySettings.asset` still reference a missing/deleted 2D URP asset GUID (`681886c5eb7344803b6206f758bf0b1c`), overriding `GraphicsSettings`! Point all quality tiers to `Assets/Settings/3D.asset` (or clear override to `null`). | **High** |
| **URP 3D Depth, Opaque Texture & Forward+** | `Assets/Settings/3D.asset`, `Assets/Settings/3D_Renderer.asset` | Enable `m_RequireDepthTexture: 1` and `m_RequireOpaqueTexture: 1` on `3D.asset` (required for 3D water refraction & depth-projected aim cone); switch `3D_Renderer.asset` `m_RenderingMode` to `Forward+` (so >4 column flash lights + lantern Point Light render without per-mesh light culling) and enable `m_SoftShadowsSupported: 1`. | **High** |
| **3D Physics Collision Matrix** | `ProjectSettings/DynamicsManager.asset` | Currently all-1s (`ffffffff...`). Replicate `Physics2DSettings.asset` exclusions: disable `PlayerAirborne` vs `Default`/`Walls`/`Enemy`/`Hitboxes`, configure `Ground` vs `Walls`, and disable unnecessary trigger-vs-trigger layer pairs. | **High** |
| **2D Sprite Lit & `_CameraSortingLayerTexture` Shaders** | `Assets/ShaderGraphs/Flashing.shadergraph`, `SeaWeedLit.shadergraph`, `WaterDIstortion.shadergraph`, `WaterDistortion 1.shadergraph`, `WaterTorrent.shadergraph`; `Assets/Materials/Greybox.mat`, `BloodParticles.mat`, `SpritesFlashy.mat`, `cutableGrass.mat`, `seaweed.mat`, `circleGradient.mat` | `Flashing` & `SeaWeedLit` use `UniversalSpriteLitSubTarget`, and `Greybox.mat` / `BloodParticles.mat` / `circleGradient.mat` use `Sprite-Lit-Default.shader`—none receive 3D lighting! Convert to 3D `UniversalLitSubTarget` / URP `Particles/Lit` or `Particles/Unlit`. Convert `WaterDIstortion` & `WaterTorrent` from `_CameraSortingLayerTexture` (2D Renderer only!) to 3D `Scene Color` (`_CameraOpaqueTexture`) + `Scene Depth`. | **High** |
| **FMOD 3D Listener Orientation** | `Assets/Prefabs/Player.prefab` (`FMODUnity.StudioListener`), `Main Camera` (`UnityEngine.AudioListener`) | `StudioListener` is currently on `Player` root. In 3D, if `Player` root rotates `0°..360°` around Y while the camera angle stays fixed, left/right 3D stereo panning flips backwards whenever the player walks toward the camera! Move `StudioListener` to `Main Camera` with `attenuationObject = Player` (or rotate only child `Visuals`, keeping `Player` root unrotated), and remove duplicate Unity `AudioListener` if unused. | **High** |
| **3D Skeletal Animation Events** | 3D replacements for `frontHeal.anim`, `chestOpen.anim`, `Bass/WindUp*.anim`, `Crab/Attack*.anim`, `JumpRD.anim`, `SmashRD.anim`, `WalkRD.anim`, `Drowned/MoveRD.anim`, `Attack*.anim`, `Recovery*.anim` (`DIeUI.anim` is 2D UI and stays as-is) | Re-author all gameplay-driving Animation Events (`Flash`, `SpawnLoot`, `WindUpEnded`, `ActivateHitbox`, `DeactivateHitbox`, `ActivateJumpHitbox`, `DeactivateJumpHitbox`, `JumpEnded`, `StartShockwave`, `StepSound`, `AttackEnd`, `AllowMove`, `ForbidMove`, `DeActivateHitbox`, `GetStuck`, `RecoveryEnd`) on the new 3D clips—omitting them soft-locks enemy/boss coroutines! | **High** |
| **Particle System 2D Collision Modules** | `bloodParticles.prefab`, `bloodParticles 1.prefab`, `bubblesEnv.prefab`, `Enemies/bubbles.prefab`, `cutGrass1..3.prefab`, `dustParticles.prefab`, `dustSmash1.prefab`, `dustSmash1 1.prefab`, `dustSmashEnv.prefab`, `dustSmashSmall.prefab` | Switch `CollisionModule` from `collisionMode: 1` (2D Physics) to `collisionMode: 0` (3D World Physics colliding with `Layers.Ground | Layers.Walls`), remove embedded `EdgeCollider2D` floor helpers (e.g., on `dustSmash1.prefab`), remove `SortingGroup` components, and align ground-burst emitters to 3D XZ. | **Medium** |
| **Authoritative Level Layout Reference** | `Assets/Scenes/FinalTutorial 1.unity` vs `Assets/Scenes/FinalTutorial.unity` & `Assets/Scenes/3DKiryu.unity` | `FinalTutorial.unity` in Build Settings was already partially stripped to a `VeryBadGrayArena` greybox test on branch `govn44.3d`. Use `FinalTutorial 1.unity` (and `Assets/Prefabs/Scene/Map/Map.prefab`) as the complete reference for all original tutorial encounters, triggers, rest spots, props, and boss arena wiring when assembling the full 3D level! | **High** |
| **Unused 2D Packages Cleanup (Final Stage)** | `Packages/manifest.json` | After all 2D prefabs/scenes are retired, optionally remove `com.unity.2d.animation`, `com.unity.2d.aseprite`, `com.unity.2d.psdimporter`, `com.unity.2d.spriteshape`, `com.unity.2d.tilemap`, `com.unity.2d.tilemap.extras`, and `com.unity.postprocessing` (PostProcessing v2 is redundant with URP's built-in Volume framework). Keep `com.unity.2d.sprite` (required for uGUI HUD/Comics/Dialogue sprites!). | **Low** |
