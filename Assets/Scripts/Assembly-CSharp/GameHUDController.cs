using System;
using System.Collections;
using System.Collections.Generic;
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

    private void Awake()
    {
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
        if (Input.GetKeyDown(KeyCode.Escape) && !isGameOver)
        {
            TogglePause();
            return;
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
        if (isGameOver) return;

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