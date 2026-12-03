using System.Collections;
using FMODUnity;
using UnityEngine;
using UnityEngine.Rendering.Universal;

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
