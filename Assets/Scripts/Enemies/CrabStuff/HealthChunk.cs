
using UnityEngine;
using UnityEngine.UI;

public class HealthChunk : MonoBehaviour
{
    [SerializeField] private Color armoredColor;
    [SerializeField] private Color nonArmoredColor;
    [SerializeField] private Color animatedArmoredColor = Color.gray;
    [SerializeField] private Image healthBarFill;
    [SerializeField] private Image animatedHealthBarFill;

    public bool isArmored = false;
    private float maxValue = 0;
    private float currentValue = 0;

    private Color animatedDefaultColor;

    private void Awake()
    {
        animatedDefaultColor = animatedHealthBarFill.color;
    }

    public void SetMaxValue(float maxValue)
    {
        this.maxValue = maxValue;
        currentValue = maxValue;

        if (isArmored)
        {
            healthBarFill.color = armoredColor;
            animatedHealthBarFill.color = animatedArmoredColor;
        }
        else
        {
            healthBarFill.color = nonArmoredColor;
            animatedHealthBarFill.color = animatedDefaultColor;
        }

        healthBarFill.fillAmount = 1f;
        animatedHealthBarFill.fillAmount = 1f;
    }

    public void SetCurrentValue(float currentValue)
    {
        this.currentValue = Mathf.Clamp(currentValue, 0, maxValue);

        healthBarFill.fillAmount = maxValue > 0
            ? this.currentValue / maxValue
            : 0f;
    }

    public void SetAnimatedValue(float value)
    {
        value = Mathf.Clamp(value, 0, maxValue);

        animatedHealthBarFill.fillAmount = maxValue > 0
            ? value / maxValue
            : 0f;
    }

    public void RemoveArmor()
    {
        if (!isArmored)
            return;

        isArmored = false;
        healthBarFill.color = nonArmoredColor;
        animatedHealthBarFill.color = animatedDefaultColor;
        SetCurrentValue(currentValue);
    }

    public void AddArmor()
    {
        if (isArmored)
            return;

        isArmored = true;
        healthBarFill.color = armoredColor;
        animatedHealthBarFill.color = animatedArmoredColor;
        SetCurrentValue(currentValue);
    }

    public float GetMaxValue()
    {
        return maxValue;
    }

    public float GetCurrentValue()
    {
        return currentValue;
    }
}
