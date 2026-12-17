using FMODUnity;
using UnityEngine;
//TODO: [TODO-3D-036] Replace 2D directional armor `SpriteRenderer` swapping (`normalSouth`/`normalNorth`/`brokenSouth`/`brokenNorth`, `sortingOrder`)
// and negative X-scale hint flipping with 3D back-mounted armor mesh states and `Vector3` hook coordinates.
// Why: In 2D, the crab's back armor had to swap North/South sprites and `sortingOrder` (2 vs 4) whenever the sprite faced up or down, and counter-flip
// `hookableHint.localScale.x`. In 3D, a back-mounted armor mesh parented to the Crab's 3D skeleton rotates naturally in world space and is occluded by the Z-buffer.
// Approach: Parent a 3D armor sub-mesh + 3D hookable trigger `Collider` to the Crab's back bone/socket, toggle intact vs cracked/vulnerable 3D mesh or material
// based solely on `crab.IsHookable`, billboard `hookableHint` toward the 3D camera, and update `Hook` / `IsPointBehind` calls to `Vector3`.
// Dependencies: Crab, HookableObjectBase, HookableHint.prefab, Crab.prefab.
public class CrabHookPoint: HookableObjectBase
{
    [SerializeField] private Crab crab;
    [SerializeField] private SpriteRenderer armor;
    [SerializeField] private Sprite normalSouth, normalNorth, brokenSouth, brokenNorth;
    
    [SerializeField] private EventReference pullSound;
    
    public bool canHook = true;
    private float originalHookHintXScale;

    private void Start()
    {
        originalHookHintXScale = hookableHint.transform.localScale.x;
        crab.OnArmorChange += UpdateHookPointActivity;
        UpdateHookPointActivity();
    }

    private void OnEnable()
    {
        crab.OnFacingDirectionChange += UpdateSprite;
    }

    private void OnDisable()
    {
        crab.OnFacingDirectionChange -= UpdateSprite;
    }

    public void UpdateSprite(int armorStage, Vector2 directionOfLook)
    {
        if (directionOfLook.y > 0)
        {
            armor.sortingOrder = 4;
            armor.sprite = crab.IsHookable ? brokenSouth : normalSouth;
        }
        else
        {
            armor.sortingOrder = 2;
            armor.sprite = crab.IsHookable ? brokenNorth : normalNorth;
        }

        UpdateHintFacing(directionOfLook);
        UpdateHookPointActivity();
    }
    
    private void UpdateHintFacing(Vector2 direction)
    {
        Vector3 scale = hookableHint.transform.localScale;

        scale.x = Mathf.Abs(originalHookHintXScale) *
                  (direction.x < 0 ? -1f : 1f);

        hookableHint.transform.localScale = scale;
    }
    
    public override void Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed)
    {
        if (crab.IsPointBehind(origin) && crab.HasArmor)
        {
            crab.RemoveArmour();
            crab.IsHookable = false;
            UpdateHookPointActivity();
            RuntimeManager.PlayOneShot("event:/Crab/CrabPull", transform.position);
        }
    }

    public override bool AllowedToHook()
    {
        if (!crab.IsPointBehind(crab.GetTarget().transform.position))
        {
            Debug.Log("Not behind crab");
        }

        if (!crab.HasArmor)
        {
            Debug.Log("Doesn't have armor");
        }
        return (crab.IsPointBehind(crab.GetTarget().transform.position) && crab.HasArmor && crab.IsHookable);
    }
    
    private void UpdateHookPointActivity()
    {
        if (crab.HasArmor)
        {
            gameObject.SetActive(true);
            
            if (crab.IsHookable)
                hookableHint.SetActive(true);
            else 
                hookableHint.SetActive(false);
        }
        else 
        {
            gameObject.SetActive(false);
            hookableHint.SetActive(false);
        }
    }
    
    private void OnDestroy()
    {
        crab.OnArmorPhaseChange -= UpdateHookPointActivity;
    }
}
