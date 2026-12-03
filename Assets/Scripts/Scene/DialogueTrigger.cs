using System;
using UnityEngine;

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
