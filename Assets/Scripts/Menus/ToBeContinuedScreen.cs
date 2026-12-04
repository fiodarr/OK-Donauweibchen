using FMODUnity;
using UnityEngine;

public class ToBeContinuedScreen: MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private EventReference doorOpenSound;

    public void StartAnimation()
    {
        animator.SetTrigger("ToBeContinued");
        RuntimeManager.PlayOneShot(doorOpenSound, transform.position);
        GameManager.Instance.SetState(GameState.Paused);
    }
}
