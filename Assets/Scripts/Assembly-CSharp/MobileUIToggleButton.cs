using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MobileUIToggleButton : MonoBehaviour
{
    private Button btn;
    private TMP_Text label;

    private void Awake()
    {
        btn = GetComponent<Button>();
        label = GetComponentInChildren<TMP_Text>(true);
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(Toggle);
        
        // Ставим кнопку последней в иерархии, чтобы она всегда была поверх
        transform.SetAsLastSibling(); 
    }

    private void OnEnable()
    {
        RefreshLabel();
    }

    private void Toggle()
    {
        bool next = !MobileInputBridge.IsMobileUIActive;
        MobileInputBridge.IsMobileUIActive = next; // Вызовет событие OnMobileUIChanged
        RefreshLabel();
    }

    private void RefreshLabel()
    {
        if (label != null)
            label.text = MobileInputBridge.IsMobileUIActive ? "Mobile UI: ON" : "Mobile UI: OFF";
    }
}