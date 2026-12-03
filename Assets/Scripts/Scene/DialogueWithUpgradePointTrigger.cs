using UnityEngine;

public class DialogueWithUpgradePointTrigger: DialogueTrigger
{
    [SerializeField] private UpgradePointObtainedNotification notification;
    [SerializeField] private PlayerComponents player;

    protected override void SpecialAction()
    {
        DialogueManager.Instance.OnCurrentDialogueComplete += ShowNotification;
    }
    
    private void ShowNotification()
    {
        notification.ReceiveUpgradePoint();
        player.inventory.GiveUpgradePoints(1);
        DialogueManager.Instance.OnCurrentDialogueComplete -= ShowNotification;
    }
}
