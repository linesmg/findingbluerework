using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIButtonJuicyAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Hover & Press")]
    public float hoverScale = 1.05f;
    public float pressScale = 0.92f;
    public float smoothSpeed = 18f;

    [Header("Panel Open Pop-In")]
    public bool animateOnEnable = true;
    public float popDuration = 0.25f;
    public float staggerPerSibling = 0.025f;

    private RectTransform rect;
    private RectTransform iconRect;
    private Button button;

    private Vector3 baseScale = Vector3.one;
    private float targetMultiplier = 1f;
    private float targetIconAngle = 0f;
    private bool isPopping;
    private bool initialized;

    private void Init()
    {
        if (initialized) return;
        rect = GetComponent<RectTransform>();
        button = GetComponent<Button>();
        if (rect != null) baseScale = rect.localScale;

        // Ищем иконку внутри кнопки (кроме самого фона кнопки)
        foreach (Image img in GetComponentsInChildren<Image>(true))
        {
            if (img.gameObject != gameObject && !img.gameObject.name.Contains("Lock"))
            {
                iconRect = img.rectTransform;
                break;
            }
        }
        initialized = true;
    }

    private void OnEnable()
    {
        Init();
        targetMultiplier = 1f;
        targetIconAngle = 0f;

        if (animateOnEnable && rect != null)
        {
            StopAllCoroutines();
            StartCoroutine(PlayPopIn());
        }
    }

    private IEnumerator PlayPopIn()
    {
        isPopping = true;
        int index = Mathf.Clamp(transform.GetSiblingIndex(), 0, 15);
        float delay = index * staggerPerSibling;

        rect.localScale = baseScale * 0.78f;
        if (delay > 0f)
            yield return new WaitForSecondsRealtime(delay);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / Mathf.Max(0.05f, popDuration);
            float p = Mathf.Clamp01(t);
            // Лёгкий пружинный отскок
            float c1 = 1.70158f;
            float c3 = c1 + 1f;
            float ease = 1f + c3 * Mathf.Pow(p - 1f, 3f) + c1 * Mathf.Pow(p - 1f, 2f);

            float mult = Mathf.LerpUnclamped(0.78f, 1f, ease);
            rect.localScale = baseScale * mult;
            yield return null;
        }

        rect.localScale = baseScale;
        isPopping = false;
    }

    private void Update()
    {
        if (rect == null || isPopping) return;
        bool interactable = button == null || button.interactable;
        float finalMult = interactable ? targetMultiplier : 1f;

        rect.localScale = Vector3.Lerp(rect.localScale, baseScale * finalMult, Time.unscaledDeltaTime * smoothSpeed);

        if (iconRect != null)
        {
            Quaternion targetRot = Quaternion.Euler(0f, 0f, interactable ? targetIconAngle : 0f);
            iconRect.localRotation = Quaternion.Lerp(iconRect.localRotation, targetRot, Time.unscaledDeltaTime * smoothSpeed);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;
        targetMultiplier = hoverScale;
        targetIconAngle = -8f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetMultiplier = 1f;
        targetIconAngle = 0f;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;
        targetMultiplier = pressScale;
        targetIconAngle = 6f;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;
        targetMultiplier = hoverScale;
        targetIconAngle = -4f;
    }
}
