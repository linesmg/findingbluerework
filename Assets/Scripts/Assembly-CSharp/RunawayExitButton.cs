using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RunawayExitButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    [Header("Дрожь при наведении")]
    public float shakeAmplitude = 3.5f;
    public float shakeFrequency = 45f;
    public float tiltAmplitude = 3f;

    [Header("Побег от курсора / тапа")]
    public int maxDodges = 3;
    public float dodgeStep = 240f;
    public float moveSpeed = 24f;
    public Vector2 bounds = new Vector2(220f, 65f);

    [Header("Реакция кнопки Stay")]
    public RectTransform stayButtonRect;
    public static int lastDodgeCount;

    [Header("Вылетающие реплики кнопки")]
    public TMP_FontAsset fontAsset;
    public Color speechColor = Color.white;
    public float speechFontSize = 36f;
    public float speechLifetime = 0.85f;
    public string[] dodgePhrases = new string[] { "NOPE!", "TOO SLOW!", "STOP IT!" };
    public string surrenderPhrase = "FINE...";

    private RectTransform rect;
    private Button button;
    private Vector2 initialAnchoredPos;
    private Vector2 targetAnchoredPos;
    private bool isHovered;
    private int dodgeCount;
    private float blockClickUntil;
    private float panicUntil;
    private bool surrenderedSpoken;
    private int lastTriggerFrame = -1;
    private bool initialized;

    public bool IsEscaping => Time.unscaledTime < blockClickUntil;

    private void Init()
    {
        if (initialized) return;
        rect = GetComponent<RectTransform>();
        button = GetComponent<Button>();

        if (fontAsset == null)
        {
            TextMeshProUGUI btnTxt = GetComponentInChildren<TextMeshProUGUI>(true);
            if (btnTxt != null) fontAsset = btnTxt.font;
        }

        if (rect != null)
        {
            initialAnchoredPos = rect.anchoredPosition;
            targetAnchoredPos = initialAnchoredPos;
        }
        initialized = true;
    }

    private void OnEnable()
    {
        Init();
        dodgeCount = 0;
        lastDodgeCount = 0;
        isHovered = false;
        blockClickUntil = 0f;
        panicUntil = 0f;
        surrenderedSpoken = false;
        lastTriggerFrame = -1;

        if (stayButtonRect != null)
            stayButtonRect.localScale = Vector3.one;

        if (rect != null)
        {
            targetAnchoredPos = initialAnchoredPos;
            rect.anchoredPosition = initialAnchoredPos;
            rect.localRotation = Quaternion.identity;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        TryDodge(eventData.position, eventData.pressEventCamera);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (TryDodge(eventData.position, eventData.pressEventCamera))
        {
            blockClickUntil = Time.unscaledTime + 0.25f;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }

    private bool TryDodge(Vector2 pointerScreenPos, Camera eventCamera)
    {
        if (rect == null) return false;

        if (lastTriggerFrame == Time.frameCount)
            return IsEscaping;
        lastTriggerFrame = Time.frameCount;

        if (dodgeCount >= maxDodges)
        {
            if (!surrenderedSpoken && !string.IsNullOrEmpty(surrenderPhrase))
            {
                surrenderedSpoken = true;
                SpawnSpeech(surrenderPhrase, GetTargetWorldPos());
            }
            return false;
        }

        int currentDodgeIndex = dodgeCount;
        dodgeCount++;
        lastDodgeCount = dodgeCount;

        Vector2 localPointer = targetAnchoredPos;
        RectTransform parentRect = rect.parent as RectTransform;
        if (parentRect != null)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRect,
                pointerScreenPos,
                eventCamera,
                out localPointer
            );
        }

        Vector2 bestPos = targetAnchoredPos;
        float bestScore = -1f;
        for (int i = 0; i < 20; i++)
        {
            float rx = Random.Range(-bounds.x, bounds.x);
            float ry = Random.Range(-bounds.y, bounds.y);
            Vector2 candidate = initialAnchoredPos + new Vector2(rx, ry);

            float distFromSelf = Vector2.Distance(candidate, targetAnchoredPos);
            float distFromPointer = Vector2.Distance(candidate, localPointer);

            if (distFromSelf >= dodgeStep * 0.65f && distFromPointer > bestScore)
            {
                bestScore = distFromPointer;
                bestPos = candidate;
            }
        }

        if (dodgePhrases != null && dodgePhrases.Length > 0)
        {
            string phrase = dodgePhrases[Mathf.Clamp(currentDodgeIndex, 0, dodgePhrases.Length - 1)];
            SpawnSpeech(phrase, transform.position);
        }

        targetAnchoredPos = bestPos;
        panicUntil = Time.unscaledTime + 0.45f;
        return true;
    }

    private Vector3 GetTargetWorldPos()
    {
        RectTransform parentRect = rect != null ? rect.parent as RectTransform : null;
        if (parentRect != null)
            return parentRect.TransformPoint(targetAnchoredPos);
        return transform.position;
    }

    private void SpawnSpeech(string text, Vector3 originWorldPos)
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        GameObject go = new GameObject("ExitSpeechText", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(canvas.transform, false);
        go.transform.SetAsLastSibling();

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(500f, 100f);
        rt.position = originWorldPos + Vector3.up * 25f;

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        if (fontAsset != null) tmp.font = fontAsset;
        tmp.fontSize = speechFontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = speechColor;
        tmp.raycastTarget = false;
        tmp.outlineWidth = 0.28f;
        tmp.outlineColor = new Color32(0, 0, 0, 255);

        float angleRad = Random.Range(45f, 135f) * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
        float speed = Random.Range(150f, 220f);
        float rotSpeed = Random.Range(-22f, 22f);

        StayReactionRunner runner = go.AddComponent<StayReactionRunner>();
        runner.StartCoroutine(AnimateSpeech(rt, tmp, dir * speed, rotSpeed));
    }

            private IEnumerator AnimateSpeech(RectTransform rt, TextMeshProUGUI tmp, Vector2 velocity, float rotSpeed)
    {
        float elapsed = 0f;
        Color startCol = tmp.color;
        rt.localScale = Vector3.one * 0.65f;

        while (rt != null)
        {
            float dt = Time.unscaledDeltaTime;
            elapsed += dt;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, speechLifetime));

            rt.anchoredPosition += velocity * dt;
            rt.Rotate(0f, 0f, rotSpeed * dt);

            tmp.color = Color.Lerp(startCol, Color.clear, t);
            rt.localScale = Vector3.one * Mathf.Lerp(0.65f, 1.2f, t);

            if (Mathf.Approximately(t, 1f)) break;
            yield return null;
        }

        if (rt != null) Destroy(rt.gameObject);
    }

    private void Update()
    {
        if (rect == null) return;

        if (button != null)
        {
            bool shouldBeInteractable = !IsEscaping;
            if (button.interactable != shouldBeInteractable)
                button.interactable = shouldBeInteractable;
        }

        float dt = Time.unscaledDeltaTime;
        Vector2 basePos = Vector2.Lerp(rect.anchoredPosition, targetAnchoredPos, dt * moveSpeed);
        bool inPanic = !Mathf.Approximately(Mathf.Max(0f, panicUntil - Time.unscaledTime), 0f);

        if (isHovered || IsEscaping || inPanic)
        {
            float t = Time.unscaledTime * shakeFrequency;
            Vector2 jitter = new Vector2(
                Mathf.Sin(t * 1.3f) * shakeAmplitude,
                Mathf.Cos(t * 1.7f) * shakeAmplitude
            );
            rect.anchoredPosition = basePos + jitter;
            rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 1.5f) * tiltAmplitude);
        }
        else
        {
            rect.anchoredPosition = basePos;
            rect.localRotation = Quaternion.Lerp(rect.localRotation, Quaternion.identity, dt * 10f);
        }

        if (stayButtonRect != null && dodgeCount != 0)
        {
            float targetStayScale = 1f + dodgeCount * 0.12f;
            if (dodgeCount == maxDodges)
                targetStayScale += Mathf.Sin(Time.unscaledTime * 8f) * 0.04f;

            stayButtonRect.localScale = Vector3.Lerp(stayButtonRect.localScale, Vector3.one * targetStayScale, dt * 10f);
        }
    }
}

