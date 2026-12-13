
using UnityEngine;
using UnityEngine.UI;

public class BatteryLevelUI : MonoBehaviour
{
    [SerializeField]
    private GameObject _uiObject;
    [SerializeField]
    private Color _highColor = Color.white;
    [SerializeField]
    private Color _mediumColor = Color.white;
    [SerializeField]
    private Color _lowColor = Color.white;
    [SerializeField]
    private Image _batteryFill;


    public void SetVisibility(bool Value)
    {
        _uiObject?.SetActive(Value);
    }

    public void UpdateBatteryUI(float Value, float maxValue)
    {
        float fillAmount = Value / maxValue;
        _batteryFill.fillAmount = fillAmount;
        Color color = _highColor;
        if (fillAmount < 0.25f)
        {
            color = _lowColor;
        }
        else if (fillAmount > 0.25f && fillAmount < 0.5f)
        {
            color = _mediumColor;
        }

        _batteryFill.color = color;
    }
}
