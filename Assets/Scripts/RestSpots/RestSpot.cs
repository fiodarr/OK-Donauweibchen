using UnityEngine;

public class RestSpot : InteractiveBase
{
    [SerializeField] public UpgradeMenu upgradeMenu;
    [SerializeField] public GameObject endRestPrompt;
    
    public string restSpotID;
    public bool isActivated;

    public void Activate()
    {
        if (isActivated) return;

        isActivated = true;

        Debug.Log("Rest spot activated: " + restSpotID);
    }

    public override void Interact(GameObject interactor)
    {
        RestSpotManager.Instance.RestAtRestSpot(this);
        
    }

    public void ShowEndRestPrompt()
    {
        endRestPrompt.SetActive(true);
    }

    public void HideEndRestPrompt()
    {
        endRestPrompt.SetActive(false);
    }

    public void HideInteractPrompt()
    {
        interactPrompt.gameObject.SetActive(false);
    }

    public void ShowInteractPrompt()
    {
        interactPrompt.gameObject.SetActive(true);
    }

    public override string GetInteractionPrompt()
    {
        return "Rest";
    }
}