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
    
    private void UpdateFlip()
    {
        Transform parent;
        bool shouldFlip = false;
        if (transform.parent)
        {
            parent = transform.parent;
        }
        else
        {
            parent = null;
        }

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
