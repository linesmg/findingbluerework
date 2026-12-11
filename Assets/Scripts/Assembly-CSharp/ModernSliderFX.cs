using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class ModernSliderFX : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Optional Icon Next to Slider")]
    public Image linkedIcon;

    [Header("Clean Colors")]
    public Color trackColor = new Color(0.14f, 0.16f, 0.22f, 0.85f);
    public Color fillColor = new Color(0.85f, 0.88f, 0.94f, 1.0f);
    public Color handleColor = Color.white;

    private Slider slider;
    private RectTransform handleRect;

    private Sprite lastIconSprite;
    private Vector3 baseIconScale = Vector3.one;
    private Vector2 baseIconSize;
    private Coroutine iconAnimRoutine;
    private float targetHandleScale = 1f;
    private bool isHovered;
    private bool isDragging;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        StyleSlider();
        AutoFindIcon();
        if (linkedIcon != null)
        {
            lastIconSprite = linkedIcon.sprite;
            baseIconScale = linkedIcon.rectTransform.localScale;
            baseIconSize = linkedIcon.rectTransform.sizeDelta;
        }

        slider.onValueChanged.AddListener(_ => CheckIconSpriteChange());
    }

    private void StyleSlider()
    {
        Transform bg = transform.Find("Background");
        if (bg != null)
        {
            Image bgImage = bg.GetComponent<Image>();
            if (bgImage != null) bgImage.color = trackColor;
        }

        if (slider.fillRect != null)
        {
            Image fillImage = slider.fillRect.GetComponent<Image>();
            if (fillImage != null) fillImage.color = fillColor;
        }

        if (slider.handleRect != null)
        {
            handleRect = slider.handleRect;
            Image handleImage = handleRect.GetComponent<Image>();
            if (handleImage != null)
            {
                handleImage.color = handleColor;
                handleImage.preserveAspect = true;
            }
            float h = Mathf.Max(handleRect.rect.height, 34f);
            handleRect.sizeDelta = new Vector2(h, h);
        }
    }

    private void AutoFindIcon()
    {
        if (linkedIcon != null || transform.parent == null) return;
        string myName = gameObject.name.ToLower();
        string keyword = myName.Contains("sound") ? "sound" : (myName.Contains("music") ? "music" : (myName.Contains("sens") ? "sens" : ""));

        foreach (Image img in transform.parent.GetComponentsInChildren<Image>(true))
        {
            if (img == null || img.transform.IsChildOf(transform)) continue;
            string n = img.gameObject.name.ToLower();
            if (n.Contains("icon") && (string.IsNullOrEmpty(keyword) || n.Contains(keyword)))
            {
                linkedIcon = img;
                return;
            }
        }
    }

    private void LateUpdate()
    {
        CheckIconSpriteChange();

        if (linkedIcon != null && baseIconSize.sqrMagnitude > 1f)
            linkedIcon.rectTransform.sizeDelta = baseIconSize;

        if (handleRect != null)
        {
            float s = Mathf.Lerp(handleRect.localScale.x, targetHandleScale, Time.unscaledDeltaTime * 20f);
            handleRect.localScale = new Vector3(s, s, 1f);
        }
    }

    private void CheckIconSpriteChange()
    {
        if (linkedIcon == null) return;
        if (linkedIcon.sprite != lastIconSprite)
        {
            lastIconSprite = linkedIcon.sprite;
            if (iconAnimRoutine != null) StopCoroutine(iconAnimRoutine);
            iconAnimRoutine = StartCoroutine(AnimateIconPop());
        }
    }

    private IEnumerator AnimateIconPop()
    {
        RectTransform rt = linkedIcon.rectTransform;
        float duration = 0.26f;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / duration;
            float p = Mathf.Clamp01(t);

            // Только лёгкое увеличение вверх (1.0 -> 1.18 -> 1.0) без сжатия в мелкий квадратик
            float pulse = Mathf.Sin(p * Mathf.PI) * 0.18f;
            float angle = Mathf.Sin(p * Mathf.PI * 3f) * 14f * (1f - p);

            rt.localScale = baseIconScale * (1f + pulse);
            rt.localRotation = Quaternion.Euler(0f, 0f, angle);
            yield return null;
        }

        rt.localScale = baseIconScale;
        rt.localRotation = Quaternion.identity;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        targetHandleScale = 1.15f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        if (!isDragging) targetHandleScale = 1f;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
        targetHandleScale = 1.25f;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
        targetHandleScale = isHovered ? 1.15f : 1f;
    }
}