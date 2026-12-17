using UnityEngine;

//TODO: [TODO-3D-061] Migrate `OnTriggerEnter2D(Collider2D)` to 3D `OnTriggerEnter(Collider)`.
// Why: `OnTriggerEnter2D` will not fire when the 3D player enters conditional fishing-rod tutorial trigger volumes.
// Approach: Replace `Collider2D` with a 3D `BoxCollider` (`isTrigger = true`) and change callback to `OnTriggerEnter(Collider other)`.
// Dependencies: PopupTrigger, PopupManager, PlayerCombat, OpenDoorPopuptrigger.prefab / FishingRodPopupTrigger.prefab.
public class ConditionalRodCollisionPopupTrigger: PopupTrigger
{
    [SerializeField] private PlayerCombat playerCombat;
    protected void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        if (playerCombat.hasFishingRod)
            ShowPopup();
    }
}
