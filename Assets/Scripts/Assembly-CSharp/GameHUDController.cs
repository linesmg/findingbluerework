using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using TMPro;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameHUDController : MonoBehaviour
{
    private const string SaveUrl = "file.es?encrypt=true&password=enMoney";
    private const string MainMenuScene = "TotalMenu1add11";
    private const BindingFlags Flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic;

    private const int DefaultMaxHp = 300;
    private const float WinDelaySeconds = 2.0f;
    private const float SpringDuration = 0.28f;
    private const float RespawnDurationSeconds = 3.0f;

    private const float HitmarkerDuration = 0.16f;
    private const int MaxKillFeedEntries = 4;
    private const float KillFeedHoldSeconds = 4.0f;
    private const float KillFeedFadeSeconds = 0.45f;
    private const float KillFeedSpacing = 8f;

    [Header("Постоянный HUD (HUD_Base)")]
    public RectTransform healthFillRect;
    public Image healthFillImage;
    public TMP_Text healthText;
    public TMP_Text weaponNameText;
    public TMP_Text ammoText;
    public TMP_Text killsText;
    public Button pauseHudButton;

    [Header("Пауза (PauseMenuPanel)")]
    public GameObject pauseMenuPanel;
    public Slider pauseSoundSlider;
    public TMP_Text pauseSoundLabel;
    public Slider pauseMusicSlider;
    public TMP_Text pauseMusicLabel;
    public Slider pauseSensSlider;
    public TMP_Text pauseSensLabel;
    public Button resumeButton;
    public Button restartButton;
    public Button pauseMainMenuButton;

    [Header("Окно победы / поражения (EndStagePanel)")]
    public GameObject endStagePanel;
    public TMP_Text endTitleText;
    public Image[] starImages;
    public TMP_Text starsText;
    public TMP_Text rewardText;
    public Button nextStageButton;
    public Button retryStageButton;
    public Button endMainMenuButton;

    [Header("Динамические иконки громкости в паузе")]
    public Image pauseSoundIconImage;
    public Sprite[] pauseSoundLevelSprites;
    public Image pauseMusicIconImage;
    public Sprite[] pauseMusicLevelSprites;

    private static GameHUDController instance;

    private int maxHp = DefaultMaxHp;
    private int currentHp = DefaultMaxHp;
    private bool isPaused;
    public static bool IsMultiplayerPaused { get; private set; }
    private bool isGameOver;
    private bool winSequenceStarted;
    private MonoBehaviour playerScript;
    private MonoBehaviour scoreManagerScript;
    private PlayerDamageNew playerDamage;
    private WeaponManager weaponManager;
    private itemStatus item;
    private int currentScore;
    private int pointsToNextRank = 100;
    private int earnedStars;
    private int chapter = 1;
    private int stage = 1;
    private int cachedAmmo = -1;
    private string cachedWeaponName = string.Empty;
    private int lastShownHp = int.MinValue;
    private int lastShownMaxHp = int.MinValue;
    private int lastShownKills = int.MinValue;
    private int lastShownTarget = int.MinValue;
    private string lastShownAmmo;
    private string lastShownWeapon;

    private readonly Color hpGreen = new Color(0.133f, 0.773f, 0.369f);
    private readonly Color hpRed = new Color(0.937f, 0.267f, 0.267f);
    private readonly Color teamBlue = new Color(0.25f, 0.65f, 1f, 1f);
    private readonly Color starGold = new Color(1f, 0.82f, 0.4f, 1f);

    private static readonly Regex LeadingDigitsRegex = new Regex(@"^\d+", RegexOptions.Compiled);
    private static readonly Regex DigitsRegex = new Regex(@"\d+", RegexOptions.Compiled);

    private static readonly string[] SlotNames =
    {
        "BASEBALL BAT", "PISTOL", "AK-47", "SHOTGUN", "SNIPER RIFLE", "RPG",
        "GRENADE", "FLAMETHROWER", "FIRE SWORD", "ICE SWORD", "LASER SWORD"
    };

    private static readonly Dictionary<string, string> WeaponNameOverrides =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "00AXE", "BASEBALL BAT" },
        { "AXE", "BASEBALL BAT" },
        { "BAT", "BAT" },
        { "01Pistol", "PISTOL" },
        { "Pistol", "PISTOL" },
        { "03Sniper", "SNIPER RIFLE" },
        { "Sniper", "SNIPER RIFLE" }
    };

    private static readonly Dictionary<Type, Dictionary<string, FieldInfo>> FieldCache =
        new Dictionary<Type, Dictionary<string, FieldInfo>>();

    private static readonly Dictionary<Sprite, Sprite> WhiteSpriteCache = new Dictionary<Sprite, Sprite>();
    private Sprite[] whitePauseSoundSprites = new Sprite[4];
    private Sprite[] whitePauseMusicSprites = new Sprite[4];

    private static Material goodSkyCache;
    private AudioSource sceneMusicSource;
    private AudioSource[] cachedAudioSources;
    private float nextAudioSyncTime;
    private bool prefsDirty;
    private Coroutine pauseSpringCoroutine;
    private Coroutine endSpringCoroutine;

    // UI оверлей смерти в мультиплеере
    private GameObject deathOverlayPanel;
    private CanvasGroup deathOverlayCanvasGroup;
    private RectTransform deathCardRect;
    private TMP_Text deathCountdownText;
    private RectTransform deathProgressFillRect;
    private Coroutine deathSpringCoroutine;
    private bool wasRespawningUI;

    // Хитмаркер
    private RectTransform hitmarkerRoot;
    private CanvasGroup hitmarkerCanvasGroup;
    private Image[] hitmarkerBars;
    private Coroutine hitmarkerCoroutine;
    private AudioSource hitmarkerAudioSource;
    private AudioClip hitmarkerClip;
    private bool hitmarkerClipProcedural;
    private int lastHitmarkerFrame = -1;
    private bool lastHitmarkerWasKill;

    // Киллфид
    private sealed class KillFeedItem
    {
        public GameObject gameObject;
        public RectTransform rect;
        public CanvasGroup canvasGroup;
        public float age;
        public float targetY;
    }

    private RectTransform killFeedContainer;
    private readonly List<KillFeedItem> killFeedItems = new List<KillFeedItem>(MaxKillFeedEntries);

    // Табло счёта команд (Blue vs Red)
    private GameObject scoreboardPanel;
    private TMP_Text scoreboardBlueCountText;
    private TMP_Text scoreboardRedCountText;
    private int lastDisplayedBlueKills = -1;
    private int lastDisplayedRedKills = -1;

    private void Awake()
    {
        instance = this;

        GameObject playerObj = GameObject.Find("Player");
        if (playerObj != null)
        {
            playerDamage = playerObj.GetComponent<PlayerDamageNew>();
            if (playerDamage == null) playerDamage = playerObj.GetComponentInChildren<PlayerDamageNew>();

            foreach (var comp in playerObj.GetComponents<MonoBehaviour>())
            {
                if (comp == null) continue;
                Type t = comp.GetType();
                if (GetFieldCached(t, "hitPoints") != null ||
                    GetFieldCached(t, "hp") != null ||
                    GetFieldCached(t, "health") != null)
                {
                    playerScript = comp;
                    break;
                }
            }
        }

        GameObject itemObj = GameObject.Find("02ItemStatus");
        if (itemObj != null) item = itemObj.GetComponent<itemStatus>();

        GameObject scoreObj = GameObject.Find("ScoreManager");
        if (scoreObj != null)
        {
            foreach (var comp in scoreObj.GetComponents<MonoBehaviour>())
            {
                if (comp == null) continue;
                if (GetFieldCached(comp.GetType(), "currentCount") != null)
                {
                    scoreManagerScript = comp;
                    break;
                }
            }
            if (scoreManagerScript == null)
                scoreManagerScript = scoreObj.GetComponent<MonoBehaviour>();
        }

        weaponManager = FindFirst<WeaponManager>();
        ParseSceneName(SceneManager.GetActiveScene().name);
    }

    private void OnEnable()
    {
        MobileInputBridge.OnMobileUIChanged += UpdateMobileUIVisibility;
    }

    private void OnDisable()
    {
        MobileInputBridge.OnMobileUIChanged -= UpdateMobileUIVisibility;
        FlushDirtyPrefs();

        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        IsMultiplayerPaused = false;
    }

    private void Start()
    {
        CanvasScaler scaler = GetComponent<CanvasScaler>();
        if (scaler != null && !Application.isMobilePlatform)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;
        }

        UpdateMobileUIVisibility();

        EnsureValidSkybox();
        Camera[] allCams = FindAll<Camera>(true);
        foreach (Camera cam in allCams)
        {
            if (cam != null && !cam.name.Contains("Weapon") && !cam.name.Contains("UI"))
                cam.clearFlags = CameraClearFlags.Skybox;
        }

        if (pauseSoundLevelSprites != null && pauseSoundLevelSprites.Length >= 4)
            for (int i = 0; i < 4; i++) whitePauseSoundSprites[i] = MakeSpriteWhite(pauseSoundLevelSprites[i]);

        if (pauseMusicLevelSprites != null && pauseMusicLevelSprites.Length >= 4)
            for (int i = 0; i < 4; i++) whitePauseMusicSprites[i] = MakeSpriteWhite(pauseMusicLevelSprites[i]);

        InitializeMaxHp();

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (endStagePanel != null) endStagePanel.SetActive(false);

        EnsureHitmarkerCreated();
        if (NetworkClient.active)
        {
            EnsureKillFeedCreated();
            EnsureScoreboardCreated();
            ApplyTeamScoreUI(NetworkPlayerSetup.blueKills, NetworkPlayerSetup.redKills);
        }
        EnsureDeathOverlayCreated();

        WireButtons();
        WireSliders();

        isPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        float initSoundVol = PlayerPrefs.GetFloat("SoundVolume", 1f);
        float initMusicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        SaveTool[] allSaveTools = FindAll<SaveTool>(true);
        for (int i = 0; i < allSaveTools.Length; i++)
        {
            if (allSaveTools[i] != null)
            {
                allSaveTools[i].soundOn = initSoundVol > 0.01f ? 1 : 0;
                allSaveTools[i].musicOn = initMusicVol > 0.01f ? 1 : 0;
            }
        }

        if ((NetworkClient.active || NetworkServer.active) && restartButton != null)
            restartButton.gameObject.SetActive(false);

        BoostMobileTouchTargets();
        RefreshAudioSourceCache();
        UpdateHealthFromScript();
        UpdateHealthUI();
        ApplyAudioVolumes();
    }

    private void UpdateMobileUIVisibility()
    {
        Transform mobileLayer = transform.Find("MobileControlsLayer");
        if (mobileLayer != null)
        {
            bool showMobile = MobileInputBridge.IsMobileUIActive;
            mobileLayer.gameObject.SetActive(showMobile);
            if (showMobile && mobileLayer.GetComponent<MobileControlsUI>() == null)
                mobileLayer.gameObject.AddComponent<MobileControlsUI>();

            if (!showMobile && !Application.isMobilePlatform)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }

    private void InitializeMaxHp()
    {
        int startHp = DefaultMaxHp;
        if (playerDamage != null)
        {
            startHp = Mathf.RoundToInt(playerDamage.hitPoints);
            FieldInfo maxField = GetFieldCached(playerDamage.GetType(), "maxHitPoints")
                              ?? GetFieldCached(playerDamage.GetType(), "maxHp")
                              ?? GetFieldCached(playerDamage.GetType(), "maxHealth");
            if (maxField != null)
            {
                try
                {
                    int maxVal = Convert.ToInt32(maxField.GetValue(playerDamage));
                    if (maxVal > 0) startHp = maxVal;
                }
                catch { }
            }
        }
        else
        {
            try
            {
                int energyLvl = PreviewLabs.PlayerPrefs.GetInt("energy", 0);
                switch (energyLvl)
                {
                    case 1: startHp = 450; break;
                    case 2: startHp = 600; break;
                    case 3: startHp = 900; break;
                    default: startHp = DefaultMaxHp; break;
                }
            }
            catch { startHp = DefaultMaxHp; }
        }
        maxHp = Mathf.Max(1, startHp);
        currentHp = maxHp;
    }

    private void WireButtons()
    {
        if (pauseHudButton != null) pauseHudButton.onClick.AddListener(TogglePause);
        if (resumeButton != null) resumeButton.onClick.AddListener(TogglePause);
        if (restartButton != null) restartButton.onClick.AddListener(RestartLevel);
        if (pauseMainMenuButton != null) pauseMainMenuButton.onClick.AddListener(GoToMainMenu);
        if (retryStageButton != null) retryStageButton.onClick.AddListener(RestartLevel);
        if (endMainMenuButton != null) endMainMenuButton.onClick.AddListener(GoToMainMenu);
        if (nextStageButton != null) nextStageButton.onClick.AddListener(GoToNextLevel);
    }

    private void WireSliders()
    {
        if (pauseSoundSlider != null)
        {
            pauseSoundSlider.minValue = 0f;
            pauseSoundSlider.maxValue = 1f;
            pauseSoundSlider.value = PlayerPrefs.GetFloat("SoundVolume", 1f);
            pauseSoundSlider.onValueChanged.AddListener(OnPauseSoundChanged);
            UpdateSoundLabel(pauseSoundSlider.value);
            UpdatePauseSoundIcon(pauseSoundSlider.value);
        }
        if (pauseMusicSlider != null)
        {
            pauseMusicSlider.minValue = 0f;
            pauseMusicSlider.maxValue = 1f;
            pauseMusicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
            pauseMusicSlider.onValueChanged.AddListener(OnPauseMusicChanged);
            UpdateMusicLabel(pauseMusicSlider.value);
            UpdatePauseMusicIcon(pauseMusicSlider.value);
        }
        if (pauseSensSlider != null)
        {
            pauseSensSlider.minValue = 0.1f;
            pauseSensSlider.maxValue = 3.0f;
            float sens = PortSettings.MouseSensitivity;
            if (sens <= 0.01f) sens = 2.5f;
            pauseSensSlider.value = Mathf.Clamp(sens, 0.1f, 3.0f);
            pauseSensSlider.onValueChanged.AddListener(OnPauseSensChanged);
            UpdateSensLabel(pauseSensSlider.value);
        }
    }

    private void Update()
    {
        bool isRespawning = PlayerDamageNew.IsLocalRespawning;

        if (pauseHudButton != null && pauseHudButton.interactable == isRespawning)
            pauseHudButton.interactable = !isRespawning;

        if (isRespawning)
        {
            ForceClosePauseOnDeath();
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && !isGameOver)
        {
            TogglePause();
            return;
        }

        UpdateDeathOverlay(isRespawning);
        UpdateKillFeedEntries();

        if (NetworkClient.active)
        {
            if (scoreboardPanel == null)
                EnsureScoreboardCreated();
            ApplyTeamScoreUI(NetworkPlayerSetup.blueKills, NetworkPlayerSetup.redKills);
        }

        bool isMultiplayer = NetworkClient.active || NetworkServer.active;
        if (isGameOver || (isPaused && !isMultiplayer)) return;

        if (NetworkClient.active && playerDamage == null && NetworkClient.localPlayer != null)
        {
            GameObject localObj = NetworkClient.localPlayer.gameObject;
            playerDamage = localObj.GetComponent<PlayerDamageNew>();
            weaponManager = localObj.GetComponentInChildren<WeaponManager>(true);
            InitializeMaxHp();
        }

        UpdateHealthFromScript();
        UpdateWeaponAndAmmo();
        UpdateKills();
        CheckWinLoseConditions();

        if (Time.unscaledTime >= nextAudioSyncTime)
        {
            nextAudioSyncTime = Time.unscaledTime + 0.15f;
            SyncLiveOneShotAudio();
        }
    }

    private void LateUpdate()
    {
        if (isPaused || isGameOver)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (!Application.isMobilePlatform && !MobileInputBridge.IsMobileUIActive && Input.touchCount == 0)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && !isPaused && !isGameOver && !Application.isMobilePlatform && !MobileInputBridge.IsMobileUIActive)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;

        if (hitmarkerClipProcedural && hitmarkerClip != null)
        {
            Destroy(hitmarkerClip);
            hitmarkerClip = null;
        }

        foreach (var kv in WhiteSpriteCache)
        {
            if (kv.Value != null && kv.Value != kv.Key)
            {
                Texture2D generatedTex = kv.Value.texture;
                Texture2D originalTex = kv.Key != null ? kv.Key.texture : null;
                Destroy(kv.Value);
                if (generatedTex != null && generatedTex != originalTex)
                    Destroy(generatedTex);
            }
        }
        WhiteSpriteCache.Clear();
        FieldCache.Clear();
    }

    // ------------------------------------------------------------------
    // Hitmarker (Multiplayer Hit Feedback)
    // ------------------------------------------------------------------

    public static void TriggerHitmarker(bool isKill = false)
    {
        if (instance == null || !instance.isActiveAndEnabled) return;
        instance.TriggerHitmarkerInternal(isKill);
    }

    private void EnsureHitmarkerCreated()
    {
        if (hitmarkerRoot != null) return;

        Transform canvasRoot = GetRootCanvasTransform();

        GameObject rootGo = new GameObject("MultiplayerHitmarker", typeof(RectTransform), typeof(CanvasGroup));
        rootGo.transform.SetParent(canvasRoot, false);
        PlaceBehindDeathOverlay(rootGo.transform);

        hitmarkerRoot = rootGo.GetComponent<RectTransform>();
        hitmarkerRoot.anchorMin = new Vector2(0.5f, 0.5f);
        hitmarkerRoot.anchorMax = new Vector2(0.5f, 0.5f);
        hitmarkerRoot.pivot = new Vector2(0.5f, 0.5f);
        hitmarkerRoot.anchoredPosition = Vector2.zero;
        hitmarkerRoot.sizeDelta = new Vector2(64f, 64f);

        hitmarkerCanvasGroup = rootGo.GetComponent<CanvasGroup>();
        hitmarkerCanvasGroup.alpha = 0f;
        hitmarkerCanvasGroup.interactable = false;
        hitmarkerCanvasGroup.blocksRaycasts = false;

        hitmarkerBars = new Image[4];
        Vector2[] positions =
        {
            new Vector2(-11f,  11f), // TopLeft
            new Vector2( 11f,  11f), // TopRight
            new Vector2(-11f, -11f), // BottomLeft
            new Vector2( 11f, -11f)  // BottomRight
        };
        float[] angles = { -45f, 45f, 45f, -45f };

        for (int i = 0; i < 4; i++)
        {
            GameObject barGo = new GameObject($"Bar_{i}", typeof(RectTransform), typeof(Image), typeof(Outline));
            barGo.transform.SetParent(hitmarkerRoot, false);

            RectTransform barRect = barGo.GetComponent<RectTransform>();
            barRect.anchorMin = new Vector2(0.5f, 0.5f);
            barRect.anchorMax = new Vector2(0.5f, 0.5f);
            barRect.pivot = new Vector2(0.5f, 0.5f);
            barRect.anchoredPosition = positions[i];
            barRect.sizeDelta = new Vector2(15f, 3.2f);
            barRect.localEulerAngles = new Vector3(0f, 0f, angles[i]);

            Image img = barGo.GetComponent<Image>();
            img.color = Color.white;
            img.raycastTarget = false;

            Outline outline = barGo.GetComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.7f);
            outline.effectDistance = new Vector2(1f, -1f);

            hitmarkerBars[i] = img;
        }
    }

    private void EnsureHitmarkerAudio()
    {
        if (hitmarkerAudioSource == null)
        {
            hitmarkerAudioSource = gameObject.AddComponent<AudioSource>();
            hitmarkerAudioSource.playOnAwake = false;
            hitmarkerAudioSource.loop = false;
            hitmarkerAudioSource.spatialBlend = 0f;
            hitmarkerAudioSource.ignoreListenerPause = true;
        }

        if (hitmarkerClip == null)
        {
            hitmarkerClip = Resources.Load<AudioClip>("Hitmarker");
            if (hitmarkerClip == null)
            {
                hitmarkerClip = CreateProceduralHitClickClip();
                hitmarkerClipProcedural = hitmarkerClip != null;
            }
        }
    }

    private static AudioClip CreateProceduralHitClickClip()
    {
        const int sampleRate = 44100;
        const float duration = 0.045f;
        int sampleCount = Mathf.RoundToInt(sampleRate * duration);
        float[] data = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float env = Mathf.Exp(-t * 95f);
            float body = Mathf.Sin(2f * Mathf.PI * 1450f * t) * 0.55f
                       + Mathf.Sin(2f * Mathf.PI * 2650f * t) * 0.35f;
            float transient = (t < 0.004f) ? (1f - t / 0.004f) * 0.45f : 0f;
            data[i] = Mathf.Clamp((body + transient) * env * 0.7f, -1f, 1f);
        }

        AudioClip clip = AudioClip.Create("ProceduralHitmarkerClick", sampleCount, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private void TriggerHitmarkerInternal(bool isKill)
    {
        EnsureHitmarkerCreated();

        if (lastHitmarkerFrame == Time.frameCount)
        {
            if (isKill && !lastHitmarkerWasKill)
            {
                lastHitmarkerWasKill = true;
                if (hitmarkerCoroutine != null) StopCoroutine(hitmarkerCoroutine);
                hitmarkerCoroutine = StartCoroutine(AnimateHitmarker(true));
            }
            return;
        }

        lastHitmarkerFrame = Time.frameCount;
        lastHitmarkerWasKill = isKill;

        PlayHitmarkerSound(isKill);

        if (hitmarkerCoroutine != null)
            StopCoroutine(hitmarkerCoroutine);
        hitmarkerCoroutine = StartCoroutine(AnimateHitmarker(isKill));
    }

    private void PlayHitmarkerSound(bool isKill)
    {
        float soundVol = PlayerPrefs.GetFloat("SoundVolume", 1f);
        if (soundVol <= 0.01f) return;

        EnsureHitmarkerAudio();
        if (hitmarkerAudioSource == null || hitmarkerClip == null) return;

        hitmarkerAudioSource.volume = soundVol;
        hitmarkerAudioSource.pitch = isKill ? 1.15f : 1.0f;
        hitmarkerAudioSource.PlayOneShot(hitmarkerClip, 1f);
    }

    private IEnumerator AnimateHitmarker(bool isKill)
    {
        if (hitmarkerRoot == null || hitmarkerCanvasGroup == null) yield break;

        Color col = isKill ? hpRed : Color.white;
        if (hitmarkerBars != null)
        {
            for (int i = 0; i < hitmarkerBars.Length; i++)
                if (hitmarkerBars[i] != null) hitmarkerBars[i].color = col;
        }

        float startScale = isKill ? 1.48f : 1.32f;
        float endScale = 0.94f;
        float elapsed = 0f;

        hitmarkerCanvasGroup.alpha = 1f;
        hitmarkerRoot.localScale = new Vector3(startScale, startScale, 1f);

        while (elapsed < HitmarkerDuration && hitmarkerRoot != null)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / HitmarkerDuration);
            float easeOut = 1f - Mathf.Pow(1f - t, 2f);
            float scale = Mathf.Lerp(startScale, endScale, easeOut);

            hitmarkerRoot.localScale = new Vector3(scale, scale, 1f);
            hitmarkerCanvasGroup.alpha = 1f - (t * t);
            yield return null;
        }

        if (hitmarkerCanvasGroup != null) hitmarkerCanvasGroup.alpha = 0f;
        if (hitmarkerRoot != null) hitmarkerRoot.localScale = Vector3.one;
        hitmarkerCoroutine = null;
    }

    // ------------------------------------------------------------------
    // Kill Feed (Top-Right)
    // ------------------------------------------------------------------

    public static void AddKillFeedEntry(string killerName, int killerTeam, string victimName, int victimTeam, string weaponName)
    {
        if (instance == null || !instance.isActiveAndEnabled) return;
        instance.AddKillFeedEntryInternal(killerName, killerTeam, victimName, victimTeam, weaponName);
    }

    private TMP_FontAsset GetUIFont()
    {
        if (healthText != null && healthText.font != null) return healthText.font;
        return TMP_Settings.defaultFontAsset;
    }

    private void EnsureKillFeedCreated()
    {
        if (killFeedContainer != null) return;

        Transform canvasRoot = GetRootCanvasTransform();
        GameObject containerGo = new GameObject("MultiplayerKillFeed", typeof(RectTransform));
        containerGo.transform.SetParent(canvasRoot, false);
        PlaceBehindDeathOverlay(containerGo.transform);

        killFeedContainer = containerGo.GetComponent<RectTransform>();
        killFeedContainer.anchorMin = new Vector2(1f, 1f);
        killFeedContainer.anchorMax = new Vector2(1f, 1f);
        killFeedContainer.pivot = new Vector2(1f, 1f);

        float topOffset = 130f;
        if (pauseHudButton != null)
        {
            RectTransform pauseRt = pauseHudButton.GetComponent<RectTransform>();
            RectTransform canvasRt = canvasRoot as RectTransform;
            if (pauseRt != null && canvasRt != null)
            {
                Vector3[] corners = new Vector3[4];
                pauseRt.GetWorldCorners(corners);
                float bottomLocalY = canvasRoot.InverseTransformPoint(corners[0]).y;
                float distFromTop = canvasRt.rect.yMax - bottomLocalY;
                if (distFromTop > 0f && distFromTop < 400f)
                    topOffset = Mathf.Max(120f, distFromTop + 16f);
            }
        }

        killFeedContainer.anchoredPosition = new Vector2(-24f, -topOffset);
        killFeedContainer.sizeDelta = new Vector2(600f, 260f);
    }

    private static string FormatKillFeedName(string rawName, string fallback)
    {
        string clean = string.IsNullOrWhiteSpace(rawName) ? fallback : rawName.Trim();
        if (clean.Length > 18) clean = clean.Substring(0, 17) + "…";
        return clean;
    }

    private Color GetTeamColor(int team)
    {
        return team == 1 ? hpRed : teamBlue;
    }

    private void AddKillFeedEntryInternal(string killerName, int killerTeam, string victimName, int victimTeam, string weaponName)
    {
        EnsureKillFeedCreated();

        while (killFeedItems.Count >= MaxKillFeedEntries)
        {
            int lastIdx = killFeedItems.Count - 1;
            if (killFeedItems[lastIdx].gameObject != null)
                Destroy(killFeedItems[lastIdx].gameObject);
            killFeedItems.RemoveAt(lastIdx);
        }

        TMP_FontAsset uiFont = GetUIFont();

        GameObject entryGo = new GameObject("KillFeedEntry", typeof(RectTransform), typeof(Image), typeof(Outline), typeof(CanvasGroup), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
        entryGo.transform.SetParent(killFeedContainer, false);

        RectTransform entryRect = entryGo.GetComponent<RectTransform>();
        entryRect.anchorMin = new Vector2(1f, 1f);
        entryRect.anchorMax = new Vector2(1f, 1f);
        entryRect.pivot = new Vector2(1f, 1f);

        Image bgImg = entryGo.GetComponent<Image>();
        bgImg.color = new Color(0.065f, 0.08f, 0.12f, 0.88f);
        bgImg.raycastTarget = false;

        Outline border = entryGo.GetComponent<Outline>();
        border.effectColor = new Color(1f, 1f, 1f, 0.12f);
        border.effectDistance = new Vector2(1f, -1f);

        CanvasGroup cg = entryGo.GetComponent<CanvasGroup>();
        cg.alpha = 1f;
        cg.interactable = false;
        cg.blocksRaycasts = false;

        HorizontalLayoutGroup layout = entryGo.GetComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(14, 14, 7, 7);
        layout.spacing = 10f;
        layout.childAlignment = TextAnchor.MiddleRight;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        ContentSizeFitter fitter = entryGo.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // [Killer]
        CreateKillFeedText(entryGo.transform, "KillerText", FormatKillFeedName(killerName, "Player"), 20f, GetTeamColor(killerTeam), uiFont);

        // [WEAPON]
        string cleanWeapon = string.IsNullOrWhiteSpace(weaponName) ? "WEAPON" : weaponName.Trim().ToUpperInvariant();
        GameObject weaponPill = new GameObject("WeaponBadge", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
        weaponPill.transform.SetParent(entryGo.transform, false);

        Image pillBg = weaponPill.GetComponent<Image>();
        pillBg.color = new Color(0.14f, 0.17f, 0.24f, 0.95f);
        pillBg.raycastTarget = false;

        HorizontalLayoutGroup pillLayout = weaponPill.GetComponent<HorizontalLayoutGroup>();
        pillLayout.padding = new RectOffset(8, 8, 2, 2);
        pillLayout.childAlignment = TextAnchor.MiddleCenter;
        pillLayout.childControlWidth = true;
        pillLayout.childControlHeight = true;
        pillLayout.childForceExpandWidth = false;
        pillLayout.childForceExpandHeight = false;

        CreateKillFeedText(weaponPill.transform, "WeaponText", cleanWeapon, 15f, new Color(0.86f, 0.89f, 0.95f, 1f), uiFont);

        // [Victim]
        CreateKillFeedText(entryGo.transform, "VictimText", FormatKillFeedName(victimName, "Player"), 20f, GetTeamColor(victimTeam), uiFont);

        LayoutRebuilder.ForceRebuildLayoutImmediate(entryRect);
        entryRect.anchoredPosition = Vector2.zero;

        KillFeedItem itemData = new KillFeedItem
        {
            gameObject = entryGo,
            rect = entryRect,
            canvasGroup = cg,
            age = 0f,
            targetY = 0f
        };

        killFeedItems.Insert(0, itemData);
        RecalculateKillFeedTargets();
    }

    private static void CreateKillFeedText(Transform parent, string objName, string text, float fontSize, Color color, TMP_FontAsset font)
    {
        GameObject go = new GameObject(objName, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = color;
        tmp.enableWordWrapping = false;
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        tmp.raycastTarget = false;
    }

    private void RecalculateKillFeedTargets()
    {
        float y = 0f;
        for (int i = 0; i < killFeedItems.Count; i++)
        {
            KillFeedItem itemData = killFeedItems[i];
            itemData.targetY = -y;
            float h = (itemData.rect != null && itemData.rect.sizeDelta.y > 1f) ? itemData.rect.sizeDelta.y : 38f;
            y += h + KillFeedSpacing;
        }
    }

    private void UpdateKillFeedEntries()
    {
        if (killFeedItems.Count == 0) return;

        float dt = Time.unscaledDeltaTime;
        bool removedAny = false;

        for (int i = killFeedItems.Count - 1; i >= 0; i--)
        {
            KillFeedItem itemData = killFeedItems[i];
            if (itemData.gameObject == null)
            {
                killFeedItems.RemoveAt(i);
                removedAny = true;
                continue;
            }

            itemData.age += dt;

            if (itemData.rect != null)
            {
                Vector2 pos = itemData.rect.anchoredPosition;
                pos.y = Mathf.Lerp(pos.y, itemData.targetY, Mathf.Clamp01(dt * 14f));
                itemData.rect.anchoredPosition = pos;
            }

            if (itemData.age >= KillFeedHoldSeconds)
            {
                float fadeT = (itemData.age - KillFeedHoldSeconds) / KillFeedFadeSeconds;
                if (fadeT >= 1f)
                {
                    Destroy(itemData.gameObject);
                    killFeedItems.RemoveAt(i);
                    removedAny = true;
                    continue;
                }
                if (itemData.canvasGroup != null)
                    itemData.canvasGroup.alpha = 1f - Mathf.Clamp01(fadeT);
            }
        }

        if (removedAny)
            RecalculateKillFeedTargets();
    }

    // ------------------------------------------------------------------
    // Team Scoreboard (Top-Center: BLUE 0 : 0 RED)
    // ------------------------------------------------------------------

    public static void UpdateTeamScoreUI(int blueKills, int redKills)
    {
        if (instance == null || !instance.isActiveAndEnabled) return;
        instance.ApplyTeamScoreUI(blueKills, redKills);
    }

    private void EnsureScoreboardCreated()
    {
        if (scoreboardPanel != null) return;

        Transform canvasRoot = GetRootCanvasTransform();
        TMP_FontAsset uiFont = GetUIFont();

        scoreboardPanel = new GameObject("MultiplayerTeamScoreboard", typeof(RectTransform), typeof(Image), typeof(Outline));
        scoreboardPanel.transform.SetParent(canvasRoot, false);
        PlaceBehindDeathOverlay(scoreboardPanel.transform);

        RectTransform panelRect = scoreboardPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 1f);
        panelRect.anchorMax = new Vector2(0.5f, 1f);
        panelRect.pivot = new Vector2(0.5f, 1f);
        panelRect.anchoredPosition = new Vector2(0f, -14f);
        panelRect.sizeDelta = new Vector2(360f, 52f);

        Image panelImg = scoreboardPanel.GetComponent<Image>();
        panelImg.color = new Color(0.075f, 0.09f, 0.135f, 0.92f);
        panelImg.raycastTarget = false;

        Outline panelOutline = scoreboardPanel.GetComponent<Outline>();
        panelOutline.effectColor = new Color(1f, 1f, 1f, 0.14f);
        panelOutline.effectDistance = new Vector2(1.5f, -1.5f);

        // Синий акцент слева
        CreateScoreboardAccent(scoreboardPanel.transform, "BlueAccent", true, teamBlue);
        // Красный акцент справа
        CreateScoreboardAccent(scoreboardPanel.transform, "RedAccent", false, hpRed);

        // BLUE   0   :   0   RED
        CreateScoreboardText(scoreboardPanel.transform, "BlueLabel", "BLUE", 18f, teamBlue, TextAlignmentOptions.MidlineLeft, 16f, 92f, uiFont);
        scoreboardBlueCountText = CreateScoreboardText(scoreboardPanel.transform, "BlueScore", "0", 28f, Color.white, TextAlignmentOptions.MidlineRight, 94f, 160f, uiFont);
        CreateScoreboardText(scoreboardPanel.transform, "Separator", ":", 24f, new Color(0.65f, 0.7f, 0.78f, 1f), TextAlignmentOptions.Center, 162f, 198f, uiFont);
        scoreboardRedCountText = CreateScoreboardText(scoreboardPanel.transform, "RedScore", "0", 28f, Color.white, TextAlignmentOptions.MidlineLeft, 200f, 266f, uiFont);
        CreateScoreboardText(scoreboardPanel.transform, "RedLabel", "RED", 18f, hpRed, TextAlignmentOptions.MidlineRight, 268f, 344f, uiFont);
    }

    private static void CreateScoreboardAccent(Transform parent, string objName, bool leftSide, Color color)
    {
        GameObject stripeGo = new GameObject(objName, typeof(RectTransform), typeof(Image));
        stripeGo.transform.SetParent(parent, false);

        RectTransform rt = stripeGo.GetComponent<RectTransform>();
        rt.anchorMin = leftSide ? new Vector2(0f, 0f) : new Vector2(1f, 0f);
        rt.anchorMax = leftSide ? new Vector2(0f, 1f) : new Vector2(1f, 1f);
        rt.pivot = leftSide ? new Vector2(0f, 0.5f) : new Vector2(1f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(5f, 0f);

        Image img = stripeGo.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
    }

    private static TMP_Text CreateScoreboardText(Transform parent, string objName, string text, float fontSize, Color color, TextAlignmentOptions alignment, float leftX, float rightX, TMP_FontAsset font)
    {
        GameObject go = new GameObject(objName, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(leftX, 0f);
        rt.offsetMax = new Vector2(rightX, 0f);

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.enableWordWrapping = false;
        tmp.raycastTarget = false;
        return tmp;
    }

    private void ApplyTeamScoreUI(int blueKills, int redKills)
    {
        if (!NetworkClient.active) return;
        EnsureScoreboardCreated();

        if (lastDisplayedBlueKills == blueKills && lastDisplayedRedKills == redKills) return;
        lastDisplayedBlueKills = blueKills;
        lastDisplayedRedKills = redKills;

        if (scoreboardBlueCountText != null)
            scoreboardBlueCountText.text = Mathf.Max(0, blueKills).ToString();
        if (scoreboardRedCountText != null)
            scoreboardRedCountText.text = Mathf.Max(0, redKills).ToString();
    }

    private void PlaceBehindDeathOverlay(Transform uiTransform)
    {
        if (deathOverlayPanel != null)
            uiTransform.SetSiblingIndex(Mathf.Max(0, deathOverlayPanel.transform.GetSiblingIndex()));
        else
            uiTransform.SetAsLastSibling();
    }

    // ------------------------------------------------------------------
    // Death Overlay (Multiplayer Respawn UI)
    // ------------------------------------------------------------------

    private Transform GetRootCanvasTransform()
    {
        Canvas ownCanvas = GetComponent<Canvas>();
        if (ownCanvas != null) return ownCanvas.transform;

        Canvas parentCanvas = GetComponentInParent<Canvas>();
        if (parentCanvas != null) return parentCanvas.rootCanvas.transform;

        return transform;
    }

    private void EnsureDeathOverlayCreated()
    {
        if (deathOverlayPanel != null) return;

        Transform canvasRoot = GetRootCanvasTransform();
        TMP_FontAsset uiFont = healthText != null ? healthText.font : null;

        // Полупрозрачный тёмный фон с CanvasGroup
        deathOverlayPanel = new GameObject("MultiplayerDeathOverlay", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        deathOverlayPanel.transform.SetParent(canvasRoot, false);
        deathOverlayPanel.transform.SetAsLastSibling();

        RectTransform bgRect = deathOverlayPanel.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        Image bgImage = deathOverlayPanel.GetComponent<Image>();
        bgImage.color = new Color(0.03f, 0.04f, 0.07f, 0.78f);
        bgImage.raycastTarget = true;

        deathOverlayCanvasGroup = deathOverlayPanel.GetComponent<CanvasGroup>();
        deathOverlayCanvasGroup.alpha = 0f;
        deathOverlayCanvasGroup.interactable = false;
        deathOverlayCanvasGroup.blocksRaycasts = true;

        // Центральная карточка
        GameObject cardGo = new GameObject("DeathCard", typeof(RectTransform), typeof(Image), typeof(Outline));
        cardGo.transform.SetParent(deathOverlayPanel.transform, false);

        deathCardRect = cardGo.GetComponent<RectTransform>();
        deathCardRect.anchorMin = new Vector2(0.5f, 0.5f);
        deathCardRect.anchorMax = new Vector2(0.5f, 0.5f);
        deathCardRect.pivot = new Vector2(0.5f, 0.5f);
        deathCardRect.sizeDelta = new Vector2(680f, 250f);

        Image cardImg = cardGo.GetComponent<Image>();
        cardImg.color = new Color(0.075f, 0.09f, 0.135f, 0.96f);

        Outline cardOutline = cardGo.GetComponent<Outline>();
        cardOutline.effectColor = new Color(0.937f, 0.267f, 0.267f, 0.38f);
        cardOutline.effectDistance = new Vector2(2f, -2f);

        // Красная верхняя полоска
        GameObject topStripeGo = new GameObject("TopAccentStripe", typeof(RectTransform), typeof(Image));
        topStripeGo.transform.SetParent(cardGo.transform, false);

        RectTransform stripeRect = topStripeGo.GetComponent<RectTransform>();
        stripeRect.anchorMin = new Vector2(0f, 1f);
        stripeRect.anchorMax = new Vector2(1f, 1f);
        stripeRect.pivot = new Vector2(0.5f, 1f);
        stripeRect.anchoredPosition = Vector2.zero;
        stripeRect.sizeDelta = new Vector2(0f, 8f);

        Image stripeImg = topStripeGo.GetComponent<Image>();
        stripeImg.color = hpRed;

        // Заголовок YOU WERE ELIMINATED
        GameObject titleGo = new GameObject("EliminatedTitle", typeof(RectTransform), typeof(TextMeshProUGUI));
        titleGo.transform.SetParent(cardGo.transform, false);

        RectTransform titleRect = titleGo.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0f, -44f);
        titleRect.sizeDelta = new Vector2(-60f, 64f);

        TextMeshProUGUI titleTmp = titleGo.GetComponent<TextMeshProUGUI>();
        if (uiFont != null) titleTmp.font = uiFont;
        titleTmp.text = "YOU WERE ELIMINATED";
        titleTmp.fontSize = 40f;
        titleTmp.fontStyle = FontStyles.Bold;
        titleTmp.alignment = TextAlignmentOptions.Center;
        titleTmp.color = hpRed;
        titleTmp.enableAutoSizing = true;
        titleTmp.fontSizeMin = 24f;
        titleTmp.fontSizeMax = 42f;

        // Текст обратного отсчёта
        GameObject countdownGo = new GameObject("RespawnCountdownText", typeof(RectTransform), typeof(TextMeshProUGUI));
        countdownGo.transform.SetParent(cardGo.transform, false);

        RectTransform countdownRect = countdownGo.GetComponent<RectTransform>();
        countdownRect.anchorMin = new Vector2(0f, 1f);
        countdownRect.anchorMax = new Vector2(1f, 1f);
        countdownRect.pivot = new Vector2(0.5f, 1f);
        countdownRect.anchoredPosition = new Vector2(0f, -118f);
        countdownRect.sizeDelta = new Vector2(-60f, 44f);

        TextMeshProUGUI countdownTmp = countdownGo.GetComponent<TextMeshProUGUI>();
        if (uiFont != null) countdownTmp.font = uiFont;
        countdownTmp.text = "Respawning in 3.0s...";
        countdownTmp.fontSize = 26f;
        countdownTmp.fontStyle = FontStyles.Normal;
        countdownTmp.alignment = TextAlignmentOptions.Center;
        countdownTmp.color = new Color(0.92f, 0.94f, 0.98f, 1f);
        deathCountdownText = countdownTmp;

        // Полоса прогресса возрождения
        GameObject barTrackGo = new GameObject("RespawnProgressTrack", typeof(RectTransform), typeof(Image));
        barTrackGo.transform.SetParent(cardGo.transform, false);

        RectTransform trackRect = barTrackGo.GetComponent<RectTransform>();
        trackRect.anchorMin = new Vector2(0.5f, 0f);
        trackRect.anchorMax = new Vector2(0.5f, 0f);
        trackRect.pivot = new Vector2(0.5f, 0f);
        trackRect.anchoredPosition = new Vector2(0f, 40f);
        trackRect.sizeDelta = new Vector2(540f, 14f);

        Image trackImg = barTrackGo.GetComponent<Image>();
        trackImg.color = new Color(0.15f, 0.18f, 0.24f, 1f);

        GameObject barFillGo = new GameObject("RespawnProgressFill", typeof(RectTransform), typeof(Image));
        barFillGo.transform.SetParent(barTrackGo.transform, false);

        deathProgressFillRect = barFillGo.GetComponent<RectTransform>();
        deathProgressFillRect.anchorMin = Vector2.zero;
        deathProgressFillRect.anchorMax = new Vector2(0f, 1f);
        deathProgressFillRect.offsetMin = Vector2.zero;
        deathProgressFillRect.offsetMax = Vector2.zero;

        Image fillImg = barFillGo.GetComponent<Image>();
        fillImg.color = hpRed;

        deathOverlayPanel.SetActive(false);
    }

    private void UpdateDeathOverlay(bool isRespawning)
    {
        if (isRespawning)
        {
            EnsureDeathOverlayCreated();

            if (!wasRespawningUI)
            {
                wasRespawningUI = true;
                deathOverlayPanel.transform.SetAsLastSibling();
                deathOverlayPanel.SetActive(true);
                if (deathOverlayCanvasGroup != null) deathOverlayCanvasGroup.alpha = 0f;

                if (deathSpringCoroutine != null)
                {
                    StopCoroutine(deathSpringCoroutine);
                    deathSpringCoroutine = null;
                }
                if (deathCardRect != null)
                    deathSpringCoroutine = StartCoroutine(AnimateSpring(deathCardRect));
            }

            if (deathOverlayCanvasGroup != null && deathOverlayCanvasGroup.alpha < 1f)
                deathOverlayCanvasGroup.alpha = Mathf.MoveTowards(deathOverlayCanvasGroup.alpha, 1f, Time.unscaledDeltaTime * 5.5f);

            float rem = Mathf.Clamp(PlayerDamageNew.LocalRespawnRemaining, 0f, RespawnDurationSeconds);
            if (deathCountdownText != null)
                deathCountdownText.text = $"Respawning in {rem.ToString("0.0", CultureInfo.InvariantCulture)}s...";

            if (deathProgressFillRect != null)
            {
                float progress = 1f - Mathf.Clamp01(rem / RespawnDurationSeconds);
                deathProgressFillRect.anchorMax = new Vector2(progress, 1f);
            }
        }
        else if (wasRespawningUI)
        {
            wasRespawningUI = false;

            if (deathSpringCoroutine != null)
            {
                StopCoroutine(deathSpringCoroutine);
                deathSpringCoroutine = null;
            }

            if (deathCardRect != null)
                deathCardRect.localScale = Vector3.one;
            if (deathOverlayCanvasGroup != null)
                deathOverlayCanvasGroup.alpha = 0f;
            if (deathOverlayPanel != null)
                deathOverlayPanel.SetActive(false);
        }
    }

    private void ForceClosePauseOnDeath()
    {
        bool hadPauseOpen = isPaused || IsMultiplayerPaused || (pauseMenuPanel != null && pauseMenuPanel.activeSelf);
        if (!hadPauseOpen) return;

        isPaused = false;
        IsMultiplayerPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        ApplyAudioVolumes();
        FlushDirtyPrefs();

        if ((NetworkClient.active || NetworkServer.active) && NetworkClient.localPlayer != null)
        {
            GameObject localObj = NetworkClient.localPlayer.gameObject;
            MouseLook[] looks = localObj.GetComponentsInChildren<MouseLook>(true);
            for (int i = 0; i < looks.Length; i++)
                if (looks[i] != null) looks[i].enabled = true;
        }

        if (pauseSpringCoroutine != null)
        {
            StopCoroutine(pauseSpringCoroutine);
            pauseSpringCoroutine = null;
        }

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.transform.localScale = Vector3.one;
            pauseMenuPanel.SetActive(false);
        }
    }

    // ------------------------------------------------------------------
    // Skybox
    // ------------------------------------------------------------------

    private void EnsureValidSkybox()
    {
        Material current = RenderSettings.skybox;
        bool needReplace = (current == null || current.shader == null || !current.shader.isSupported);
        if (!needReplace && current != null)
        {
            string matName = current.name.Trim().ToLower();
            if (matName == "2" || matName == "1" || matName.Contains("default") || matName.Contains("white"))
                needReplace = true;
        }

        if (needReplace)
        {
            if (goodSkyCache == null)
            {
                foreach (Material m in Resources.FindObjectsOfTypeAll<Material>())
                {
                    if (m != null && m.name.Contains("ColdSpringDaySkybox"))
                    {
                        goodSkyCache = m;
                        break;
                    }
                }
            }
            if (goodSkyCache == null)
            {
                Shader procShader = Shader.Find("Skybox/Procedural");
                if (procShader != null)
                {
                    goodSkyCache = new Material(procShader);
                    goodSkyCache.SetColor("_SkyTint", new Color(0.28f, 0.52f, 0.85f, 1f));
                    goodSkyCache.SetColor("_GroundColor", new Color(0.36f, 0.34f, 0.32f, 1f));
                }
            }
            if (goodSkyCache != null)
            {
                RenderSettings.skybox = goodSkyCache;
                DynamicGI.UpdateEnvironment();
            }
        }
    }

    // ------------------------------------------------------------------
    // HP
    // ------------------------------------------------------------------

    private void UpdateHealthFromScript()
    {
        if (playerDamage != null)
        {
            int hp = Mathf.RoundToInt(playerDamage.hitPoints);
            if (hp > maxHp) maxHp = hp;
            if (maxHp <= 0) maxHp = DefaultMaxHp;
            currentHp = Mathf.Clamp(hp, 0, maxHp);
            UpdateHealthUI();
            return;
        }

        if (playerScript == null) return;

        try
        {
            int? hp = ReadIntField(playerScript, "hitPoints")
                   ?? ReadIntField(playerScript, "hp")
                   ?? ReadIntField(playerScript, "health");
            if (!hp.HasValue) return;

            if (hp.Value > maxHp) maxHp = hp.Value;
            if (maxHp <= 0) maxHp = DefaultMaxHp;
            currentHp = Mathf.Clamp(hp.Value, 0, maxHp);
            UpdateHealthUI();
        }
        catch { }
    }

    private void UpdateHealthUI()
    {
        if (currentHp == lastShownHp && maxHp == lastShownMaxHp) return;
        lastShownHp = currentHp;
        lastShownMaxHp = maxHp;

        float ratio = maxHp > 0 ? (float)currentHp / maxHp : 0f;
        if (healthFillRect != null) healthFillRect.localScale = new Vector3(Mathf.Clamp01(ratio), 1f, 1f);
        if (healthFillImage != null) healthFillImage.color = ratio > 0.3f ? hpGreen : hpRed;
        if (healthText != null) healthText.text = $"HP: {currentHp} / {maxHp}";
    }

    // ------------------------------------------------------------------
    // Weapon / Ammo
    // ------------------------------------------------------------------

    private void UpdateWeaponAndAmmo()
    {
        int slot = GetActiveSlot();
        GameObject weaponObj = GetActiveWeaponObject();
        Component weapon = GetWeaponBehaviour(weaponObj);
        string typeName = weapon != null ? weapon.GetType().Name : string.Empty;

        string prettyName = PrettyWeaponName(slot, weaponObj != null ? weaponObj.name : string.Empty);
        if (!string.IsNullOrEmpty(prettyName))
        {
            cachedWeaponName = prettyName;
            if (weaponNameText != null && lastShownWeapon != prettyName)
            {
                weaponNameText.text = prettyName;
                lastShownWeapon = prettyName;
            }
        }
        else if (weaponNameText != null && string.IsNullOrEmpty(cachedWeaponName))
        {
            if (lastShownWeapon != "UNARMED")
            {
                weaponNameText.text = "UNARMED";
                lastShownWeapon = "UNARMED";
            }
        }

        if (ammoText == null) return;

        bool isMelee = slot == 0 || slot >= 8 ||
                       typeName == "MeleeScript" || typeName == "MeleeScriptFire";
        if (isMelee)
        {
            cachedAmmo = -1;
            SetAmmoText("MELEE");
            return;
        }

        if (IsNoLimits(slot, typeName))
        {
            cachedAmmo = -1;
            SetAmmoText("inf");
            return;
        }

        if (TryGetCurrentAmmo(weapon, typeName, out int cur))
        {
            cachedAmmo = cur;
            SetAmmoText(cur.ToString());
            return;
        }

        if (cachedAmmo >= 0) SetAmmoText(cachedAmmo.ToString());
    }

    private void SetAmmoText(string value)
    {
        if (value == lastShownAmmo) return;
        lastShownAmmo = value;
        ammoText.text = value;
    }

    private int GetActiveSlot()
    {
        if (weaponManager != null && weaponManager.weaponToSelect >= 0) return weaponManager.weaponToSelect;
        return -1;
    }

    private GameObject GetActiveWeaponObject()
    {
        if (weaponManager != null && weaponManager.weaponsInUse != null)
        {
            int idx = weaponManager.weaponToSelect;
            if (idx >= 0 && idx < weaponManager.weaponsInUse.Length && weaponManager.weaponsInUse[idx] != null)
                return weaponManager.weaponsInUse[idx];
        }

        Transform parent = null;
        if (playerDamage != null) parent = playerDamage.transform;
        else
        {
            GameObject p = GameObject.Find("Player");
            if (p != null) parent = p.transform;
        }
        if (parent == null) return null;

        Component[] comps = parent.GetComponentsInChildren<Component>(true);
        GameObject meleeCandidate = null;
        foreach (Component c in comps)
        {
            if (c == null || !c.gameObject.activeInHierarchy) continue;
            string tn = c.GetType().Name;
            if (tn == "WeaponScriptNEW" || tn == "WeaponScriptNEW1" || tn == "WeaponScript2" ||
                tn == "SniperScript" || tn == "ShotGunScriptNEW" || tn == "GrenadeScript" ||
                tn == "FlameScript" || tn == "FlamerScript")
                return c.gameObject;
            if ((tn == "MeleeScript" || tn == "MeleeScriptFire") && meleeCandidate == null)
                meleeCandidate = c.gameObject;
        }
        return meleeCandidate;
    }

    private static bool IsWeaponType(string tn)
    {
        return tn == "WeaponScriptNEW" || tn == "WeaponScriptNEW1" || tn == "WeaponScript2" ||
               tn == "SniperScript" || tn == "ShotGunScriptNEW" || tn == "GrenadeScript" ||
               tn == "MeleeScript" || tn == "MeleeScriptFire" ||
               tn == "FlameScript" || tn == "FlamerScript";
    }

    private Component GetWeaponBehaviour(GameObject go)
    {
        if (go == null) return null;

        foreach (Component m in go.GetComponents<Component>())
        {
            if (m != null && IsWeaponType(m.GetType().Name)) return m;
        }

        foreach (Component m in go.GetComponentsInChildren<Component>(true))
        {
            if (m != null && IsWeaponType(m.GetType().Name)) return m;
        }

        return null;
    }

    private bool IsNoLimits(int slot, string typeName)
    {
        if (NetworkClient.active) return true;
        try
        {
            switch (slot)
            {
                case 1: return PreviewLabs.PlayerPrefs.GetInt("w0", 0) == 1;
                case 2: return PreviewLabs.PlayerPrefs.GetInt("w1", 0) == 1;
                case 3: return PreviewLabs.PlayerPrefs.GetInt("w2", 0) == 1;
                case 4: return PreviewLabs.PlayerPrefs.GetInt("w3", 0) == 1;
                case 5: return PreviewLabs.PlayerPrefs.GetInt("w4", 0) == 1;
                case 6: return PreviewLabs.PlayerPrefs.GetInt("w5", 0) == 1;
                case 7: return PreviewLabs.PlayerPrefs.GetInt("w6", 0) == 1;
                case 8: return PreviewLabs.PlayerPrefs.GetInt("w7", 0) == 1;
                case 9: return PreviewLabs.PlayerPrefs.GetInt("w8", 0) == 1;
                case 10: return PreviewLabs.PlayerPrefs.GetInt("w9", 0) == 1;
            }

            if (typeName == "WeaponScriptNEW") return PreviewLabs.PlayerPrefs.GetInt("w0", 0) == 1;
            if (typeName == "WeaponScriptNEW1") return PreviewLabs.PlayerPrefs.GetInt("w1", 0) == 1;
            if (typeName == "ShotGunScriptNEW") return PreviewLabs.PlayerPrefs.GetInt("w2", 0) == 1;
            if (typeName == "SniperScript") return PreviewLabs.PlayerPrefs.GetInt("w3", 0) == 1;
            if (typeName == "WeaponScript2") return PreviewLabs.PlayerPrefs.GetInt("w4", 0) == 1;
            if (typeName == "GrenadeScript") return PreviewLabs.PlayerPrefs.GetInt("w5", 0) == 1;
            if (typeName == "FlamerScript" || typeName == "FlameScript") return PreviewLabs.PlayerPrefs.GetInt("w6", 0) == 1;
        }
        catch { }
        return false;
    }

    private bool TryGetCurrentAmmo(Component weapon, string typeName, out int ammo)
    {
        ammo = 0;
        if (weapon is WeaponScriptNEW gun)
        {
            ammo = Mathf.Max(0, gun.CurrentAmmo);
            return true;
        }
        if (weapon is SniperScript sniper)
        {
            ammo = Mathf.Max(0, sniper.CurrentAmmo);
            return true;
        }

        string live = ReadSpriteText(weapon);
        if (!string.IsNullOrEmpty(live))
        {
            Match m = DigitsRegex.Match(live);
            if (m.Success && int.TryParse(m.Value, out int parsed))
            {
                ammo = Mathf.Max(0, parsed);
                return true;
            }
        }

        if (item != null)
        {
            int? pool = null;
            if (typeName == "ShotGunScriptNEW") pool = ReadItemInt("a3") ?? ReadItemInt("a2") ?? ReadItemInt("a1");
            else if (typeName == "GrenadeScript") pool = ReadItemInt("a6") ?? ReadItemInt("a5");
            if (pool.HasValue)
            {
                ammo = Mathf.Max(0, pool.Value);
                return true;
            }
        }

        if (weapon != null)
        {
            int? local = ReadIntField(weapon, "bulletsLeft")
                      ?? ReadIntField(weapon, "currentAmmo")
                      ?? ReadIntField(weapon, "clipAmmo")
                      ?? ReadIntField(weapon, "ammo");
            if (local.HasValue)
            {
                ammo = Mathf.Max(0, local.Value);
                return true;
            }
        }

        return false;
    }

    private int? ReadItemInt(string fieldName)
    {
        if (item == null) return null;
        return ReadIntField(item, fieldName);
    }

    private static string ReadSpriteText(Component weapon)
    {
        if (weapon == null) return null;
        try
        {
            FieldInfo f = GetFieldCached(weapon.GetType(), "txt");
            if (f == null) return null;
            object sprite = f.GetValue(weapon);
            if (sprite == null) return null;
            PropertyInfo p = sprite.GetType().GetProperty("Text");
            return p?.GetValue(sprite, null) as string;
        }
        catch { return null; }
    }

    private string PrettyWeaponName(int slot, string rawName)
    {
        if (slot >= 0 && slot < SlotNames.Length) return SlotNames[slot];
        if (string.IsNullOrEmpty(rawName)) return string.Empty;

        string cleaned = LeadingDigitsRegex.Replace(rawName, string.Empty).Trim();
        if (string.IsNullOrEmpty(cleaned)) cleaned = rawName.Trim();

        if (WeaponNameOverrides.TryGetValue(rawName, out string overrideName)) return overrideName;
        if (WeaponNameOverrides.TryGetValue(cleaned, out overrideName)) return overrideName;

        string upper = cleaned.ToUpperInvariant();
        if (upper == "AXE") return "BASEBALL BAT";
        if (upper == "SNIPER") return "SNIPER RIFLE";
        return upper;
    }

    // ------------------------------------------------------------------
    // Kills
    // ------------------------------------------------------------------

    private void UpdateKills()
    {
        if (scoreManagerScript == null) return;
        try
        {
            int? cur = ReadIntField(scoreManagerScript, "currentCount");
            int? target = ReadIntField(scoreManagerScript, "pointsToNextRank");
            if (cur.HasValue) currentScore = cur.Value;
            if (target.HasValue) pointsToNextRank = target.Value;

            if (currentScore == lastShownKills && pointsToNextRank == lastShownTarget) return;
            lastShownKills = currentScore;
            lastShownTarget = pointsToNextRank;

            if (killsText != null) killsText.text = $"Kills: {currentScore} / {pointsToNextRank}";
        }
        catch { }
    }

    // ------------------------------------------------------------------
    // Win / Lose
    // ------------------------------------------------------------------

    private void CheckWinLoseConditions()
    {
        if (NetworkClient.active) return; // В мультиплеере смерть обрабатывается респавном в PlayerDamageNew

        if (isGameOver) return;

        if (currentHp <= 0)
        {
            TriggerGameOver(false);
        }
        else if (pointsToNextRank > 0 && currentScore >= pointsToNextRank && !winSequenceStarted)
        {
            winSequenceStarted = true;
            StartCoroutine(WinDelayCoroutine());
        }
    }

    private IEnumerator WinDelayCoroutine()
    {
        yield return new WaitForSecondsRealtime(WinDelaySeconds);
        TriggerGameOver(true);
    }

    private static string StarKey(int chap, int stg) => $"Level_{chap}Stage{stg}Stars";

    private void TriggerGameOver(bool isWin)
    {
        if (isGameOver) return;
        isGameOver = true;
        isPaused = false;
        FlushDirtyPrefs();

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);

        if (endStagePanel != null)
        {
            endStagePanel.SetActive(true);
            if (endSpringCoroutine != null) StopCoroutine(endSpringCoroutine);
            endSpringCoroutine = StartCoroutine(AnimateSpring(endStagePanel.transform));
        }

        CleanupStamps();

        if (isWin && stage > 0)
            UnlockNextLevel();

        UpdateHealthFromScript();

        if (isWin)
        {
            int killed = 0;
            if (scoreManagerScript != null)
            {
                int? k = ReadIntField(scoreManagerScript, "killedWhitemons");
                if (k.HasValue) killed = k.Value;
            }
            earnedStars = killed == 0 ? 3 : 1;
        }
        else earnedStars = 0;

        string starKey = StarKey(chapter, stage);
        int prevStars = PlayerPrefs.GetInt(starKey, 0);
        bool isFinalStage = (chapter == 11 && stage == 5);

        if (endTitleText != null)
        {
            if (isWin)
                endTitleText.text = isFinalStage ? "GAME COMPLETED!" : "STAGE CLEAR";
            else
                endTitleText.text = "MISSION FAILED";

            endTitleText.color = isWin ? starGold : hpRed;
        }

        if (starImages != null)
        {
            for (int i = 0; i < starImages.Length; i++)
            {
                if (starImages[i] == null) continue;
                bool earned = isWin && i < earnedStars;
                starImages[i].gameObject.SetActive(earned);
                if (earned) starImages[i].color = starGold;
            }
        }

        if (starsText != null)
        {
            starsText.text = (isWin && isFinalStage)
                ? $"{earnedStars} / 3 STARS\nAll 65 stages cleared. The WhiteMons are finally safe!"
                : $"{earnedStars} / 3 STARS";
        }

        if (isWin)
        {
            int goldEarned = 0;
            string reasonNote = string.Empty;

            if (earnedStars == 3 && prevStars != 3)
            {
                goldEarned += 10;
            }
            else if (earnedStars == 3)
            {
                reasonNote = "Already Earned";
            }
            else
            {
                string sceneName = SceneManager.GetActiveScene().name;
                bool isAnimalStage = sceneName.EndsWith("16") || sceneName.Equals("s115", StringComparison.OrdinalIgnoreCase);
                reasonNote = isAnimalStage ? "Animal Killed" : "Whitemon Killed";
            }

            bool gotFinalBonus = false;
            if (isFinalStage && PlayerPrefs.GetInt("FinalBonusClaimed", 0) == 0)
            {
                PlayerPrefs.SetInt("FinalBonusClaimed", 1);
                goldEarned += 100;
                gotFinalBonus = true;
            }

            if (goldEarned != 0)
            {
                AddGold(goldEarned);
                if (rewardText != null)
                {
                    rewardText.text = gotFinalBonus
                        ? $"+{goldEarned} GOLD (FINAL BONUS!)"
                        : $"+{goldEarned} GOLD";
                }
            }
            else if (rewardText != null)
            {
                rewardText.text = $"0 GOLD\n({reasonNote})";
            }

            SaveProgress(starKey, prevStars);
        }
        else if (rewardText != null)
        {
            rewardText.text = "TRY AGAIN";
        }

        if (nextStageButton != null) nextStageButton.gameObject.SetActive(isWin && !isFinalStage);
    }

    private void UnlockNextLevel()
    {
        int maxStageForLevel = (chapter == 11) ? 5 : 6;
        int nextStage = stage + 1;
        int nextChapter = chapter;
        if (nextStage > maxStageForLevel)
        {
            nextStage = 1;
            nextChapter = Mathf.Min(chapter + 1, 11);
        }

        int curMaxLvl = Mathf.Max(
            PlayerPrefs.GetInt("MaxUnlockedLevel", 1),
            PreviewLabs.PlayerPrefs.GetInt("MaxUnlockedLevel", 1));
        if (nextChapter > curMaxLvl)
        {
            PlayerPrefs.SetInt("MaxUnlockedLevel", nextChapter);
            try { PreviewLabs.PlayerPrefs.SetInt("MaxUnlockedLevel", nextChapter); } catch { }
        }

        string stgKey = $"Level_{nextChapter}_UnlockedStage";
        int curMaxStg = Mathf.Max(
            PlayerPrefs.GetInt(stgKey, 1),
            PreviewLabs.PlayerPrefs.GetInt(stgKey, 1));
        if (nextStage > curMaxStg)
        {
            PlayerPrefs.SetInt(stgKey, nextStage);
            try { PreviewLabs.PlayerPrefs.SetInt(stgKey, nextStage); } catch { }
        }

        PlayerPrefs.Save();
        try { PreviewLabs.PlayerPrefs.Flush(); } catch { }
    }

    private void AddGold(int amount)
    {
        try
        {
            int currentGold = ES2.Exists(SaveUrl) ? ES2.Load<int>(SaveUrl) : 0;
            ES2.Save(currentGold + amount, SaveUrl);
        }
        catch (Exception e)
        {
            Debug.LogWarning("AddGold failed: " + e.Message);
        }
    }

    private void SaveProgress(string starKey, int prevStars)
    {
        if (earnedStars > prevStars)
        {
            PlayerPrefs.SetInt(starKey, earnedStars);
            try { PreviewLabs.PlayerPrefs.SetInt(starKey, earnedStars); } catch { }
        }

        int maxStageForLevel = (chapter == 11) ? 5 : 6;
        if (stage < maxStageForLevel)
        {
            string nextStageKey = $"Level_{chapter}_UnlockedStage";
            if (stage + 1 > PlayerPrefs.GetInt(nextStageKey, 1))
            {
                PlayerPrefs.SetInt(nextStageKey, stage + 1);
                try { PreviewLabs.PlayerPrefs.SetInt(nextStageKey, stage + 1); } catch { }
            }
        }
        else if (chapter < 11)
        {
            if (chapter + 1 > PlayerPrefs.GetInt("MaxUnlockedLevel", 1))
            {
                PlayerPrefs.SetInt("MaxUnlockedLevel", chapter + 1);
                try { PreviewLabs.PlayerPrefs.SetInt("MaxUnlockedLevel", chapter + 1); } catch { }
            }
        }

        PlayerPrefs.Save();
        try { PreviewLabs.PlayerPrefs.Flush(); } catch { }
    }

    private void CleanupStamps()
    {
        GameObject[] all = FindAll<GameObject>(true);
        foreach (GameObject go in all)
        {
            if (go != null && go.name.StartsWith("Stamp"))
                Destroy(go);
        }
    }

    // ------------------------------------------------------------------
    // Pause / Scene
    // ------------------------------------------------------------------

    private void TogglePause()
    {
        if (isGameOver || PlayerDamageNew.IsLocalRespawning) return;

        bool isMultiplayer = NetworkClient.active || NetworkServer.active;
        isPaused = !isPaused;
        Time.timeScale = (!isMultiplayer && isPaused) ? 0f : 1f;
        AudioListener.pause = false;
        ApplyAudioVolumes();

        IsMultiplayerPaused = isMultiplayer && isPaused;

        if (isMultiplayer && NetworkClient.localPlayer != null)
        {
            GameObject localObj = NetworkClient.localPlayer.gameObject;
            MouseLook[] looks = localObj.GetComponentsInChildren<MouseLook>(true);
            for (int i = 0; i < looks.Length; i++)
                if (looks[i] != null) looks[i].enabled = !isPaused;
        }

        if (!isPaused)
            FlushDirtyPrefs();

        if (pauseMenuPanel != null)
        {
            if (pauseSpringCoroutine != null)
            {
                StopCoroutine(pauseSpringCoroutine);
                pauseSpringCoroutine = null;
            }

            if (isPaused)
            {
                pauseMenuPanel.SetActive(true);
                pauseSpringCoroutine = StartCoroutine(AnimateSpring(pauseMenuPanel.transform));
            }
            else
            {
                pauseMenuPanel.transform.localScale = Vector3.one;
                pauseMenuPanel.SetActive(false);
            }
        }
    }

    private void PrepareForSceneLoad()
    {
        FlushDirtyPrefs();
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    private void RestartLevel()
    {
        if (NetworkClient.active || NetworkServer.active) return;
        PrepareForSceneLoad();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void GoToMainMenu()
    {
        PrepareForSceneLoad();
        if (NetworkClient.active || NetworkServer.active)
        {
            MultiplayerMatchSpawner.LeaveMatchToMenu(MainMenuScene);
            return;
        }
        SceneManager.LoadScene(MainMenuScene);
    }

    private void GoToNextLevel()
    {
        PrepareForSceneLoad();
        SceneManager.LoadScene(GetNextSceneName(chapter, stage));
    }

    private string GetNextSceneName(int chap, int stg)
    {
        if (chap == 11 && stg >= 5) return MainMenuScene;
        if (stg < 6) return $"s{chap}{stg + 1}";
        if (chap < 11) return $"s{chap + 1}1";
        return MainMenuScene;
    }

    private void ParseSceneName(string sceneName)
    {
        if (sceneName.Equals("instruction", StringComparison.OrdinalIgnoreCase))
        {
            chapter = 1;
            stage = 0;
            return;
        }
        if (string.IsNullOrEmpty(sceneName) || !sceneName.StartsWith("s")) return;

        string numbers = sceneName.Substring(1);
        if (numbers.Length == 2 && int.TryParse(numbers[0].ToString(), out int c2) && int.TryParse(numbers[1].ToString(), out int s2))
        {
            chapter = c2;
            stage = s2;
        }
        else if (numbers.Length == 3 && int.TryParse(numbers.Substring(0, 2), out int c3) && int.TryParse(numbers[2].ToString(), out int s3))
        {
            chapter = c3;
            stage = s3;
        }
    }

    // ------------------------------------------------------------------
    // Audio
    // ------------------------------------------------------------------

    private void OnPauseSoundChanged(float val)
    {
        PlayerPrefs.SetFloat("SoundVolume", val);
        AudioListener.volume = val;
        int isOn = val > 0.01f ? 1 : 0;
        PlayerPrefs.SetInt("soundON", isOn);
        try { PreviewLabs.PlayerPrefs.SetInt("soundOn", isOn); } catch { }
        prefsDirty = true;

        SaveTool[] allSaveTools = FindAll<SaveTool>(true);
        for (int i = 0; i < allSaveTools.Length; i++)
        {
            if (allSaveTools[i] != null) allSaveTools[i].soundOn = isOn;
        }

        UpdateSoundLabel(val);
        UpdatePauseSoundIcon(val);
        ApplyAudioVolumes();
    }

    private void OnPauseMusicChanged(float val)
    {
        PlayerPrefs.SetFloat("MusicVolume", val);
        int isOn = val > 0.01f ? 1 : 0;
        PlayerPrefs.SetInt("musicON", isOn);
        try { PreviewLabs.PlayerPrefs.SetInt("musicOn", isOn); } catch { }
        prefsDirty = true;

        SaveTool[] allSaveTools = FindAll<SaveTool>(true);
        for (int i = 0; i < allSaveTools.Length; i++)
        {
            if (allSaveTools[i] != null) allSaveTools[i].musicOn = isOn;
        }

        UpdateMusicLabel(val);
        UpdatePauseMusicIcon(val);
        ApplyAudioVolumes();
    }

    private void OnPauseSensChanged(float val)
    {
        PortSettings.MouseSensitivity = val;
        prefsDirty = true;
        UpdateSensLabel(val);
    }

    private void FlushDirtyPrefs()
    {
        if (!prefsDirty) return;
        prefsDirty = false;
        PlayerPrefs.Save();
        try { PreviewLabs.PlayerPrefs.Flush(); } catch { }
    }

    private void UpdateSoundLabel(float val)
    {
        if (pauseSoundLabel != null) pauseSoundLabel.text = $"Sound Volume: {Mathf.RoundToInt(val * 100f)}%";
    }

    private void UpdateMusicLabel(float val)
    {
        if (pauseMusicLabel != null) pauseMusicLabel.text = $"Music Volume: {Mathf.RoundToInt(val * 100f)}%";
    }

    private void UpdateSensLabel(float val)
    {
        if (pauseSensLabel != null) pauseSensLabel.text = $"Sensitivity: {val:F1}";
    }

    private void UpdatePauseSoundIcon(float val)
    {
        if (pauseSoundIconImage == null || pauseSoundLevelSprites == null || pauseSoundLevelSprites.Length < 4) return;
        int idx = val <= 0.01f ? 0 : val <= 0.33f ? 1 : val <= 0.66f ? 2 : 3;
        pauseSoundIconImage.sprite = whitePauseSoundSprites[idx] ?? pauseSoundLevelSprites[idx];
    }

    private void UpdatePauseMusicIcon(float val)
    {
        if (pauseMusicIconImage == null || pauseMusicLevelSprites == null || pauseMusicLevelSprites.Length < 4) return;
        int idx = val <= 0.01f ? 0 : val <= 0.33f ? 1 : val <= 0.66f ? 2 : 3;
        pauseMusicIconImage.sprite = whitePauseMusicSprites[idx] ?? pauseMusicLevelSprites[idx];
    }

    private bool IsMusicSource(AudioSource src)
    {
        if (src == null) return false;
        if (src == sceneMusicSource) return true;

        string objName = src.gameObject != null ? src.gameObject.name.ToLower() : string.Empty;
        string clipName = src.clip != null ? src.clip.name.ToLower() : string.Empty;

        if (objName.Contains("player") || objName.Contains("foot") || objName.Contains("step") ||
            objName.Contains("flamer") || objName.Contains("weapon") || objName.Contains("one shot") ||
            clipName.Contains("step") || clipName.Contains("foot") || clipName.Contains("walk") ||
            clipName.Contains("run") || clipName.Contains("fire") || clipName.Contains("flame") ||
            clipName.Contains("shot") || clipName.Contains("reload") || clipName.Contains("empty"))
            return false;

        if (objName.Contains("bgm") || objName.Contains("music") || objName.Contains("soundtrack") ||
            clipName.Contains("bgm") || clipName.Contains("music") || clipName.Contains("theme") ||
            clipName.Contains("stage"))
            return true;

        if (src.loop && src.transform.root != null && src.transform.root.name != "Player")
            return true;

        return false;
    }

    private void RefreshAudioSourceCache()
    {
        cachedAudioSources = FindAll<AudioSource>(true);
        sceneMusicSource = null;
        foreach (AudioSource src in cachedAudioSources)
        {
            if (IsMusicSource(src))
            {
                sceneMusicSource = src;
                sceneMusicSource.ignoreListenerPause = true;
                break;
            }
        }
    }

    private void EnsureSceneMusic()
    {
        if (sceneMusicSource != null) return;

        AudioClip bgmClip = Resources.Load<AudioClip>("StageMusic");
        if (bgmClip == null)
        {
            foreach (AudioClip clip in Resources.FindObjectsOfTypeAll<AudioClip>())
            {
                if (clip != null && clip.length > 15f)
                {
                    string n = clip.name.ToLower();
                    if (n.Contains("music") || n.Contains("bgm") || n.Contains("theme") || n.Contains("stage"))
                    {
                        bgmClip = clip;
                        break;
                    }
                }
            }
        }

        if (bgmClip != null)
        {
            GameObject musicGo = new GameObject("StageMusicPlayer");
            sceneMusicSource = musicGo.AddComponent<AudioSource>();
            sceneMusicSource.clip = bgmClip;
            sceneMusicSource.loop = true;
            sceneMusicSource.playOnAwake = false;
            sceneMusicSource.ignoreListenerPause = true;
        }
    }

    private void ApplyAudioVolumes()
    {
        EnsureSceneMusic();

        float soundVol = PlayerPrefs.GetFloat("SoundVolume", 1f);
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);

        AudioListener.volume = soundVol;

        if (sceneMusicSource != null)
        {
            sceneMusicSource.ignoreListenerPause = true;
            sceneMusicSource.ignoreListenerVolume = true;
            sceneMusicSource.volume = musicVol;
            if (musicVol > 0.01f && !sceneMusicSource.isPlaying && sceneMusicSource.clip != null)
                sceneMusicSource.Play();
            else if (musicVol <= 0.01f && sceneMusicSource.isPlaying)
                sceneMusicSource.Stop();
        }
    }

    private void SyncLiveOneShotAudio()
    {
        float soundVol = PlayerPrefs.GetFloat("SoundVolume", 1f);
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);

        AudioSource[] liveSources = FindAll<AudioSource>(false);
        for (int i = 0; i < liveSources.Length; i++)
        {
            AudioSource src = liveSources[i];
            if (src == null) continue;

            if (IsMusicSource(src))
            {
                src.ignoreListenerPause = true;
                if (!Mathf.Approximately(src.volume, musicVol))
                    src.volume = musicVol;
            }
            else
            {
                if (!Mathf.Approximately(src.volume, soundVol))
                    src.volume = soundVol;
            }
        }
    }

    // ------------------------------------------------------------------
    // Animation / Sprites
    // ------------------------------------------------------------------

    private IEnumerator AnimateSpring(Transform target)
    {
        target.gameObject.SetActive(true);
        target.localScale = Vector3.zero;
        float elapsed = 0f;

        while (elapsed < SpringDuration && target != null)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / SpringDuration);
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float scale = 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
            target.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }
        if (target != null)
            target.localScale = Vector3.one;
    }

    private static Sprite MakeSpriteWhite(Sprite original)
    {
        if (original == null) return null;
        if (WhiteSpriteCache.TryGetValue(original, out Sprite cached) && cached != null)
            return cached;

        Texture2D src = original.texture;
        if (src == null || !src.isReadable)
        {
            WhiteSpriteCache[original] = original;
            return original;
        }

        Rect r = original.rect;
        int x0 = Mathf.RoundToInt(r.x);
        int y0 = Mathf.RoundToInt(r.y);
        int w = Mathf.RoundToInt(r.width);
        int h = Mathf.RoundToInt(r.height);
        if (w <= 0 || h <= 0)
        {
            WhiteSpriteCache[original] = original;
            return original;
        }

        Color[] pixels = src.GetPixels(x0, y0, w, h);
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color(1f, 1f, 1f, pixels[i].a);

        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            filterMode = src.filterMode,
            wrapMode = src.wrapMode,
            name = src.name + "_White"
        };
        tex.SetPixels(pixels);
        tex.Apply();

        Sprite white = Sprite.Create(
            tex,
            new Rect(0f, 0f, w, h),
            new Vector2(0.5f, 0.5f),
            original.pixelsPerUnit,
            0,
            SpriteMeshType.FullRect);
        white.name = original.name + "_White";
        WhiteSpriteCache[original] = white;
        return white;
    }

    // ------------------------------------------------------------------
    // Mobile UI
    // ------------------------------------------------------------------

    private void BoostMobileTouchTargets()
    {
        Selectable[] controls =
        {
            pauseHudButton, resumeButton, restartButton, pauseMainMenuButton,
            nextStageButton, retryStageButton, endMainMenuButton
        };

        foreach (Selectable ctrl in controls)
        {
            if (ctrl == null) continue;
            if (ctrl.transform.Find("TouchHitbox") != null) continue;

            GameObject hitGo = new GameObject("TouchHitbox", typeof(RectTransform), typeof(Image));
            hitGo.transform.SetParent(ctrl.transform, false);

            RectTransform rt = hitGo.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(-18f, -14f);
            rt.offsetMax = new Vector2(18f, 14f);

            Image img = hitGo.GetComponent<Image>();
            img.color = new Color(0f, 0f, 0f, 0f);
            img.raycastTarget = true;
        }
    }

    // ------------------------------------------------------------------
    // Reflection helpers (кэшированные)
    // ------------------------------------------------------------------

    private static FieldInfo GetFieldCached(Type t, string name)
    {
        if (t == null) return null;
        if (FieldCache.TryGetValue(t, out var map) && map.TryGetValue(name, out var fi))
            return fi;

        if (!FieldCache.TryGetValue(t, out map))
        {
            map = new Dictionary<string, FieldInfo>();
            FieldCache[t] = map;
        }

        fi = t.GetField(name, Flags);
        map[name] = fi;
        return fi;
    }

    private static int? ReadIntField(object obj, string name)
    {
        if (obj == null) return null;
        try
        {
            FieldInfo f = GetFieldCached(obj.GetType(), name);
            if (f == null) return null;
            object v = f.GetValue(obj);
            if (v == null) return null;
            return Convert.ToInt32(v);
        }
        catch { return null; }
    }

    // ------------------------------------------------------------------
    // Unity API compatibility
    // ------------------------------------------------------------------

    private static T[] FindAll<T>(bool includeInactive) where T : UnityEngine.Object
    {
#if UNITY_2022_2_OR_NEWER
        return UnityEngine.Object.FindObjectsByType<T>(
            includeInactive ? FindObjectsInactive.Include : FindObjectsInactive.Exclude,
            FindObjectsSortMode.None);
#else
        return UnityEngine.Object.FindObjectsOfType<T>(includeInactive);
#endif
    }

    private static T FindFirst<T>() where T : UnityEngine.Object
    {
#if UNITY_2023_1_OR_NEWER
        return UnityEngine.Object.FindFirstObjectByType<T>();
#else
        return UnityEngine.Object.FindObjectOfType<T>();
#endif
    }
}