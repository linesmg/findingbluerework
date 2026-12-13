using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StayReactionSpawner : MonoBehaviour
{
    [Header("Настройки надписи")]
    public TMP_FontAsset fontAsset;
    public Color textColor = new Color(1f, 0.85f, 0.15f, 1f);
    public float fontSize = 44f;
    public float lifetime = 1.75f;
    public float minSpeed = 140f;
    public float maxSpeed = 230f;

    [Header("Конфетти при нажатии Stay")]
    public bool enableConfetti = true;
    public int confettiCount = 18;
    public float confettiLifetime = 1.5f;
    public Vector2 confettiSize = new Vector2(14f, 8f);
    public Color[] confettiColors = new Color[]
    {
        new Color(0.18f, 0.55f, 1f, 1f),   // Синий (Blue)
        new Color(1f, 1f, 1f, 1f),         // Белый (WhiteMons)
        new Color(1f, 0.85f, 0.15f, 1f),   // Золотой
        new Color(0.18f, 0.82f, 0.44f, 1f) // Зелёный (Stay)
    };

    [Header("Текст попапа для повторных открытий")]
    public TextMeshProUGUI popupWarningText;

    [Header("Варианты фраз")]
    public string[] phrases = new string[]
    {
        "Hooray!",
        "Good choice!",
        "We knew you'd stay!",
        "One of us!",
        "Blue is happy!",
        "Let's go!",
        "WhiteMons, get ready!",
        "Smart move!",
        "Back in action!",
        "Don't scare us like that!"
    };

    [Header("Фразы, если перед этим довели кнопку EXIT")]
    public int minDodgesForTease = 3;
    public string[] exitTeasePhrases = new string[]
    {
        "Haha, nice try, EXIT button!",
        "All that running for nothing!",
        "EXIT is crying right now."
    };

    private static int stayCount;
    private int lastPhraseIndex = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        stayCount = 0;
    }

    private void Awake()
    {
        if (fontAsset == null)
        {
            TextMeshProUGUI childTxt = GetComponentInChildren<TextMeshProUGUI>(true);
            if (childTxt != null) fontAsset = childTxt.font;
            else if (popupWarningText != null) fontAsset = popupWarningText.font;
        }
    }

    public void SpawnReaction()
    {
        stayCount++;

        if (popupWarningText != null)
        {
            if (stayCount >= 3 && stayCount < 10)
            {
                popupWarningText.text = "Okay, we get it, you like clicking buttons. Stay as long as you want.";
            }
            else if (stayCount >= 10 && stayCount < 20)
            {
                popupWarningText.text = "You are officially part of the squad now. Stop trying to leave!";
            }
            else if (stayCount >= 20)
            {
                popupWarningText.text = "Seriously, the Play button is literally right behind this window.";
            }
        }

        string msg;
        if (RunawayExitButton.lastDodgeCount >= minDodgesForTease && exitTeasePhrases != null && exitTeasePhrases.Length > 0)
        {
            msg = exitTeasePhrases[Random.Range(0, exitTeasePhrases.Length)];
        }
        else
        {
            msg = PickNonRepeatingPhrase();
        }

        Canvas canvas = FindTargetCanvas();
        if (canvas == null) return;

        if (enableConfetti)
        {
            int count = (stayCount == 10 || stayCount == 20) ? confettiCount * 2 : confettiCount;
            SpawnConfettiBurst(canvas, transform.position, count, stayCount == 10);
        }

        Vector2 randomOffset = new Vector2(Random.Range(-45f, 45f), 10f);
        CreateFloatingLabel(canvas, msg, textColor, fontSize, transform.position, randomOffset);

        if (stayCount == 10)
        {
            CreateFloatingLabel(
                canvas,
                "Secret Unlocked: Loyal Recruit!",
                new Color(1f, 0.95f, 0.35f, 1f),
                fontSize + 6f,
                transform.position,
                new Vector2(0f, 75f)
            );
        }
        else if (stayCount == 20)
        {
            CreateFloatingLabel(
                canvas,
                "Secret: Master of Indecision!",
                new Color(0.55f, 0.9f, 1f, 1f),
                fontSize + 6f,
                transform.position,
                new Vector2(0f, 75f)
            );
        }
    }

    private string PickNonRepeatingPhrase()
    {
        if (phrases == null || phrases.Length == 0) return "Hooray!";
        if (phrases.Length == 1) return phrases[0];

        int idx = Random.Range(0, phrases.Length);
        if (idx == lastPhraseIndex)
            idx = (idx + Random.Range(1, phrases.Length)) % phrases.Length;

        lastPhraseIndex = idx;
        return phrases[idx];
    }

    private void CreateFloatingLabel(Canvas canvas, string text, Color col, float size, Vector3 startWorldPos, Vector2 anchoredOffset)
    {
        GameObject go = new GameObject("StayFloatingText", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(canvas.transform, false);
        go.transform.SetAsLastSibling();

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(1000f, 140f);
        rt.position = startWorldPos;
        Vector3 anchored3D = rt.anchoredPosition3D;
        rt.anchoredPosition3D = new Vector3(anchored3D.x + anchoredOffset.x, anchored3D.y + anchoredOffset.y, 0f);

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        if (fontAsset != null) tmp.font = fontAsset;
        tmp.fontSize = size;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.color = col;
        tmp.raycastTarget = false;
        tmp.outlineWidth = 0.28f;
        tmp.outlineColor = new Color32(0, 0, 0, 255);

        float angleRad = Random.Range(45f, 135f) * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
        float speed = Random.Range(minSpeed, maxSpeed);
        float rotSpeed = Random.Range(-18f, 18f);

        StayReactionRunner runner = go.AddComponent<StayReactionRunner>();
        runner.StartCoroutine(AnimateLabel(rt, tmp, dir * speed, rotSpeed));
    }

    private void SpawnConfettiBurst(Canvas canvas, Vector3 startWorldPos, int count, bool goldenShower)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject piece = new GameObject("StayConfetti", typeof(RectTransform), typeof(Image));
            piece.transform.SetParent(canvas.transform, false);
            piece.transform.SetAsLastSibling();

            RectTransform rt = piece.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(
                confettiSize.x * Random.Range(0.75f, 1.35f),
                confettiSize.y * Random.Range(0.75f, 1.35f)
            );
            rt.position = startWorldPos;
            Vector3 p3 = rt.anchoredPosition3D;
            rt.anchoredPosition3D = new Vector3(p3.x + Random.Range(-35f, 35f), p3.y + Random.Range(-10f, 15f), 0f);

            Image img = piece.GetComponent<Image>();
            img.raycastTarget = false;
            if (goldenShower)
            {
                img.color = Random.value < 0.7f
                    ? new Color(1f, 0.88f, 0.2f, 1f)
                    : Color.white;
            }
            else if (confettiColors != null && confettiColors.Length > 0)
            {
                img.color = confettiColors[Random.Range(0, confettiColors.Length)];
            }

            float angleRad = Random.Range(20f, 160f) * Mathf.Deg2Rad;
            float speed = Random.Range(240f, 560f);
            Vector2 velocity = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad)) * speed;

            Vector3 rotSpeed3D = new Vector3(
                Random.Range(-420f, 420f),
                Random.Range(-420f, 420f),
                Random.Range(-280f, 280f)
            );

            StayReactionRunner runner = piece.AddComponent<StayReactionRunner>();
            runner.StartCoroutine(AnimateConfetti(rt, img, velocity, rotSpeed3D));
        }
    }

    private IEnumerator AnimateLabel(RectTransform rt, TextMeshProUGUI tmp, Vector2 velocity, float rotSpeed)
    {
        float elapsed = 0f;
        Color startCol = tmp.color;
        float life = Mathf.Max(0.1f, lifetime);
        float swayPhase = Random.Range(0f, 10f);
        rt.localScale = Vector3.one * 0.5f;

        while (elapsed < life && rt != null)
        {
            float dt = Time.unscaledDeltaTime;
            elapsed += dt;
            float p = Mathf.Clamp01(elapsed / life);

            float sway = Mathf.Sin(elapsed * 6f + swayPhase) * 35f;
            rt.anchoredPosition += (velocity * (1f - p * 0.55f) + new Vector2(sway, 0f)) * dt;
            rt.Rotate(0f, 0f, rotSpeed * dt);

            float scale;
            if (p < 0.14f)
                scale = Mathf.Lerp(0.5f, 1.22f, p / 0.14f);
            else if (p < 0.28f)
                scale = Mathf.Lerp(1.22f, 1f, (p - 0.14f) / 0.14f);
            else
                scale = 1f;

            rt.localScale = Vector3.one * scale;

            float fade = p < 0.55f ? 1f : 1f - ((p - 0.55f) / 0.45f);
            tmp.color = new Color(startCol.r, startCol.g, startCol.b, startCol.a * fade);

            yield return null;
        }

        if (rt != null) Destroy(rt.gameObject);
    }

    private IEnumerator AnimateConfetti(RectTransform rt, Image img, Vector2 velocity, Vector3 rotSpeed3D)
    {
        float elapsed = 0f;
        float life = Mathf.Max(0.2f, confettiLifetime * Random.Range(0.8f, 1.2f));
        Color startCol = img.color;
        const float gravity = -920f;

        while (elapsed < life && rt != null)
        {
            float dt = Time.unscaledDeltaTime;
            elapsed += dt;
            float p = Mathf.Clamp01(elapsed / life);

            velocity.y += gravity * dt;
            velocity *= Mathf.Exp(-1.6f * dt);

            rt.anchoredPosition += velocity * dt;
            rt.Rotate(rotSpeed3D * dt);

            float alpha = p < 0.65f ? 1f : 1f - ((p - 0.65f) / 0.35f);
            img.color = new Color(startCol.r, startCol.g, startCol.b, startCol.a * alpha);

            yield return null;
        }

        if (rt != null) Destroy(rt.gameObject);
    }

    private Canvas FindTargetCanvas()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null) return canvas.rootCanvas;

#if UNITY_2023_1_OR_NEWER
        canvas = FindFirstObjectByType<Canvas>();
#else
        canvas = FindObjectOfType<Canvas>();
#endif
        return canvas != null ? canvas.rootCanvas : null;
    }
}

public class StayReactionRunner : MonoBehaviour { }