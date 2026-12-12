// GameHUDController.cs
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameHUDController : MonoBehaviour
{
    private const string SaveUrl = "file.es?encrypt=true&password=enMoney";
    private const string MainMenuScene = "TotalMenu1add11";
    private const BindingFlags Flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic;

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

    private int maxHp = 300;
    private int currentHp = 300;
    private bool isPaused;
    private bool isGameOver;
    private bool hpSynced;
    private bool winSequenceStarted = false;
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
    private static readonly Dictionary<Sprite, Sprite> whiteSpriteCache = new Dictionary<Sprite, Sprite>();
    private Sprite[] whitePauseSoundSprites = new Sprite[4];
    private Sprite[] whitePauseMusicSprites = new Sprite[4];

    // GameHUDController.cs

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
            if (t.GetField("hitPoints", Flags) != null ||
                t.GetField("hp", Flags) != null ||
                t.GetField("health", Flags) != null)
            {
                playerScript = comp;
                break;
            }
        }
    }
    GameObject itemObj = GameObject.Find("02ItemStatus");
    if (itemObj != null) item = itemObj.GetComponent<itemStatus>();
    GameObject scoreObj = GameObject.Find("ScoreManager");
    if (scoreObj != null) scoreManagerScript = scoreObj.GetComponent<MonoBehaviour>();
    weaponManager = FindObjectOfType<WeaponManager>();
    ParseSceneName(SceneManager.GetActiveScene().name);
}

private static Material goodSkyCache;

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


