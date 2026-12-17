using UnityEngine;

//TODO: [TODO-3D-016] Migrate `PlayerInteractor` from `Physics2D.OverlapCircle` (`Collider2D`) and `Vector2.Distance` to 3D `Physics.OverlapSphere` and `Vector3.Distance`.
// Why: `Physics2D.OverlapCircle` cannot detect 3D `Collider` components on interactables or rest spots, and `Vector2.Distance` ignores the Z axis on the 3D ground plane.
// Approach: Query nearby 3D colliders via `Physics.OverlapSphereNonAlloc(transform.position, detectionRadius, buffer, Layers.Interactables | Layers.RestSpots, QueryTriggerInteraction.Collide)`,
// select the closest `InteractiveBase` (resolving via `GetComponentInParent<InteractiveBase>()`), and compute proximity with `Vector3.Distance`.
// Dependencies: InteractiveBase, RestSpot, JumpOffObject, PickUpFishingRod, PickUpLantern, RestSpot.prefab, interactive prefabs.
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private PlayerComponents playerComponents;
    [SerializeField] private float interactionRadius = 1.5f;
    [SerializeField] private float detectionRadius = 3.5f;

    private InteractiveBase detectedInteractable;

    private void OnEnable()
    {
        playerComponents.inputHandler.InteractPressed += Interact;
    }

    private void OnDisable()
    {
        playerComponents.inputHandler.InteractPressed -= Interact;
    }

    private void Update()
    {
        DetectInteractable();
    }

    private void DetectInteractable()
    {
        Collider2D hit = Physics2D.OverlapCircle(
            transform.position,
            detectionRadius,
            Layers.Interactables | Layers.RestSpots
        );
        
        if (hit != null)
        {
            InteractiveBase interactiveBase = hit.GetComponent<InteractiveBase>();

            if (!interactiveBase)
            {
                if (detectedInteractable)
                {
                    detectedInteractable.HidePrompt();
                    detectedInteractable = null;
                }
                return;
            }
            
            if (interactiveBase != detectedInteractable)
            {
                if (detectedInteractable)
                {
                    detectedInteractable.HidePrompt();
                }
                detectedInteractable = interactiveBase;
                detectedInteractable.ShowPrompt();
            }
            float distance = Vector2.Distance(transform.position, hit.transform.position);
            detectedInteractable.ChangePromptTransparency(distance, detectionRadius, interactionRadius);
        }
    }

    private void Interact()
    {
        if (!playerComponents.combat.CanAttack) return;
        
        if (detectedInteractable == null) return;
        
        if (Vector2.Distance(detectedInteractable.transform.position, transform.position) < interactionRadius) 
            detectedInteractable?.Interact(this.gameObject);
        
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}