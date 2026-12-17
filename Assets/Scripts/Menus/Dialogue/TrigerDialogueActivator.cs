
using UnityEngine;

//TODO: [TODO-3D-062] Migrate `OnTriggerEnter2D(Collider2D)` to 3D `OnTriggerEnter(Collider)`.
// Why: `OnTriggerEnter2D` will not detect the 3D player collider reaching end-of-level dialogue trigger zones (`EndGameDoor.prefab`).
// Approach: Replace `Collider2D` on `EndGameDoor.prefab` with a 3D `BoxCollider` (`isTrigger = true`) and implement `OnTriggerEnter(Collider collision)`.
// Dependencies: DialogueManager, GameManager, EndGameDoor.prefab.
public class TrigerDialogueActivator: MonoBehaviour
{
    [SerializeField] private TextAsset textAsset;
    [SerializeField] private DialogueManager  dialogueManager;
    [SerializeField] private GameObject toBeContinuedObject;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            dialogueManager.StartDialogue(textAsset);
            dialogueManager.OnCurrentDialogueComplete += EndGame;
        }
    }

    private void EndGame()
    {
        GameManager.Instance.SetState(GameState.Paused);
        toBeContinuedObject.SetActive(true);
    }
    
}
