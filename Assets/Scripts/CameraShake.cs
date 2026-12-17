using System.Collections;
using UnityEngine;

//TODO: [TODO-3D-008] Adapt `CameraShake` from world-XY additive translation (`new Vector3(x, y, 0f)`) to camera-local 3D space.
// Why: Adding `(x, y, 0)` directly to `transform.position` shakes strictly in world XY (ignoring camera pitch/yaw in 3D) and
// permanently mutates `transform.position` each frame instead of applying a zero-sum local offset around the camera rig.
// Approach: Apply shake along the camera's local view plane (`transform.right * x + transform.up * y`, or via a child camera pivot's
// `localPosition` reset cleanly before/after rendering, or Cinemachine Impulse) so shake looks uniform at any 3D camera angle.
// Dependencies: CameraController, Main Camera hierarchy in 3D scenes.
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [SerializeField] private bool useUnscaledTime = true;

    private Coroutine shakeRoutine;

    private float currentDuration;
    private float currentMagnitude;

    private Vector3 shakeOffset;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void LateUpdate()
    {
        transform.position += shakeOffset;
    }

    public void Shake(float duration, float magnitude)
    {
        currentDuration = Mathf.Max(currentDuration, duration);
        currentMagnitude = Mathf.Max(currentMagnitude, magnitude);

        if (shakeRoutine == null)
            shakeRoutine = StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        float elapsed = 0f;

        while (elapsed < currentDuration)
        {
            float x = Random.Range(-1f, 1f) * currentMagnitude;
            float y = Random.Range(-1f, 1f) * currentMagnitude;

            shakeOffset = new Vector3(x, y, 0f);

            elapsed += useUnscaledTime
                ? Time.unscaledDeltaTime
                : Time.deltaTime;

            yield return null;
        }

        shakeOffset = Vector3.zero;

        currentDuration = 0f;
        currentMagnitude = 0f;
        shakeRoutine = null;
    }

    private void OnDisable()
    {
        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            shakeRoutine = null;
        }

        shakeOffset = Vector3.zero;
        currentDuration = 0f;
        currentMagnitude = 0f;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}