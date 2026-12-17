using System.Collections;
using FMODUnity;
using UnityEngine;
using UnityEngine.Rendering.Universal;

//TODO: [TODO-3D-046] Replace URP 2D `Light2D` (`[SerializeField] private Light2D light`) with a 3D `UnityEngine.Light` or screen-space UI glow effect.
// Why: `Light2D` produces no lighting output under URP's 3D `UniversalRendererData` (`3D_Renderer.asset`).
// Approach: If the upgrade notification remains a 3D world-space effect around the player/trigger, replace `Light2D` with a 3D Point `Light` (recalibrating peak
// intensity for 3D linear lighting); if presented solely on the HUD Canvas, drive a UI `CanvasGroup` / `Image` glow instead of a scene light.
// Dependencies: DialogueWithUpgradePointTrigger, Assets/Prefabs/Overlay/MusicChangeTrigger.prefab, Assets/Settings/3D_Renderer.asset.
public class UpgradePointObtainedNotification: MonoBehaviour
{
    [SerializeField] private Light2D light;
    [SerializeField] private GameObject notificationObject;
    [SerializeField] private EventReference upgradePointObtainedSound;

    public void ReceiveUpgradePoint()
    {
        StartCoroutine(Animation());
    }

    [SerializeField] private float fadeDuration = 6f;

    IEnumerator Animation()
    {
        light.gameObject.SetActive(true);
        notificationObject.SetActive(true);

        light.intensity = 0f;

        float elapsed = 0f;
        RuntimeManager.PlayOneShot(upgradePointObtainedSound, transform.position);
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            light.intensity = Mathf.Lerp(0f, 5f, elapsed / fadeDuration);
            yield return null;
        }

        light.intensity = 5f;

        elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            light.intensity = Mathf.Lerp(5f, 0f, elapsed / fadeDuration);
            yield return null;
        }

        light.intensity = 0f;
        light.gameObject.SetActive(false);
        notificationObject.SetActive(false);
    }
}
