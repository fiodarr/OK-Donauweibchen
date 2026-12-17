using FMODUnity;
using UnityEngine;

public class ToBeContinuedScreen: MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private EventReference doorOpenSound;

    public void StartAnimation()
    {
        animator.SetTrigger("ToBeContinued");
        //TODO: [TODO-3D-067] Use non-positional `RuntimeManager.PlayOneShot(doorOpenSound)` (or pass the 3D door's world position) instead of UI `transform.position`.
        // Why: `ToBeContinuedScreen` lives on a Screen-Space UI Canvas where `transform.position` is in pixel space rather than 3D world space; passing it to
        // a 3D-spatialized FMOD door event causes severe distance attenuation or wrong stereo panning relative to the 3D `StudioListener`.
        // Approach: Call `RuntimeManager.PlayOneShot(doorOpenSound)` for non-positional UI playback, or play the spatialized door sound from `TutorialFinalDoor.transform.position`.
        // Dependencies: TutorialFinalDoor, FMOD `StudioListener`, ToBeContinued.prefab.
        RuntimeManager.PlayOneShot(doorOpenSound, transform.position);
        GameManager.Instance.SetState(GameState.Paused);
    }
}
