
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractionInfoUI : MonoBehaviour
{
    [SerializeField]
    private GameObject _uiObject;
    [SerializeField]
    private TMP_Text _nameText;

    public void SetVisible(bool Value)
    {
        _uiObject?.SetActive(Value);
    }

    public void SetNameText(string text)
    {
        if (_nameText != null)
        {
            _nameText.text = text;
            Canvas.ForceUpdateCanvases();

            if (_uiObject != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_uiObject.GetComponent<RectTransform>());
            }

            Canvas.ForceUpdateCanvases();
        }
    }
}
