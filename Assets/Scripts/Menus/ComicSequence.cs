using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FMOD.Studio;
using FMODUnity;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class ComicSequence : MonoBehaviour
{
    [SerializeField] private ComicPanel[] comicPanels;
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private GameObject fullComic;
    [SerializeField] private float panelFadeDuration = 0.25f;
    private List<ComicPanel> currentlyActivePanels = new List<ComicPanel>(); 
    private float size;
    private int currentPanel;

    private List<EventInstance> persistentSounds = new List<EventInstance>();
    
    public Action OnCurrentComicComplete;
    
    private void Start()
    {
        size = comicPanels.Length;
    }

    public void Play()
    {
         GameManager.Instance.SetState(GameState.Comic);
         inputHandler.ComicNext += NextPamel;
         currentPanel = -1;
         ShowComic();
         NextPamel();
    }

    private void Stop()
    {
        GameManager.Instance.SetState(GameState.Gameplay);
        inputHandler.ComicNext -= NextPamel;
        HideComic();
        
        foreach (EventInstance persistentSound in persistentSounds)
        {
            if (persistentSound.isValid())
            {
                persistentSound.stop(STOP_MODE.ALLOWFADEOUT);
                persistentSound.release();
            }
        }
        
        OnCurrentComicComplete?.Invoke();
        
    }

    private void ShowComic()
    {
        fullComic.SetActive(true);
    }
    
    private void HideComic()
    {
        fullComic.SetActive(false);
    }

    private void NextPamel()
    {
        currentPanel++;
        if (currentPanel >= comicPanels.Length)
        {
            Stop();
            return;
        }
        
        if (comicPanels[currentPanel].refreshPrevious)
        {
            foreach (var panel in currentlyActivePanels)
            {
                panel.gameObject.SetActive(false);
            }

            currentlyActivePanels.Clear();
        }

        if (comicPanels[currentPanel].stopPreviousInstance)
        {
            foreach (EventInstance persistentSound in persistentSounds)
            {
                if (persistentSound.isValid())
                {
                    persistentSound.stop(STOP_MODE.ALLOWFADEOUT);
                }
            }
        }

        if (comicPanels[currentPanel].changeMusicParameter)
        {
            EnvironmentDirector.Instance.GetCurrentMusic().setParameterByName(
                    comicPanels[currentPanel].musicParameter,
                    1
                );
        }

        if (comicPanels[currentPanel].createInstance)
        {
            persistentSounds.Add(
                RuntimeManager.CreateInstance(
                comicPanels[currentPanel].soundOfAppearance
                )
            );

            persistentSounds.Last().start();
        }
        
        comicPanels[currentPanel].gameObject.SetActive(true);
        StartCoroutine(ComicAppearanceCoroutine(comicPanels[currentPanel].thisImage));
        currentlyActivePanels.Add(comicPanels[currentPanel]);
    }

    private IEnumerator ComicAppearanceCoroutine(Image image)
    {
        if (image == null)
            yield break;

        Color color = image.color;
        color.a = 0f;
        image.color = color;

        if (panelFadeDuration <= 0f)
        {
            color.a = 1f;
            image.color = color;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < panelFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / panelFadeDuration);

            // Ease-out curve: starts fast, settles smoothly
            color.a = 1f - Mathf.Pow(1f - t, 3f);
            image.color = color;

            yield return null;
        }

        color.a = 1f;
        image.color = color;
    }
    
    
}