private void Start()
{

    CanvasScaler scaler = GetComponent<CanvasScaler>();
    if (scaler != null && !Application.isMobilePlatform)
    {
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 1f;
    }

        Transform mobileLayer = transform.Find("MobileControlsLayer");
    if (mobileLayer != null)
    {
        bool showMobile = MobileInputBridge.IsMobileUIActive;
        mobileLayer.gameObject.SetActive(showMobile);
        if (showMobile && mobileLayer.GetComponent<MobileControlsUI>() == null)
            mobileLayer.gameObject.AddComponent<MobileControlsUI>();
    }

    EnsureValidSkybox();
    Camera[] allCams = FindObjectsOfType<Camera>(true);
    foreach (Camera cam in allCams)
    {
        if (cam != null && !cam.name.Contains("Weapon") && !cam.name.Contains("UI"))
            cam.clearFlags = CameraClearFlags.Skybox;
    }

    if (pauseSoundLevelSprites != null && pauseSoundLevelSprites.Length >= 4)
    {
        for (int i = 0; i < 4; i++) whitePauseSoundSprites[i] = MakeSpriteWhite(pauseSoundLevelSprites[i]);
    }
    if (pauseMusicLevelSprites != null && pauseMusicLevelSprites.Length >= 4)
    {
        for (int i = 0; i < 4; i++) whitePauseMusicSprites[i] = MakeSpriteWhite(pauseMusicLevelSprites[i]);
    }
    int startHp = 300;
    if (playerDamage != null) startHp = playerDamage.hitPoints;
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
                default: startHp = 300; break;
            }
        }
        catch { startHp = 300; }
    }
    maxHp = Mathf.Max(1, startHp);
    currentHp = maxHp;
    if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
    if (endStagePanel != null) endStagePanel.SetActive(false);
    if (pauseHudButton != null) pauseHudButton.onClick.AddListener(TogglePause);
    if (resumeButton != null) resumeButton.onClick.AddListener(TogglePause);
    if (restartButton != null) restartButton.onClick.AddListener(RestartLevel);
    if (pauseMainMenuButton != null) pauseMainMenuButton.onClick.AddListener(GoToMainMenu);
    if (retryStageButton != null) retryStageButton.onClick.AddListener(RestartLevel);
    if (endMainMenuButton != null) endMainMenuButton.onClick.AddListener(GoToMainMenu);
    if (nextStageButton != null) nextStageButton.onClick.AddListener(GoToNextLevel);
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
        BoostMobileTouchTargets();
    UpdateHealthFromScript();
    UpdateHealthUI();
    ApplyAudioVolumes();


}

    private void Update()
    {
        if (!hpSynced)
        {
            if (playerDamage != null)
            {
                maxHp = Mathf.Max(1, playerDamage.hitPoints);
                currentHp = maxHp;
            }
            hpSynced = true;
        }
        if (Input.GetKeyDown(KeyCode.Escape) && !isGameOver)
        {
            TogglePause();
            return;
        }
                        if (isGameOver)
        {
                    foreach (GameObject go in FindObjectsOfType<GameObject>())
        {
            if (go != null && go.name.StartsWith("Stamp"))
                Destroy(go);
        }
        }
        if (isPaused) return;

        UpdateHealthFromScript();
        UpdateWeaponAndAmmo();
        UpdateKills();
        CheckWinLoseConditions();

                float sv = PlayerPrefs.GetFloat("SoundVolume", 1f);
        if (sv < 0.99f)
        {
            foreach (AudioSource a in FindObjectsOfType<AudioSource>())
            {
                if (a != null && a.gameObject.name == "One shot audio")
                    a.volume = sv * 0.7f;

               if (killsText != null && killsText.text.Contains("/"))
        {
            string[] parts = killsText.text.Replace("Kills:", "").Trim().Split('/');
            if (parts.Length == 2 && int.TryParse(parts[0].Trim(), out int curK) && int.TryParse(parts[1].Trim(), out int maxK) && maxK > 0 && curK >= maxK)
            {
                foreach (GameObject go in FindObjectsOfType<GameObject>())
                {
                    if (go != null && go.name.StartsWith("Stamp"))
                        Destroy(go);
                }
            }
        }

        {
            foreach (GameObject go in FindObjectsOfType<GameObject>())
            {
                if (go != null && go.name.StartsWith("Stamp"))
                    Destroy(go);
            }
        }
            }
        }
    }


            private void LateUpdate()
    {
        if (isPaused || isGameOver || Application.isMobilePlatform || Input.touchCount > 0)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        {
                    foreach (GameObject go in FindObjectsOfType<GameObject>())
        {
            if (go != null && go.name.StartsWith("Stamp"))
                Destroy(go);
        }

        }
        }
    }

        private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && !isPaused && !isGameOver)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }






        private void OnDisable()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }


    private void UpdateHealthFromScript()
    {
        if (playerDamage != null)
        {
            int hp = playerDamage.hitPoints;
            if (hp > maxHp) maxHp = hp;
            if (maxHp <= 0) maxHp = 300;
            currentHp = Mathf.Clamp(hp, 0, maxHp);
            UpdateHealthUI();
            return;
        }
        if (playerScript == null) return;
        try
        {
            int? hp = ReadIntField(playerScript, playerScript.GetType(), Flags, "hitPoints")
                ?? ReadIntField(playerScript, playerScript.GetType(), Flags, "hp")
                ?? ReadIntField(playerScript, playerScript.GetType(), Flags, "health");
            if (!hp.HasValue) return;
            if (hp.Value > maxHp) maxHp = hp.Value;
            if (maxHp <= 0) maxHp = 300;
            currentHp = Mathf.Clamp(hp.Value, 0, maxHp);
            UpdateHealthUI();
        }
        catch { }
    }

    private void UpdateHealthUI()
    {
        float ratio = maxHp > 0 ? (float)currentHp / maxHp : 0f;
        if (healthFillRect != null) healthFillRect.localScale = new Vector3(Mathf.Clamp01(ratio), 1f, 1f);
        if (healthFillImage != null) healthFillImage.color = ratio > 0.3f ? hpGreen : hpRed;
        if (healthText != null) healthText.text = $"HP: {currentHp} / {maxHp}";
    }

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
            if (weaponNameText != null) weaponNameText.text = prettyName;
        }
        else if (weaponNameText != null && string.IsNullOrEmpty(cachedWeaponName))
        {
            weaponNameText.text = "UNARMED";
        }
        if (ammoText == null) return;
        bool isMelee = slot == 0 || slot >= 8 ||
                       typeName == "MeleeScript" || typeName == "MeleeScriptFire";
        if (isMelee)
        {
            cachedAmmo = -1;
            ammoText.text = "MELEE";
            return;
        }
        if (IsNoLimits(slot, typeName))
        {
            cachedAmmo = -1;
            ammoText.text = "inf";
            return;
        }
        if (TryGetCurrentAmmo(weapon, typeName, out int cur))
        {
            cachedAmmo = cur;
            ammoText.text = cur.ToString();
            return;
        }
        if (cachedAmmo >= 0) ammoText.text = cachedAmmo.ToString();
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
        if (tn == "WeaponScriptNEW" || tn == "WeaponScriptNEW1" || tn == "SniperScript" || tn == "ShotGunScriptNEW" || tn == "GrenadeScript")
            return c.gameObject;
        if ((tn == "MeleeScript" || tn == "MeleeScriptFire") && meleeCandidate == null)
            meleeCandidate = c.gameObject;
    }
    return meleeCandidate;
}

    private static bool IsWeaponType(string tn)
    {
        return tn == "WeaponScriptNEW" || tn == "WeaponScriptNEW1" || tn == "SniperScript" || tn == "ShotGunScriptNEW" ||
               tn == "GrenadeScript" || tn == "MeleeScript" || tn == "MeleeScriptFire" ||
               tn == "FlameScript" || tn == "FlamerScript";
    }

    private Component GetWeaponBehaviour(GameObject go)
    {
        if (go == null) return null;
        foreach (var m in go.GetComponents<MonoBehaviour>())
        {
            if (m != null && IsWeaponType(m.GetType().Name)) return m;
        }
        foreach (var m in go.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (m != null && IsWeaponType(m.GetType().Name)) return m;
        }
        return null;
    }

    private bool IsNoLimits(int slot, string typeName)
    {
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
            Type t = weapon.GetType();
            int? local = ReadIntField(weapon, t, Flags, "bulletsLeft")
                ?? ReadIntField(weapon, t, Flags, "currentAmmo")
                ?? ReadIntField(weapon, t, Flags, "clipAmmo")
                ?? ReadIntField(weapon, t, Flags, "ammo");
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
        return ReadIntField(item, item.GetType(), Flags, fieldName);
    }

    private static string ReadSpriteText(Component weapon)
    {
        if (weapon == null) return null;
        try
        {
            FieldInfo f = weapon.GetType().GetField("txt", Flags);
            if (f == null) return null;
            object sprite = f.GetValue(weapon);
            if (sprite == null) return null;
            PropertyInfo p = sprite.GetType().GetProperty("Text");
            if (p == null) return null;
            return p.GetValue(sprite, null) as string;
        }
        catch { return null; }
    }

    private static int? ReadIntField(object obj, Type t, BindingFlags flags, string name)
    {
        try
        {
            if (obj == null || t == null) return null;
            FieldInfo f = t.GetField(name, flags);
            if (f == null) return null;
            object v = f.GetValue(obj);
            if (v == null) return null;
            return Convert.ToInt32(v);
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

    private void UpdateKills()
    {
        if (scoreManagerScript == null) return;
        try
        {
            Type t = scoreManagerScript.GetType();
            int? cur = ReadIntField(scoreManagerScript, t, Flags, "currentCount");
            int? target = ReadIntField(scoreManagerScript, t, Flags, "pointsToNextRank");
            if (cur.HasValue) currentScore = cur.Value;
            if (target.HasValue) pointsToNextRank = target.Value;
            if (killsText != null) killsText.text = $"Kills: {currentScore} / {pointsToNextRank}";
        }
        catch { }
    }

    private void CheckWinLoseConditions()
    {
        if (isGameOver) return;
        if (currentHp <= 0)
        {
            TriggerGameOver(false);
        }
        else if (currentScore >= pointsToNextRank && !winSequenceStarted)
        {
            winSequenceStarted = true;
            StartCoroutine(WinDelayCoroutine());
        }
    }

    private IEnumerator WinDelayCoroutine()
    {
        yield return new WaitForSecondsRealtime(2.0f);
        TriggerGameOver(true);
    }

    private static string StarKey(int chap, int stg)
    {
        return $"Level_{chap}Stage{stg}Stars";
    }

    private void TriggerGameOver(bool isWin)
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (endStagePanel != null)
        {
            endStagePanel.SetActive(true);
            StartCoroutine(AnimateSpring(endStagePanel.transform));
        }

                        foreach (GameObject go in FindObjectsOfType<GameObject>())
        {
            if (go != null && go.name.StartsWith("Stamp"))
                Destroy(go);
        }
                if (isWin && stage > 0)
        {
            int nextStage = stage + 1;
            int nextChapter = chapter;
            if (nextStage > 6)
            {
                nextStage = 1;
                nextChapter = Mathf.Min(chapter + 1, 11);
            }

            int curMaxLvl = Mathf.Max(PlayerPrefs.GetInt("MaxUnlockedLevel", 1), PreviewLabs.PlayerPrefs.GetInt("MaxUnlockedLevel", 1));
            if (nextChapter > curMaxLvl)
            {
                PlayerPrefs.SetInt("MaxUnlockedLevel", nextChapter);
                PreviewLabs.PlayerPrefs.SetInt("MaxUnlockedLevel", nextChapter);
            }

            string stgKey = $"Level_{nextChapter}_UnlockedStage";
            int curMaxStg = Mathf.Max(PlayerPrefs.GetInt(stgKey, 1), PreviewLabs.PlayerPrefs.GetInt(stgKey, 1));
            if (nextStage > curMaxStg)
            {
                PlayerPrefs.SetInt(stgKey, nextStage);
                PreviewLabs.PlayerPrefs.SetInt(stgKey, nextStage);
            }

            PlayerPrefs.Save();
            try { PreviewLabs.PlayerPrefs.Flush(); } catch { }
        }





        UpdateHealthFromScript();
        if (isWin)
        {
            int killed = 0;
            if (scoreManagerScript != null)
            {
                int? k = ReadIntField(scoreManagerScript, scoreManagerScript.GetType(), Flags, "killedWhitemons");
                if (k.HasValue) killed = k.Value;
            }
            if (killed == 0) earnedStars = 3;
            else earnedStars = 1;
        }
        else earnedStars = 0;
        string starKey = StarKey(chapter, stage);
        int prevStars = PlayerPrefs.GetInt(starKey, 0);
        if (endTitleText != null)
        {
            endTitleText.text = isWin ? "STAGE CLEAR" : "MISSION FAILED";
            endTitleText.color = isWin ? starGold : hpRed;
        }
        if (starImages != null)
        {
            for (int i = 0; i < starImages.Length; i++)
            {
                if (starImages[i] == null) continue;
                bool earned = isWin && i < earnedStars;
                starImages[i].gameObject.SetActive(earned);
                if (earned) starImages[i].color = new Color(1f, 0.82f, 0.4f, 1f);
            }
        }
        if (starsText != null) starsText.text = $"{earnedStars} / 3 STARS";
        if (isWin)
        {
            if (earnedStars == 3 && prevStars < 3)
            {
                if (rewardText != null) rewardText.text = "+10 GOLD";
                AddGold(10);
            }
            else if (earnedStars == 3)
            {
                if (rewardText != null) rewardText.text = "0 GOLD (Already Earned)";
            }
            else
            {
                if (rewardText != null)
                {
                    string sceneName = SceneManager.GetActiveScene().name;
                    if (sceneName.EndsWith("16"))
                        rewardText.text = "0 GOLD\n(Animal Killed)";
                    else
                        rewardText.text = "0 GOLD\n(Whitemon Killed)";
                }
            }
            SaveProgress(starKey, prevStars);
        }
        else if (rewardText != null) rewardText.text = "TRY AGAIN";
        if (nextStageButton != null) nextStageButton.gameObject.SetActive(isWin);
    }

    private void AddGold(int amount)
    {
        try
        {
            int currentGold = ES2.Exists(SaveUrl) ? ES2.Load<int>(SaveUrl) : 0;
            ES2.Save(currentGold + amount, SaveUrl);
        }
        catch (Exception e) { Debug.LogWarning("AddGold failed: " + e.Message); }
    }

    private void SaveProgress(string starKey, int prevStars)
    {
        if (earnedStars > prevStars) PlayerPrefs.SetInt(starKey, earnedStars);
        if (stage < 6)
        {
            string nextStageKey = $"Level{chapter}_UnlockedStage";
            if (stage + 1 > PlayerPrefs.GetInt(nextStageKey, 1)) PlayerPrefs.SetInt(nextStageKey, stage + 1);
        }
        else if (chapter < 11)
        {
            if (chapter + 1 > PlayerPrefs.GetInt("MaxUnlockedLevel", 1))
                PlayerPrefs.SetInt("MaxUnlockedLevel", chapter + 1);
        }
        PlayerPrefs.Save();
    }

                private void TogglePause()
    {
        if (isGameOver) return;
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        ApplyAudioVolumes();
        AudioListener.pause = isPaused;
        if (pauseMenuPanel != null)
        {
            if (isPaused)
            {
                pauseMenuPanel.SetActive(true);
                StartCoroutine(AnimateSpring(pauseMenuPanel.transform));
            }
            else
            {
                pauseMenuPanel.SetActive(false);
            }
        }
    }



    private void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(MainMenuScene);
    }

    private void GoToNextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(GetNextSceneName(chapter, stage));
    }

    private string GetNextSceneName(int chap, int stg)
    {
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

        if (string.IsNullOrEmpty(sceneName)) return;
        if (!sceneName.StartsWith("s")) return;
        string numbers = sceneName.Substring(1);
        if (numbers.Length == 2)
        {
            chapter = int.Parse(numbers[0].ToString());
            stage = int.Parse(numbers[1].ToString());
        }
        else if (numbers.Length == 3)
        {
            chapter = int.Parse(numbers.Substring(0, 2));
            stage = int.Parse(numbers[2].ToString());
        }
    }


            private void OnPauseSoundChanged(float val)
    {
        PlayerPrefs.SetFloat("SoundVolume", val);
        PlayerPrefs.SetInt("soundON", val > 0.01f ? 1 : 0);
        try { PreviewLabs.PlayerPrefs.SetInt("soundOn", val > 0.01f ? 0 : 1); PreviewLabs.PlayerPrefs.Flush(); } catch { }
        SaveTool st = FindObjectOfType<SaveTool>();
        if (st != null) st.soundOn = val > 0.01f ? 0 : 1;
        PlayerPrefs.Save();
        UpdateSoundLabel(val);
        UpdatePauseSoundIcon(val);
        ApplyAudioVolumes();
    }


    private void OnPauseMusicChanged(float val)
    {
        PlayerPrefs.SetFloat("MusicVolume", val);
        PlayerPrefs.SetInt("musicON", val > 0.01f ? 1 : 0);
        try { PreviewLabs.PlayerPrefs.SetInt("musicOn", val > 0.01f ? 0 : 1); PreviewLabs.PlayerPrefs.Flush(); } catch { }
        PlayerPrefs.Save();
        UpdateMusicLabel(val);
        UpdatePauseMusicIcon(val);
        ApplyAudioVolumes();
    }


    private void OnPauseSensChanged(float val)
    {
        PortSettings.MouseSensitivity = val;
        PlayerPrefs.Save();
        UpdateSensLabel(val);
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
        if (val <= 0.01f) pauseSoundIconImage.sprite = whitePauseSoundSprites[0] ?? pauseSoundLevelSprites[0];
        else if (val <= 0.33f) pauseSoundIconImage.sprite = whitePauseSoundSprites[1] ?? pauseSoundLevelSprites[1];
        else if (val <= 0.66f) pauseSoundIconImage.sprite = whitePauseSoundSprites[2] ?? pauseSoundLevelSprites[2];
        else pauseSoundIconImage.sprite = whitePauseSoundSprites[3] ?? pauseSoundLevelSprites[3];
    }

    private void UpdatePauseMusicIcon(float val)
    {
        if (pauseMusicIconImage == null || pauseMusicLevelSprites == null || pauseMusicLevelSprites.Length < 4) return;
        if (val <= 0.01f) pauseMusicIconImage.sprite = whitePauseMusicSprites[0] ?? pauseMusicLevelSprites[0];
        else if (val <= 0.33f) pauseMusicIconImage.sprite = whitePauseMusicSprites[1] ?? pauseMusicLevelSprites[1];
        else if (val <= 0.66f) pauseMusicIconImage.sprite = whitePauseMusicSprites[2] ?? pauseMusicLevelSprites[2];
        else pauseMusicIconImage.sprite = whitePauseMusicSprites[3] ?? pauseMusicLevelSprites[3];
    }

        private bool IsMusicSource(AudioSource src)
    {
        if (src == null) return false;
        string objName = src.gameObject != null ? src.gameObject.name.ToLower() : string.Empty;
        string clipName = src.clip != null ? src.clip.name.ToLower() : string.Empty;

        // Исключаем шаги, оружие и эффекты, даже если у них стоит loop = true
        if (objName.Contains("player") || objName.Contains("foot") || objName.Contains("step") ||
            objName.Contains("flamer") || objName.Contains("weapon") ||
            clipName.Contains("step") || clipName.Contains("foot") || clipName.Contains("walk") ||
            clipName.Contains("run") || clipName.Contains("fire") || clipName.Contains("flame"))
            return false;

        if (objName.Contains("bgm") || objName.Contains("music") || objName.Contains("soundtrack") ||
            clipName.Contains("bgm") || clipName.Contains("music") || clipName.Contains("theme"))
            return true;

        // Если источник зациклен и висит на камере или отдельном менеджере без игрока — это музыка
        if (src.loop && src.transform.root != null && src.transform.root.name != "Player")
            return true;

        return false;
    }

        private AudioSource sceneMusicSource;

            private void EnsureSceneMusic()
    {
        if (sceneMusicSource != null) return;
        foreach (AudioSource src in FindObjectsOfType<AudioSource>(true))
        {
            if (IsMusicSource(src))
            {
                sceneMusicSource = src;
                break;
            }
        }
        if (sceneMusicSource == null)
        {
            AudioClip bgmClip = Resources.Load<AudioClip>("StageMusic");
            if (bgmClip != null)
            {
                GameObject musicGo = new GameObject("StageMusicPlayer");
                sceneMusicSource = musicGo.AddComponent<AudioSource>();
                sceneMusicSource.clip = bgmClip;
                sceneMusicSource.loop = true;
                sceneMusicSource.playOnAwake = false;
            }
        }
    }



    private void ApplyAudioVolumes()
    {
        EnsureSceneMusic();
        float soundVol = PlayerPrefs.GetFloat("SoundVolume", 1f);
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        AudioListener.volume = 1f;

        AudioSource[] allSources = FindObjectsOfType<AudioSource>(true);
                foreach (AudioSource src in allSources)
        {
            if (src == null) continue;
            bool isMusic = (src == sceneMusicSource) || IsMusicSource(src);
            src.ignoreListenerPause = isMusic;
            src.volume = isMusic ? musicVol : soundVol;
            if (!isPaused) src.UnPause();
        }


        if (sceneMusicSource != null)
        {
            if (musicVol > 0.01f && !sceneMusicSource.isPlaying && sceneMusicSource.clip != null)
                sceneMusicSource.Play();
            else if (musicVol <= 0.01f && sceneMusicSource.isPlaying)
                sceneMusicSource.Stop();
        }
    }



    private IEnumerator AnimateSpring(Transform target)
    {
        target.gameObject.SetActive(true);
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

    private static Sprite MakeSpriteWhite(Sprite original)
    {
        if (original == null) return null;
        if (whiteSpriteCache.TryGetValue(original, out Sprite cached) && cached != null)
            return cached;
        Texture2D src = original.texture;
        if (src == null || !src.isReadable)
        {
            whiteSpriteCache[original] = original;
            return original;
        }
        Rect r = original.rect;
        int x0 = Mathf.RoundToInt(r.x);
        int y0 = Mathf.RoundToInt(r.y);
        int w = Mathf.RoundToInt(r.width);
        int h = Mathf.RoundToInt(r.height);
        if (w <= 0 || h <= 0)
        {
            whiteSpriteCache[original] = original;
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
        whiteSpriteCache[original] = white;
        return white;
    }
        private void BoostMobileTouchTargets()
    {
        Selectable[] controls = { pauseHudButton, resumeButton, restartButton, pauseMainMenuButton,
                                  nextStageButton, retryStageButton, endMainMenuButton,
                                  pauseSoundSlider, pauseMusicSlider, pauseSensSlider };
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

}