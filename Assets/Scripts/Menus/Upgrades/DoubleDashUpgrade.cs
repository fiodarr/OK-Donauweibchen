using UnityEngine;

[CreateAssetMenu(
    fileName = "DoubleDashUpgrade",
    menuName = "Upgrades/Double Dash Upgrade"
)]
public class DoubleDashUpgrade: Upgrade
{
    public override void Apply(PlayerComponents player)
    {
        player.combat.UpgradeDash();
    }

    public override void Cancel(PlayerComponents player)
    {
        player.combat.CancelUpgradeDash();
    }
}
