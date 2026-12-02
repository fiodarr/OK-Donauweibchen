using UnityEngine;

public class UpgradeBox: MonoBehaviour
{
    private Sprite upgradeSprite;

    public void SetUpgrade(Upgrade upgrade)
    {
        upgradeSprite = upgrade.upgradeSprite;
    }
}
