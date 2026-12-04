using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenu: MonoBehaviour
{
    [SerializeField] PlayerInputHandler playerInput;
    [SerializeField] Animator fadeOutAnimator;
    [SerializeField] string nextScene;
    [SerializeField] LoadingScene loadingScene;
    private bool isLoading;

    private void Start()
    {
        playerInput.AnyFkngButtonPressed += StartFadeOut;
        isLoading = false;
    }
    
    private void StartFadeOut()
    {
        if (isLoading) 
            return;
        fadeOutAnimator.SetTrigger("CountinueGame");
        playerInput.AnyFkngButtonPressed -= StartFadeOut;
        StartCoroutine(NextScene());
    }
    
    private IEnumerator NextScene()
    {
        yield return new WaitForSeconds(1f);
        loadingScene.LoadScene(nextScene);
    }
    
}
