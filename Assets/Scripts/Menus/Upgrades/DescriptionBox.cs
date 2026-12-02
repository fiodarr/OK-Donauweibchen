using TMPro;
using UnityEngine;


public class DescriptionBox: MonoBehaviour
{
    [SerializeField] private TextMeshPro description;
    
    public void SetUpgrade(Upgrade upgrade)
    {
        description.text = upgrade.upgradeDescription;
    }
}
