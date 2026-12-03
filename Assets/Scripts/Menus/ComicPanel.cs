using FMODUnity;
using UnityEngine;

public class ComicPanel: MonoBehaviour
{
    public EventReference soundOfAppearance;
    public bool refreshPrevious;
    public bool createInstance = false;
    public bool stopPreviousInstance = false;

    private void OnEnable()
    {
        if (!soundOfAppearance.IsNull && !createInstance)
            RuntimeManager.PlayOneShot(soundOfAppearance, transform.position);
    }
} 
