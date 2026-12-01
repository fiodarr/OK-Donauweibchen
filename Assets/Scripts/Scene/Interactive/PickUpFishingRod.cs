using UnityEngine;

public class PickUpFishingRod: InteractiveBase
{
    [SerializeField] private GameObject[] fishingRodHintsToEnable; 
        
    public override void Interact(GameObject interactor)
    {
        if (!interactor.TryGetComponent(out PlayerCombat player)) return;
        
        player.PickUpFishingRod();
        foreach (GameObject rodHint in fishingRodHintsToEnable)
        {
            rodHint.SetActive(true);
        }
        Destroy(gameObject);
    }

    public override string GetInteractionPrompt()
    {
        return "Pick Up";
    }
}
