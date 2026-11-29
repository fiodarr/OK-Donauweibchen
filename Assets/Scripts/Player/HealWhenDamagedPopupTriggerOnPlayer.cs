using UnityEngine;

public class HealWhenDamagedPopupTriggerOnPlayer: MonoBehaviour
{
    [SerializeField] PlayerStatus playerStatus;
    [SerializeField] PopupData popupData;
    private bool used = false;
    
    
    private void Start()
    {
        playerStatus.OnHealthChanged += (currentHealth, maxHealth) =>
        {
            if (currentHealth < maxHealth)
            {
                PopupManager.Instance.TriggerPopup(popupData);
            }
        };

    }
}
