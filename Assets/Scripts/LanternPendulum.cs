using UnityEngine;

//TODO: [TODO-3D-020] Generalize `LanternPendulum` from a 1-axis 2D Z-rotation pendulum (`Vector2`, `acceleration.x`, `Euler(0, 0, angle)`)
// to a 2-axis 3D spherical pendulum driven by 3D world acceleration (`Vector3`).
// Why: Measuring only `Vector2` XY position ignores Z-axis movement on the 3D ground plane, using only `smoothedAcceleration.x` produces zero
// swing when moving along Z, and rotating around local Z (`Euler(0, 0, angle)`) does not account for the 3D player character rotating around Y.
// Approach: Track `Vector3` world position/velocity/acceleration of `pivot`, transform `smoothedAcceleration` into `pivot.parent`'s local space
// (`InverseTransformDirection`), and run the spring-damper simulation on 2 tilt angles (pitch around local X from local Z acceleration, and roll
// around local Z from local X acceleration), or use a 3D physics `ConfigurableJoint` with angular limits on the 3D lantern prop.
// Dependencies: PlayerController, Lantern, Player.prefab.
public class LanternPendulum : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform pivot;

    [Header("Physics")]
    [SerializeField] private float gravity = 9.81f;
    [SerializeField] private float accelerationInfluence = 1.5f;
    [SerializeField] private float stiffness = 25f;
    [SerializeField] private float damping = 7f;
    [SerializeField] private float maxAngle = 40f;

    [Header("Acceleration Smoothing")]
    [SerializeField] private float accelerationSmoothing = 8f;

    private Vector2 previousPosition;
    private Vector2 previousVelocity;
    private Vector2 smoothedAcceleration;

    private float angle;
    private float angularVelocity;

    private Quaternion initialRotation;

    private void Start()
    {
        if (pivot == null)
        {
            enabled = false;
            return;
        }

        previousPosition = pivot.position;
        initialRotation = pivot.localRotation;
    }

    private void LateUpdate()
    {
        float dt = Time.deltaTime;

        if (dt <= 0f)
            return;

        // Measure pivot velocity
        Vector2 currentPosition = pivot.position;

        Vector2 velocity =
            (currentPosition - previousPosition) / dt;

        // Measure pivot acceleration
        Vector2 acceleration =
            (velocity - previousVelocity) / dt;

        previousPosition = currentPosition;
        previousVelocity = velocity;

        // Smooth acceleration
        float smoothing = 1f - Mathf.Exp(
            -accelerationSmoothing * dt
        );

        smoothedAcceleration = Vector2.Lerp(
            smoothedAcceleration,
            acceleration,
            smoothing
        );

        // Calculate target angle
        float targetAngle = Mathf.Atan2(
            -smoothedAcceleration.x * accelerationInfluence,
            gravity
        ) * Mathf.Rad2Deg;

        targetAngle = Mathf.Clamp(
            targetAngle,
            -maxAngle,
            maxAngle
        );

        // Spring-damper simulation
        float angularAcceleration =
            (targetAngle - angle) * stiffness
            - angularVelocity * damping;

        angularVelocity += angularAcceleration * dt;
        angle += angularVelocity * dt;

        // Clamp rotation
        if (angle > maxAngle || angle < -maxAngle)
        {
            angle = Mathf.Clamp(angle, -maxAngle, maxAngle);
            angularVelocity = 0f;
        }

        // Apply rotation around pivot
        pivot.localRotation =
            initialRotation *
            Quaternion.Euler(0f, 0f, angle);
    }
}