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
    private bool[] isObtained = new bool[3];
    [SerializeField] private TextMeshPro feedbackText;
    [SerializeField] private TextMeshPro nameAndPriceText;

    [SerializeField] private GameObject openMenuInputHint;
    [SerializeField] private GameObject closeMenuInputHint;
    [SerializeField] private GameObject toggleDescriptionHint;

    [SerializeField] private TextMeshPro numberOfUpgradePointsText;
    
    private int currentUpgradeIndex = 0;
    private bool descriptionShown = false;
    private bool menuIsOpen = false;

    public Action OnMenuOpen;
    public Action OnMenuClose;

    public void ActivateInputListening()
    {
        player.inputHandler.OpenUpgradeMenuPressed += Open;
        player.inputHandler.CloseUpgradeMenuPressed += Close;
        player.inputHandler.ToggleDescriptionPressed += ToggleDescription;
        player.inputHandler.YDirectionalInputPressed += ScrollUpgrades;
    }

    public void DeactivateInputListening()
    {
        player.inputHandler.OpenUpgradeMenuPressed -= Open;
        player.inputHandler.CloseUpgradeMenuPressed -= Close;
        player.inputHandler.ToggleDescriptionPressed -= ToggleDescription;
        player.inputHandler.YDirectionalInputPressed -= ScrollUpgrades;
    }

    public void ShowOpenHint()
    {
        openMenuInputHint.SetActive(true);
        toggleDescriptionHint.SetActive(false);
        closeMenuInputHint.SetActive(false);
    }

    public void ShowCloseHint()
    {
        openMenuInputHint.SetActive(false);
        toggleDescriptionHint.SetActive(true);
        closeMenuInputHint.SetActive(true);
    }

    public void HideOpenHint()
    {
        openMenuInputHint.SetActive(false);
        closeMenuInputHint.SetActive(false);
    }
    
    private void Open()
    {
        if (!menuIsOpen)
        {
            ShowDescription();
            ResetState();
            visuals.SetActive(true);
            ShowCloseHint();
            menuIsOpen = true;
            OnMenuOpen?.Invoke();
            UpdateUpgradePoints();
        }
        else
        {
            TryBuyUpgrade();
        }
    }

    private void Close()
    {
        if (menuIsOpen)
        {
            HideDescription();
            ResetState();
            visuals.SetActive(false);
            ShowOpenHint();
            menuIsOpen = false;
            OnMenuClose?.Invoke();
            UpdateUpgradePoints();
        }
        else
        {
            RestSpotManager.Instance.ExitRestSpot();
        }
    }

    private void TryBuyUpgrade()
    {
        if (isObtained[currentUpgradeIndex]) 
            return;
        if (player.inventory.TryUseUpgradePoints(upgradesList[currentUpgradeIndex].upgradeCost))
        {
            upgradesList[currentUpgradeIndex].Apply(player); //TODO: make upgrades remember themselves
            isObtained[currentUpgradeIndex] = true;
            feedbackText.color = Color.green;
            feedbackText.text = upgradesList[currentUpgradeIndex].upgradeName + " has been obtained";
        }
        else
        {
            feedbackText.color = Color.red;
            feedbackText.text = "Not enough upgrade points";
        }
        UpdateUpgradePoints();
    }

    private void ScrollUpgrades(float yDirection)
    {
        if (!menuIsOpen)
        {
            return;
        }
        
        if (yDirection > 0)
        {
            currentUpgradeIndex++;
            if (currentUpgradeIndex >= upgradeBoxes.Length)
            {
                currentUpgradeIndex = 0;
            }
        }
        else
        {
            currentUpgradeIndex--;
            if (currentUpgradeIndex < 0)
            {
                currentUpgradeIndex = upgradeBoxes.Length - 1;
            }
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
    }

    private void SetupBoxes()
    {
        int index = currentUpgradeIndex;
        upgradeBoxes[0].SetUpgrade(upgradesList[index]);
        upgradeBoxes[2].SetUpgrade(upgradesList[(index + 1) % 3]); //top box with the upgrade that is going to be next
        int prevIndex = index-1;
        if (prevIndex == -1)
        {
            prevIndex = 2;
        }
        upgradeBoxes[1].SetUpgrade(upgradesList[prevIndex]); //bottom box with the previous upgrade
        nameAndPriceText.text = upgradesList[currentUpgradeIndex].upgradeName+ "\nCost: " + upgradesList[currentUpgradeIndex].upgradeCost + " Upgrade Point";

        feedbackText.text = "";
        feedbackText.color = Color.white;
        if (isObtained[currentUpgradeIndex])
        {
            feedbackText.color = Color.green;
            feedbackText.text = "Already Obtained";
        }
        descriptionBox.SetUpgrade(upgradesList[index]);
    }

    private void UpdateUpgradePoints()
    {
        int number = player.inventory.GetUpgradePoints();
        string countSuffix = number == 1 ? "" : "s";
        numberOfUpgradePointsText.text = "You currently have " + number + " Upgrade Point" + countSuffix;
    }
}
