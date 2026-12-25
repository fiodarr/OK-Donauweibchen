using System;
using System.Collections;
using FMODUnity;
using UnityEngine;

//TODO: [TODO-3D-010] Migrate `PlayerController` from 2D physics (`Rigidbody2D`, `Collider2D`, `OnTriggerEnter2D`/`Exit2D`) and 2D
// directional sprite parameters to 3D physics (`Rigidbody` + `CapsuleCollider`, or `CharacterController`) and 3D XZ movement/rotation.
// Why: `Rigidbody2D`, `Collider2D`, and `Collider2D.forceSendLayers` (a 2D-only API) do not function with 3D level geometry. Additionally,
// the WIP camera-relative code in `FixedUpdate` implicitly casts `mainCamera.transform.forward` to `Vector2` (discarding `.z`!), swaps
// `movement.x`/`movement.y`, overwrites vertical gravity velocity, and drives 2D `DirX`/`DirY` sprite blend trees instead of rotating a 3D rig.
// Approach: Replace `Rigidbody2D`/`Collider2D` with a 3D `Rigidbody` (freeze X/Z rotation, use `Collider.excludeLayers` or layer matrix) and
// `CapsuleCollider`; compute horizontal `Vector3` camera basis (`camForward.y = 0; camRight.y = 0`) with `moveDir = camForward * input.y + camRight * input.x`;
// set `rb.linearVelocity = new Vector3(moveDir.x * speed, rb.linearVelocity.y, moveDir.z * speed)`; smoothly rotate `visualRoot`/`transform`
// around Y (`Quaternion.LookRotation`) and drive a single 3D locomotion speed parameter; migrate `"Stairs"` triggers to `OnTriggerEnter`/`Exit` or 3D slope handling.
// Dependencies: Player.prefab, PlayerInputHandler, PlayerCombat, CharacterSorting (retire), Visuals.controller, Layers.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : Hitable
{
    private PlayerComponents playerComponents;
    private Camera mainCamera;

    private Coroutine stepsRoutine;

    [SerializeField] private EventReference footsteps;
    [SerializeField] private EventReference takeDamageSound;
    [SerializeField] private ParticleSystem walkingParticles;
    [SerializeField] private ParticleSystem damageParticles;
    [SerializeField] private Transform damPartPiv;
    [SerializeField] private float modelRotationSpeed = 10f;
    private bool isMoving = false;

    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody rb;

    public Vector3 FacingDirection { get; private set; }
    public Action OnDamaged;

    [SerializeField] private Collider solidCollider;

    //Cliff Jumping will be different in future
    [Header("Cliff Jump")]
    [SerializeField] private Transform visualRoot;
    [SerializeField] private float jumpVisualHeight = 1f;
    private AnimationCurve movementCurve = AnimationCurve.Linear(0, 0, 1, 1);
    private AnimationCurve heightCurve = AnimationCurve.EaseInOut(0, 0, 1, 0);

    [SerializeField] private Animator animator, damageScreenAnimator;

    private int originalLayer;

    private bool isPerformingCliffJump;
    private Vector3 jumpStart;
    private Vector3 jumpDestination;
    private float jumpDuration;
    private float jumpElapsed;
    private Vector3 visualStartPosition;

    private bool isOnStairs;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerComponents = GetComponent<PlayerComponents>();
        //solidCollider.forceSendLayers -= Layers.Enemy;
        
        originalLayer = gameObject.layer;
        mainCamera = Camera.main;

        rb.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        FacingDirection = Vector3.forward;
    }

    private void Update()   
    {
        if (GameManager.Instance.CurrentState != GameState.Gameplay) return;

        RefreshAimDirection();
    }

    public void RefreshAimDirection()
    {
        Vector2 input = playerComponents.inputHandler.MoveInput;
        Vector3 direction = GetCameraRelativeMovement(input);

        if (direction.sqrMagnitude > 0.001f)
        {
            FacingDirection = direction.normalized;
        }
    }

    private void FixedUpdate()
    {
        if (isPerformingCliffJump)
        {
            UpdateCliffJump();
            return;
        }

        if (playerComponents.combat.LockMove || playerComponents.status.movementLocked)
        {
            rb.linearVelocity = new Vector3
            (
                0f,
                rb.linearVelocity.y,
                0f
            );

            UpdateMovementAnimation(false);
            
            return;
        }

        Vector2 input = playerComponents.inputHandler.MoveInput;
        Vector3 movement = GetCameraRelativeMovement(input);
        
        //Here I should calculate final velocity, but adjust its direction to be forward for camera for W,
        //opposite for that for S, right for D, and left for A. It should be affected only by horizontal axis of camera
        //and shouldn't affect movespeed
        
        float speed = moveSpeed * (isOnStairs ? 0.7f : 1f);
        
        rb.linearVelocity = new Vector3(movement.x * speed, rb.linearVelocity.y, movement.z * speed);
        
        bool moving = movement.sqrMagnitude > 0.001f;

        if (moving)
        {
            FacingDirection = movement.normalized;
            
            Quaternion targetRotation = Quaternion.LookRotation(FacingDirection,  Vector3.up);
            
            visualRoot.rotation = Quaternion.Slerp(visualRoot.rotation, targetRotation, Time.deltaTime * modelRotationSpeed);

            if (stepsRoutine != null)
            {
                stepsRoutine = StartCoroutine(Footsteps());
                isMoving = true;
            }
        }
        else
        {
            isMoving = false;

            if (stepsRoutine != null)
            {
                StopCoroutine(stepsRoutine);
                stepsRoutine = null;
            }
        }
        
        UpdateMovementAnimation(moving);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Stairs"))
            isOnStairs = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Stairs"))
            isOnStairs = false;
    }

    //TODO: [TODO-3D-011] Migrate cliff jumping (`TryStartCliffJump`, `UpdateCliffJump`) and `OnTakeDamage` knockback from 2D XY to full 3D `(X, Y, Z)`.
    // Why: `TryStartCliffJump` currently takes a `Vector2 destination` (truncating `destinationPoint.transform.position.z`!) and fakes jump height by
    // offsetting `visualRoot.localPosition.y` while sliding the 2D body across a flat XY plane. `OnTakeDamage` also uses `Vector2` and `ForceMode2D.Impulse`.
    // Approach: Accept `Vector3 destination` so the player traverses true 3D elevation differences (`Vector3.Lerp(jumpStart, jumpDestination, movementT) + Vector3.up * arcHeight`)
    // via 3D `rb.MovePosition` (with `rb.isKinematic = true` or gravity suspended during jump, and `PlayerAirborne` exclusions configured in 3D `DynamicsManager`),
    // and update `OnTakeDamage` to `Vector3 damageDirection` using 3D `rb.AddForce(..., ForceMode.Impulse)`.
    // Dependencies: JumpOffObject, JumpOffCliff.prefab, Hitable, DynamicsManager.asset.
    public bool TryStartCliffJump(Vector3 destination, float duration, AnimationCurve movementC, AnimationCurve heightC)
    {
        if (isPerformingCliffJump ||
            duration <= 0f ||
            playerComponents.combat.LockMove ||
            playerComponents.status.movementLocked)
            return false;

        movementCurve = movementC;
        heightCurve = heightC;

        isPerformingCliffJump = true;
        gameObject.layer = LayerMask.NameToLayer("PlayerAirborne");

        jumpStart = rb.position;
        jumpDestination = destination;
        jumpDuration = duration;
        jumpElapsed = 0f;

        visualStartPosition = visualRoot.localPosition;

        rb.linearVelocity = Vector2.zero;

        isMoving = false;

        if (stepsRoutine != null)
        {
            StopCoroutine(stepsRoutine);
            stepsRoutine = null;
        }

        playerComponents.combat.SetExternalActionLock(true);

        return true;
    }

    private void UpdateCliffJump()
    {
        jumpElapsed += Time.fixedDeltaTime;

        float t = Mathf.Clamp01(jumpElapsed / jumpDuration);

        float movementT = movementCurve.Evaluate(t);

        rb.MovePosition(Vector2.Lerp(jumpStart, jumpDestination, movementT));

        float height = heightCurve.Evaluate(t) * jumpVisualHeight;

        visualRoot.localPosition = visualStartPosition + Vector3.up * height;

        if (t >= 1f)
        {
            rb.position = jumpDestination;
            visualRoot.localPosition = visualStartPosition;

            isPerformingCliffJump = false;
            playerComponents.combat.SetExternalActionLock(false);
            gameObject.layer = originalLayer;
        }
    }

    protected override void OnTakeDamage(Vector2 damageDirection, DamageData[] damage, float knockback)
    {
        OnDamaged?.Invoke();
        playerComponents.status.TakeDamage(damage);
        RuntimeManager.PlayOneShot(takeDamageSound);
        GamepadVibration.Instance.Vibrate(2, 0.1f);
        Vector3 knockbackDirection = new Vector3(
            damageDirection.x,
            0f,
            damageDirection.y);
        rb.AddForce(knockbackDirection * knockback, ForceMode.Impulse);
        playerComponents.lantern.Blink();
        Instantiate(damageParticles, damPartPiv.position, Quaternion.identity);
        if (damageScreenAnimator!=null)
            damageScreenAnimator.SetTrigger("hit");
        Debug.Log("Took Damage");
    }

    IEnumerator Footsteps()
    {
        while (isMoving)
        {
            RuntimeManager.PlayOneShot(footsteps);
            yield return new WaitForSeconds(0.4f);
        }

        stepsRoutine = null;
    }

    private Vector3 GetCameraRelativeMovement(Vector2 input)
    {
        Vector3 cameraForward = Vector3.ProjectOnPlane(mainCamera.transform.forward, Vector3.up)
            .normalized;
        Vector3 cameraRight = Vector3.ProjectOnPlane(mainCamera.transform.right, Vector3.up)
            .normalized;
        
        Vector3 movement = cameraForward * input.y + cameraRight * input.x;
        return movement;

    }

    private void UpdateMovementAnimation(bool isMoving)
    {
        if (isMoving || !walkingParticles.isEmitting)
        {
            walkingParticles.Play();
        }
        else if (!isMoving)
        {
            walkingParticles.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }
        
        animator.SetBool("IsMoving", isMoving);
    }
}