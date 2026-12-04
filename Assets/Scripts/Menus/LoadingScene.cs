using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScene: MonoBehaviour
{
    public GameObject loadingScreen;
    [SerializeField] private Image FishyFishImage;
    [SerializeField] private Sprite[] fishAnimationSprites;
    private bool wasOpened = false;

    public void LoadScene(string sceneName)
    {
        if (!wasOpened)
        {
            wasOpened = true;
            StartCoroutine(LoadSceneAsync(sceneName));
        }
    }
    
    IEnumerator LoadSceneAsync(string sceneName)
    {
        // 1. Enable the loading screen FIRST
        loadingScreen.SetActive(true);
        
        // Wait one frame so Unity renders the UI and starts the Animator
        yield return null;

        // 2. Throttle background loading so the main thread can keep animating
        ThreadPriority originalPriority = Application.backgroundLoadingPriority;
        Application.backgroundLoadingPriority = ThreadPriority.Low;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        // Wait until the scene is fully loaded in the background (stops at 0.9)
        while (operation.progress < 0.9f)
        {
            //float progress = Mathf.Clamp01(operation.progress / 0.9f);
            //FishyFishImage.sprite = fishAnimationSprites[((int)(progress * 100)) % 3];
            yield return null;
        }

        // 3. Restore priority before activating the new scene
        Application.backgroundLoadingPriority = originalPriority;
        
        yield return new WaitForSecondsRealtime(2f);
        operation.allowSceneActivation = true;
    }
}
