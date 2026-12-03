using System;
using System.Collections.Generic;
using UnityEngine;

public class ComicSequence : MonoBehaviour
{
    [SerializeField] private ComicPanel[] comicPanels;
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private GameObject fullComic;
    private List<ComicPanel> currentlyActivePanels = new List<ComicPanel>(); 
    private float size;
    private int currentPanel;
    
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
        comicPanels[currentPanel].gameObject.SetActive(true);
        currentlyActivePanels.Add(comicPanels[currentPanel]);
    }
    
    
}
