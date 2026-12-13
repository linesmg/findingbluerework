using System.Collections;
using TMPro;
using UnityEngine;

public class TitleAutoShift : MonoBehaviour
{
    public static TitleAutoShift instance;

    [Header("Основные ссылки")]
    public GameObject mainMenuPanel;
    public float shiftedLeft = 360f;
    public float shiftedRight = -620f;
    public float smoothSpeed = 14f;

    [Header("Кнопки справа (FaqBtn и др.)")]
    public RectTransform[] rightSideButtons;
    public float buttonsHideOffsetX = 350f;

    [Header("Плашка уведомления справа")]
    public RectTransform toastBanner;
    public TMP_Text toastTitleText;
    public TMP_Text toastText;
    public float toastDuration = 6f;
    public float toastHiddenOffsetX = 650f;

    private RectTransform rect;
    private Vector2[] buttonsBasePos;
    private Vector2 toastBasePos;
    private bool showingToast = false;
    private Coroutine toastCoroutine;

    private void Awake()
    {
        instance = this;
        rect = GetComponent<RectTransform>();
        if (mainMenuPanel == null && transform.parent != null)
        {
            Transform p = transform.parent.Find("MainMenuPanel");
            if (p != null) mainMenuPanel = p.gameObject;
        }
        if (rightSideButtons != null)
        {
            buttonsBasePos = new Vector2[rightSideButtons.Length];
            for (int i = 0; i < rightSideButtons.Length; i++)
                if (rightSideButtons[i] != null) buttonsBasePos[i] = rightSideButtons[i].anchoredPosition;
        }
        if (toastBanner != null)
        {
            toastBasePos = toastBanner.anchoredPosition;
            toastBanner.anchoredPosition = toastBasePos + new Vector2(toastHiddenOffsetX, 0f);
            toastBanner.gameObject.SetActive(false);
        }
    }

    public void ShowCustomToast(string title, string body)
    {
        if (toastTitleText != null) toastTitleText.text = title;
        if (toastText != null) toastText.text = body;

        if (toastCoroutine != null) StopCoroutine(toastCoroutine);
        toastCoroutine = StartCoroutine(ToastRoutine());
    }

    public void ShowDisconnectToast(string myNick, string hostNick, string roomCode, bool wasHost)
    {
        string ownerText = wasHost ? "You (lobby closed)" : hostNick;
        ShowCustomToast(
            "Disconnected!",
            $"{myNick}, you have been disconnected from the lobby created by {ownerText}. Code: {roomCode} in case that was a misclick."
        );
    }

    public void ShowLeaderMigratedToast()
    {
        ShowCustomToast(
            "Leader disconnected!",
            "Lobby will not be disbanded as from now on you are the leader of this lobby."
        );
    }

        public void ShowLobbyDisbandedToast(string hostNick, string roomCode)
    {
        ShowCustomToast(
            "Lobby disbanded!",
            $"The lobby (Code: {roomCode}) was closed because the host {hostNick} disbanded it."
        );
    }


    private IEnumerator ToastRoutine()
    {
        showingToast = true;
        if (toastBanner != null) toastBanner.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(toastDuration);
        showingToast = false;
        yield return new WaitForSecondsRealtime(0.45f);
        if (!showingToast && toastBanner != null) toastBanner.gameObject.SetActive(false);
        toastCoroutine = null;
    }

    private void Update()
    {
        if (rect == null || mainMenuPanel == null) return;
        float dt = Time.unscaledDeltaTime * smoothSpeed;

        float targetLeft = mainMenuPanel.activeInHierarchy ? 0f : shiftedLeft;
        Vector2 offMin = rect.offsetMin;
        offMin.x = Mathf.Lerp(offMin.x, targetLeft, dt);
        rect.offsetMin = offMin;

        float targetRight = showingToast ? shiftedRight : 0f;
        Vector2 offMax = rect.offsetMax;
        offMax.x = Mathf.Lerp(offMax.x, targetRight, dt);
        rect.offsetMax = offMax;

        if (rightSideButtons != null && buttonsBasePos != null)
        {
            for (int i = 0; i < rightSideButtons.Length; i++)
            {
                if (rightSideButtons[i] == null) continue;
                Vector2 targetPos = showingToast ? buttonsBasePos[i] + new Vector2(buttonsHideOffsetX, 0f) : buttonsBasePos[i];
                rightSideButtons[i].anchoredPosition = Vector2.Lerp(rightSideButtons[i].anchoredPosition, targetPos, dt);
            }
        }

        if (toastBanner != null && toastBanner.gameObject.activeSelf)
        {
            Vector2 targetToastPos = showingToast ? toastBasePos : toastBasePos + new Vector2(toastHiddenOffsetX, 0f);
            toastBanner.anchoredPosition = Vector2.Lerp(toastBanner.anchoredPosition, targetToastPos, dt);
        }
    }
}
