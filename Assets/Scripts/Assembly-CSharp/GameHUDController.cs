// ============================================================
// GameHUDController.cs — Finding Blue Remaster (Unity 2022.3 LTS)
// ============================================================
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

    // --- Внутреннее состояние ---
    private int maxHp = 300;
    private int currentHp = 300;
    private bool isPaused;
    private bool isGameOver;
    private bool hpSynced;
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
    private readonly Color starGold = new Color(1f, 0.82f, 0.4f, 1f); // #FFD166
    private static readonly Regex LeadingDigitsRegex = new Regex(@"^\d+", RegexOptions.Compiled);
    private static readonly Regex DigitsRegex = new Regex(@"\d+", RegexOptions.Compiled);

    // Имена стволов по слотам WeaponManager.weaponToSelect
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

    private void Awake()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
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

    private void Start()
    {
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
        }
        if (pauseMusicSlider != null)
        {
            pauseMusicSlider.minValue = 0f;
            pauseMusicSlider.maxValue = 1f;
            pauseMusicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
            pauseMusicSlider.onValueChanged.AddListener(OnPauseMusicChanged);
            UpdateMusicLabel(pauseMusicSlider.value);
        }
        if (pauseSensSlider != null)
        {
            pauseSensSlider.minValue = 0.5f;
            pauseSensSlider.maxValue = 6.0f;
            float sens = PortSettings.MouseSensitivity;
            if (sens <= 0.01f) sens = 2.5f;
            pauseSensSlider.value = Mathf.Clamp(sens, 0.5f, 6.0f);
            pauseSensSlider.onValueChanged.AddListener(OnPauseSensChanged);
            UpdateSensLabel(pauseSensSlider.value);
        }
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

        if (!isPaused && !isGameOver)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (Input.GetKeyDown(KeyCode.Escape) && !isGameOver)
        {
            TogglePause();
            return;
        }
        if (isPaused || isGameOver) return;
        UpdateHealthFromScript();
        UpdateWeaponAndAmmo();
        UpdateKills();
        CheckWinLoseConditions();
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // ---------------- HP ----------------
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

    // ---------------- Оружие и патроны ----------------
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
        // "inf" только для реально бесконечных стволов или купленного No Limits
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
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) parent = p.transform;
        }
        if (parent == null) return null;
        Component[] comps = parent.GetComponentsInChildren<Component>(true);
        GameObject meleeCandidate = null;
        foreach (Component c in comps)
        {
            if (c == null || !c.gameObject.activeInHierarchy) continue;
            string tn = c.GetType().Name;
            if (tn == "WeaponScriptNEW" || tn == "SniperScript" || tn == "ShotGunScriptNEW" || tn == "GrenadeScript")
                return c.gameObject;
            if ((tn == "MeleeScript" || tn == "MeleeScriptFire") && meleeCandidate == null)
                meleeCandidate = c.gameObject;
        }
        return meleeCandidate;
    }

    private static bool IsWeaponType(string tn)
    {
        return tn == "WeaponScriptNEW" || tn == "SniperScript" || tn == "ShotGunScriptNEW" ||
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

    // Реальный флаг No Limits конкретного ствола (itemStatus.weaponN / PreviewLabs)
    private bool IsNoLimits(int slot, string typeName)
    {
        if (slot >= 7) return true; // огнемёт и мечи бесконечны по своей природе
        int idx = slot - 1;
        if (idx < 0)
        {
            if (typeName == "SniperScript") idx = 3;
            else if (typeName == "WeaponScriptNEW") idx = 0;
            else return false;
        }
        if (item != null)
        {
            switch (idx)
            {
                case 0: if (item.weapon0 == 1) return true; break;
                case 1: if (item.weapon1 == 1) return true; break;
                case 2: if (item.weapon2 == 1) return true; break;
                case 3: if (item.weapon3 == 1) return true; break;
                case 4: if (item.weapon4 == 1) return true; break;
                case 5: if (item.weapon5 == 1) return true; break;
                case 6: if (item.weapon6 == 1) return true; break;
                case 7: if (item.weapon7 == 1) return true; break;
                case 8: if (item.weapon8 == 1) return true; break;
                case 9: if (item.weapon9 == 1) return true; break;
            }
        }
        try { if (PreviewLabs.PlayerPrefs.GetInt("weapon" + idx, 0) == 1) return true; }
        catch { }
        return false;
    }

    // Только живой счётчик обоймы, никаких bulletsPerMag / magazines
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
        // Дробовик / гранаты: живой счётчик, который сам ствол пишет в свой SpriteText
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

    // ---------------- Счёт ----------------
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
        if (currentHp <= 0) TriggerGameOver(false);
        else if (currentScore >= pointsToNextRank) TriggerGameOver(true);
    }

    // ---------------- Финал этапа ----------------
    private static string StarKey(int chap, int stg)
    {
        return $"Level_{chap}_Stage_{stg}_Stars";
    }

    private void TriggerGameOver(bool isWin)
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (endStagePanel != null) endStagePanel.SetActive(true);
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

        // старый рекорд этапа читаем ДО сохранения нового
        string starKey = StarKey(chapter, stage);
        int prevStars = PlayerPrefs.GetInt(starKey, 0);

        if (endTitleText != null)
        {
            endTitleText.text = isWin ? "STAGE CLEAR" : "MISSION FAILED";
            endTitleText.color = isWin ? starGold : hpRed;
        }

        // лишние звёзды не красим, а выключаем
        if (starImages != null)
        {
            for (int i = 0; i < starImages.Length; i++)
            {
                if (starImages[i] == null) continue;
                bool earned = isWin && i < earnedStars;
                starImages[i].gameObject.SetActive(earned);
                if (earned) starImages[i].color = new Color(1f, 0.82f, 0.4f, 1f); // #FFD166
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
                if (rewardText != null) rewardText.text = "0 GOLD (Whitemon Killed)";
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
            string nextStageKey = $"Level_{chapter}_UnlockedStage";
            if (stage + 1 > PlayerPrefs.GetInt(nextStageKey, 1)) PlayerPrefs.SetInt(nextStageKey, stage + 1);
        }
        else if (chapter < 11)
        {
            if (chapter + 1 > PlayerPrefs.GetInt("MaxUnlockedLevel", 1))
                PlayerPrefs.SetInt("MaxUnlockedLevel", chapter + 1);
        }
        PlayerPrefs.Save();
    }

    // ---------------- Пауза / сцены ----------------
    private void TogglePause()
    {
        if (isGameOver) return;
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(isPaused);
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

    // ---------------- Настройки ----------------
    private void OnPauseSoundChanged(float val)
    {
        PlayerPrefs.SetFloat("SoundVolume", val);
        PlayerPrefs.SetInt("soundON", val > 0.01f ? 1 : 0);
        PlayerPrefs.Save();
        AudioListener.volume = val > 0.01f ? 1f : 0f;
        UpdateSoundLabel(val);
        ApplyAudioVolumes();
    }

    private void OnPauseMusicChanged(float val)
    {
        PlayerPrefs.SetFloat("MusicVolume", val);
        PlayerPrefs.SetInt("musicON", val > 0.01f ? 1 : 0);
        PlayerPrefs.Save();
        UpdateMusicLabel(val);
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

    private void ApplyAudioVolumes()
    {
        float soundVol = PlayerPrefs.GetFloat("SoundVolume", 1f);
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        AudioSource[] allSources = FindObjectsOfType<AudioSource>(true);
        foreach (AudioSource src in allSources)
        {
            if (src == null) continue;
            string n = src.gameObject.name.ToLower();
            bool isMusic = n.Contains("music") || (n.Contains("sound") && src.loop);
            src.volume = isMusic ? musicVol : soundVol;
        }
    }
}