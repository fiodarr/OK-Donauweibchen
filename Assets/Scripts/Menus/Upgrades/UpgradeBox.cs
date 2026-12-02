using UnityEngine;
using UnityEngine.UI;

public class UpgradeBox: MonoBehaviour
{
    [SerializeField] private Image upgradeSprite;

    public void SetUpgrade(Upgrade upgrade)
    {
        upgradeSprite.sprite = upgrade.upgradeSprite;
    }
}
