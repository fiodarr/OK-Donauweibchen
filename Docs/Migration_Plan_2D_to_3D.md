# Complete 2D-to-3D Migration Plan — OK-Donauweibchen

## 1. Executive Summary & Current Project State

This document defines the end-to-end engineering, asset, and level-design roadmap for transitioning **OK-Donauweibchen** from a top-down 2D sprite/Physics2D Unity project to a **fully 3D** game while preserving all existing gameplay mechanics, combat feel, progression systems, narrative flow, and FMOD audio architecture.

### 1.1 Baseline Audit of the Repository (Branch `govn44.3d`)
- **Engine & Core Packages:** Unity `6000.3.24f1`, Universal Render Pipeline (`com.unity.render-pipelines.universal` `17.3.0`), Input System (`com.unity.inputsystem` `1.20.0`), uGUI (`com.unity.ugui` `2.0.0`) + TextMeshPro, Timeline (`1.8.13`), and **FMOD Studio** (`Assets/Plugins/FMOD`, 11 `.bank` files in `Assets/StreamingAssets/`).
- **Codebase Scale:** `138` hand-written C# scripts (`10,907` lines, excluding auto-generated `Assets/Input/InputActions.cs`) plus `1` custom HLSL UI shader (`NewUnlitUniversalRFishingRodAimOverlay.shader`) and `7` ShaderGraphs.
  - **`90` C# scripts (`65%`) are already dimension-agnostic** and require **zero source-code changes** (game state, timescale/aim slow-motion, health/armor/modifiers, upgrades, dialogue, comic sequences, popups, HUD bars/counters, FMOD music intensity director, gamepad rumble, hit-stop, enemy attack slot manager).
  - **`48` C# scripts + `1` shader (`67` total `//TODO: [TODO-3D-XXX]` annotations)** require targeted modifications or retirement (`CharacterSorting.cs`, `StairZone.cs`). Every code change is cataloged in `Docs/TODO_Documentation_2D_to_3D.md`.
- **Existing Early 3D Prototyping on Current Branch:**
  - `Assets/Settings/3D.asset` (`UniversalRenderPipelineAsset`) and `Assets/Settings/3D_Renderer.asset` (`UniversalRendererData`) exist and `ProjectSettings/GraphicsSettings.asset` points to `3D.asset`, **however** all six quality tiers in `ProjectSettings/QualitySettings.asset` still reference a deleted/missing 2D URP asset GUID (`681886c5eb7344803b6206f758bf0b1c`), which overrides `GraphicsSettings` at runtime!
  - Initial 3D assets exist in `Assets/3DModels/`: `VeryBadGrayArena.fbx`, `Column1.fbx`, `StandaloneRock1.fbx`, `StandaloneRock2.fbx`, and `mermaid mp.blend`.
  - `Assets/Scenes/3DKiryu.unity` contains a minimal 3D test scene (`VeryBadGrayArena`, perspective `Main Camera`, `Directional Light`).
  - `Assets/Scenes/FinalTutorial.unity` (currently enabled in `EditorBuildSettings.asset`) has already been stripped down on this branch to a greybox test containing `VeryBadGrayArena`, `Player`, `GameDirector`, and `Canvas`, whereas **`Assets/Scenes/FinalTutorial 1.unity`** (`602 KB`) preserves the **complete 2D tutorial & boss level** with all enemy encounters, triggers, props, rest spots, and dialogue wiring.
  - `Assets/Scripts/Player/PlayerController.cs` (lines 90–108) contains an incomplete WIP camera-relative movement snippet that casts `mainCamera.transform.forward` to `Vector2` (discarding `.z`), swaps X/Y inputs, and still drives a `Rigidbody2D`.

### 1.2 Fundamental Coordinate & Spatial Mapping
| Concept | Current 2D Implementation | Target Full 3D Implementation |
|---|---|---|
| **Horizontal Ground Plane** | **XY plane** (`+X` right, `+Y` north/up-screen, `Z = 0`) | **XZ plane** (`+X` right, `+Z` forward, `Y` = ground elevation) |
| **Vertical Elevation / Gravity** | Faked via `visualRoot.localPosition.y` (`PlayerController` cliff jump) and `StairZone` sprite shrinking; `Physics2D.gravity = (0, -9.81)` unused on kinematic/top-down bodies | **World +Y / -Y axis** (`Physics.gravity = (0, -9.81, 0)`) with real 3D floors, stairs, ramps, and cliff drops |
| **Depth Occlusion** | `SortingGroup`, dynamic `sortingOrder = -Round(feet.y * 100)`, `"SortingWalls"` triggers, `Slash` front/back `sortingOrder` | **Hardware 3D Z-Buffer (Depth Buffer)** on URP `UniversalRendererData` |
| **Character Facing** | 4-quadrant 2D sprite blend trees (`DirX`/`DirY`, `MoveX`/`MoveY`) + negative `localScale.x` mirror-flipping | **Smooth 3D Y-axis rotation** (`Quaternion.LookRotation(dirXZ, Vector3.up)`) + forward-oriented 3D skeletal animations |
| **Horizontal Rotation (Hitboxes / Cones / Projectiles)** | Z-axis rotation `Quaternion.Euler(0f, 0f, angle)` (`transform.right` = forward) | **Y-axis rotation** `Quaternion.LookRotation(dirXZ, Vector3.up)` (`transform.forward` = `+Z` forward) |

---

## 2. Decisions & Missing Information Requiring Development Team Input

Before locking Phase 1–3 implementation details, the development team should align on the following five design and technical decisions:

1. **Camera Perspective, Framing & Wall Occlusion Strategy (`TODO-3D-007`)**
   - *Decision required:* Will the 3D camera use a **fixed-yaw angled perspective view** (e.g., `45°–55°` pitch, fixed world yaw, `35°–50°` FOV—closest to the current top-down action gameplay and simplest for directional readability) or a **player-rotatable third-person/orbit camera**?
   - *Related level-art rule:* If the camera sits to the south (`-Z`) looking north (`+Z`), tall southern corridor walls will visually occlude the player unless either (a) level designers author diorama-style low southern walls, or (b) we add a camera-to-player raycast shader feature that dithers/fades obstructing wall meshes.
