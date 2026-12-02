using UnityEngine;

[CreateAssetMenu(
    fileName = "ExtraLanternCharge",
    menuName = "Upgrades/Extra Lantern Charge"
)]
public class ExtraLanternChargeUpgrade: Upgrade
{
    public override void Apply(PlayerComponents player)
    {
        player.lantern.IncreaseMaxCharges(1);
    }

    public override void Cancel(PlayerComponents player)
    {
        player.lantern.DecreaseMaxCharges(1);
    }
}
