using UnityEngine;
using UnityEngine.UI;

public class InputPromptVisual: MonoBehaviour
{
    [SerializeField] private InputVisual sprites;
    [SerializeField] private GameObject visuals;
    [SerializeField] private Image image;
    [SerializeField] private GameObject imageBackFill;

    private BaseEnemy parentEnemy;
    private Vector3 originalScale;
    
    private bool isShown = false;
    public bool IsShown => isShown;
    
    private void Awake()
    {
        originalScale = transform.localScale;
    }
    
    public void Show()
    {
        isShown = true;

        UpdateSprite();

        visuals.SetActive(true);
    }

    private void Start()
    {
        GameManager.Instance.controlSchemeChanged += UpdateSprite;
        parentEnemy = GetComponentInParent<BaseEnemy>();
        if (parentEnemy)
        {
            parentEnemy.OnDirectionChange += UpdateSprite;
        }

    }

    private void OnEnable()
    {
        UpdateSprite();
    }
    
    public void Hide()
    {
        isShown = false;
        
        visuals.SetActive(false);
    }
    
    //TODO: [TODO-3D-063] Replace 2D parent X-scale counter-flipping (`UpdateFlip`) with 3D camera billboarding in `LateUpdate`.
    // Why: `UpdateFlip()` counteracts negative `parent.localScale.x` used to mirror 2D enemy sprites. In 3D, enemies rotate 360 degrees around the Y axis
    // instead of flipping X scale, and an angled 3D camera views un-billboarded world-space prompt canvases (`KickPromptCanvas`, `InteractPromptCanvas`)
    // skewed or backwards whenever the parent rotates.
    // Approach: Remove negative-scale flipping once `CharacterSorting` is retired, and orient the world-space prompt toward the active 3D camera in `LateUpdate()`
    // (`transform.rotation = Camera.main.transform.rotation`) while removing 2D `worldui` SortingLayer reliance in favor of depth-tested or overlay UI material.
    // Dependencies: BaseEnemy, InteractiveBase, RestSpot, KickPromptCanvas.prefab, InteractPromptCanvas.prefab, Main Camera.
    private void UpdateFlip()
    {
        bool shouldFlip = false;
        Transform parent = transform.parent;

        while (parent != null)
        {
            if (parent.localScale.x < 0)
                shouldFlip = !shouldFlip;

            parent = parent.parent;
        }

        Vector3 scale = originalScale;
        scale.x = Mathf.Abs(originalScale.x) * (shouldFlip ? -1f : 1f);

        transform.localScale = scale;
    }

    public void UpdateSprite()
    {
        ChangeSprite();
        UpdateFlip();
    }

    public void SetAlpha(float distance, float detectionRange, float interactionRange)
    {
        float alpha = 1 - (distance - interactionRange) / (detectionRange - interactionRange);
        Debug.Log($"{transform.root.name} | alpha={alpha:F2} | target={imageBackFill.name} | self={imageBackFill.activeSelf} | inHierarchy={imageBackFill.activeInHierarchy} | parent={imageBackFill.transform.root.name}");
        if (alpha >= 1f)
        {
            imageBackFill.SetActive(true);
        }
        else
        {
            imageBackFill.SetActive(false);
        }
        image.color = new Color(image.color.r, image.color.g, image.color.b, alpha);
    }
    
    private void ChangeSprite()
    {
        if (!GameManager.Instance)
            return;
        
        switch (GameManager.Instance.CurrentControlScheme)
        {
            case PlayerInputHandler.ControlScheme.KeyboardMouse:
                image.sprite = sprites.keyboardSchemeSprite;
                break;
            case PlayerInputHandler.ControlScheme.Controller:
                image.sprite = sprites.playstationSchemeSprite;
                break;
            case PlayerInputHandler.ControlScheme.XboxController:
                image.sprite =  sprites.xboxSchemeSprite;
                break;
            default:
                Debug.LogError($"Unknown control scheme {GameManager.Instance.CurrentControlScheme}");
                break;
        }
    }
}
