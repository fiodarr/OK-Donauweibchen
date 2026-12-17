using TMPro;
using UnityEngine;


//TODO: [TODO-3D-065] Change `TextMeshPro description` (3D world-space `MeshRenderer` text) to `TMP_Text` / `TextMeshProUGUI` alongside `UpgradeMenu` 3D UI migration.
// Why: World-space `TMPro.TextMeshPro` relies on 2D `SortingLayer` (`worldui`) in `UpgradeMenu.prefab` and clips into 3D scene geometry or tilts relative to an angled 3D camera.
// Approach: Reference `TMP_Text` (`TextMeshProUGUI`) inside a Screen-Space UI `UpgradeMenu` canvas (or a camera-billboarded World-Space Canvas).
// Dependencies: UpgradeMenu (TODO-3D-064), UpgradeMenu.prefab.
public class DescriptionBox: MonoBehaviour
{
    [SerializeField] private TextMeshPro description;
    
    public void SetUpgrade(Upgrade upgrade)
    {
        description.text = upgrade.upgradeDescription;
    }
}
