using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class BackButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float slideDistance = 140f;
    public float animDuration = 0.28f;

    private RectTransform rect;
    private RectTransform iconRect;
    private CanvasGroup canvasGroup;
    private Vector2 baseAnchoredPos;
    private Vector2 baseIconPos;
    private bool initialized;

    private float targetScale = 1f;
    private float targetIconOffsetX = 0f;
    private Coroutine enterRoutine;

    private void Init()
    {
        if (initialized) return;
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        if (rect != null) baseAnchoredPos = rect.anchoredPosition;

        Transform icon = transform.Find("Icon");
        if (icon != null)
        {
            iconRect = icon.GetComponent<RectTransform>();
            if (iconRect != null) baseIconPos = iconRect.anchoredPosition;
        }
        initialized = true;
    }

    private void OnEnable()
    {
        Init();
        targetScale = 1f;
        targetIconOffsetX = 0f;
        if (enterRoutine != null) StopCoroutine(enterRoutine);
        enterRoutine = StartCoroutine(PlaySlideIn());
    }

    private IEnumerator PlaySlideIn()
    {
        if (rect == null) yield break;
        float t = 0f;
        Vector2 startPos = baseAnchoredPos + new Vector2(-slideDistance, 0f);
        rect.anchoredPosition = startPos;
        rect.localScale = Vector3.one * 0.9f;
        if (canvasGroup != null) canvasGroup.alpha = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / Mathf.Max(0.05f, animDuration);
            float p = Mathf.Clamp01(t);
            // BackOut easing с лёгким пружинным перелётом
            float c1 = 1.70158f;
            float c3 = c1 + 1f;
            float ease = 1f + c3 * Mathf.Pow(p - 1f, 3f) + c1 * Mathf.Pow(p - 1f, 2f);

            rect.anchoredPosition = Vector2.LerpUnclamped(startPos, baseAnchoredPos, ease);
            rect.localScale = Vector3.LerpUnclamped(Vector3.one * 0.9f, Vector3.one, Mathf.SmoothStep(0f, 1f, p));
            if (canvasGroup != null) canvasGroup.alpha = Mathf.Clamp01(p * 1.6f);
            yield return null;
        }

        rect.anchoredPosition = baseAnchoredPos;
        rect.localScale = Vector3.one;
        if (canvasGroup != null) canvasGroup.alpha = 1f;
    }

    private void Update()
    {
        if (rect != null)
        {
            float s = Mathf.Lerp(rect.localScale.x, targetScale, Time.unscaledDeltaTime * 18f);
            rect.localScale = new Vector3(s, s, 1f);
        }
        if (iconRect != null)
        {
            Vector2 targetIcon = baseIconPos + new Vector2(targetIconOffsetX, 0f);
            iconRect.anchoredPosition = Vector2.Lerp(iconRect.anchoredPosition, targetIcon, Time.unscaledDeltaTime * 18f);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = 1.06f;
        targetIconOffsetX = -7f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = 1f;
        targetIconOffsetX = 0f;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = 0.93f;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = 1.04f;
    }
}
