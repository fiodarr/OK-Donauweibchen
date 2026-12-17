using UnityEngine;

//TODO: [TODO-3D-060] Migrate `OnTriggerEnter2D(Collider2D)` to 3D `OnTriggerEnter(Collider)`.
// Why: Tutorial popup trigger zones (`EnemyPopupTrigger.prefab`, `LanternPopupTrigger.prefab`, `FishingRodPopupTrigger.prefab`, `ArmoredPopupTrigger.prefab`)
// will not detect a 3D player collider via `OnTriggerEnter2D`.
// Approach: Replace `Collider2D` on all popup trigger prefabs with 3D `BoxCollider` (`isTrigger = true`) volumes and switch to `OnTriggerEnter(Collider other)`.
// Dependencies: PopupTrigger, PopupManager, Assets/Prefabs/Scene/Popups/Triggers/*.prefab.
public class CollisionPopupTrigger: PopupTrigger
{
    protected void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        ShowPopup();
    }
}
