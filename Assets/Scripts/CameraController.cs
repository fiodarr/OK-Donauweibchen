using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private PlayerComponents playerComponents;
    [SerializeField] private float followSpeed = 5f;
    [SerializeField] private float directionOffset = 5f;

    [Header("3D Camera Offset")]
    [SerializeField] private Vector3 cameraOffset3D = new Vector3(0f, 10f, -10f);
    [SerializeField] private bool useInitialOffsetOnStart = true;

    private Transform target;

    void Start()
    {
        target = playerComponents.transform;

        if (useInitialOffsetOnStart && target != null)
        {
            cameraOffset3D = transform.position - target.position;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 moveOffset = Vector3.zero;

        if (!playerComponents.combat.IsAimingUtility && !playerComponents.status.movementLocked)
        {
            Vector2 input = playerComponents.inputHandler.MoveInput;

            Vector3 camForwardXZ = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            Vector3 camRightXZ = Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized;

            moveOffset = (camRightXZ * input.x + camForwardXZ * input.y) * directionOffset;
        }

        Vector3 targetPosition3D = target.position + cameraOffset3D + moveOffset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition3D,
            followSpeed * Time.deltaTime
        );
    }

    public void SetPosition(Vector3 pos)
    {
        transform.position = pos + cameraOffset3D;
    }
}