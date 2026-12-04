using UnityEngine;

public class FallingCollumn: MonoBehaviour
{
    [SerializeField] private Animator animator;
    
    public void Fall()
    {
        animator.ResetTrigger("Revert");
        animator.SetTrigger("Fall");
    }
    
    public void ResetAnimation()
    {
        animator.ResetTrigger("Fall");
        animator.SetTrigger("Revert");
    }
}
