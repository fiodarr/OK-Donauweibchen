using UnityEngine;

public class FleingMermaid: MonoBehaviour
{
    [SerializeField] private Animator animator;
    public void Flee()
    {
        animator.SetTrigger("Flea");
    }
}
