using System;
using FMODUnity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager: MonoBehaviour
{
    private DialogueLine[] dialogueLines;
    [SerializeField] private GameObject dialogueWindow;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI dialogueNameText;
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private Image firstSprite;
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
            DialogueLine line = dialogueLines[currentLine];
            dialogueText.text = line.line;
            dialogueNameText.text = line.name;
            if (line.firstSprite)
            {
                SetSprite(firstSprite, line.firstSprite);
            }

            if (!line.sound.IsNull)
            {
                RuntimeManager.PlayOneShot(line.sound);
            }
        }
    }
    
    public void SetSprite(Image image, Sprite sprite)
    {
        image.sprite = sprite;

        if (sprite == null)
            return;

        RectTransform rect = image.rectTransform;

        float maxWidth = 739.415f;
        float maxHeight = 869.3f;

        float scale = Mathf.Min(
            maxWidth / sprite.rect.width,
            maxHeight / sprite.rect.height
        );

        rect.sizeDelta = sprite.rect.size * scale;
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
