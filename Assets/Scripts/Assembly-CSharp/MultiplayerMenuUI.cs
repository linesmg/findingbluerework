using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;
using EpicTransport;
using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MultiplayerMenuUI : MonoBehaviour
{
    [Header("Панель и верхние элементы")]
    public GameObject multiplayerPanel;
    public GameObject mainMenuPanel;
    public Button multiplayerBackButton;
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
    public GameObject[] playerSlotObjects;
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

    private readonly Color activeTabColor = new Color(0.145f, 0.388f, 0.922f);
    private readonly Color inactiveTabColor = new Color(0.086f, 0.133f, 0.290f);
    private readonly Color notReadyColor = new Color(0.117f, 0.160f, 0.231f);
    private readonly Color readyColor = new Color(0.117f, 0.419f, 0.278f);

    private bool isPvpMode = true;
    private int currentSubModeIndex = 0;
    private readonly string[] pvpSubModes = { "1v1 (2 Players)", "2v2 (4 Players)", "4v4 (8 Players)" };
    private readonly string[] coopSubModes = { "Chapter 1", "Chapter 2", "Chapter 3", "Chapter 4", "Chapter 5", "Chapter 6", "Chapter 7", "Chapter 8", "Chapter 9", "Chapter 10", "Chapter 11" };

    private string currentRoomCode = "";
    public static string LocalMatchNickname = "Player";
    public static int LocalMatchTeam = 0;
    public static string ActiveLobbyId = "";
    private string currentEosLobbyId = "";
    private string currentHostNickname = "Host";
    private int currentMemberCount = 0;
    private bool isHost = false;
    private bool isReady = false;
    private bool isBusyConnecting = false;
    private int myTeam = 0;
    private bool inLobby = false;
    private Coroutine rulesSpringCoroutine;
    private ulong memberStatusNotifyId;
    private float syncTimer = 0f;

    private void Start()
    {
        if (rulesPopup != null) rulesPopup.SetActive(false);
        if (multiplayerBackButton != null) multiplayerBackButton.onClick.AddListener(OnMultiplayerBackClicked);
        if (nicknameInput != null)
        {
            nicknameInput.characterLimit = 10;
            nicknameInput.onEndEdit.AddListener(OnNicknameChangedLive);
        }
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
        HideAllSlots();
        if (roomHeaderText != null) roomHeaderText.text = "";
        UpdateModeUI();
        UpdateLobbyUI();

        if (MultiplayerMatchSpawner.ShowHostLeftMatchToast)
        {
            MultiplayerMatchSpawner.ShowHostLeftMatchToast = false;
            if (TitleAutoShift.instance != null)
                TitleAutoShift.instance.ShowCustomToast("Host ended the match!", "The host left the game, so the match was closed.");
        }
    }

    private void OnEnable()
    {
        if (!inLobby && !isBusyConnecting && roomHeaderText != null)
            roomHeaderText.text = "";
    }

    private void SyncStaticMatchInfo()
    {
        LocalMatchTeam = myTeam;
        LocalMatchNickname = GetPlayerNickname();
        PlayerPrefs.SetString("MP_MyNickname", LocalMatchNickname);
        PlayerPrefs.SetInt("MP_MyTeam", LocalMatchTeam);
    }

    private void EnsureValidNickname()
    {
        if (nicknameInput == null) return;
        string clean = nicknameInput.text.Trim();
        if (clean.Length > 10) clean = clean.Substring(0, 10);
        if (string.IsNullOrEmpty(clean))
            clean = "Player_" + UnityEngine.Random.Range(100, 999);
        nicknameInput.text = clean;
    }

    private void OnNicknameChangedLive(string newNick)
    {
        EnsureValidNickname();
        if (!inLobby) return;
        if (isHost) currentHostNickname = GetPlayerNickname();
        SyncStaticMatchInfo();
        SyncMyMemberAttributes();
        RefreshLobbyMembers();
    }

    private void OnMultiplayerBackClicked()
    {
        bool wasInRoom = inLobby && !string.IsNullOrEmpty(currentRoomCode);
        bool wasHost = isHost;
        string savedMyNick = GetPlayerNickname();
        string savedHostNick = isHost ? savedMyNick : currentHostNickname;
        string savedCode = currentRoomCode;

        isBusyConnecting = false;
        if (inLobby) OnLeaveRoomClicked();
        else UpdateLobbyUI();

        if (multiplayerPanel != null) multiplayerPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);

        if (wasInRoom && TitleAutoShift.instance != null)
            TitleAutoShift.instance.ShowDisconnectToast(savedMyNick, savedHostNick, savedCode, wasHost);
    }

    private void Update()
    {
        if (inLobby && !string.IsNullOrEmpty(currentEosLobbyId))
        {
            syncTimer += Time.unscaledDeltaTime;
            if (syncTimer >= 0.8f)
            {
                syncTimer = 0f;
                RefreshLobbyMembers();
                LocalMatchTeam = myTeam;
                LocalMatchNickname = GetPlayerNickname();
            }
        }
    }

    private void OnDisable()
    {
        if (rulesPopup != null) rulesPopup.SetActive(false);
    }

    private uint GetMaxPlayersFor(bool pvp, int subIndex)
    {
        if (!pvp) return 4;
        if (subIndex == 0) return 2;
        if (subIndex == 1) return 4;
        return 8;
    }

    private uint GetMaxPlayersForCurrentMode() { return GetMaxPlayersFor(isPvpMode, currentSubModeIndex); }

    private void SetMode(bool pvp)
    {
        if (inLobby && (!isHost || isReady)) return;
        if (inLobby && isHost && currentMemberCount > GetMaxPlayersFor(pvp, 0)) return;
        isPvpMode = pvp;
        currentSubModeIndex = 0;
        UpdateModeUI();
        UpdateLobbyUI();
        if (inLobby && isHost)
        {
            SyncLobbySettings();
            RefreshLobbyMembers();
        }
    }

    private void ChangeSubMode(int direction)
    {
        if (inLobby && (!isHost || isReady)) return;
        string[] list = isPvpMode ? pvpSubModes : coopSubModes;
        int nextIndex = (currentSubModeIndex + direction + list.Length) % list.Length;
        if (inLobby && isHost && currentMemberCount > GetMaxPlayersFor(isPvpMode, nextIndex)) return;
        currentSubModeIndex = nextIndex;
        UpdateModeUI();
        if (inLobby && isHost) SyncLobbySettings();
    }

    private void UpdateModeUI()
    {
        SetButtonColor(modePvpButton, isPvpMode ? activeTabColor : inactiveTabColor);
        SetButtonColor(modeCoopButton, isPvpMode ? inactiveTabColor : activeTabColor);
        if (subModeText != null)
        {
            string[] list = isPvpMode ? pvpSubModes : coopSubModes;
            int safeIndex = Mathf.Clamp(currentSubModeIndex, 0, list.Length - 1);
            subModeText.text = list[safeIndex];
        }
    }

    private void OnCreateRoomClicked()
    {
        if (inLobby || isBusyConnecting) return;
        if (!EOSManager.Initialized)
        {
            if (roomHeaderText != null) roomHeaderText.text = "EOS: " + EOSManager.LastError;
            return;
        }
        EnsureValidNickname();
        isBusyConnecting = true;
        UpdateLobbyUI();
        if (roomHeaderText != null) roomHeaderText.text = "Creating room...";
        string generatedCode = GenerateRoomCode();
        var createOptions = new CreateLobbyOptions
        {
            LocalUserId = EOSManager.LocalUserProductID,
            MaxLobbyMembers = GetMaxPlayersForCurrentMode(),
            PermissionLevel = LobbyPermissionLevel.Publicadvertised,
            PresenceEnabled = false,
            BucketId = "DefaultBucket"
        };
        EOSManager.GetLobbyInterface().CreateLobby(ref createOptions, null, (ref CreateLobbyCallbackInfo info) =>
        {
            isBusyConnecting = false;
            if (multiplayerPanel != null && !multiplayerPanel.activeInHierarchy)
            {
                if (info.ResultCode == Result.Success)
                {
                    var dOpt = new DestroyLobbyOptions { LobbyId = info.LobbyId, LocalUserId = EOSManager.LocalUserProductID };
                    EOSManager.GetLobbyInterface().DestroyLobby(ref dOpt, null, (ref DestroyLobbyCallbackInfo cb) => { });
                }
                UpdateLobbyUI();
                return;
            }
            if (info.ResultCode != Result.Success)
            {
                if (roomHeaderText != null) roomHeaderText.text = "Error: " + info.ResultCode;
                UpdateLobbyUI();
                return;
            }
            currentEosLobbyId = info.LobbyId;
            ActiveLobbyId = currentEosLobbyId;
            currentRoomCode = generatedCode;
            currentHostNickname = GetPlayerNickname();
            isHost = true;
            SyncLobbySettings();
            SubscribeToLobbyUpdates();
            if (NetworkManager.singleton != null) NetworkManager.singleton.StartHost();
            EnterLobbyUI("CODE: " + currentRoomCode);
            SyncMyMemberAttributes();
            RefreshLobbyMembers();
        });
    }

    private void SyncLobbySettings()
    {
        if (string.IsNullOrEmpty(currentEosLobbyId) || !isHost) return;
        var modOptions = new UpdateLobbyModificationOptions { LobbyId = currentEosLobbyId, LocalUserId = EOSManager.LocalUserProductID };
        if (EOSManager.GetLobbyInterface().UpdateLobbyModification(ref modOptions, out LobbyModification modHandle) == Result.Success)
        {
            var codeAttr = new LobbyModificationAddAttributeOptions { Attribute = new AttributeData { Key = "ROOM_CODE", Value = currentRoomCode }, Visibility = LobbyAttributeVisibility.Public };
            var modeAttr = new LobbyModificationAddAttributeOptions { Attribute = new AttributeData { Key = "MODE_PVP", Value = isPvpMode ? "1" : "0" }, Visibility = LobbyAttributeVisibility.Public };
            var subAttr = new LobbyModificationAddAttributeOptions { Attribute = new AttributeData { Key = "SUB_MODE", Value = currentSubModeIndex.ToString() }, Visibility = LobbyAttributeVisibility.Public };
            modHandle.AddAttribute(ref codeAttr);
            modHandle.AddAttribute(ref modeAttr);
            modHandle.AddAttribute(ref subAttr);
            var maxOpt = new LobbyModificationSetMaxMembersOptions { MaxMembers = GetMaxPlayersForCurrentMode() };
            modHandle.SetMaxMembers(ref maxOpt);
            var updateOptions = new UpdateLobbyOptions { LobbyModificationHandle = modHandle };
            EOSManager.GetLobbyInterface().UpdateLobby(ref updateOptions, null, (ref UpdateLobbyCallbackInfo cb) => { modHandle.Release(); });
        }
    }

    private void SyncMyMemberAttributes()
    {
        if (string.IsNullOrEmpty(currentEosLobbyId) || !EOSManager.Initialized) return;
        var modOptions = new UpdateLobbyModificationOptions { LobbyId = currentEosLobbyId, LocalUserId = EOSManager.LocalUserProductID };
        if (EOSManager.GetLobbyInterface().UpdateLobbyModification(ref modOptions, out LobbyModification modHandle) == Result.Success)
        {
            var nickAttr = new LobbyModificationAddMemberAttributeOptions { Attribute = new AttributeData { Key = "NICK", Value = GetPlayerNickname() }, Visibility = LobbyAttributeVisibility.Public };
            var teamAttr = new LobbyModificationAddMemberAttributeOptions { Attribute = new AttributeData { Key = "TEAM", Value = myTeam.ToString() }, Visibility = LobbyAttributeVisibility.Public };
            var readyAttr = new LobbyModificationAddMemberAttributeOptions { Attribute = new AttributeData { Key = "READY", Value = isReady ? "1" : "0" }, Visibility = LobbyAttributeVisibility.Public };
            modHandle.AddMemberAttribute(ref nickAttr);
            modHandle.AddMemberAttribute(ref teamAttr);
            modHandle.AddMemberAttribute(ref readyAttr);
            var updateOptions = new UpdateLobbyOptions { LobbyModificationHandle = modHandle };
            EOSManager.GetLobbyInterface().UpdateLobby(ref updateOptions, null, (ref UpdateLobbyCallbackInfo cb) => { modHandle.Release(); });
        }
    }

    private void OnJoinCodeClicked()
    {
        if (inLobby || isBusyConnecting) return;
        if (!EOSManager.Initialized)
        {
            if (roomHeaderText != null) roomHeaderText.text = "EOS: " + EOSManager.LastError;
            return;
        }
        string code = roomCodeInput != null ? roomCodeInput.text.Trim() : "";
        if (string.IsNullOrEmpty(code)) return;
        EnsureValidNickname();
        isBusyConnecting = true;
        UpdateLobbyUI();
        if (roomHeaderText != null) roomHeaderText.text = "Searching " + code + "...";
        var searchOptions = new CreateLobbySearchOptions { MaxResults = 5 };
        if (EOSManager.GetLobbyInterface().CreateLobbySearch(ref searchOptions, out LobbySearch searchHandle) != Result.Success)
        {
            isBusyConnecting = false;
            UpdateLobbyUI();
            return;
        }
        var paramOptions = new LobbySearchSetParameterOptions { Parameter = new AttributeData { Key = "ROOM_CODE", Value = code }, ComparisonOp = ComparisonOp.Equal };
        searchHandle.SetParameter(ref paramOptions);
        var findOptions = new LobbySearchFindOptions { LocalUserId = EOSManager.LocalUserProductID };
        searchHandle.Find(ref findOptions, null, (ref LobbySearchFindCallbackInfo findInfo) =>
        {
            if (multiplayerPanel != null && !multiplayerPanel.activeInHierarchy)
            {
                isBusyConnecting = false;
                searchHandle.Release();
                return;
            }
            var countOptions = new LobbySearchGetSearchResultCountOptions();
            if (findInfo.ResultCode != Result.Success || searchHandle.GetSearchResultCount(ref countOptions) == 0)
            {
                isBusyConnecting = false;
                if (roomHeaderText != null) roomHeaderText.text = "Room not found!";
                UpdateLobbyUI();
                searchHandle.Release();
                return;
            }
            var copyOptions = new LobbySearchCopySearchResultByIndexOptions { LobbyIndex = 0 };
            if (searchHandle.CopySearchResultByIndex(ref copyOptions, out LobbyDetails details) == Result.Success)
            {
                var infoOptions = new LobbyDetailsCopyInfoOptions();
                details.CopyInfo(ref infoOptions, out LobbyDetailsInfo? lobbyInfo);
                string foundLobbyId = lobbyInfo != null ? lobbyInfo.Value.LobbyId : "";
                details.Release();
                if (!string.IsNullOrEmpty(foundLobbyId)) JoinEosLobbyById(foundLobbyId, code);
                else { isBusyConnecting = false; UpdateLobbyUI(); }
            }
            else { isBusyConnecting = false; UpdateLobbyUI(); }
            searchHandle.Release();
        });
    }

    private void JoinEosLobbyById(string lobbyId, string code)
    {
        var joinOptions = new JoinLobbyByIdOptions { LobbyId = lobbyId, LocalUserId = EOSManager.LocalUserProductID, PresenceEnabled = false };
        EOSManager.GetLobbyInterface().JoinLobbyById(ref joinOptions, null, (ref JoinLobbyByIdCallbackInfo info) =>
        {
            isBusyConnecting = false;
            if (multiplayerPanel != null && !multiplayerPanel.activeInHierarchy)
            {
                if (info.ResultCode == Result.Success)
                {
                    var lOpt = new LeaveLobbyOptions { LobbyId = info.LobbyId, LocalUserId = EOSManager.LocalUserProductID };
                    EOSManager.GetLobbyInterface().LeaveLobby(ref lOpt, null, (ref LeaveLobbyCallbackInfo cb) => { });
                }
                return;
            }
            if (info.ResultCode != Result.Success)
            {
                if (roomHeaderText != null) roomHeaderText.text = "Join failed: " + info.ResultCode;
                UpdateLobbyUI();
                return;
            }
            currentEosLobbyId = info.LobbyId;
            ActiveLobbyId = currentEosLobbyId;
            currentRoomCode = code;
            isHost = false;
            SubscribeToLobbyUpdates();
            int autoTeam = 0;
            var copyOptions = new CopyLobbyDetailsHandleOptions { LobbyId = currentEosLobbyId, LocalUserId = EOSManager.LocalUserProductID };
            if (EOSManager.GetLobbyInterface().CopyLobbyDetailsHandle(ref copyOptions, out LobbyDetails details) == Result.Success)
            {
                var ownerOptions = new LobbyDetailsGetLobbyOwnerOptions();
                ProductUserId ownerId = details.GetLobbyOwner(ref ownerOptions);
                int blueCount = 0;
                int redCount = 0;
                var countOpt = new LobbyDetailsGetMemberCountOptions();
                uint mCount = details.GetMemberCount(ref countOpt);
                for (uint i = 0; i < mCount; i++)
                {
                    var idxOpt = new LobbyDetailsGetMemberByIndexOptions { MemberIndex = i };
                    ProductUserId mId = details.GetMemberByIndex(ref idxOpt);
                    if (mId == EOSManager.LocalUserProductID) continue;
                    string tStr = GetMemberAttr(details, mId, "TEAM", "0");
                    if (tStr == "1") redCount++;
                    else blueCount++;
                }
                if (redCount < blueCount) autoTeam = 1;
                details.Release();

                EnterLobbyUI("CODE: " + currentRoomCode);
                myTeam = autoTeam;
                SyncStaticMatchInfo();
                UpdateLobbyUI();
                SyncMyMemberAttributes();
                RefreshLobbyMembers();

                if (ownerId != null && NetworkManager.singleton != null)
                {
                    NetworkManager.singleton.networkAddress = ownerId.ToString();
                    NetworkManager.singleton.StartClient();
                }
                return;
            }
            EnterLobbyUI("CODE: " + currentRoomCode);
            myTeam = autoTeam;
            SyncStaticMatchInfo();
            UpdateLobbyUI();
            SyncMyMemberAttributes();
            RefreshLobbyMembers();
        });
    }

    private void SubscribeToLobbyUpdates()
    {
        var notifyOptions = new AddNotifyLobbyMemberStatusReceivedOptions();
        memberStatusNotifyId = EOSManager.GetLobbyInterface().AddNotifyLobbyMemberStatusReceived(ref notifyOptions, null, (ref LobbyMemberStatusReceivedCallbackInfo info) =>
        {
            if (info.LobbyId == currentEosLobbyId) RefreshLobbyMembers();
        });
    }

    private string GetLobbyAttr(LobbyDetails details, string key, string fallback)
    {
        var opt = new LobbyDetailsCopyAttributeByKeyOptions { AttrKey = key };
        if (details.CopyAttributeByKey(ref opt, out Epic.OnlineServices.Lobby.Attribute? attr) == Result.Success && attr != null)
            return attr.Value.Data.Value.Value.AsUtf8;
        return fallback;
    }

    private string GetMemberAttr(LobbyDetails details, ProductUserId memberId, string key, string fallback)
    {
        var opt = new LobbyDetailsCopyMemberAttributeByKeyOptions { TargetUserId = memberId, AttrKey = key };
        if (details.CopyMemberAttributeByKey(ref opt, out Epic.OnlineServices.Lobby.Attribute? attr) == Result.Success && attr != null)
            return attr.Value.Data.Value.Value.AsUtf8;
        return fallback;
    }

    private void RefreshLobbyMembers()
    {
        if (string.IsNullOrEmpty(currentEosLobbyId) || playerSlotObjects == null) return;
        var copyOptions = new CopyLobbyDetailsHandleOptions { LobbyId = currentEosLobbyId, LocalUserId = EOSManager.LocalUserProductID };
        if (EOSManager.GetLobbyInterface().CopyLobbyDetailsHandle(ref copyOptions, out LobbyDetails details) != Result.Success)
        {
            ForceExitDisconnectedLobby("Host closed the room");
            return;
        }
        var memberCountOptions = new LobbyDetailsGetMemberCountOptions();
        uint memberCount = details.GetMemberCount(ref memberCountOptions);
        currentMemberCount = (int)memberCount;
        if (memberCount == 0)
        {
            details.Release();
            ForceExitDisconnectedLobby("Host closed the room");
            return;
        }
        var ownerOptions = new LobbyDetailsGetLobbyOwnerOptions();
        ProductUserId ownerId = details.GetLobbyOwner(ref ownerOptions);
        if (!isHost && ownerId == EOSManager.LocalUserProductID)
        {
            isHost = true;
            currentHostNickname = GetPlayerNickname();
            if (NetworkManager.singleton != null)
            {
                if (NetworkClient.isConnected) NetworkManager.singleton.StopClient();
                NetworkManager.singleton.StartHost();
            }
            SyncLobbySettings();
            UpdateLobbyUI();
            if (TitleAutoShift.instance != null)
                TitleAutoShift.instance.ShowLeaderMigratedToast();
        }
        if (!isHost)
        {
            bool hostPvp = GetLobbyAttr(details, "MODE_PVP", "1") == "1";
            int hostSub = 0;
            int.TryParse(GetLobbyAttr(details, "SUB_MODE", "0"), out hostSub);
            if (isPvpMode != hostPvp || currentSubModeIndex != hostSub)
            {
                isPvpMode = hostPvp;
                currentSubModeIndex = hostSub;
                UpdateModeUI();
                UpdateLobbyUI();
            }
        }
        HideAllSlots();
        bool allReady = true;
        int blueCount = 0;
        int redCount = 0;
        for (int i = 0; i < playerSlotObjects.Length; i++)
        {
            if (i >= memberCount || playerSlotObjects[i] == null) continue;
            var memberIndexOptions = new LobbyDetailsGetMemberByIndexOptions { MemberIndex = (uint)i };
            ProductUserId memberId = details.GetMemberByIndex(ref memberIndexOptions);
            bool isMe = memberId == EOSManager.LocalUserProductID;
            bool isSlotOwner = memberId == ownerId;
            string rawNick = isMe ? GetPlayerNickname() : GetMemberAttr(details, memberId, "NICK", "Player_" + (i + 1));
            if (isSlotOwner) currentHostNickname = rawNick;
            string teamStr = isMe ? myTeam.ToString() : GetMemberAttr(details, memberId, "TEAM", "0");
            string readyStr = isMe ? (isReady ? "1" : "0") : GetMemberAttr(details, memberId, "READY", "0");
            int teamVal = teamStr == "1" ? 1 : 0;
            if (teamVal == 0) blueCount++;
            else redCount++;
            bool memberReady = readyStr == "1";
            if (!memberReady) allReady = false;
            playerSlotObjects[i].SetActive(true);
            if (slotNameTexts != null && i < slotNameTexts.Length && slotNameTexts[i] != null)
                slotNameTexts[i].text = isSlotOwner ? rawNick + " <color=#FACC15>[HOST]" : rawNick;
            UpdateSlotTeam(i, teamVal);
            UpdateSlotStatus(i, memberReady ? "READY" : "Waiting");
        }
        if (startMatchBtn != null && inLobby && isHost)
        {
            bool canStart = isPvpMode ? (memberCount >= 2 && blueCount > 0 && redCount > 0) : (memberCount >= 1);
            startMatchBtn.interactable = allReady && canStart;
        }
        details.Release();
    }

    private void ForceExitDisconnectedLobby(string reason)
    {
        string savedHost = currentHostNickname;
        string savedCode = currentRoomCode;
        if (!string.IsNullOrEmpty(currentEosLobbyId) && EOSManager.Initialized)
            EOSManager.GetLobbyInterface().RemoveNotifyLobbyMemberStatusReceived(memberStatusNotifyId);
        if (NetworkManager.singleton != null && NetworkClient.isConnected)
            NetworkManager.singleton.StopClient();
        inLobby = false;
        isHost = false;
        isReady = false;
        isBusyConnecting = false;
        currentMemberCount = 0;
        currentRoomCode = "";
        currentEosLobbyId = "";
        if (roomHeaderText != null) roomHeaderText.text = reason;
        HideAllSlots();
        UpdateLobbyUI();
        if (!string.IsNullOrEmpty(savedCode) && TitleAutoShift.instance != null)
            TitleAutoShift.instance.ShowLobbyDisbandedToast(savedHost, savedCode);
    }

    private void OnHostIpClicked()
    {
        if (inLobby || isBusyConnecting) return;
        EnsureValidNickname();
        string ip = GetLocalIPv4();
        currentRoomCode = ip;
        currentHostNickname = GetPlayerNickname();
        isHost = true;
        EnterLobbyUI("LAN IP: " + ip);
        myTeam = 0;
        SyncStaticMatchInfo();
        ShowLocalSoloSlot();
        if (NetworkManager.singleton != null) NetworkManager.singleton.StartHost();
    }

    private void OnJoinIpClicked()
    {
        if (inLobby || isBusyConnecting) return;
        string ip = ipAddressInput != null ? ipAddressInput.text.Trim() : "";
        if (string.IsNullOrEmpty(ip)) return;
        EnsureValidNickname();
        currentRoomCode = ip;
        currentHostNickname = ip;
        isHost = false;
        EnterLobbyUI("JOINED IP: " + currentRoomCode);
        myTeam = isPvpMode ? 1 : 0;
        SyncStaticMatchInfo();
        ShowLocalSoloSlot();
        if (NetworkManager.singleton != null)
        {
            NetworkManager.singleton.networkAddress = ip;
            NetworkManager.singleton.StartClient();
        }
    }

    private void EnterLobbyUI(string header)
    {
        inLobby = true;
        isReady = false;
        myTeam = 0;
        if (roomHeaderText != null) roomHeaderText.text = header;
        UpdateLobbyUI();
        SyncStaticMatchInfo();
    }

    private void ShowLocalSoloSlot()
    {
        HideAllSlots();
        if (playerSlotObjects != null && playerSlotObjects.Length > 0 && playerSlotObjects[0] != null)
        {
            playerSlotObjects[0].SetActive(true);
            if (slotNameTexts != null && slotNameTexts.Length > 0 && slotNameTexts[0] != null)
                slotNameTexts[0].text = isHost ? GetPlayerNickname() + " <color=#FACC15>[HOST]" : GetPlayerNickname();
            UpdateSlotTeam(0, myTeam);
            UpdateSlotStatus(0, "Waiting");
        }
    }

    private void HideAllSlots()
    {
        if (playerSlotObjects == null) return;
        for (int i = 0; i < playerSlotObjects.Length; i++)
            if (playerSlotObjects[i] != null) playerSlotObjects[i].SetActive(false);
    }

    private string GetPlayerNickname()
    {
        string nick = nicknameInput != null ? nicknameInput.text.Trim() : "";
        if (nick.Length > 10) nick = nick.Substring(0, 10);
        return string.IsNullOrEmpty(nick) ? "Player" : nick;
    }

    private void OnCopyCodeClicked()
    {
        if (!string.IsNullOrEmpty(currentRoomCode)) GUIUtility.systemCopyBuffer = currentRoomCode;
    }

    private void OnSwitchTeamClicked()
    {
        if (!inLobby || !isPvpMode || isReady) return;
        myTeam = myTeam == 0 ? 1 : 0;
        SyncStaticMatchInfo();
        SyncMyMemberAttributes();
        RefreshLobbyMembers();
    }

    private void OnReadyClicked()
    {
        if (!inLobby) return;
        isReady = !isReady;
        SyncStaticMatchInfo();
        UpdateLobbyUI();
        SyncMyMemberAttributes();
        RefreshLobbyMembers();
    }

    private void OnStartMatchClicked()
    {
        if (!isHost || !isReady) return;
        SyncStaticMatchInfo();
        if (NetworkManager.singleton != null)
        {
            string targetScene = isPvpMode ? "sPvPArena" : ("s" + (currentSubModeIndex + 1) + "1");
            NetworkManager.singleton.ServerChangeScene(targetScene);
        }
    }

    private void OnLeaveRoomClicked()
    {
        if (!string.IsNullOrEmpty(currentEosLobbyId) && EOSManager.Initialized)
        {
            EOSManager.GetLobbyInterface().RemoveNotifyLobbyMemberStatusReceived(memberStatusNotifyId);
            if (isHost)
            {
                var destroyOpt = new DestroyLobbyOptions { LobbyId = currentEosLobbyId, LocalUserId = EOSManager.LocalUserProductID };
                EOSManager.GetLobbyInterface().DestroyLobby(ref destroyOpt, null, (ref DestroyLobbyCallbackInfo cb) => { });
            }
            else
            {
                var leaveOpt = new LeaveLobbyOptions { LobbyId = currentEosLobbyId, LocalUserId = EOSManager.LocalUserProductID };
                EOSManager.GetLobbyInterface().LeaveLobby(ref leaveOpt, null, (ref LeaveLobbyCallbackInfo cb) => { });
            }
        }
        if (NetworkManager.singleton != null)
        {
            if (NetworkServer.active && NetworkClient.isConnected) NetworkManager.singleton.StopHost();
            else if (NetworkClient.isConnected) NetworkManager.singleton.StopClient();
        }
        inLobby = false;
        isHost = false;
        isBusyConnecting = false;
        currentMemberCount = 0;
        currentRoomCode = "";
        currentEosLobbyId = "";
        isReady = false;
        myTeam = 0;
        SyncStaticMatchInfo();
        if (roomHeaderText != null) roomHeaderText.text = "";
        HideAllSlots();
        UpdateLobbyUI();
    }

    private void UpdateLobbyUI()
    {
        bool canEditLeftMenu = !inLobby && !isBusyConnecting;
        bool canHostChangeMode = !inLobby || (isHost && !isReady);
        if (nicknameInput != null) nicknameInput.interactable = !isBusyConnecting;
        if (modePvpButton != null) modePvpButton.interactable = canHostChangeMode && !isBusyConnecting;
        if (modeCoopButton != null) modeCoopButton.interactable = canHostChangeMode && !isBusyConnecting;
        if (prevSubModeButton != null) prevSubModeButton.interactable = canHostChangeMode && !isBusyConnecting;
        if (nextSubModeButton != null) nextSubModeButton.interactable = canHostChangeMode && !isBusyConnecting;
        if (createRoomButton != null) createRoomButton.interactable = canEditLeftMenu;
        if (roomCodeInput != null) roomCodeInput.interactable = canEditLeftMenu;
        if (joinCodeButton != null) joinCodeButton.interactable = canEditLeftMenu;
        if (hostIpButton != null) hostIpButton.interactable = canEditLeftMenu;
        if (ipAddressInput != null) ipAddressInput.interactable = canEditLeftMenu;
        if (joinIpButton != null) joinIpButton.interactable = canEditLeftMenu;
        if (copyCodeButton != null) copyCodeButton.gameObject.SetActive(inLobby);
        if (switchTeamBtn != null)
        {
            switchTeamBtn.gameObject.SetActive(inLobby && isPvpMode);
            switchTeamBtn.interactable = !isReady;
        }
        if (readyBtn != null)
        {
            readyBtn.gameObject.SetActive(inLobby);
            SetButtonColor(readyBtn, isReady ? readyColor : notReadyColor);
        }
        if (startMatchBtn != null)
        {
            startMatchBtn.gameObject.SetActive(inLobby && isHost);
            if (!inLobby) startMatchBtn.interactable = false;
        }
        if (leaveRoomBtn != null) leaveRoomBtn.gameObject.SetActive(inLobby);
    }

    private void UpdateSlotTeam(int slotIndex, int teamVal)
    {
        if (slotTeamTexts == null || slotIndex >= slotTeamTexts.Length || slotTeamTexts[slotIndex] == null) return;
        if (!isPvpMode)
        {
            slotTeamTexts[slotIndex].text = "Co-op";
            slotTeamTexts[slotIndex].color = Color.cyan;
            return;
        }
        slotTeamTexts[slotIndex].text = teamVal == 0 ? "Blue" : "Red";
        slotTeamTexts[slotIndex].color = teamVal == 0 ? Color.cyan : Color.red;
    }

    private void UpdateSlotStatus(int slotIndex, string status)
    {
        if (slotStatusTexts != null && slotIndex < slotStatusTexts.Length && slotStatusTexts[slotIndex] != null)
        {
            slotStatusTexts[slotIndex].text = status;
            slotStatusTexts[slotIndex].color = status == "READY" ? Color.green : Color.white;
        }
    }

    private static void SetButtonColor(Button btn, Color color)
    {
        if (btn == null) return;
        Image img = btn.GetComponent(typeof(Image)) as Image;
        if (img != null) img.color = color;
    }

    private string GenerateRoomCode()
    {
        int num = Math.Abs(Guid.NewGuid().GetHashCode()) % 900000 + 100000;
        return num.ToString();
    }

    private string GetLocalIPv4()
    {
        try
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
                if (ip.AddressFamily == AddressFamily.InterNetwork && ip.ToString() != "127.0.0.1") return ip.ToString();
        }
        catch (Exception e) { Debug.LogWarning("Could not get local IP: " + e.Message); }
        return "127.0.0.1";
    }

    private void OpenRulesPopup()
    {
        if (rulesPopup == null) return;
        rulesPopup.SetActive(true);
        if (rulesTitleText != null) rulesTitleText.text = "MULTIPLAYER RULES";
        if (rulesBodyText != null) rulesBodyText.text = "PVP ARENA:\n- Team Deathmatch 1v1 up to 4v4.\n- Earn points for each frag.\n- Instant respawn after 3 seconds.\n\nCO-OP CAMPAIGN:\n- Play through Chapters 1-11 with up to 4 players.\n- Enemies and doors are synchronized.\n- Friendly fire is disabled.";
        if (rulesPopupCard != null)
        {
            if (rulesSpringCoroutine != null) StopCoroutine(rulesSpringCoroutine);
            rulesSpringCoroutine = StartCoroutine(AnimateSpring(rulesPopupCard));
        }
    }

    private void CloseRulesPopup() { if (rulesPopup != null) rulesPopup.SetActive(false); }

    private IEnumerator AnimateSpring(Transform target)
    {
        target.localScale = Vector3.zero;
        float duration = 0.28f;
        float elapsed = 0f;
        while (elapsed < duration && target != null)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float c1 = 1.70158f;
            float c3 = c1 + 1f;
            float scale = 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
            target.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }
        if (target != null) target.localScale = Vector3.one;
        rulesSpringCoroutine = null;
    }
}