using FMODUnity;
using UnityEngine;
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
