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
        //TODO: [TODO-3D-066] Use non-positional `RuntimeManager.PlayOneShot(soundOfAppearance)` instead of passing UI `transform.position`.
        // Why: On a Screen-Space UI Canvas (`IntroComic.prefab`, `BossFightComic.prefab`), `transform.position` is in screen pixel coordinates (e.g., `(960, 540, 0)`),
        // which in a 3D world is hundreds of meters away from the FMOD `StudioListener`, causing any 3D-spatialized FMOD event to attenuate or pan erroneously.
        // Approach: Call `RuntimeManager.PlayOneShot(soundOfAppearance)` so comic panel SFX always play as 2D UI audio regardless of 3D world listener coordinates.
        // Dependencies: ComicSequence, FMOD `StudioListener` placement, IntroComic.prefab, BossFightComic.prefab.
        if (!soundOfAppearance.IsNull && !createInstance)
            RuntimeManager.PlayOneShot(soundOfAppearance, transform.position);
    }
} 
