using System.Collections;
using TMPro;
using UnityEngine;

public class StayReactionSpawner : MonoBehaviour
{
    [Header("Настройки надписи")]
    public TMP_FontAsset fontAsset;
    public Color textColor = new Color(1f, 0.85f, 0.15f, 1f);
    public float fontSize = 44f;
    public float lifetime = 1.6f;
    public float minSpeed = 140f;
    public float maxSpeed = 240f;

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

    private static int stayCount;

    public void SpawnReaction()
    {
        stayCount++;

        if (popupWarningText != null)
        {
            if (stayCount >= 3 && stayCount < 10)
            {
                popupWarningText.text = "Okay, we get it, you like clicking buttons. Stay as long as you want.";
            }
            else if (stayCount >= 10)
            {
                popupWarningText.text = "You are officially part of the squad now. Stop trying to leave!";
            }
        }

        string msg = RunawayExitButton.lastDodgeCount >= 3
            ? "Haha, nice try, EXIT button!"
            : ((phrases != null && phrases.Length > 0) ? phrases[Random.Range(0, phrases.Length)] : "Hooray!");

        CreateFloatingLabel(msg, textColor, fontSize, transform.position);

        if (stayCount == 10)
        {
            CreateFloatingLabel("Secret Unlocked: Loyal Recruit!", new Color(1f, 0.95f, 0.35f, 1f), fontSize + 6f, transform.position + Vector3.up * 60f);
        }
    }

    private void CreateFloatingLabel(string text, Color col, float size, Vector3 startWorldPos)
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        GameObject go = new GameObject("StayFloatingText", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(canvas.transform, false);
        go.transform.SetAsLastSibling();

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(720f, 130f);
        rt.position = startWorldPos;

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        if (fontAsset != null) tmp.font = fontAsset;
        tmp.fontSize = size;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = col;
        tmp.raycastTarget = false;
        tmp.outlineWidth = 0.28f;
        tmp.outlineColor = new Color32(0, 0, 0, 255);

        float angleRad = Random.Range(35f, 145f) * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
        float speed = Random.Range(minSpeed, maxSpeed);
        float rotSpeed = Random.Range(-25f, 25f);

        StayReactionRunner runner = go.AddComponent<StayReactionRunner>();
        runner.StartCoroutine(AnimateAndDestroy(rt, tmp, dir * speed, rotSpeed));
    }

    private IEnumerator AnimateAndDestroy(RectTransform rt, TextMeshProUGUI tmp, Vector2 velocity, float rotSpeed)
    {
        float elapsed = 0f;
        Color startCol = tmp.color;
        rt.localScale = Vector3.one * 0.6f;

        while (elapsed < lifetime && rt != null)
        {
            float dt = Time.unscaledDeltaTime;
            elapsed += dt;
            float p = Mathf.Clamp01(elapsed / lifetime);

            rt.anchoredPosition += velocity * (1f - p * 0.5f) * dt;
            rt.Rotate(0f, 0f, rotSpeed * dt);

            float scale = p < 0.15f ? Mathf.Lerp(0.6f, 1.15f, p / 0.15f) : Mathf.Lerp(1.15f, 1f, (p - 0.15f) / 0.85f);
            rt.localScale = Vector3.one * scale;

            float alpha = p < 0.55f ? 1f : 1f - ((p - 0.55f) / 0.45f);
            tmp.color = new Color(startCol.r, startCol.g, startCol.b, alpha);

            yield return null;
        }

        if (rt != null) Destroy(rt.gameObject);
    }
}

public class StayReactionRunner : MonoBehaviour { }
