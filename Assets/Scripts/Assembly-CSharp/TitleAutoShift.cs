using UnityEngine;

public class TitleAutoShift : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public float shiftedLeft = 360f;
    public float smoothSpeed = 14f;

    private RectTransform rect;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        if (mainMenuPanel == null && transform.parent != null)
        {
            Transform p = transform.parent.Find("MainMenuPanel");
            if (p != null) mainMenuPanel = p.gameObject;
        }
    }

    private void Update()
    {
        if (rect == null || mainMenuPanel == null) return;
        float targetLeft = mainMenuPanel.activeInHierarchy ? 0f : shiftedLeft;
        Vector2 offMin = rect.offsetMin;
        offMin.x = Mathf.Lerp(offMin.x, targetLeft, Time.unscaledDeltaTime * smoothSpeed);
        rect.offsetMin = offMin;
    }
}
