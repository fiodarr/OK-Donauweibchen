using FMODUnity;
using UnityEngine;
using UnityEngine.UI;

public class ComicPanel: MonoBehaviour
{
    public Image thisImage;
    public EventReference soundOfAppearance;
    public bool refreshPrevious;
    public bool createInstance = false;
    public bool stopPreviousInstance = false;
    public bool changeMusicParameter = false;
    public string musicParameter = "";


    private void Awake()
    {
        thisImage = GetComponent<Image>();
    }
    
    private void OnEnable()
    {
        if (!soundOfAppearance.IsNull && !createInstance)
            RuntimeManager.PlayOneShot(soundOfAppearance, transform.position);
    }
} 