2. **Scope of Verticality in Movement & Combat (`TODO-3D-002`, `TODO-3D-006`, `TODO-3D-010`, `TODO-3D-011`)**
   - *Decision required:* Should combat remain **grounded planar 3D** (characters walk up/down 3D stairs/ramps and jump off scripted `JumpOffObject` cliffs, while attacks/hooks/shockwaves stay horizontal on the current platform—*recommended to preserve all existing enemy/boss balance*), or does the team want to add a **free manual Jump action** (which would require vertical jump evasion rules for `Crab`'s `ShockwaveHitbox`, aerial attack states, and ledge-fall prevention)?
3. **Fishing-Rod Aiming Visual Style in 3D (`TODO-3D-025`, `TODO-3D-026`)**
   - *Decision required:* When holding the fishing rod (`IsAimingUtility`), should the game keep the **noir full-screen darkening overlay with a lit 3D-occluded spotlight cone** (implemented via scene-depth world-XZ reconstruction in URP) or switch to a **diegetic 3D ground-projected cone mesh / URP Decal** on the seafloor?
4. **Rest-Spot `UpgradeMenu` & Prompt Presentation (`TODO-3D-063`, `TODO-3D-064`)**
   - *Decision required:* Should `UpgradeMenu` convert from a World-Space XY menu into a **Screen-Space HUD Overlay** (matching `PowerupMenu` and `DialogueObject`, completely immune to 3D wall clipping—*recommended*) or remain a **diegetic floating 3D World-Space Canvas** billboarded toward the camera above each `RestSpot`?
5. **3D Art Scale, Rigging & Death Visual Convention (`TODO-3D-033`, `TODO-3D-043`)**
   - *Decision required:* Confirm world metric scale (`1 Unity unit = 1 meter`) across all new Blender/FBX exports (`mermaid mp.blend`, Fisherman, Drowned, Bass, Shrimp, Crab) relative to existing gameplay radii (e.g., `PlayerController.moveSpeed = 5`, `PlayerInteractor.interactionRadius = 1.5`, `Crab.detectionRange = 10`), and confirm whether enemy deaths (`BaseEnemy.FadeOut`) should use **3D shader dissolve/dither fade** (*recommended*), sinking into the seabed, or 3D ragdolls.

---

## 3. Comprehensive Domain-by-Domain Technical Architecture

### 3.1 Architecture & Preservation Strategy (Necessary Changes vs. Optional Improvements)

A core principle of this migration is **preserving working systems rather than rewriting them unnecessarily**:

| System | Strictly Necessary for 3D? | Architectural Decision | Optional Improvements (Deferrable) |
|---|---|---|---|
| `GameManager`, `GameState`, `HitStopManager`, `GamepadVibration` | **No changes needed** | Keep 100% as-is (`Time.timeScale` slow-mo & hit-stop work identically in 3D). | None needed. |
| `EntityStatus`, `PlayerStatus`, `Modifier`, `VulnerableModifier`, `GlobalModifiers` | **No changes needed** | Keep 100% as-is (pure health/armor/threshold math). | Optional directional backstab modifier in 3D. |
| `DialogueManager`, `ComicSequence`, `PopupManager`, `MainMenu`, `LoadingScene`, HUD (`BubbleHealthUI`, `CurrencyUI`, `ItemChargesUI`, `CrabHealthBar`) | **No structural changes** (only 2 one-line FMOD `PlayOneShot` fixes in `ComicPanel` & `ToBeContinuedScreen`) | Keep 2D illustrated comics, portraits, popups, and HUD bubbles on Screen-Space uGUI Canvases. | Optional 3D main-menu background diorama scene behind UI. |
| `PlayerController` Movement | **Yes** (`Rigidbody2D` -> 3D `Rigidbody` + `CapsuleCollider`, XZ camera-relative velocity) | Keep `Rigidbody` impulse architecture so `PlayerCombat` dash/lunge/knockback `AddForce` calls work without rewriting combat movement. | Slope-angle speed curve or `CharacterController` (not recommended due to `AddForce` rewrite). |
| `Crab` Boss Steering | **Yes** (`Physics2D.CircleCast` -> 3D `Physics.SphereCast` on XZ) | Preserve the exact side-persisting 3-ray `SphereCast` obstacle avoidance and state machine (`Crab.cs`). | Unity `NavMeshAgent` pathfinding (only needed if future boss arenas have complex multi-room mazes). |
| `Hitbox` / `PermanentHitbox` / `ShockwaveHitbox` | **Yes** (`Collider2D`/`OnTriggerStay2D` -> 3D `Collider`/`OnTriggerStay`) | Preserve polymorphic `Hitbox` trigger hierarchy and `AttackData` timing coroutines. | Sub-frame weapon bone sweep raycasts (only needed if attacks become ultra-fast/thin). |
| `EnvironmentDirector` & FMOD Banks | **Only trigger & listener updates** (`IntensityMonitor` + `MusicChangeTrigger` 3D colliders, `StudioListener` orientation) | Keep `EnvironmentDirector` and all existing FMOD EventReferences intact. | Adding 3D FMOD reverb zones (`Snapshot` triggers) inside caves/shipwrecks. |

---

### 3.2 Complete Script Disposition Inventory

#### A. Scripts to Retire / Remove (`2` scripts, plus `1` optional unused data class)
- `Assets/Scripts/CharacterSorting.cs` (`TODO-3D-041`) — 2D `SortingGroup` Y-sorting, `"SortingWalls"` layer-swapping, fake stair scaling, and negative `localScale.x` flipping (harmful to 3D mesh normals).
- `Assets/Scripts/StairZone.cs` (`TODO-3D-042`) — 2D fake perspective scale data for `CharacterSorting`.
- `Assets/Scripts/Player/UtilityItemData.cs` (`TODO-3D-023`) — Unreferenced legacy `Collider2D` wrapper (update to `Collider` or delete).

#### B. Existing Scripts & Shaders to Modify (`46` scripts + `1` shader)
- **Physics & Spatial Utilities (2):** `Layers.cs` (`TODO-3D-001`), `StaticUtilities/TargetFinder.cs` (`TODO-3D-002`).
- **Combat Hitboxes & Damage Base (4):** `Hitable.cs` (`TODO-3D-003`), `Hitbox.cs` (`TODO-3D-004`), `PermanentHitbox.cs` (`TODO-3D-005`), `ShockwaveHitbox.cs` (`TODO-3D-006`).
- **Camera (2):** `CameraController.cs` (`TODO-3D-007`), `CameraShake.cs` (`TODO-3D-008`).
- **Player Movement, Input, Combat, Lighting & Loot (12):** `Player/PlayerInputHandler.cs` (`TODO-3D-009`), `Player/PlayerController.cs` (`TODO-3D-010`, `TODO-3D-011`), `Player/PlayerCombat.cs` (`TODO-3D-012`), `Player/AttackData.cs` (`TODO-3D-013`), `Player/Slash.cs` (`TODO-3D-014`), `VerticalSlash.cs` (`TODO-3D-015`), `Player/PlayerInteractor.cs` (`TODO-3D-016`), `Player/PlayerInventory.cs` (`TODO-3D-017`), `Player/BasePearl.cs` (`TODO-3D-018`), `Player/Lanthern.cs` (`TODO-3D-019`), `LanternPendulum.cs` (`TODO-3D-020`), `RestSpots/RestSpotManager.cs` (`TODO-3D-047`).
- **Fishing Rod / Hook System & Props (9 + 1 shader):** `Player/IHookable.cs` (`TODO-3D-021`), `Player/UtilityItem.cs` (`TODO-3D-022`), `Player/Utility/TargeChooseUtility.cs` (`TODO-3D-024`), `Player/Utility/FishingRodAimEffect.cs` (`TODO-3D-025`), `ShaderGraphs/NewUnlitUniversalRFishingRodAimOverlay.shader` (`TODO-3D-026`), `Scene/Hookable/HookableObjectBase.cs` (`TODO-3D-027`), `baseChest.cs` (`TODO-3D-028`), `DropLootOnEvent.cs` (`TODO-3D-029`), `Scene/Hookable/Planks.cs` (`TODO-3D-030`), `Scene/Hookable/TutorialFinalDoor.cs` (`TODO-3D-031`), `Scene/Hookable/TutorialFinishDoor.cs` (`TODO-3D-032`).
- **Enemies, Boss & Projectiles (8):** `Enemies/BaseEnemy.cs` (`TODO-3D-033`), `Enemies/ChargingEnemy.cs` (`TODO-3D-034`), `Enemies/Crab.cs` (`TODO-3D-035`), `Enemies/CrabHookPoint.cs` (`TODO-3D-036`), `Enemies/Drowned.cs` (`TODO-3D-037`), `Enemies/Shrimp.cs` (`TODO-3D-038`), `Enemies/ProjectileMovement.cs` (`TODO-3D-039`), `Enemies/KickTrajectoryVisual.cs` (`TODO-3D-040`).
- **Rendering, Materials & Environment Props (4):** `FlashController.cs` (`TODO-3D-043`), `ColumnsFlash.cs` (`TODO-3D-044`), `CuttableGrass.cs` (`TODO-3D-045`), `Scene/ScriptedObjects/UpgradePointObtainedNotification.cs` (`TODO-3D-046`).
- **Scene/Audio/Popup Triggers (15):** `Enemies/CrabStuff/CrabHpBarTrigger.cs` (`TODO-3D-048`), `Enemies/Scripted/ScriptedEnemyActionTrigger.cs` (`TODO-3D-049`), `Scene/ComicAppearTrigger.cs` (`TODO-3D-050`), `Scene/CrabHealthbarTrigger.cs` (`TODO-3D-051`), `Scene/DialogueTrigger.cs` (`TODO-3D-052`), `Scene/ITriggerable.cs` (`TODO-3D-053`), `Scene/ScriptedObjects/TriggerableObject.cs` (`TODO-3D-054`), `Scene/EventTrigger.cs` (`TODO-3D-055`), `Scene/ScriptedObjects/FallingShip.cs` (`TODO-3D-056`), `Scene/MusicChangeTrigger.cs` (`TODO-3D-057`), `Scene/ParameterChangeTrigger.cs` (`TODO-3D-058`), `Scene/Intensity/IntensityMonitor.cs` (`TODO-3D-059`), `Scene/Popups/PopupTriggers/CollisionPopupTrigger.cs` (`TODO-3D-060`), `Scene/Popups/PopupTriggers/ConditionalRodCollisionPopupTrigger.cs` (`TODO-3D-061`), `Menus/Dialogue/TrigerDialogueActivator.cs` (`TODO-3D-062`).
- **World-Space UI & UI Audio (5):** `Player/Prompts/InputPromptVisual.cs` (`TODO-3D-063`), `Menus/Upgrades/UpgradeMenu.cs` (`TODO-3D-064`), `Menus/Upgrades/DescriptionBox.cs` (`TODO-3D-065`), `Menus/ComicPanel.cs` (`TODO-3D-066`), `Menus/ToBeContinuedScreen.cs` (`TODO-3D-067`).

#### C. Small New Helper Components Recommended (`1` required, `1` optional)
- **[Required]** `WorldSpaceBillboard.cs` (~20 lines): Reusable `LateUpdate` camera-alignment component (`transform.rotation = mainCamera.transform.rotation`) for non-`InputPromptVisual` floating world indicators (`Player.prefab -> HealWhenLowPrompt`, `RestSpot.prefab -> EndRestPromptCanvas`, `HookableHint.prefab`, `UtilityItem -> chosenTargetSprite`).
- **[Optional]** `CameraObstructionFader.cs`: Raycasts/SphereCasts from `Main Camera` to `PlayerPivot` against `Layers.Walls` and sets a `_DitherAlpha` `MaterialPropertyBlock` value on tall foreground walls if level geometry ever occludes the player.

#### D. Existing Scripts Preserved Unchanged (`90` scripts)
Includes `GameManager`, `GameState`, `EntityStatus`, `PlayerStatus`, `PlayerComponents`, `PlayerUpgrades`, `Weapon`, `DamageData`, `AttackDataTag`, `EnemyAttackManager`, `Bass`, `BassScripted`, `CrabAnimationEvents`, `LanternAnimationEvents`, `DieTpEmitter`, `HitStopManager`, `GamepadVibration`, `GlobalModifiers`, `Modifier`, `ModifierEntry`, `VulnerableModifier`, `LootData`, `DestroyAfterParticles`, `RestSpot`, `RestSpotCloseController`, `RestSpotWithUpgrade`, `EnvironmentDirector`, `ArenaStaticIntensityEmitter`, `StaticIntensityEmitter`, `IIntensityEmitter`, `InteractiveBase`, `IInteractable`, `JumpOffObject`, `PickUpFishingRod`, `PickUpLantern`, `FinishDoor`, `FallingCollumn`, `FleingMermaid`, `DialogueWithUpgradePointTrigger`, `PopupManager`, `PopupParser`, `PopupTrigger`, `PopupUI`, `PopupData`, `InputReferenceData`, `IPopupCancelObject`, `InputVisual`, `SoundEvent`, `DialogueManager`, `DialogueParser`, `DialogueSoundSupplier`, `DialogueSpriteSupplier`, `ComicSequence`, `LoadingScene`, `MainMenu`, `PowerupBuyMenu`, `DoubleDashUpgrade`, `ExtraLanternChargeUpgrade`, `GreaterFishingRodSlowUpgrade`, `Upgrade`, `UpgradeBox`, `PlayerUpgrade`, `BubbleHealthUI`, `BubbleRandomSeed`, `CurrencyUI`, `ItemChargesUI`, `UIFloat`, `HudParent`, `CrabHealthBar`, `HealthChunk`, `HealthbarTest`, `HealWhenDamagedPopupTriggerOnPlayer`, and `VerticalSlashPositioner`.

---

### 3.3 Physics Migration: 2D (`Physics2D`) to 3D (`Physics`)

1. **Critical Layer Split — `Ground` vs. `Walls` (`TODO-3D-001`):**
   - Add Layer `20: Ground` in `ProjectSettings/TagManager.asset` and `Layers.Ground` in `Layers.cs`.
   - Assign all walkable 3D floors, stairs, ramps, and arena ground meshes (`VeryBadGrayArena.fbx` floor) to `Ground`, and assign all vertical blocking boundaries, cliffs, rocks (`StandaloneRock1.fbx`, `StandaloneRock2.fbx`), and arena pillars (`Column1.fbx`) to `Walls` (Layer 7).
2. **3D Layer Collision Matrix (`ProjectSettings/DynamicsManager.asset`):**
   - Currently `DynamicsManager.asset` has every layer pair enabled (`0xffffffff...`). Before running 3D gameplay, update `Edit > Project Settings > Physics > Layer Collision Matrix`:
     - **`PlayerAirborne` (Layer 14):** Disable collisions with `Default`, `Walls`, `Enemy`, `Hitboxes`, `Hookable`, `RestSpots`, and `Interactables` (matching `Physics2DSettings.asset` so cliff jumps clear cliff walls and enemies cleanly), keeping collision only with `Ground` if needed on landing.
     - **`Player` (Layer 6) vs. `Enemy` (Layer 13):** Verify whether body-blocking between Player and Enemies is desired (`PlayerController` previously ran `solidCollider.forceSendLayers -= Layers.Enemy`). Keep `Player` vs `Ground` and `Player` vs `Walls` enabled; use a zero-friction `PhysicsMaterial` on character `CapsuleCollider`s so characters slide smoothly along 3D walls without snagging.
     - **Trigger-only layers (`Hitboxes` [8], `IgnoreHits` [10], `RestSpots` [11], `Interactables` [12], `Pickup` [15]):** Disable collisions against irrelevant static layers to reduce broadphase 3D contact pairs, while keeping `IgnoreHits` (`IntensityMonitor`) enabled against `Enemy` and `Default` (`ArenaIntensityEmitter`).
3. **2D-to-3D Physics API Mapping Across Scripts:**
   - `Rigidbody2D` -> `Rigidbody` (`useGravity = true` for grounded characters, `useGravity = false` for `Bubble.prefab` projectiles and kinematic weapon/trigger holders; `constraints = FreezeRotationX | FreezeRotationY | FreezeRotationZ`; `interpolation = Interpolate`). Note: `rb.angularVelocity` changes from `float` (`0f`) to `Vector3` (`Vector3.zero`), and `rb.simulated` is replaced by `rb.isKinematic` + `rb.detectCollisions`.
   - `Collider2D` (`BoxCollider2D`, `CircleCollider2D`, `CapsuleCollider2D`, `PolygonCollider2D`) -> `Collider` (`CapsuleCollider` for characters/enemies, `BoxCollider` for hitboxes/doors/triggers, `SphereCollider` for pearls/projectiles/detection monitors, convex `MeshCollider` for `UtilityItem` aim cones and `ShockwaveHitbox` cylinder).
   - `Physics2D.OverlapCircle` / `OverlapCircleAll` / `OverlapCircleNonAlloc` -> `Physics.OverlapSphere` / `Physics.OverlapSphereNonAlloc` (passing `QueryTriggerInteraction.Collide` for `PlayerInteractor` and `PlayerInventory`, `QueryTriggerInteraction.Ignore` for solid enemy detection).
   - `Physics2D.Raycast` / `Linecast` / `CircleCast` -> `Physics.Raycast` / `Linecast` / `SphereCast` (always cast from chest/waist height `+0.5m..1.0m` above floor Y with `QueryTriggerInteraction.Ignore` so uneven 3D floors never block horizontal line-of-sight!).
   - `ForceMode2D.Impulse` -> `ForceMode.Impulse` (re-tune `Rigidbody.mass` and `Rigidbody.linearDamping` on `Player.prefab` and enemy prefabs so knockback, lunge, and dash distances match 2D).

---

### 3.4 Visuals, Shaders, Lighting, VFX & Animation Pipeline

1. **Fix Broken URP Quality Settings Override (Blocker):**
   - `ProjectSettings/QualitySettings.asset` overrides `GraphicsSettings.asset` on all 6 quality levels (`Very Low` through `Ultra`) with missing GUID `681886c5eb7344803b6206f758bf0b1c`. Reassign all 6 quality levels to `Assets/Settings/3D.asset` (`ca84bd7c5bfec4a72b72d9a9d0e542cf`) or clear per-quality overrides to `None`.
2. **Configure `Assets/Settings/3D.asset` & `3D_Renderer.asset`:**
   - On `3D.asset`: enable **Depth Texture** (`m_RequireDepthTexture: 1`), **Opaque Texture** (`m_RequireOpaqueTexture: 1`), **Soft Shadows** (`m_SoftShadowsSupported: 1`), and **Additional Light Shadows** (`m_AdditionalLightShadowsSupported: 1` for the player's lantern casting eerie underwater shadows!).
   - On `3D_Renderer.asset`: switch **Rendering Path** from `Forward` (`0`) to **`Forward+` (`2`)** so the player's lantern + multiple flashing boss-arena columns (`ColumnsFlash`) + projectile lights never hit Forward's 4-lights-per-mesh cutoff on the 3D arena floor; add **SSAO (Screen Space Ambient Occlusion)** renderer feature for grounding 3D rocks and characters.
   - Enable Unity 3D exponential underwater **Fog** in `RenderSettings` + URP `Volume` (`DefaultVolumeProfile.asset`) for deep-water atmosphere.
3. **Shader & Material Migration:**
   - `Flashing.shadergraph` (`SpritesFlashy.mat`) & `SeaWeedLit.shadergraph` (`cutableGrass.mat`, `seaweed.mat`): Duplicate/switch active SubTarget from `UniversalSpriteLitSubTarget` (2D Sprite Lit) to **`UniversalLitSubTarget` (3D URP Lit)**, keeping `_FlashAmount` (and adding `_Dissolve` / dithered alpha clip for `BaseEnemy.FadeOut`).
   - `WaterDIstortion.shadergraph`, `WaterDistortion 1.shadergraph`, `WaterTorrent.shadergraph`: Switch from `UniversalSpriteUnlitSubTarget` + `_CameraSortingLayerTexture` (2D Renderer exclusive!) to 3D **Transparent `UniversalUnlitSubTarget` / `UniversalLitSubTarget`** sampling **`Scene Color` (`_CameraOpaqueTexture`)** + **`Scene Depth` (`_CameraDepthTexture`)**.
   - `Greybox.mat`, `BloodParticles.mat`, `circleGradient.mat`: Currently assigned `Shaders/2D/Sprite-Lit-Default.shader`! Switch `Greybox.mat` to `Universal Render Pipeline/Lit`, and `BloodParticles.mat` / `circleGradient.mat` to `Universal Render Pipeline/Particles/Lit` or `Particles/Unlit`.
4. **Particle Systems (`12` Prefabs):**
   - `bloodParticles.prefab`, `bloodParticles 1.prefab`, `bubblesEnv.prefab`, `Enemies/bubbles.prefab`, `cutGrass1..3.prefab`, `dustParticles.prefab`, `dustSmash1.prefab`, `dustSmash1 1.prefab`, `dustSmashEnv.prefab`, `dustSmashSmall.prefab`: Switch `CollisionModule` from `2D` (`collisionMode: 1`) to **`3D` (`collisionMode: 0`)** colliding with `Ground | Walls`, delete embedded `EdgeCollider2D` helper children (`dustSmash1.prefab`), remove `SortingGroup` components, and re-orient horizontal burst shapes from XY to XZ.
5. **3D Animation Controllers & Mandatory Animation Events Matrix:**
   - Replace 4-quadrant 2D directional Blend Trees (`DirX`/`DirY` in `Visuals.controller`, `MoveX`/`MoveY` in `Drowned.controller`, `DirY` in `Crab.controller`, `VerticalDirection` in `Bass.controller`) with single forward-facing 3D skeletal animation states (keeping all existing state/trigger parameter names—`IsMoving`, `IsAttacking`, `attackIndex`, `attackType`, `Dash`, `IsAimingFish`, `cast`, `pull`, `endPull`, `rest`, `restEnd`, `restUp`, `Heal`, `IsDead`, etc.—note `PlayerCombat.WaitForRestUp()` specifically polls `IsName("restUp")`!).
   - **CRITICAL:** The following **Animation Events** drive coroutine `WaitUntil` gates and combat hitboxes; every single one **must** be re-authored on the corresponding 3D skeletal animation clips (and the receiver script placed on the same GameObject as the 3D `Animator`):

   | Entity / Prefab | Event Receiver Script | 2D Clip(s) Currently Holding Event | Required Function Name(s) on 3D Clips | Consequence if Omitted |
   |---|---|---|---|---|
   | **Player Lantern** (`Player.prefab`) | `LanternAnimationEvents` | `frontHeal.anim` | `Flash` | Lantern heal light pulse never plays |
   | **Chest** (`chest.prefab`) | `baseChest` | `chestOpen.anim` | `SpawnLoot` | Hooked chests open visually but **never drop pearls** |
   | **Bass** (`Bass.prefab`) | `ChargingEnemy` | `WindUpRD.anim`, `WindUpRU.anim` | `WindUpEnded` | Bass **soft-locks forever** in `EnemyState.Preparing` |
   | **Crab Boss** (`Crab.prefab`) | `CrabAnimationEvents` | `AttackRD/RU.anim`, `JumpRD.anim`, `SmashRD.anim`, `WalkRD.anim` | `WindUpEnded`, `ActivateHitbox`, `DeactivateHitbox`, `ActivateJumpHitbox`, `DeactivateJumpHitbox`, `JumpEnded`, `StartShockwave`, `StepSound`, `AttackEnd` | Crab **soft-locks forever** in `Preparing` or `Attack`, or deals zero damage |
   | **Drowned** (`Drowned.prefab`) | `Drowned` | `MoveRD.anim`, `Attack*.anim`, `Recovery*.anim` | `AllowMove`, `ForbidMove`, `ActivateHitbox`, `DeActivateHitbox`, `GetStuck`, `RecoveryEnd` | Drowned cannot walk (`canMove` stuck true) and **soft-locks forever** mid-attack |
   | **Death UI** (`DrownPanel.prefab`) | `DieTpEmitter` | `DIeUI.anim` *(2D UI — keep as-is)* | `Respawn` | *(Already 2D Screen-Space UI; keep unchanged)* |

---

### 3.5 UI & Audio (FMOD) Considerations

- **Screen-Space UI (Preserved Unchanged):** `MainMenu`, `LoadingScene`, `Canvas.prefab` HUD (`BubbleHealthUI` + `Bubble.shadergraph`, `ItemChargesUI`, `CurrencyUI`, `CrabHealthBar`, `PopupUI`, `DialogueObject`, `IntroComic`, `BossFightComic`, `DrownPanel`, `ToBeContinued`, `PowerupMenu`) are Screen-Space uGUI hierarchies and continue working in 3D without layout changes.
- **World-Space UI Requiring Adaptation:**
  1. `KickPromptCanvas.prefab` & `InteractPromptCanvas.prefab` (`InputPromptVisual`, `TODO-3D-063`): Remove 2D parent `localScale.x` flip check and billboard toward `Camera.main` in `LateUpdate`; use overlay UI material or vertical clearance above 3D colliders instead of 2D `worldui` SortingLayer.
  2. `UpgradeMenu.prefab` (`UpgradeMenu` `TODO-3D-064`, `DescriptionBox` `TODO-3D-065`): Replace 3D world-space `TMPro.TextMeshPro` (`MeshRenderer`) text components with `TextMeshProUGUI` (`TMP_Text`) and convert to a Screen-Space UI panel (or camera-billboarded World-Space Canvas).
  3. `Player.prefab -> HealWhenLowPrompt` & `RestSpot.prefab -> EndRestPromptCanvas`: Attach `WorldSpaceBillboard` (or move `HealWhenLowPrompt` onto HUD `Canvas.prefab`).
- **FMOD 3D Spatial Audio & Listener Orientation:**
  1. **`FMODUnity.StudioListener` Placement (`Player.prefab` vs `Main Camera`):** Currently `StudioListener` sits on `Player.prefab` root. In 2D, `Player` never rotated (`Quaternion.identity`). In 3D, if `Player` root rotates `0°..360°` around Y while the camera stays at a fixed angle, **3D left/right stereo panning reverses whenever the player faces the camera!** Fix by moving `FMODUnity.StudioListener` onto **`Main Camera`** and assigning `StudioListener.attenuationObject = Player` (a built-in FMOD Unity feature that measures 3D distance attenuation from the Player's body while keeping stereo/surround panning aligned with the Camera's view!), and remove/disable Unity's unused `AudioListener` component on `Main Camera`.
  2. **Positional vs. Non-Positional `PlayOneShot`:** Fix `ComicPanel.cs` (`TODO-3D-066`) and `ToBeContinuedScreen.cs` (`TODO-3D-067`) so Screen-Space UI elements call `RuntimeManager.PlayOneShot(eventRef)` without passing pixel-space `RectTransform.position`. All gameplay world calls (`BaseEnemy`, `Crab`, `ChargingEnemy`, `Drowned`, `Shrimp`, `baseChest`, `CuttableGrass`, `Planks`, `FallingShip`) already pass world `transform.position` and will automatically spatialize in 3D `(X, Y, Z)`!

---

### 3.6 Complete Prefab & Scene Conversion Inventory

| Prefab / Scene Path | Current 2D Components | Required 3D Prefab / Hierarchy Modifications |
|---|---|---|
| `Assets/Prefabs/Player.prefab` | `Rigidbody2D`, `Collider2D` (root + `feet`), `CharacterSorting`, `SortingGroup`, `SpriteRenderer`, `Light2D` (`Global Light 2D` + `Sprite Light 2D`), `StudioListener`, `IntensityMonitor` (`CircleCollider2D`), `HealWhenLowPrompt` (`TextMeshPro`) | Replace `Rigidbody2D`/`Collider2D`/`feet` with 3D `Rigidbody` (freeze rotations, `Interpolate`) + `CapsuleCollider` (zero-friction `PhysicsMaterial`); remove `CharacterSorting` & `SortingGroup`; mount 3D Fisherman skeletal rig under `Visuals` with 3D `Animator` + `FlashController`; attach 3D lantern mesh + 3D Point `Light` to hand/pole pivot (`LanternPendulum`); replace `Global Light 2D` with scene `Directional Light` link; convert `IntensityMonitor` to 3D `SphereCollider` trigger; move `StudioListener` to `Main Camera` (`attenuationObject = Player`). |
| `Assets/Prefabs/Weapons/KnifeWeapon.prefab` & `Kick.prefab` | `Rigidbody2D`, `Collider2D` triggers (`hitbox 1..3`), `SpriteRenderer` (`Slash`, `VerticalSlash`), `Animator` | Replace `Rigidbody2D`/`Collider2D` with kinematic 3D `Rigidbody` + 3D `BoxCollider` triggers; replace `SpriteRenderer` slashes with 3D slash mesh/particle arcs (`TODO-3D-014`, `TODO-3D-015`); re-bind `AttackData.slash` `UnityEvent<Vector3>` callbacks (`TODO-3D-013`). |
| `Assets/Prefabs/Weapons/UtilityItem.prefab` | `Rigidbody2D`, `PolygonCollider2D` (`DefaultTrigger`, `SmartTrigger`), `SpriteRenderer` (`chosenTargetSprite`) | Replace with kinematic 3D `Rigidbody` + 3D convex wedge `MeshCollider` triggers (`DefaultTrigger` wide cone, `SmartTrigger` narrow cone, ~3m vertical height); billboard or 3D-mesh `chosenTargetSprite` (`TODO-3D-022`, `TODO-3D-024`). |
| `Assets/Prefabs/Enemies/Bass.prefab` | `Rigidbody2D`, `Collider2D` (hurtbox + child `Hitbox`), `SpriteRenderer`, `SortingGroup`, `CharacterSorting`, `ShadowCaster2D`, `ParticleSystem`, `Animator` | Replace with 3D `Rigidbody` + `CapsuleCollider` hurtbox + 3D `BoxCollider` trigger hitbox; remove `CharacterSorting`, `SortingGroup`, `ShadowCaster2D`; add 3D Bass rig + `Flashing3DLit` material (`_FlashAmount` + `_Dissolve`) + `WindUpEnded` 3D Animation Event; update child `bubbles` particle orientation (`TODO-3D-033`, `TODO-3D-034`). |
| `Assets/Prefabs/Enemies/Drowned.prefab` | `Rigidbody2D`, `Collider2D`, `SpriteRenderer`, `SortingGroup`, `ShadowCaster2D`, `Animator` | Replace with 3D `Rigidbody` + `CapsuleCollider` + 3D melee `Hitbox` trigger; remove `SortingGroup` & `ShadowCaster2D`; add 3D Drowned rig + `Flashing3DLit` material + all 6 required Animation Events (`AllowMove`, `ForbidMove`, `ActivateHitbox`, `DeActivateHitbox`, `GetStuck`, `RecoveryEnd`) (`TODO-3D-037`). |
| `Assets/Prefabs/Enemies/Shimp.prefab` & `Assets/Prefabs/Bubble.prefab` | `Shimp`: `Rigidbody2D`, `Collider2D`, `SpriteRenderer`, `SortingGroup`, `Animator`. `Bubble`: `Rigidbody2D`, `Collider2D`, `SpriteRenderer`, `SortingGroup`, `CharacterSorting`, `Light2D`, `Animator` | `Shimp`: 3D `Rigidbody` + `CapsuleCollider` + 3D Shrimp rig + `projectileSpawnPoint` socket (`TODO-3D-038`). `Bubble`: 3D `Rigidbody` (`useGravity = false`) + 3D trigger `SphereCollider` + 3D translucent bubble mesh/VFX + optional 3D Point `Light`; remove `CharacterSorting`, `SortingGroup`, `Light2D` (`TODO-3D-005`, `TODO-3D-039`). |
| `Assets/Prefabs/Enemies/Crab.prefab` | `Rigidbody2D`, `Collider2D` (hurtboxes, melee/jump `Hitbox`, `ShockwaveHitbox`, `CrabHookPoint`), `SpriteRenderer`, `SortingGroup`, `CharacterSorting`, `Animator` | Replace with 3D `Rigidbody` + 3D `CapsuleCollider`/`BoxCollider` hurtboxes + 3D melee/jump `BoxCollider` triggers + convex cylinder `MeshCollider` trigger on `ShockwaveHitbox` (`TODO-3D-006`) + rear-carapace `CrabHookPoint` 3D `SphereCollider` (`Layers.Hookable`) & 3D intact/cracked armor meshes (`TODO-3D-036`); remove `CharacterSorting` & `SortingGroup`; re-author all 9 `CrabAnimationEvents` on 3D boss clips (`TODO-3D-035`). |
| `Assets/Prefabs/RestSpot.prefab` & `UpgradeMenu.prefab` | `RestSpot`: `Rigidbody2D`, `Collider2D`, `SpriteRenderer`, World-Space `EndRestPromptCanvas`. `UpgradeMenu`: World-Space `Canvas` (`worldui`) + 6 `TMPro.TextMeshPro` 3D meshes | `RestSpot`: 3D prop mesh + 3D trigger `SphereCollider`/`BoxCollider` (`Layers.RestSpots`) + solid `BoxCollider` + child `Transform spawnPoint` (`TODO-3D-047`) + billboarded prompt. `UpgradeMenu`: convert `TextMeshPro` -> `TextMeshProUGUI` (`TMP_Text`) and switch to Screen-Space UI or camera-billboarded World-Space Canvas (`TODO-3D-064`, `TODO-3D-065`). |
| `chest.prefab`, `Pearl.prefab`, `Planks.prefab`, `FinishDoorObject.prefab`, `JumpOffCliff.prefab`, `PickUpFishingRod.prefab`, `PickUpLantern.prefab`, `HookableHint.prefab` | `Rigidbody2D` / `Collider2D`, `SpriteRenderer`, `SortingGroup`, `Light2D` (on `PickUpLantern`, `HookableHint`) | Replace with 3D prop meshes, 3D solid/trigger `BoxCollider`/`SphereCollider`s on their existing layers (`Hookable`, `Pickup`, `Interactables`, `Walls`), 3D Point `Light`s instead of `Light2D`, `SpawnLoot` event on 3D `chest`, and `WorldSpaceBillboard` on `HookableHint` & `InteractPromptCanvas`. |
| `CutableGrass1..5.prefab`, `weed.prefab`, `FallingShip.prefab`, `Mermaid.prefab`, `stair.prefab` | `Collider2D`, `SpriteRenderer`, `SortingGroup`, 2D `.anim` sprite sequences | `CutableGrass`: 3D trigger collider + uncut/cut 3D kelp meshes (`SeaWeed3DLit`, `TODO-3D-045`). `FallingShip`: 3D shipwreck mesh + 3D vertical drop animation + 3D wall collider (`TODO-3D-056`). `Mermaid`: 3D rig from `Assets/3DModels/mermaid mp.blend` + 3D flee animation. `stair`: replace with 3D stair mesh + smooth sloped ramp `BoxCollider` on `Layers.Ground` (`TODO-3D-042`). |
| All Trigger Prefabs (`ArenaIntensityEmitter`, `MusicChangeTrigger`, `MusicParameterChangeTrigger`, `BossHealthBarTrigger`, `EndGameDoor`, `Popups/Triggers/*.prefab`) | `Collider2D` (+ `Rigidbody2D` on music/intensity triggers; `Light2D` on `Overlay/MusicChangeTrigger`) | Replace `Collider2D`/`Rigidbody2D` with 3D `BoxCollider`/`SphereCollider` (`isTrigger = true`, sized ~3–4m tall along Y so the 3D player cannot bypass them); replace `Light2D` on `UpgradePointObtainedNotification` (`TODO-3D-046`). |
| `Assets/Scenes/FinalTutorial.unity` (guided by `Assets/Scenes/FinalTutorial 1.unity` & `Map.prefab`) | Currently stripped greybox (`VeryBadGrayArena`); `FinalTutorial 1.unity` has complete 2D layout | Block out and dress the complete 3D seabed level (`Tutorial` -> `Mermaid` intro -> `PickUpLantern` -> `Drowned`/`Bass`/`Shrimp` rooms -> `Planks`/`FinishDoorObject`/`chest` -> `JumpOffCliff` -> `FallingShip` -> `RestSpot` & `UpgradeMenu` -> `Crab` boss arena with `Column1.fbx` flashing pillars & `EndGameDoor`) matching `FinalTutorial 1.unity`. |

---

## 4. Dependency-Ordered Phased Implementation Roadmap

```mermaid
flowchart TD
    D["Team Decisions (Section 2)"] --> P0["Phase 0: URP 3D Pipeline, Physics Matrix, Layers & Core 3D Shaders"]
    P0 --> P1["Phase 1: Core 3D Contracts — TargetFinder, Hitable, Hitboxes & IHookable"]
    P1 --> P2["Phase 2: 3D Camera Rig, Input Aiming, Player Movement, Lantern & FMOD Listener"]
    P2 --> P3["Phase 3: Player Combat, 3D Slash VFX & Fishing-Rod Hook / Aim System"]
    P3 --> P4["Phase 4: Interactions, Rest Spots, Pearls, Hookable Props & World-Space UI"]
    P3 --> P5["Phase 5: Standard 3D Enemies (Bass, Drowned, Shrimp), Projectiles & Ping-Pong"]
    P4 --> P6["Phase 6: 3D Crab Boss Fight, Back-Armor Hook, Shockwaves & Flashing Columns"]
    P5 --> P6
    P6 --> P7["Phase 7: Full 3D Level Assembly, Set-Pieces, Scene Triggers & Water/Particle VFX"]
    P7 --> P8["Phase 8: Retire Legacy 2D Systems, Package Cleanup & End-to-End Verification"]
```

---

### Phase 0: Project Foundation — URP 3D Pipeline, Physics Matrix, Layers & Core Shaders

1. **Objectives**
   - Eliminate hidden URP rendering and 3D physics configuration blockers before modifying gameplay code.
   - Establish the 3D `Ground` vs. `Walls` layer architecture and 3D `DynamicsManager` collision matrix.
   - Port core character/prop Lit & Flashing shaders from 2D `Sprite Lit` to 3D URP `Lit` so 3D meshes render with lighting, shadows, damage flashes, and death dissolve.
2. **Tasks to Complete**
   - **[Required]** Fix `ProjectSettings/QualitySettings.asset`: assign `Assets/Settings/3D.asset` to all 6 quality levels (`Very Low`–`Ultra`), removing broken GUID `681886c5eb7344803b6206f758bf0b1c`.
   - **[Required]** Update `Assets/Settings/3D.asset` (`m_RequireDepthTexture: 1`, `m_RequireOpaqueTexture: 1`, `m_SoftShadowsSupported: 1`, `m_AdditionalLightShadowsSupported: 1`) and `Assets/Settings/3D_Renderer.asset` (`m_RenderingMode: Forward+` [`2`], optional SSAO renderer feature).
   - **[Required]** Add Layer `20: Ground` in `ProjectSettings/TagManager.asset` and expose `Layers.Ground` in `Assets/Scripts/Layers.cs` (`TODO-3D-001`).
   - **[Required]** Configure `ProjectSettings/DynamicsManager.asset` 3D Layer Collision Matrix (replicate `Physics2DSettings.asset` `PlayerAirborne` exclusions and trigger-layer matrix).
   - **[Required]** Switch `Assets/Materials/Greybox.mat` from `2D/Sprite-Lit-Default` to `Universal Render Pipeline/Lit`, create a 3D `UniversalLitSubTarget` variant of `Assets/ShaderGraphs/Flashing.shadergraph` (exposing `_FlashAmount` and `_Dissolve` / dithered alpha), and migrate `Assets/Scripts/FlashController.cs` (`TODO-3D-043`) from `SpriteRenderer` to `Renderer[]`.
   - **[Optional]** Create a reusable zero-friction `Assets/Materials/CharacterZeroFriction.physicMaterial` (`dynamicFriction = 0, staticFriction = 0, frictionCombine = Minimum`) for character `CapsuleCollider` walls-sliding.
3. **Relevant Scripts, Prefabs, and Other Assets**
   - Scripts: `Assets/Scripts/Layers.cs` (`TODO-3D-001`), `Assets/Scripts/FlashController.cs` (`TODO-3D-043`).
   - Settings & Shaders: `ProjectSettings/QualitySettings.asset`, `ProjectSettings/GraphicsSettings.asset`, `ProjectSettings/TagManager.asset`, `ProjectSettings/DynamicsManager.asset`, `Assets/Settings/3D.asset`, `Assets/Settings/3D_Renderer.asset`, `Assets/ShaderGraphs/Flashing.shadergraph`, `Assets/Materials/Greybox.mat`, `Assets/Materials/SpritesFlashy.mat`.
   - Test Scene: `Assets/Scenes/3DKiryu.unity` (`VeryBadGrayArena.fbx` floor assigned to `Ground`, walls assigned to `Walls`).
4. **Dependencies and Prerequisites**
   - Team alignment on Section 2 decisions (specifically world scale `1 unit = 1m` and camera angle).
5. **Expected Result**
   - `3DKiryu.unity` renders 3D meshes with real-time URP 3D directional + point lights and shadows across all quality tiers; `FlashController.FlashOnce()` flashes multi-mesh 3D models white without `NullReferenceException`; 3D physics distinguishes walkable `Ground` from blocking `Walls`.
6. **Testing and Verification Criteria**
   - Switch between `Very Low`, `Medium`, and `Ultra` in Unity Quality Settings and confirm `QualitySettings.renderPipeline` resolves to `3D.asset` with active 3D shadows and >4 simultaneous point lights (`Forward+`).
   - Drop a test 3D `Rigidbody` capsule onto `VeryBadGrayArena` in `3DKiryu.unity`: verify it rests on `Ground`, blocks on `Walls`, passes through `Walls` when switched to layer `PlayerAirborne`, and flashes white via `FlashController`.

---

### Phase 1: Core Shared Contracts — Spatial Queries, Combat Hitboxes & Hookable Interfaces

1. **Objectives**
   - Migrate all shared base classes, interfaces, and spatial query utilities from `Vector2` / `Collider2D` / `Physics2D` to `Vector3` / `Collider` / `Physics` in a single coordinated compile pass so Player, Enemy, and Prop subsystems can migrate cleanly without circular signature conflicts.
2. **Tasks to Complete**
   - **[Required]** Migrate `TargetFinder.cs` (`TODO-3D-002`) to `Physics.OverlapSphereNonAlloc`, `Collider`, `GetComponentInParent<T>()`, and horizontal `XZ`-projected `Vector3` distance/angle queries.
   - **[Required]** Update `Hitable.cs` (`TODO-3D-003`) `TakeDamage` / `OnTakeDamage` signatures from `Vector2` to `Vector3` (updating override stubs across subclasses so the project compiles cleanly).
   - **[Required]** Migrate `Hitbox.cs` (`TODO-3D-004`), `PermanentHitbox.cs` (`TODO-3D-005`), and `ShockwaveHitbox.cs` (`TODO-3D-006`) to 3D `Collider`, 3D `Rigidbody`, `OnTriggerStay(Collider)`, `(diameter, waveHeight, diameter)` XZ shockwave expansion, elevated `Physics.Linecast`, and `Vector3` directions; update `AttackData.cs` (`TODO-3D-013`) `UnityEvent<Vector3> slash`.
   - **[Required]** Update `IHookable.cs` (`TODO-3D-021`) and `HookableObjectBase.cs` (`TODO-3D-027`) (`Hook`, `GetPosition`, `GetVisualPosition`) from `Vector2` to `Vector3` (updating override signatures in subclasses).
   - **[Required]** Update `ITriggerable.cs` (`TODO-3D-053`) and `TriggerableObject.cs` (`TODO-3D-054`) `Trigger` parameter from `Collider2D` to `Collider`.
3. **Relevant Scripts, Prefabs, and Other Assets**
   - Scripts: `StaticUtilities/TargetFinder.cs` (`TODO-3D-002`), `Hitable.cs` (`TODO-3D-003`), `Hitbox.cs` (`TODO-3D-004`), `PermanentHitbox.cs` (`TODO-3D-005`), `ShockwaveHitbox.cs` (`TODO-3D-006`), `Player/AttackData.cs` (`TODO-3D-013`), `Player/IHookable.cs` (`TODO-3D-021`), `Scene/Hookable/HookableObjectBase.cs` (`TODO-3D-027`), `Scene/ITriggerable.cs` (`TODO-3D-053`), `Scene/ScriptedObjects/TriggerableObject.cs` (`TODO-3D-054`), plus signature updates on subclasses.
4. **Dependencies and Prerequisites**
   - **Phase 0** completed (`Layers.Ground` vs `Layers.Walls` available).
5. **Expected Result**
   - The entire `Assembly-CSharp` project compiles with zero errors against 3D `Vector3` and `UnityEngine.Collider` core contracts.
6. **Testing and Verification Criteria**
   - Zero C# compiler errors or missing interface implementations in Unity/Rider.
   - Unit/sandbox test in `3DKiryu.unity`: activate a 3D `Hitbox`, a moving `PermanentHitbox`, and an expanding `ShockwaveHitbox` behind and in front of a 3D `Column1.fbx` obstacle (`Layers.Walls`), verifying `Hitable.OnTakeDamage(Vector3)` receives horizontal `XZ` directions and the column blocks `ShockwaveHitbox` while the `Ground` floor does not.

---

### Phase 2: 3D Camera Rig, Input Aiming, Player Movement, Lantern & FMOD Listener

1. **Objectives**
   - Deliver a fully playable 3D Player character in the 3D greybox arena with camera-relative `XZ` movement, 3D ray-plane mouse & stick aiming, 3D cliff jumping, 3D lantern/world lighting, and properly oriented 3D FMOD spatial audio.
2. **Tasks to Complete**
   - **[Required]** Migrate `CameraController.cs` (`TODO-3D-007`) to 3D rig follow + `XZ` look-ahead + `SetPosition(Vector3)`, and migrate `CameraShake.cs` (`TODO-3D-008`) to camera-local child/view-plane offsets.
   - **[Required]** Migrate `PlayerInputHandler.cs` (`TODO-3D-009`) `LookDirection` & `AimDirection` to `Vector3` world-`XZ` vectors (ray-plane intersection `ScreenPointToRay` -> `Plane(Vector3.up, pivotPos)` for Mouse; camera-yaw-transformed stick vector for Gamepad).
   - **[Required]** Migrate `PlayerController.cs` (`TODO-3D-010`, `TODO-3D-011`) to 3D `Rigidbody` + `CapsuleCollider`, fix the broken WIP camera-relative `Vector3` velocity math (preserving `rb.linearVelocity.y`), add smooth Y-axis character rotation, migrate `"Stairs"` triggers to `OnTriggerEnter`/`Exit`, and migrate `TryStartCliffJump` / `UpdateCliffJump` / `OnTakeDamage` to true 3D `(X, Y, Z)` arcs and `ForceMode.Impulse`.
   - **[Required]** Migrate `Lanthern.cs` (`TODO-3D-019`) from `Light2D` to a 3D Point `Light` (`lanternLight`) + scene `Directional Light` / `RenderSettings.ambientIntensity` (`globalLight`), and migrate `LanternPendulum.cs` (`TODO-3D-020`) to a 2-axis local-space 3D spherical spring-damper.
   - **[Required]** Move `FMODUnity.StudioListener` from `Player.prefab` to `Main Camera` with `attenuationObject` bound to `Player`, and convert `Player.prefab` (removing `Rigidbody2D`, `Collider2D`, `feet`, `CharacterSorting`, `SortingGroup`, `Light2D`s; attaching 3D Fisherman rig/placeholder + 3D Animator).
3. **Relevant Scripts, Prefabs, and Other Assets**
   - Scripts: `CameraController.cs` (`TODO-3D-007`), `CameraShake.cs` (`TODO-3D-008`), `Player/PlayerInputHandler.cs` (`TODO-3D-009`), `Player/PlayerController.cs` (`TODO-3D-010`, `TODO-3D-011`), `Player/Lanthern.cs` (`TODO-3D-019`), `LanternPendulum.cs` (`TODO-3D-020`).
   - Prefabs & Scenes: `Assets/Prefabs/Player.prefab`, `Assets/Scenes/3DKiryu.unity`, 3D Fisherman model & 3D Animator Controller (`frontHeal` clip retaining `Flash` Animation Event).
4. **Dependencies and Prerequisites**
   - **Phases 0 & 1** completed.
5. **Expected Result**
   - Player walks smoothly across flat 3D ground, up/down 3D ramps/stairs, and jumps down 3D cliffs; mouse cursor and gamepad sticks aim accurately in 3D world space; lantern casts 3D dynamic light/shadows, swings in 2 axes during 3D movement, and dims world lighting as HP drops; FMOD stereo panning stays aligned with the screen regardless of player facing angle.
6. **Testing and Verification Criteria**
   - Verify WASD and Left-Stick move straight up/down/left/right relative to the 3D camera at equal speed (`moveSpeed = 5`), including diagonal clamping, without floating or snagging on 3D walls/ramps.
   - Place markers at 8 compass angles around the player and verify `LookDirection` points directly under the mouse cursor at screen corners (testing perspective foreshortening correction).
   - Walk in circles around a looping 3D FMOD sound source: confirm left/right headphone panning matches screen left/right even when the player faces toward the camera (`-Z`).
   - Trigger lantern heal (`Q` / `Circle` / `B`), take test damage, and die: verify 3D lights blink, flash on the `Flash` animation event, dim proportionally to HP, and fade out to black on death.

---

### Phase 3: Player Combat, 3D Slash VFX & Fishing-Rod Hook Utility

1. **Objectives**
   - Restore full 3-hit melee knife combos, secondary kick attacks, directional dashing, autolock, and the slow-motion fishing-rod aiming & hooking mechanic in 3D `XZ` space.
2. **Tasks to Complete**
   - **[Required]** Migrate `PlayerCombat.cs` (`TODO-3D-012`) to 3D `Rigidbody` (`ForceMode.Impulse`), `Physics.OverlapSphere` in `UpdateNearestEnemy()`, Y-axis hitbox rotation `Quaternion.LookRotation(currentDirection, Vector3.up)`, camera-relative dash vector, and 3D character facing during attacks and utility aiming.
   - **[Required]** Migrate `Slash.cs` (`TODO-3D-014`) and `VerticalSlash.cs` (`TODO-3D-015`) to 3D `Vector3` orientations and 3D mesh/particle slash arcs; convert `KnifeWeapon.prefab` and `Kick.prefab` to 3D `BoxCollider` triggers and rebind `AttackData.slash` `UnityEvent<Vector3>` Inspector listeners.
   - **[Required]** Migrate `UtilityItem.cs` (`TODO-3D-022`), `UtilityItemData.cs` (`TODO-3D-023`), and `TargeChooseUtility.cs` (`TODO-3D-024`) to 3D Y-axis aiming cone rotation, 3D convex wedge `MeshCollider` triggers (`DefaultTrigger`, `SmartTrigger` on `UtilityItem.prefab`), elevated `Physics.Raycast` wall line-of-sight checks, and 3D `Vector3` target reticle positioning.
   - **[Required]** Migrate `FishingRodAimEffect.cs` (`TODO-3D-025`) and `NewUnlitUniversalRFishingRodAimOverlay.shader` (`TODO-3D-026`) to 3D horizontal `Physics.Raycast` occlusion around `Vector3.up` and perspective-accurate 3D world-XZ cone projection.
3. **Relevant Scripts, Prefabs, and Other Assets**
   - Scripts & Shaders: `Player/PlayerCombat.cs` (`TODO-3D-012`), `Player/Slash.cs` (`TODO-3D-014`), `VerticalSlash.cs` (`TODO-3D-015`), `Player/UtilityItem.cs` (`TODO-3D-022`), `Player/UtilityItemData.cs` (`TODO-3D-023`), `Player/Utility/TargeChooseUtility.cs` (`TODO-3D-024`), `Player/Utility/FishingRodAimEffect.cs` (`TODO-3D-025`), `ShaderGraphs/NewUnlitUniversalRFishingRodAimOverlay.shader` (`TODO-3D-026`).
   - Prefabs & Materials: `Assets/Prefabs/Weapons/KnifeWeapon.prefab`, `Assets/Prefabs/Weapons/Kick.prefab`, `Assets/Prefabs/Weapons/UtilityItem.prefab`, `Assets/Prefabs/Overlay/FishingRodAim.prefab`, `Assets/Materials/FishingRodAimMaterial.mat`.
4. **Dependencies and Prerequisites**
   - **Phases 1 & 2** completed.
5. **Expected Result**
   - 3-hit knife combo, heavy finisher particles, kick, dash (and Double Dash upgrade), melee autolock, and tap-vs-hold smart fishing-rod aiming/slow-motion/wall-shadowing operate seamlessly in 3D.
6. **Testing and Verification Criteria**
   - Attack in all 8 directions around a 3D dummy target: verify autolock snaps within the `180°` forward half-sphere, hitboxes sweep horizontally on `XZ` (never tilting vertically into the floor), and slash VFX align with the 3D swing plane.
   - Hold Right-Mouse / Right-Stick near a 3D wall/column: verify slow-motion activates (`0.66x`, or `0.33x` with upgrade), the 3D aim cone matches actual `TargetChooseUtility` hook range at both horizontal and vertical screen angles, 3D walls cast accurate occlusion shadows in the cone, and targets behind 3D walls cannot be hooked while targets in open view display `chosenTargetSprite` directly above their 3D position.

---

### Phase 4: Interactions, Rest Spots, Pickups, Hookable Props & World-Space UI

1. **Objectives**
   - Migrate all interactive world objects, checkpoint/respawn handling, pearl magnetic pickups, hookable doors/chests/planks, cuttable foliage, and world-space UI prompts/upgrade menus to 3D.
2. **Tasks to Complete**
   - **[Required]** Migrate `PlayerInteractor.cs` (`TODO-3D-016`) to `Physics.OverlapSphereNonAlloc` (selecting nearest `InteractiveBase` and clearing prompt when exiting range) and `Vector3.Distance`.
   - **[Required]** Migrate `PlayerInventory.cs` (`TODO-3D-017`) to `Physics.OverlapSphereNonAlloc` and `BasePearl.cs` (`TODO-3D-018`) to 3D `Collider` + `Vector3.MoveTowards` (fixing Z-zeroing attraction); fix horizontal `XZ` loot scatter in `baseChest.cs` (`TODO-3D-028`) and `DropLootOnEvent.cs` (`TODO-3D-029`).
   - **[Required]** Fix `RestSpotManager.cs` (`TODO-3D-047`) `RespawnPlayer()` to spawn at `RestSpot`'s horizontal `XZ` `spawnPoint` (instead of vertical `+ Vector3.up`) and snap `CameraController.SetPosition(Vector3)`.
   - **[Required]** Update `Planks.cs` (`TODO-3D-030`), `TutorialFinalDoor.cs` (`TODO-3D-031`), `TutorialFinishDoor.cs` (`TODO-3D-032`), and `CuttableGrass.cs` (`TODO-3D-045` + 3D `SeaWeedLit` ShaderGraph) to 3D meshes and 3D colliders.
   - **[Required]** Add 3D camera billboarding to `InputPromptVisual.cs` (`TODO-3D-063`) and `WorldSpaceBillboard` (`HookableHint.prefab`, `EndRestPromptCanvas`, `HealWhenLowPrompt`), and migrate `UpgradeMenu.cs` (`TODO-3D-064`) + `DescriptionBox.cs` (`TODO-3D-065`) from XY `TMPro.TextMeshPro` to `TMP_Text` (`TextMeshProUGUI`) on Screen-Space UI (or billboarded overlay World-Space Canvas).
3. **Relevant Scripts, Prefabs, and Other Assets**
   - Scripts: `Player/PlayerInteractor.cs` (`TODO-3D-016`), `Player/PlayerInventory.cs` (`TODO-3D-017`), `Player/BasePearl.cs` (`TODO-3D-018`), `baseChest.cs` (`TODO-3D-028`), `DropLootOnEvent.cs` (`TODO-3D-029`), `Scene/Hookable/Planks.cs` (`TODO-3D-030`), `Scene/Hookable/TutorialFinalDoor.cs` (`TODO-3D-031`), `Scene/Hookable/TutorialFinishDoor.cs` (`TODO-3D-032`), `CuttableGrass.cs` (`TODO-3D-045`), `RestSpots/RestSpotManager.cs` (`TODO-3D-047`), `Player/Prompts/InputPromptVisual.cs` (`TODO-3D-063`), `Menus/Upgrades/UpgradeMenu.cs` (`TODO-3D-064`), `Menus/Upgrades/DescriptionBox.cs` (`TODO-3D-065`).
   - Prefabs & Shaders: `Pearl.prefab`, `chest.prefab`, `RestSpot.prefab`, `UpgradeMenu.prefab`, `Planks.prefab`, `FinishDoorObject.prefab`, `JumpOffCliff.prefab`, `PickUpFishingRod.prefab`, `PickUpLantern.prefab`, `HookableHint.prefab`, `InteractPromptCanvas.prefab`, `KickPromptCanvas.prefab`, `CutableGrass1..5.prefab`, `SeaWeedLit.shadergraph`.
4. **Dependencies and Prerequisites**
   - **Phases 1–3** completed.
5. **Expected Result**
   - Player can pick up the 3D lantern and fishing rod, hook 3D chests/planks/doors, collect scattered 3D pearls at any `(X, Y, Z)` location, slice 3D seaweed (which regrows after resting), rest and buy upgrades without tilted/clipped UI text, and respawn cleanly beside the 3D rest spot upon death.
6. **Testing and Verification Criteria**
   - Hook a 3D `chest.prefab` placed at `Z = 25`: confirm `SpawnLoot` event fires, pearls scatter horizontally on `XZ` around `(X, Y, 25)` (never snapping to `Z = 0` or floating vertically), magnetize smoothly into the player in 3D, and increment `CurrencyUI`.
   - Cut 3D grass, rest at `RestSpot`, open `UpgradeMenu`, purchase an upgrade, exit rest spot, and verify grass resets and `UpgradeMenu` text never clips into nearby 3D walls.
   - Die and respawn via `DrownPanel` (`DieTpEmitter.Respawn`): confirm player spawns grounded at `RestSpot.spawnPoint` (not dropped onto the top of the rest spot!) and the 3D camera snaps cleanly.

---

### Phase 5: Standard 3D Enemies (`Bass`, `Drowned`, `Shrimp`), Projectiles & Ping-Pong Physics

1. **Objectives**
   - Migrate `BaseEnemy` and all three standard enemy archetypes (`ChargingEnemy`/`Bass`/`BassScripted`, `Drowned`, `Shrimp` + `Bubble` projectile) to 3D physics, 3D rigs/animations, and 3D hook-stun-kick ping-pong ricochet combat.
2. **Tasks to Complete**
   - **[Required]** Migrate `BaseEnemy.cs` (`TODO-3D-033`) to 3D `Rigidbody` (freeze rotations), 3D `Collider[] hurtbox`, `Vector3` knockback (`ForceMode.Impulse`), `Vector3` `HookRoutine`/`PullTowards` (preserving ground Y elevation!), 3D `OnCollisionStay(Collision)` ping-pong wall/enemy ricochet damage, and 3D `Renderer` shadow-casting toggle + shader dissolve/dither `FadeOut()`.
   - **[Required]** Migrate `ChargingEnemy.cs` (`TODO-3D-034`) (`Bass`, `BassScripted`) to `Physics.OverlapSphere`, elevated `Physics.Linecast`, 3D `XZ` sinusoidal swim/plunge (`Vector3.Cross(Vector3.up, dirXZ)`), `OnCollisionStay(Collision)` wall-stun (`EnemyState.Vulnerable`), and 3D Y-axis mesh & bubble trail rotation; author `WindUpEnded` event on 3D Bass wind-up clip.
   - **[Required]** Migrate `Drowned.cs` (`TODO-3D-037`) to `Physics.OverlapSphere`, `Vector3.Distance`, gravity-preserving `XZ` lurch velocity, and 3D Y-axis rotation; author all 6 required Animation Events (`AllowMove`, `ForbidMove`, `ActivateHitbox`, `DeActivateHitbox`, `GetStuck`, `RecoveryEnd`) on 3D Drowned clips.
   - **[Required]** Migrate `Shrimp.cs` (`TODO-3D-038`) and `ProjectileMovement.cs` (`TODO-3D-039`) (+ `Bubble.prefab`) to `Physics.OverlapSphere`, 3D Y-axis Shrimp rotation, `Quaternion.LookRotation(shootDirection3D, Vector3.up)`, and 3D `Rigidbody` (`useGravity = false`) flying along `transform.forward * speed`.
   - **[Optional / Polish]** Migrate and re-enable `KickTrajectoryVisual.cs` (`TODO-3D-040`) using 3D `XZ` `Physics.Raycast` and ground-aligned 3D quads/decals or `LineRenderer`.
3. **Relevant Scripts, Prefabs, and Other Assets**
   - Scripts: `Enemies/BaseEnemy.cs` (`TODO-3D-033`), `Enemies/ChargingEnemy.cs` (`TODO-3D-034`), `Enemies/Drowned.cs` (`TODO-3D-037`), `Enemies/Shrimp.cs` (`TODO-3D-038`), `Enemies/ProjectileMovement.cs` (`TODO-3D-039`), `Enemies/KickTrajectoryVisual.cs` (`TODO-3D-040`).
   - Prefabs: `Assets/Prefabs/Enemies/Bass.prefab`, `Drowned.prefab`, `Shimp.prefab`, `Assets/Prefabs/Bubble.prefab`, `Assets/Prefabs/Enemies/Prompts/KickTrajectoryVisual.prefab`.
4. **Dependencies and Prerequisites**
   - **Phases 1–3** completed.
5. **Expected Result**
   - All three regular enemy types detect, chase/retreat, attack, get stunned on missed attacks/wall crashes, get hooked and pulled in 3D, display camera-billboarded kick prompts, ricochet off 3D walls and other enemies when kicked (`Pingponged`), dissolve on death, drop pearls on `XZ`, and respawn cleanly after resting.
6. **Testing and Verification Criteria**
   - **Bass test:** Provoke charge into a 3D wall (`Layers.Walls`) -> verify it enters `Vulnerable` state (`2x` damage modifier + flash) and does **not** prematurely stun against the 3D `Ground` floor.
   - **Drowned test:** Verify lurching walk cadence (`AllowMove`/`ForbidMove`), dodge its attack so it misses -> verify `GetStuck` triggers `3s` `Vulnerable` window and `RecoveryEnd` returns it to `Idle` without hanging.
   - **Shrimp test:** Verify 3D bubble projectiles fly straight toward player chest height in `XZ`, damage the player on hit, and destroy themselves on 3D `Walls` after `wallCollisionDelay`.
   - **Hook + Kick Ping-Pong test:** Hook each enemy -> verify `PullTowards` pulls it along the 3D ground to `afterHookDistance` without snapping `Z` to `0`, `KickPromptCanvas` faces the camera regardless of enemy Y rotation, and kicking (`Space` / `L2` / `LT`) launches the enemy into a 3D wall or second enemy for `40% maxHP + 1` ping-pong collision damage!

---

### Phase 6: 3D Boss Fight (`Crab`), Back-Armor Hook & Arena Columns/Shockwaves

1. **Objectives**
   - Migrate the multi-phase `Crab` boss encounter, 3D obstacle avoidance around arena columns, 3-wave column-occluded 3D shockwaves, rear-shell hookable armor plates, and synchronized 3D column flash lighting.
2. **Tasks to Complete**
   - **[Required]** Migrate `Crab.cs` (`TODO-3D-035`) to `Physics.OverlapSphere`, elevated horizontal 3D `Physics.SphereCast` obstacle avoidance (`Quaternion.AngleAxis(angle, Vector3.up)`), smooth Y-axis rotation (`transform.forward`), 3D `XZ` `IsPointBehind(Vector3)`, full `Vector3 hookPointInitialLocalPos` caching, and 3D `JumpAttack` / `MoveTowardsTarget` (with optional vertical Y parabola during jumps).
   - **[Required]** Migrate `CrabHookPoint.cs` (`TODO-3D-036`) to a rear-mounted 3D carapace armor mesh/socket (toggling intact vs cracked/vulnerable 3D visuals without 2D North/South sprite or `sortingOrder` swaps) + billboarded `hookableHint` + `Vector3` `Hook`.
   - **[Required]** Migrate `ColumnsFlash.cs` (`TODO-3D-044`) from `List<Light2D>` to `List<Light>` (3D Point/Spot lights paired with 3D `FlashController` on `Assets/3DModels/Column1.fbx` arena pillars).
   - **[Required]** Assemble `Assets/Prefabs/Enemies/Crab.prefab` with 3D Crab skeletal rig, 3D hurtboxes/hitboxes, 3D cylinder `ShockwaveHitbox`, `CrabAnimationEvents` on the 3D `Animator`, and all 9 required Animation Events across walk, claw attack, jump, and smash clips.
3. **Relevant Scripts, Prefabs, and Other Assets**
   - Scripts: `Enemies/Crab.cs` (`TODO-3D-035`), `Enemies/CrabHookPoint.cs` (`TODO-3D-036`), `ColumnsFlash.cs` (`TODO-3D-044`), `ShockwaveHitbox.cs` (`TODO-3D-006`), `CrabAnimationEvents.cs`, `CrabHealthBar.cs`.
   - Prefabs & Models: `Assets/Prefabs/Enemies/Crab.prefab`, `Assets/3DModels/Column1.fbx`, `Assets/3DModels/VeryBadGrayArena.fbx`, `Assets/Prefabs/Enemies/CrabStuff/CrabHealthBar.prefab`.
4. **Dependencies and Prerequisites**
   - **Phases 1–5** completed.
5. **Expected Result**
   - Complete 3-phase 3D Crab boss battle: Crab steers around 3D columns, performs claw and jump attacks, leaps to `arenaCenter` at `66.6%` and `33.3%` HP with `999999` armor, unleashes 3 expanding 3D ground shockwaves accompanied by flashing 3D arena columns (whose pillars block the shockwave linecast!), exposes its glowing cracked rear armor, requires the player to Circle behind its 3D `transform.forward` back hemisphere to rip the armor off with the fishing rod, updates `CrabHealthBar` chunks and FMOD `"FinishCrab"` music parameter on death, and resets cleanly if the player dies and respawns!
6. **Testing and Verification Criteria**
   - Fight the 3D Crab through both `66.6%` and `33.3%` armor thresholds to `0` HP:
     - Stand behind a 3D `Column1` pillar during `SmashAttack` -> confirm `ShockwaveHitbox`'s 3D `Physics.Linecast` blocks damage behind the column while hitting in open line-of-sight, and `ColumnsFlash` smoothly fades 3D lights + column emission.
     - Try hooking `CrabHookPoint` from in front of the Crab -> confirm `AllowedToHook()` / `IsPointBehind` rejects frontal hooks; run behind the 3D Crab -> confirm `hookableHint` activates and hooking strips armor and updates `CrabHealthBar`.
     - Intentionally die mid-Phase 2 -> confirm `Crab.Respawn()` resets HP, armor phase (`0`), hitboxes, shockwave clones, and `CrabHealthBar` visibility cleanly.

---

### Phase 7: Full 3D Level Assembly, Narrative/Audio Triggers, Set-Pieces & VFX Polish

1. **Objectives**
   - Migrate all remaining scene triggers, dynamic music intensity volumes, scripted environmental set-pieces (`Mermaid`, `FallingShip`, `FallingCollumn`), 3D water distortion shaders, and 3D particle collision prefabs, and assemble the complete playable 3D level in `Assets/Scenes/FinalTutorial.unity` matching every encounter and beat in `Assets/Scenes/FinalTutorial 1.unity`.
2. **Tasks to Complete**
   - **[Required]** Migrate all 13 trigger & notification scripts to 3D `OnTriggerEnter(Collider)` / `OnTriggerExit(Collider)` and 3D `Light`: `UpgradePointObtainedNotification.cs` (`TODO-3D-046`), `CrabHpBarTrigger.cs` (`TODO-3D-048`), `ScriptedEnemyActionTrigger.cs` (`TODO-3D-049`), `ComicAppearTrigger.cs` (`TODO-3D-050`), `CrabHealthbarTrigger.cs` (`TODO-3D-051`), `DialogueTrigger.cs` (`TODO-3D-052`), `EventTrigger.cs` (`TODO-3D-055`), `FallingShip.cs` (`TODO-3D-056`), `MusicChangeTrigger.cs` (`TODO-3D-057`), `ParameterChangeTrigger.cs` (`TODO-3D-058`), `IntensityMonitor.cs` (`TODO-3D-059`), `CollisionPopupTrigger.cs` (`TODO-3D-060`), `ConditionalRodCollisionPopupTrigger.cs` (`TODO-3D-061`), and `TrigerDialogueActivator.cs` (`TODO-3D-062`), plus convert all corresponding trigger prefabs to 3D `BoxCollider`/`SphereCollider` volumes.
   - **[Required]** Fix UI non-positional FMOD calls in `ComicPanel.cs` (`TODO-3D-066`) and `ToBeContinuedScreen.cs` (`TODO-3D-067`).
   - **[Required]** Migrate scripted 3D set-pieces: rig & animate `Assets/3DModels/mermaid mp.blend` on `Mermaid.prefab` (`FleingMermaid` `"Flea"` trigger), author 3D ship crash mesh/animation/collider on `FallingShip.prefab`, and author 3D falling column animation on `Column1.fbx` (`FallingCollumn` `"Fall"`/`"Revert"`).
   - **[Required]** Port `WaterDIstortion.shadergraph`, `WaterDistortion 1.shadergraph`, and `WaterTorrent.shadergraph` from `_CameraSortingLayerTexture` to 3D URP Transparent `Scene Color` (`_CameraOpaqueTexture`) + `Scene Depth`, switch `BloodParticles.mat` / `circleGradient.mat` to URP 3D Particle shaders, and switch all `12` particle prefabs' `CollisionModule` from `2D` (`collisionMode: 1`) to `3D` (`collisionMode: 0`) (removing embedded `EdgeCollider2D` helpers).
   - **[Required]** Assemble the complete 3D level in `Assets/Scenes/FinalTutorial.unity` using `Assets/Scenes/FinalTutorial 1.unity` as the room-by-room checklist (starting comic & Mermaid intro dialogue -> lantern pickup -> Drowned/Bass/Shrimp tutorial encounters & popup triggers -> scripted Bass ambush -> planks/doors/chests -> cliff jump -> falling ship -> upgrade point shrine & rest spots -> boss comic & Crab boss arena -> final hookable exit door & `ToBeContinued`).
3. **Relevant Scripts, Prefabs, and Other Assets**
   - Scripts: `TODO-3D-046`, `TODO-3D-048`–`TODO-3D-062`, `TODO-3D-066`, `TODO-3D-067`, `FleingMermaid.cs`, `FallingCollumn.cs`.
   - Assets & Scenes: `Assets/Scenes/FinalTutorial.unity`, `Assets/Scenes/FinalTutorial 1.unity` (reference), `Assets/3DModels/*`, `Mermaid.prefab`, `FallingShip.prefab`, all trigger prefabs, all 12 particle prefabs, `WaterDIstortion.shadergraph`, `WaterTorrent.shadergraph`, `DefaultVolumeProfile.asset`.
4. **Dependencies and Prerequisites**
   - **Phases 2–6** completed.
5. **Expected Result**
   - The entire game from `MainMenu.unity` through the end of `FinalTutorial.unity` is playable end-to-end in full 3D with complete narrative, tutorial popups, dynamic FMOD music transitions, underwater lighting/fog/refraction, and 3D VFX.
6. **Testing and Verification Criteria**
   - Walk through every trigger zone in `FinalTutorial.unity`: verify starting comic -> starting dialogue -> Mermaid 3D flee animation -> tutorial popups (input icons switching dynamically between Keyboard/Mouse, DualShock, and Xbox!) -> dynamic music `Intensity` ramping (`None` -> `Low` -> `High` via `IntensityMonitor`) -> `FallingShip` drop & checkpoint update -> `DialogueWithUpgradePointTrigger` awarding +1 Upgrade Point -> `BossFightComic` & `CrabHealthBar` arena lock-in -> post-Crab `TutorialFinalDoor` hook -> `ToBeContinued` screen.
   - Verify blood, dust, and cut-grass particles bounce/settle on 3D `Ground` meshes instead of falling infinitely through the floor.

---

### Phase 8: Retirement of Legacy 2D Systems, Package Cleanup & End-to-End Verification

1. **Objectives**
   - Remove deprecated 2D sorting/scaling scripts, clean up unused 2D physics components/layers/packages, and execute a full standalone build & regression pass.
2. **Tasks to Complete**
   - **[Required]** Verify zero prefabs or active scenes reference `CharacterSorting` (`TODO-3D-041`) or `StairZone` (`TODO-3D-042`), then remove `Assets/Scripts/CharacterSorting.cs` and `Assets/Scripts/StairZone.cs`.
   - **[Required]** Run an automated project scan confirming zero remaining `Rigidbody2D`, `Collider2D`, `SortingGroup`, `Light2D`, or `ShadowCaster2D` components exist in `Assets/Prefabs/` or build-enabled scenes (`MainMenu.unity`, `FinalTutorial.unity`).
   - **[Optional]** Clean up unused 2D layers (`SortingWalls`, `feet`, `onlyParticles`) in `TagManager.asset` and remove unused 2D packages (`com.unity.2d.animation`, `com.unity.2d.aseprite`, `com.unity.2d.psdimporter`, `com.unity.2d.spriteshape`, `com.unity.2d.tilemap`, `com.unity.2d.tilemap.extras`, and legacy `com.unity.postprocessing`) from `Packages/manifest.json` while **retaining `com.unity.2d.sprite`** (used by uGUI HUD, dialogue portraits, input icons, and comic panels!).
3. **Relevant Scripts, Prefabs, and Other Assets**
   - `Assets/Scripts/CharacterSorting.cs` (`TODO-3D-041`), `Assets/Scripts/StairZone.cs` (`TODO-3D-042`), `ProjectSettings/TagManager.asset`, `ProjectSettings/EditorBuildSettings.asset`, `Packages/manifest.json`.
4. **Dependencies and Prerequisites**
   - **Phases 0–7** completed and verified.
5. **Expected Result**
   - Clean, warning-free 3D Unity project with zero legacy 2D physics/renderer overhead, verified in a standalone Windows build (`Assets/Settings/Build Profiles/Windows.asset`).
6. **Testing and Verification Criteria**
   - **Full Regression Checklist (Standalone Build & Editor):**
     1. *Controls:* Full playthrough on Keyboard+Mouse AND Gamepad (Xbox & DualShock prompt switching, rumble, right-stick fishing-rod aim, restart hotkey `J`).
     2. *Physics & Geometry:* Stress-test dashing and ping-pong kicking enemies into every 3D corner, stair ramp, cliff jump, and boss column to confirm zero out-of-bounds clipping or snagging.
     3. *Death & Checkpoints:* Test death & respawn at every `RestSpot` and during each phase of the `Crab` boss fight.
     4. *Performance & Rendering:* Verify stable frame pacing under URP 3D `Forward+` across `Low`, `High`, and `Ultra` quality presets with zero missing-shader pink materials or null-reference exceptions in `Player.log`.
