using TMPro;
using UnityEngine;


public class DescriptionBox: MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI description;
    
    public void SetUpgrade(Upgrade upgrade)
    {
        description.text = upgrade.upgradeDescription;
    }
}
