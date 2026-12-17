using System;
using UnityEngine;

//TODO: [TODO-3D-052] Migrate `OnTriggerEnter2D(Collider2D)` to 3D `OnTriggerEnter(Collider)`.
// Why: 2D trigger callbacks do not fire when a 3D player collider enters narrative or upgrade-point dialogue zones (including subclass `DialogueWithUpgradePointTrigger`).
// Approach: Replace `Collider2D` on dialogue trigger objects with a 3D `BoxCollider` (`isTrigger = true`) and implement `OnTriggerEnter(Collider other)` using `other.CompareTag("Player")`.
// Dependencies: DialogueManager, DialogueWithUpgradePointTrigger, UpgradePointObtainedNotification.
public class DialogueTrigger: MonoBehaviour
{
    [SerializeField] private TextAsset dialogue;
    private bool isUsed;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isUsed && other.tag == "Player")
        {
            DialogueManager.Instance.StartDialogue(dialogue);
            SpecialAction();
            isUsed = true;
        }
        
    }

    protected virtual void SpecialAction()
    {
        throw new NotImplementedException();
    }
}
