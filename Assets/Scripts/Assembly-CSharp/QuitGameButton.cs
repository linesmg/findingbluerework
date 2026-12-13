using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class QuitGameButton : MonoBehaviour
{
    public float tvOffDuration = 0.42f;
    private bool isQuitting;

    public void QuitGame()
    {
        if (isQuitting) return;
        isQuitting = true;
        StartCoroutine(PlayTvOffAndQuit());
    }

    private IEnumerator PlayTvOffAndQuit()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = FindObjectOfType<Canvas>();

        if (canvas != null)
        {
            // Чёрный фон на весь экран
            GameObject bgGo = new GameObject("TvOffBlackout", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(canvas.transform, false);
            bgGo.transform.SetAsLastSibling();
            RectTransform bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            Image bgImg = bgGo.GetComponent<Image>();
            bgImg.color = new Color(0f, 0f, 0f, 0f);

            // Яркая белая полоса кинескопа по центру
            GameObject lineGo = new GameObject("TvOffBeam", typeof(RectTransform), typeof(Image));
            lineGo.transform.SetParent(bgGo.transform, false);
            RectTransform lineRt = lineGo.GetComponent<RectTransform>();
            lineRt.anchorMin = new Vector2(0.5f, 0.5f);
            lineRt.anchorMax = new Vector2(0.5f, 0.5f);
            lineRt.pivot = new Vector2(0.5f, 0.5f);
            lineRt.sizeDelta = new Vector2(Screen.width, Screen.height);
            Image lineImg = lineGo.GetComponent<Image>();
            lineImg.color = Color.white;

            float half = tvOffDuration * 0.5f;
            float t = 0f;

            // Фаза 1: экран схлопывается по вертикали в тонкую яркую линию
            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / half);
                bgImg.color = new Color(0f, 0f, 0f, p);
                lineRt.sizeDelta = new Vector2(Screen.width, Mathf.Lerp(Screen.height, 6f, p * p));
                yield return null;
            }

            // Фаза 2: линия сжимается в точку в центре экрана и гаснет
            t = 0f;
            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / half);
                lineRt.sizeDelta = new Vector2(Mathf.Lerp(Screen.width, 0f, p), Mathf.Lerp(6f, 0f, p));
                lineImg.color = new Color(1f, 1f, 1f, 1f - p);
                yield return null;
            }
        }

        yield return new WaitForSecondsRealtime(0.08f);

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
