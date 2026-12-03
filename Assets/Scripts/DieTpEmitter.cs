using Unity.VisualScripting;
using UnityEngine;

public class DieTpEmitter : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] PlayerStatus status;
    public void Animate()
    {
        animator.SetTrigger("Die");
    }
    public void Respawn()
    {
        status.Respawn();
    }
}
