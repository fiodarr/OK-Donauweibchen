using FMODUnity;
using UnityEngine;

public class ComicPanel: MonoBehaviour
{
    public EventReference soundOfAppearance;
    public bool refreshPrevious;

    private void OnEnable()
    {
        if (!soundOfAppearance.IsNull)
            RuntimeManager.PlayOneShot(soundOfAppearance, transform.position);
    }
} 
