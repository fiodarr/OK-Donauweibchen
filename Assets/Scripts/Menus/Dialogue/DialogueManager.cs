using System;
using System.Collections;
using FMODUnity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    private DialogueLine[] dialogueLines;
    [SerializeField] private GameObject dialogueWindow;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI dialogueNameText;
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private Image firstSprite;
    [SerializeField] private float charactersPerSecond = 40f;

    private int currentLine;
    private int linesMax;
    private Coroutine typingCoroutine;
    private bool isTyping;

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
        inputHandler.DialogueNext += HandleNextInput;
        GameManager.Instance.SetState(GameState.Dialogue);
        dialogueLines = DialogueParser.GetDialogueLines(textAsset);
        dialogueWindow.SetActive(true);
        linesMax = dialogueLines.Length;
        currentLine = 0;
        HudParent.Instance.HideHud();

        ShowLine(currentLine);
    }

    private void HandleNextInput()
    {
        // If still printing, finish the current line immediately instead of advancing
        if (isTyping)
        {
            CompleteCurrentLine();
            return;
        }

        currentLine++;
        if (currentLine >= linesMax)
        {
            EndDialogue();
        }
        else
        {
            ShowLine(currentLine);
        }
    }

    private void ShowLine(int index)
    {
        DialogueLine line = dialogueLines[index];
        dialogueNameText.text = line.name;

        if (line.firstSprite)
        {
            SetSprite(firstSprite, line.firstSprite);
        }

        if (!line.sound.IsNull)
        {
            RuntimeManager.PlayOneShot(line.sound);
        }

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeLine(line.line));
    }

    private IEnumerator TypeLine(string text)
    {
        isTyping = true;
        dialogueText.text = text;
        dialogueText.ForceMeshUpdate();

        int totalCharacters = dialogueText.textInfo.characterCount;
        dialogueText.maxVisibleCharacters = 0;

        float delay = 1f / Mathf.Max(charactersPerSecond, 1f);

        for (int i = 1; i <= totalCharacters; i++)
        {
            dialogueText.maxVisibleCharacters = i;
            yield return new WaitForSecondsRealtime(delay);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    private void CompleteCurrentLine()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        dialogueText.maxVisibleCharacters = dialogueText.textInfo.characterCount;
        isTyping = false;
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
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isTyping = false;
        HudParent.Instance.ShowHud();
        dialogueWindow.SetActive(false);
        GameManager.Instance.SetState(GameState.Gameplay);
        inputHandler.DialogueNext -= HandleNextInput;
        OnCurrentDialogueComplete?.Invoke();
    }
}