using System;
using System.Collections;
using FMODUnity;
using UnityEngine;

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
    private bool isMoving = false;

    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;

    public Vector2 FacingDirection { get; private set; }
    public Action OnDamaged;

    [SerializeField] private Collider2D solidCollider;

    //Cliff Jumping will be different in future
    [Header("Cliff Jump")]
    [SerializeField] private Transform visualRoot;
    [SerializeField] private float jumpVisualHeight = 1f;
    private AnimationCurve movementCurve = AnimationCurve.Linear(0, 0, 1, 1);
    private AnimationCurve heightCurve = AnimationCurve.EaseInOut(0, 0, 1, 0);

    [SerializeField] private Animator animator, damageScreenAnimator;

    private int originalLayer;

    private bool isPerformingCliffJump;
    private Vector2 jumpStart;
    private Vector2 jumpDestination;
    private float jumpDuration;
    private float jumpElapsed;
    private Vector3 visualStartPosition;

    private bool isOnStairs;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerComponents = GetComponent<PlayerComponents>();
        solidCollider.forceSendLayers -= Layers.Enemy;
        originalLayer = gameObject.layer;

        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (GameManager.Instance.CurrentState != GameState.Gameplay) return;

        RefreshAimDirection();
    }

    public void RefreshAimDirection()
    {
        Vector2 direction = playerComponents.inputHandler.MoveInput;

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
            return;
        }

        Vector2 movement = playerComponents.inputHandler.MoveInput.normalized;
        
        Vector2 cameraForward = mainCamera.transform.forward;
        Vector2 cameraRight = mainCamera.transform.right;

        cameraForward.y = 0;
        cameraForward.Normalize();
        cameraRight.y = 0;
        cameraRight.Normalize();
        
        movement = cameraForward * movement.x + cameraRight * movement.y;
        
        //Here I should calculate final velocity, but adjust its direction to be forward for camera for W,
        //opposite for that for S, right for D, and left for A. It should be affected only by horizontal axis of camera
        //and shouldn't affect movespeed
        
        

        rb.linearVelocity = movement * moveSpeed * (isOnStairs ? 0.7f : 1f);

        if (movement.sqrMagnitude > 0.001f)
        {
            if (stepsRoutine == null)
            {
                stepsRoutine = StartCoroutine(Footsteps());
                isMoving = true;
            }

            animator.SetFloat("DirX", movement.x);
            animator.SetFloat("DirY", movement.y);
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

        if (isMoving)
        {
            if (!walkingParticles.isEmitting)
                walkingParticles.Play();
        }
        else
        {
            walkingParticles.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }

        animator.SetBool("IsMoving", isMoving);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Stairs"))
            isOnStairs = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Stairs"))
            isOnStairs = false;
    }

    public bool TryStartCliffJump(Vector2 destination, float duration, AnimationCurve movementC, AnimationCurve heightC)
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
        Vector2 knockbackDirection = damageDirection.normalized;
        rb.AddForce(knockbackDirection * knockback, ForceMode2D.Impulse);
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
}