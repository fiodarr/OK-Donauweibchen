using System;
using TMPro;
using UnityEngine;

public class UpgradeMenu: MonoBehaviour
{
    [SerializeField] private Upgrade[] upgradesList;
    [SerializeField] private DescriptionBox descriptionBox;
    [SerializeField] private PlayerComponents player;
    [SerializeField] private GameObject visuals;
    [SerializeField] private UpgradeBox[] upgradeBoxes; //index 0 - current one, index 1 - down; index 2 - upper
    [SerializeField] private TextMeshProUGUI feedbackText;
    
    [SerializeField] private RestSpotCloseController closeController;
    
    private int currentUpgradeIndex = 0;
    private bool descriptionShown = false;
    private bool menuIsOpen = false;

    private void Start()
    {
        //Assign all inputs 
        // public event Action<float> BuyTimePressedChanged;
        // public event Action BuyPressed;
        // public event Action BuyReleased;
        // public event Action SavepointExitPressed;
        // public event Action OpenUpgradeMenuPressed;
        // public event Action CloseUpgradeMenuPressed;
        // public event Action ToggleDescriptionPressed;
        // public event Action<float> YDirectionalInputPressed;

        player.inputHandler.OpenUpgradeMenuPressed += Open;
        player.inputHandler.CloseUpgradeMenuPressed += Close;
        player.inputHandler.ToggleDescriptionPressed += ShowDescription;
        
        
        //player.inputHandler.BuyTimePressedChanged
    }
    
    private void Open()
    {
        ResetState();
        visuals.SetActive(true);
    }

    private void Close()
    {
        
        ResetState();
        visuals.SetActive(false);
    }

    private void TryBuyUpgrade()
    {
        //TODO: make player need to hold button for some time to buy upgrade (with screenshake obv)
        if (player.inventory.TryUseUpgradePoints(upgradesList[currentUpgradeIndex].upgradeCost))
        {
            upgradesList[currentUpgradeIndex].Apply(player); //TODO: make upgrades remember themselves
        }
    }

    private void ScrollUpgrades(float yDirection)
    {
        if (yDirection > 0)
        {
            currentUpgradeIndex++;
        }
        else
        {
            currentUpgradeIndex--;
        }
        
        SetupBoxes();
    }

    private void ToggleDescription()
    {
        descriptionShown = !descriptionShown;
        if (descriptionShown)
        {
            ShowDescription();
        }
        else
        {
            HideDescription();
        }
    }
    
    private void ShowDescription()
    {
        descriptionShown = true;
        descriptionBox.gameObject.SetActive(true);
    }

    private void HideDescription()
    {
        descriptionShown = false;
        descriptionBox.gameObject.SetActive(false);
    }

    private void ResetState()
    {
        currentUpgradeIndex = 0;
        
        SetupBoxes();
        HideDescription();
    }

    private void SetupBoxes()
    {
        int index = currentUpgradeIndex;
        upgradeBoxes[0].SetUpgrade(upgradesList[index]);
        upgradeBoxes[2].SetUpgrade(upgradesList[(index + 1) % 3]); //top box with the upgrade that is going to be next
        upgradeBoxes[1].SetUpgrade(upgradesList[(index - 1) % 3]); //bottom box with the previous upgrade
        
        HideDescription();
        descriptionBox.SetUpgrade(upgradesList[index]);
    }
}
