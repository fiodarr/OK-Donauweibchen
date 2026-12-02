using UnityEngine;

[CreateAssetMenu(
    fileName = "GreaterFishingRodSlowUpgrade",
    menuName = "Upgrades/Greater Fishing Rod Slow Upgrade"
)]
public class GreaterFishingRodSlowUpgrade: Upgrade
{
    public override void Apply(PlayerComponents player)
    {
        GameManager.Instance.ChangeAimSlowMotion(0.2f);
    }

    public override void Cancel(PlayerComponents player)
    {
        GameManager.Instance.ChangeAimSlowMotion(0.6f);
    }
}
