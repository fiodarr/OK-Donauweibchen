using TMPro;
using UnityEngine;

//TODO: [TODO-3D-007] Migrate `CameraController` from 2D XY planar tracking (fixed Z) to 3D camera rig positioning in `(X, Y, Z)`.
// Why: Reading only `(target.position.x, target.position.y)` while preserving `transform.position.z` locks the camera to a 2D XY plane,
// maps `MoveInput.y` to vertical world +Y instead of horizontal depth +Z, and `SetPosition(Vector2)` truncates Z on respawn.
// Approach: Maintain a configurable 3D world/rig offset (e.g., angled top-down/isometric offset `(0, height, -distance)` with fixed pitch,
// or Cinemachine 3D camera), project `MoveInput` onto the camera's horizontal XZ basis (`camRightXZ * input.x + camForwardXZ * input.y`)
// for look-ahead offset, and change `SetPosition(Vector2)` to `SetPosition(Vector3)` snapping to `pos + cameraOffset3D`.
// Dependencies: CameraShake, PlayerController, PlayerInputHandler, RestSpotManager.RespawnPlayer, FishingRodAimEffect.
public class CameraController : MonoBehaviour
{
    [SerializeField] private PlayerComponents playerComponents;
    private Transform target;
    [SerializeField] private float followSpeed = 5f, directionOffset = 5f;

    void Start()
    {
        target = playerComponents.transform;
    }

    void Update()
    {
        Vector2 moveOffset;
        if (playerComponents.combat.IsAimingUtility)
        {
            moveOffset = Vector2.zero;
        }
        else
        {
            moveOffset = playerComponents.inputHandler.MoveInput * directionOffset;
        }
                
        if (playerComponents.status.movementLocked)
        {
            moveOffset = Vector2.zero;
        }

        Vector2 targetPosition = (new Vector2(
            target.position.x,
            target.position.y
        ) + moveOffset);

        Vector3 targetPosition3D = new Vector3(targetPosition.x, targetPosition.y, transform.position.z);

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition3D,
            followSpeed * Time.deltaTime
        );
    }

    public void SetPosition(Vector2 pos)
    {
        transform.position = new Vector3(pos.x, pos.y, transform.position.z); ;
    }
}