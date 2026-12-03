using System;
using TMPro;
using UnityEngine;

public class DialogueManager: MonoBehaviour
{
    private DialogueLine[] dialogueLines;
    [SerializeField] private GameObject dialogueWindow;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI dialogueNameText;
    [SerializeField] private PlayerInputHandler inputHandler;
    private int currentLine;
    private int linesMax;
    
    public static DialogueManager Instance { get; private set; }
    
    public event Action OnCurrentDialogueComplete;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
   public void StartDialogue(TextAsset textAsset)
    {
        inputHandler.DialogueNext += NextLine;
        GameManager.Instance.SetState(GameState.Dialogue);
        dialogueLines = DialogueParser.GetDialogueLines(textAsset);
        dialogueWindow.SetActive(true);
        linesMax = dialogueLines.Length;
        currentLine = 0;
        dialogueText.text = dialogueLines[currentLine].line;
        dialogueNameText.text = dialogueLines[currentLine].name;
        HudParent.Instance.HideHud();
    }

    private void NextLine()
    {
        currentLine++;
        if (currentLine >= linesMax) EndDialogue();
        else
        {
            dialogueText.text = dialogueLines[currentLine].line;
            dialogueNameText.text = dialogueLines[currentLine].name;
        }
    }

    private void EndDialogue()
    {
        HudParent.Instance.ShowHud();
        dialogueWindow.SetActive(false);
        GameManager.Instance.SetState(GameState.Gameplay);
        inputHandler.DialogueNext -= NextLine;
        OnCurrentDialogueComplete?.Invoke();
        
    }
}
