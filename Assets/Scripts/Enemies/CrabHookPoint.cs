using FMODUnity;
using UnityEngine;
public class CrabHookPoint: HookableObjectBase
{
    [SerializeField] private Crab crab;
    [SerializeField] private SpriteRenderer armor;
    [SerializeField] private Sprite normalSouth, normalNorth, brokenSouth, brokenNorth;
    
    [SerializeField] private EventReference pullSound;
    
    public bool canHook = true;

    private void Start()
    {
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

    private void UpdateSprite(int armorStage, Vector2 directionOfLook)
    {
        if (directionOfLook.y > 0)
        {
            armor.sortingOrder = 4;
            armor.sprite = armorStage == 2 ? brokenSouth : normalSouth;
        }
        else
        {
            armor.sortingOrder = 2;
            armor.sprite = armorStage == 2 ? brokenNorth : normalNorth;
        }
    }
    
    public override void Hook(Vector2 origin, Vector2 direction, float offset, float pullSpeed)
    {
        if (crab.IsPointBehind(origin) && crab.HasArmor)
        {
            crab.RemoveArmour();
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
        return (crab.IsPointBehind(crab.GetTarget().transform.position) && crab.HasArmor);
    }
    
    private void UpdateHookPointActivity()
    {
        if (crab.HasArmor)
        {
            gameObject.SetActive(true);
            hookableHint.SetActive(true);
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
