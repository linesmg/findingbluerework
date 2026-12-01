using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DebugMobileUIButton : MonoBehaviour
{
    private TMP_Text buttonText;
    private Image buttonImage;
    private Button button;

    private void Awake()
    {
#if !UNITY_EDITOR && !DEVELOPMENT_BUILD
        gameObject.SetActive(false);
        return;
#endif
        buttonText = GetComponentInChildren<TMP_Text>();
        buttonImage = GetComponent<Image>();
        button = GetComponent<Button>();
        UpdateVisual();
    }

    public void OnClick()
    {
        PortMenuExtras.ToggleDebugMobileUI();
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        bool isOn = PortMenuExtras.DebugForceMobileUI;

        if (buttonText != null)
        {
            buttonText.text = isOn ? "Mobile UI: ON" : "Mobile UI: OFF";
            buttonText.color = Color.white;
        }

        Color targetColor = isOn ? new Color(0.18f, 0.55f, 0.34f) : new Color(0.85f, 0.35f, 0.35f);

        if (buttonImage != null)
            buttonImage.color = targetColor;

        if (button != null)
        {
            ColorBlock cb = button.colors;
            cb.normalColor = targetColor;
            cb.highlightedColor = targetColor * 1.15f;
            cb.selectedColor = targetColor;
            cb.pressedColor = targetColor * 0.85f;
            button.colors = cb;
        }
    }
}
