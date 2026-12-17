using UnityEngine;
using System.Collections;

//TODO: [TODO-3D-014] Replace 2D `SpriteRenderer` slash visuals and Y-direction `sortingOrder` swapping with 3D slash VFX/meshes.
// Why: `spriteRenderer.sortingOrder = direction.y > 0 ? backOrder : frontOrder` relies on 2D sprite sorting order to fake depth behind
// or in front of a 2D character sprite, which does not work with 3D opaque meshes rendered via the hardware Z-buffer.
// Approach: Update `DoSlash(Vector2)` to `DoSlash(Vector3)`, orient a 3D slash arc mesh (`MeshRenderer`), `ParticleSystem`, or `TrailRenderer`
// on the 3D attack plane using `Quaternion.LookRotation(direction, Vector3.up)`, and let 3D depth testing handle character occlusion naturally.
// Dependencies: AttackData, VerticalSlash, PlayerCombat, KnifeWeapon.prefab.
public class Slash : MonoBehaviour
{
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;
    [SerializeField] private string animationTrigger = "Slash";
    [SerializeField] private int frontOrder = 99;
    [SerializeField] private int backOrder = -99;

    private Coroutine slashCoroutine;

    private void Awake()
    {
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;
    }

    public virtual void DoSlash(Vector2 direction)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder =
                direction.y > 0 ? backOrder : frontOrder;
        }

        if (animator != null)
            animator.SetTrigger(animationTrigger);

        if (slashCoroutine != null)
            StopCoroutine(slashCoroutine);

        slashCoroutine = StartCoroutine(ShowSlash());
    }

    protected virtual IEnumerator ShowSlash()
    {
        if (spriteRenderer == null)
            yield break;

        spriteRenderer.enabled = true;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.enabled = false;
        slashCoroutine = null;
    }
}