using UnityEngine;

public abstract class Upgrade: ScriptableObject
{
    public Sprite upgradeSprite;
    public string upgradeName;
    public string upgradeDescription;
    public int upgradeCost;
    
    public abstract void Apply(PlayerComponents player);
    public abstract void Cancel(PlayerComponents player);
}
