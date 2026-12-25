using System;
using System.Collections;
using FMODUnity;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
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
    private bool originalUseGravity;

    private bool isOnStairs;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerComponents = GetComponent<PlayerComponents>();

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
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            UpdateMovementAnimation(false);
            return;
        }

        Vector2 input = playerComponents.inputHandler.MoveInput;
        Vector3 movement = GetCameraRelativeMovement(input);

        float speed = moveSpeed * (isOnStairs ? 0.7f : 1f);

        rb.linearVelocity = new Vector3(movement.x * speed, rb.linearVelocity.y, movement.z * speed);

        bool moving = movement.sqrMagnitude > 0.001f;

        if (moving)
        {
            FacingDirection = movement.normalized;

            Quaternion targetRotation = Quaternion.LookRotation(FacingDirection, Vector3.up);
            visualRoot.rotation = Quaternion.Slerp(visualRoot.rotation, targetRotation, Time.fixedDeltaTime * modelRotationSpeed);

            if (stepsRoutine == null)
            {
                isMoving = true;
                stepsRoutine = StartCoroutine(Footsteps());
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

        originalUseGravity = rb.useGravity;
        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;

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
        float arcHeight = heightCurve.Evaluate(t) * jumpVisualHeight;

        Vector3 nextPosition = Vector3.Lerp(jumpStart, jumpDestination, movementT) + Vector3.up * arcHeight;
        rb.MovePosition(nextPosition);

        if (t >= 1f)
        {
            rb.MovePosition(jumpDestination);
            rb.useGravity = originalUseGravity;

            isPerformingCliffJump = false;
            playerComponents.combat.SetExternalActionLock(false);
            gameObject.layer = originalLayer;
        }
    }

    protected override void OnTakeDamage(Vector3 damageDirection, DamageData[] damage, float knockback)
    {
        OnDamaged?.Invoke();
        playerComponents.status.TakeDamage(damage);
        RuntimeManager.PlayOneShot(takeDamageSound);
        GamepadVibration.Instance.Vibrate(2, 0.1f);

        Vector3 knockbackDirection = new Vector3(damageDirection.x, 0f, damageDirection.z);
        if (knockbackDirection.sqrMagnitude > 0.0001f)
        {
            knockbackDirection.Normalize();
        }

        rb.AddForce(knockbackDirection * knockback, ForceMode.Impulse);
        playerComponents.lantern.Blink();
        Instantiate(damageParticles, damPartPiv.position, Quaternion.identity);
        if (damageScreenAnimator != null)
            damageScreenAnimator.SetTrigger("hit");
        Debug.Log("Took Damage");
    }

    private IEnumerator Footsteps()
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
        Vector3 cameraForward = Vector3.ProjectOnPlane(mainCamera.transform.forward, Vector3.up).normalized;
        Vector3 cameraRight = Vector3.ProjectOnPlane(mainCamera.transform.right, Vector3.up).normalized;

        return cameraForward * input.y + cameraRight * input.x;
    }

    private void UpdateMovementAnimation(bool isMoving)
    {
        if (isMoving || !walkingParticles.isEmitting)
        {
            walkingParticles.Play();
        }
        else if (!isMoving || walkingParticles.isEmitting)
        {
            walkingParticles.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }

        animator.SetBool("IsMoving", isMoving);
    }
}