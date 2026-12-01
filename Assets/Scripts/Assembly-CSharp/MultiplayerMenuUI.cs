using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MultiplayerMenuUI : MonoBehaviour
{
    [Header("Панель и верхние элементы")]
    public GameObject multiplayerPanel;
    public Button rulesHelpButton;
    public TMP_InputField nicknameInput;

    [Header("Режимы")]
    public Button modePvpButton;
    public Button modeCoopButton;
    public Button prevSubModeButton;
    public Button nextSubModeButton;
    public TMP_Text subModeText;

    [Header("EOS Online")]
    public Button createRoomButton;
    public TMP_InputField roomCodeInput;
    public Button joinCodeButton;

    [Header("LAN / Direct IP")]
    public TMP_InputField ipAddressInput;
    public Button hostIpButton;
    public Button joinIpButton;

    [Header("Лобби")]
    public TMP_Text roomHeaderText;
    public Button copyCodeButton;
    public GameObject[] playerSlotObjects; // 4 слота
    public TMP_Text[] slotNameTexts;
    public TMP_Text[] slotTeamTexts;
    public TMP_Text[] slotStatusTexts;
    public Button switchTeamBtn;
    public Button readyBtn;
    public Button startMatchBtn;
    public Button leaveRoomBtn;

    [Header("Попап правил")]
    public GameObject rulesPopup;
    public Transform rulesPopupCard;
    public TMP_Text rulesTitleText;
    public TMP_Text rulesBodyText;
    public Button rulesCloseBtn;

    // Цвета
    private readonly Color activeTabColor = new Color(0.145f, 0.388f, 0.922f);   // #2563EB
    private readonly Color inactiveTabColor = new Color(0.086f, 0.133f, 0.290f); // #16224A
    private readonly Color notReadyColor = new Color(0.117f, 0.160f, 0.231f);    // #1E293B
    private readonly Color readyColor = new Color(0.117f, 0.419f, 0.278f);       // #1E6B47

    // Состояние
    private bool isPvpMode = true;
    private int currentSubModeIndex = 0;
    private string[] pvpSubModes = { "1v1 (2 Players)", "2v2 (4 Players)", "4v4 (8 Players)" };
    private string[] coopSubModes = { "Chapter 1", "Chapter 2", "Chapter 3", "Chapter 4", "Chapter 5", "Chapter 6", "Chapter 7", "Chapter 8", "Chapter 9", "Chapter 10", "Chapter 11" };

    private string currentRoomCode = "";
    private bool isReady = false;
    private int myTeam = 0; // 0 = Blue, 1 = Red
    private bool inLobby = false;

    private void Start()
    {
        // Инициализация UI
        if (multiplayerPanel != null) multiplayerPanel.SetActive(false);
        if (rulesPopup != null) rulesPopup.SetActive(false);

        // Привязка кнопок
        if (rulesHelpButton != null) rulesHelpButton.onClick.AddListener(OpenRulesPopup);
        if (rulesCloseBtn != null) rulesCloseBtn.onClick.AddListener(CloseRulesPopup);
        
        if (modePvpButton != null) modePvpButton.onClick.AddListener(() => SetMode(true));
        if (modeCoopButton != null) modeCoopButton.onClick.AddListener(() => SetMode(false));
        if (prevSubModeButton != null) prevSubModeButton.onClick.AddListener(() => ChangeSubMode(-1));
        if (nextSubModeButton != null) nextSubModeButton.onClick.AddListener(() => ChangeSubMode(1));

        if (createRoomButton != null) createRoomButton.onClick.AddListener(OnCreateRoomClicked);
        if (joinCodeButton != null) joinCodeButton.onClick.AddListener(OnJoinCodeClicked);
        if (hostIpButton != null) hostIpButton.onClick.AddListener(OnHostIpClicked);
        if (joinIpButton != null) joinIpButton.onClick.AddListener(OnJoinIpClicked);
        
        if (copyCodeButton != null) copyCodeButton.onClick.AddListener(OnCopyCodeClicked);
        if (switchTeamBtn != null) switchTeamBtn.onClick.AddListener(OnSwitchTeamClicked);
        if (readyBtn != null) readyBtn.onClick.AddListener(OnReadyClicked);
        if (startMatchBtn != null) startMatchBtn.onClick.AddListener(OnStartMatchClicked);
        if (leaveRoomBtn != null) leaveRoomBtn.onClick.AddListener(OnLeaveRoomClicked);

        // Инициализация лобби
        for (int i = 0; i < playerSlotObjects.Length; i++)
        {
            if (playerSlotObjects[i] != null) playerSlotObjects[i].SetActive(false);
        }

        UpdateModeUI();
        UpdateLobbyUI();
    }

    // ================= РЕЖИМЫ =================
    private void SetMode(bool pvp)
    {
        isPvpMode = pvp;
        currentSubModeIndex = 0;
        UpdateModeUI();
    }

    private void ChangeSubMode(int direction)
    {
        if (isPvpMode)
        {
            currentSubModeIndex = (currentSubModeIndex + direction + pvpSubModes.Length) % pvpSubModes.Length;
            subModeText.text = pvpSubModes[currentSubModeIndex];
        }
        else
        {
            currentSubModeIndex = (currentSubModeIndex + direction + coopSubModes.Length) % coopSubModes.Length;
            subModeText.text = coopSubModes[currentSubModeIndex];
        }
    }

    private void UpdateModeUI()
    {
        // Цвета вкладок
        if (modePvpButton != null) modePvpButton.GetComponent<Image>().color = isPvpMode ? activeTabColor : inactiveTabColor;
        if (modeCoopButton != null) modeCoopButton.GetComponent<Image>().color = isPvpMode ? inactiveTabColor : activeTabColor;

        // Текст подрежима
        if (subModeText != null)
        {
            if (isPvpMode) subModeText.text = pvpSubModes[currentSubModeIndex];
            else subModeText.text = coopSubModes[currentSubModeIndex];
        }
    }

    // ================= ЛОББИ (ЛОКАЛЬНАЯ ИМИТАЦИЯ) =================
    private void OnCreateRoomClicked()
    {
        currentRoomCode = GenerateRoomCode();
        inLobby = true;
        if (roomHeaderText != null) roomHeaderText.text = "CODE: " + currentRoomCode;
        
        // Включаем слот 0 для локального игрока
        if (playerSlotObjects.Length > 0 && playerSlotObjects[0] != null)
        {
            playerSlotObjects[0].SetActive(true);
            if (slotNameTexts.Length > 0 && slotNameTexts[0] != null)
                slotNameTexts[0].text = string.IsNullOrEmpty(nicknameInput.text) ? "Player 1" : nicknameInput.text;
            UpdateSlotTeam(0);
            UpdateSlotStatus(0, "Waiting");
        }
        UpdateLobbyUI();
    }

    private void OnJoinCodeClicked()
    {
        // Заглушка: имитируем вход
        if (string.IsNullOrEmpty(roomCodeInput.text)) return;
        inLobby = true;
        currentRoomCode = roomCodeInput.text;
        if (roomHeaderText != null) roomHeaderText.text = "JOINED: " + currentRoomCode;
        
        if (playerSlotObjects.Length > 0 && playerSlotObjects[0] != null)
        {
            playerSlotObjects[0].SetActive(true);
            if (slotNameTexts.Length > 0 && slotNameTexts[0] != null)
                slotNameTexts[0].text = string.IsNullOrEmpty(nicknameInput.text) ? "Player 1" : nicknameInput.text;
            UpdateSlotTeam(0);
            UpdateSlotStatus(0, "Waiting");
        }
        UpdateLobbyUI();
    }

    private void OnHostIpClicked()
    {
        string ip = GetLocalIPv4();
        currentRoomCode = ip;
        inLobby = true;
        if (roomHeaderText != null) roomHeaderText.text = "LAN IP: " + ip;
        
        if (playerSlotObjects.Length > 0 && playerSlotObjects[0] != null)
        {
            playerSlotObjects[0].SetActive(true);
            if (slotNameTexts.Length > 0 && slotNameTexts[0] != null)
                slotNameTexts[0].text = string.IsNullOrEmpty(nicknameInput.text) ? "Player 1" : nicknameInput.text;
            UpdateSlotTeam(0);
            UpdateSlotStatus(0, "Waiting");
        }
        UpdateLobbyUI();
    }

    private void OnJoinIpClicked()
    {
        if (string.IsNullOrEmpty(ipAddressInput.text)) return;
        inLobby = true;
        currentRoomCode = ipAddressInput.text;
        if (roomHeaderText != null) roomHeaderText.text = "JOINED IP: " + currentRoomCode;
        
        if (playerSlotObjects.Length > 0 && playerSlotObjects[0] != null)
        {
            playerSlotObjects[0].SetActive(true);
            if (slotNameTexts.Length > 0 && slotNameTexts[0] != null)
                slotNameTexts[0].text = string.IsNullOrEmpty(nicknameInput.text) ? "Player 1" : nicknameInput.text;
            UpdateSlotTeam(0);
            UpdateSlotStatus(0, "Waiting");
        }
        UpdateLobbyUI();
    }

    private void OnCopyCodeClicked()
    {
        if (!string.IsNullOrEmpty(currentRoomCode))
        {
            GUIUtility.systemCopyBuffer = currentRoomCode;
            Debug.Log("Code copied: " + currentRoomCode);
        }
    }

    private void OnSwitchTeamClicked()
    {
        myTeam = myTeam == 0 ? 1 : 0;
        UpdateSlotTeam(0);
    }

    private void OnReadyClicked()
    {
        isReady = !isReady;
        UpdateSlotStatus(0, isReady ? "READY" : "Waiting");
        
        if (readyBtn != null)
            readyBtn.GetComponent<Image>().color = isReady ? readyColor : notReadyColor;
    }

    private void OnStartMatchClicked()
    {
        if (!isReady) return;
        // Заглушка для запуска
        Debug.Log("[Multiplayer] Starting match with mode: " + (isPvpMode ? "PvP" : "Coop") + " SubMode: " + currentSubModeIndex);
    }

    private void OnLeaveRoomClicked()
    {
        inLobby = false;
        currentRoomCode = "";
        isReady = false;
        if (roomHeaderText != null) roomHeaderText.text = "";
        foreach (var slot in playerSlotObjects) if (slot != null) slot.SetActive(false);
        UpdateLobbyUI();
    }

    private void UpdateLobbyUI()
    {
        // Управление видимостью кнопок (можно расширить)
        if (switchTeamBtn != null) switchTeamBtn.gameObject.SetActive(inLobby);
        if (readyBtn != null) readyBtn.gameObject.SetActive(inLobby);
        if (startMatchBtn != null) startMatchBtn.gameObject.SetActive(inLobby);
        if (leaveRoomBtn != null) leaveRoomBtn.gameObject.SetActive(inLobby);
    }

    private void UpdateSlotTeam(int slotIndex)
    {
        if (slotIndex < slotTeamTexts.Length && slotTeamTexts[slotIndex] != null)
            slotTeamTexts[slotIndex].text = myTeam == 0 ? "Blue" : "Red";
        if (slotIndex < slotTeamTexts.Length && slotTeamTexts[slotIndex] != null)
            slotTeamTexts[slotIndex].color = myTeam == 0 ? Color.cyan : Color.red;
    }

    private void UpdateSlotStatus(int slotIndex, string status)
    {
        if (slotIndex < slotStatusTexts.Length && slotStatusTexts[slotIndex] != null)
            slotStatusTexts[slotIndex].text = status;
    }

    private string GenerateRoomCode()
    {
        return UnityEngine.Random.Range(100000, 999999).ToString();
    }

    private string GetLocalIPv4()
    {
        try
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork && ip.ToString() != "127.0.0.1")
                    return ip.ToString();
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not get local IP: " + e.Message);
        }
        return "127.0.0.1";
    }

    // ================= ПОПАП ПРАВИЛ =================
    private void OpenRulesPopup()
    {
        if (rulesPopup == null) return;
        rulesPopup.SetActive(true);
        if (rulesTitleText != null) rulesTitleText.text = "MULTIPLAYER RULES";
        if (rulesBodyText != null)
        {
            rulesBodyText.text = 
                "<b>PVP ARENA:</b>\n" +
                "- Team Deathmatch 1v1 up to 4v4.\n" +
                "- Earn points for each frag.\n" +
                "- Instant respawn after 3 seconds.\n\n" +
                "<b>CO-OP CAMPAIGN:</b>\n" +
                "- Play through Chapters 1-11 with up to 4 players.\n" +
                "- Enemies and doors are synchronized.\n" +
                "- Friendly fire is disabled.";
        }
        if (rulesPopupCard != null) StartCoroutine(AnimateSpring(rulesPopupCard));
    }

    private void CloseRulesPopup()
    {
        if (rulesPopup != null) rulesPopup.SetActive(false);
    }

    private IEnumerator AnimateSpring(Transform target)
    {
        target.localScale = Vector3.zero;
        float duration = 0.28f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float c1 = 1.70158f;
            float c3 = c1 + 1f;
            float scale = 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);

            target.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }
        target.localScale = Vector3.one;
    }
}