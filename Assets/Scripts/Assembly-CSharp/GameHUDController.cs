using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameHUDController : MonoBehaviour
{
    private const string SaveUrl = "file.es?encrypt=true&password=enMoney";
    private const string MainMenuScene = "TotalMenu1add11";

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
    private int maxHp = 100;
    private int currentHp = 100;
    private bool isPaused = false;
    private bool isGameOver = false;
    
    // Ссылки на игровые скрипты
    private MonoBehaviour playerScript;
    private MonoBehaviour itemStatusScript;
    private MonoBehaviour scoreManagerScript;

    // Данные для победы/поражения
    private int currentScore = 0;
    private int pointsToNextRank = 100;
    private int earnedStars = 0;
    private int chapter = 1;
    private int stage = 1;

    // Цвета
    private readonly Color hpGreen = new Color(0.133f, 0.773f, 0.369f); // #22C55E
    private readonly Color hpRed = new Color(0.937f, 0.267f, 0.267f);   // #EF4444
    private readonly Color starGold = new Color(1f, 0.820f, 0.400f);    // #FFD166
    private readonly Color starGrey = new Color(0.200f, 0.255f, 0.333f); // #334155

    private void Awake()
    {
        // 1. Ищем игрока и его скрипт здоровья
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            foreach (var comp in playerObj.GetComponents<MonoBehaviour>())
            {
                if (comp.GetType().GetField("hp", BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic) != null ||
                    comp.GetType().GetField("health", BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic) != null)
                {
                    playerScript = comp;
                    break;
                }
            }
        }

        // 2. Ищем скрипты оружия и очков
        GameObject itemObj = GameObject.Find("02ItemStatus");
        if (itemObj != null) itemStatusScript = itemObj.GetComponent<MonoBehaviour>();

        GameObject scoreObj = GameObject.Find("ScoreManager");
        if (scoreObj != null) scoreManagerScript = scoreObj.GetComponent<MonoBehaviour>();

        // 3. Определяем максимальное HP
        int energyLvl = PreviewLabs.PlayerPrefs.GetInt("energy", 0);
        switch (energyLvl)
        {
            case 0: maxHp = 100; break;
            case 1: maxHp = 150; break;
            case 2: maxHp = 200; break;
            case 3: maxHp = 300; break;
        }
        currentHp = maxHp;

        ParseSceneName(SceneManager.GetActiveScene().name);

        // 4. Принудительный захват курсора
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Start()
    {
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
            pauseSensSlider.minValue = 0.2f;
            pauseSensSlider.maxValue = 3.0f;
            pauseSensSlider.value = PortSettings.MouseSensitivity;
            pauseSensSlider.onValueChanged.AddListener(OnPauseSensChanged);
            UpdateSensLabel(pauseSensSlider.value);
        }

        UpdateHealthUI();
    }

    private void Update()
    {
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

    private void UpdateHealthFromScript()
    {
        if (playerScript == null) return;
        try
        {
            FieldInfo hpField = playerScript.GetType().GetField("hp", BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
            if (hpField != null) currentHp = Convert.ToInt32(hpField.GetValue(playerScript));
            
            FieldInfo healthField = playerScript.GetType().GetField("health", BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
            if (healthField != null) currentHp = Convert.ToInt32(healthField.GetValue(playerScript));

            if (currentHp < 0) currentHp = 0;
            if (currentHp > maxHp) currentHp = maxHp;
            UpdateHealthUI();
        }
        catch { }
    }

    private void UpdateHealthUI()
    {
        float ratio = (float)currentHp / maxHp;
        if (healthFillRect != null) healthFillRect.localScale = new Vector3(Mathf.Clamp01(ratio), 1f, 1f);
        if (healthFillImage != null) healthFillImage.color = ratio > 0.3f ? hpGreen : hpRed;
        if (healthText != null) healthText.text = $"HP: {currentHp}";
    }

    private void UpdateWeaponAndAmmo()
    {
        if (itemStatusScript == null) return;
        try
        {
            FieldInfo ammoField = itemStatusScript.GetType().GetField("ammo", BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
            FieldInfo maxAmmoField = itemStatusScript.GetType().GetField("maxAmmo", BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);

            if (ammoText != null && ammoField != null)
            {
                int ammo = Convert.ToInt32(ammoField.GetValue(itemStatusScript));
                int maxAmmo = maxAmmoField != null ? Convert.ToInt32(maxAmmoField.GetValue(itemStatusScript)) : 0;
                if (maxAmmo <= 0) ammoText.text = "∞";
                else ammoText.text = $"{ammo} / {maxAmmo}";
            }
        }
        catch { }
    }

    private void UpdateKills()
    {
        if (scoreManagerScript == null) return;
        try
        {
            FieldInfo currentScoreField = scoreManagerScript.GetType().GetField("currentCount", BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
            FieldInfo targetScoreField = scoreManagerScript.GetType().GetField("pointsToNextRank", BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);

            if (currentScoreField != null) currentScore = Convert.ToInt32(currentScoreField.GetValue(scoreManagerScript));
            if (targetScoreField != null) pointsToNextRank = Convert.ToInt32(targetScoreField.GetValue(scoreManagerScript));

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

    private void TriggerGameOver(bool isWin)
    {
        if (isGameOver) return;
        isGameOver = true;

        if (endStagePanel != null) endStagePanel.SetActive(true);
        
        // Отпускаем курсор
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (isWin)
        {
            float hpRatio = (float)currentHp / maxHp;
            if (hpRatio >= 0.8f) earnedStars = 3;
            else if (hpRatio >= 0.4f) earnedStars = 2;
            else earnedStars = 1;
        }
        else earnedStars = 0;

        if (endTitleText != null)
        {
            endTitleText.text = isWin ? "STAGE CLEAR" : "MISSION FAILED";
            endTitleText.color = isWin ? starGold : hpRed;
        }

        for (int i = 0; i < starImages.Length; i++)
            if (starImages[i] != null) starImages[i].color = i < earnedStars ? starGold : starGrey;
        
        if (starsText != null) starsText.text = $"{earnedStars} / 3 STARS";

        if (isWin)
        {
            if (earnedStars == 3)
            {
                if (rewardText != null) rewardText.text = "+10 GOLD";
                AddGold(10);
            }
            else if (rewardText != null) rewardText.text = "0 GOLD (3★ for +10)";
        }
        else if (rewardText != null) rewardText.text = "TRY AGAIN";

        if (nextStageButton != null) nextStageButton.gameObject.SetActive(isWin);
        if (isWin) SaveProgress();
    }

    private void AddGold(int amount)
    {
        int currentGold = ES2.Exists(SaveUrl) ? ES2.Load<int>(SaveUrl) : 0;
        ES2.Save(currentGold + amount, SaveUrl);
    }

    private void SaveProgress()
    {
        string starKey = $"Level_{chapter}_Stage_{stage}_Stars";
        if (earnedStars > PlayerPrefs.GetInt(starKey, 0)) PlayerPrefs.SetInt(starKey, earnedStars);

        if (stage < 6)
        {
            string nextStageKey = $"Level_{chapter}_UnlockedStage";
            if (stage + 1 > PlayerPrefs.GetInt(nextStageKey, 1)) PlayerPrefs.SetInt(nextStageKey, stage + 1);
        }
        else if (chapter < 11)
        {
            if (chapter + 1 > PlayerPrefs.GetInt("MaxUnlockedLevel", 1)) PlayerPrefs.SetInt("MaxUnlockedLevel", chapter + 1);
        }
        PlayerPrefs.Save();
    }

    private void TogglePause()
    {
        if (isGameOver) return;

        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(isPaused);

        if (isPaused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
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
        else if (chap < 11) return $"s{chap + 1}1";
        else return MainMenuScene;
    }

    private void ParseSceneName(string sceneName)
    {
        if (sceneName.StartsWith("s"))
        {
            string numbers = sceneName.Substring(1);
            if (numbers.Length == 2) { chapter = int.Parse(numbers[0].ToString()); stage = int.Parse(numbers[1].ToString()); }
            else if (numbers.Length == 3) { chapter = int.Parse(numbers.Substring(0, 2)); stage = int.Parse(numbers[2].ToString()); }
        }
    }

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

    private void UpdateSoundLabel(float val) { if (pauseSoundLabel != null) pauseSoundLabel.text = $"Sound Volume: {Mathf.RoundToInt(val * 100f)}%"; }
    private void UpdateMusicLabel(float val) { if (pauseMusicLabel != null) pauseMusicLabel.text = $"Music Volume: {Mathf.RoundToInt(val * 100f)}%"; }
    private void UpdateSensLabel(float val) { if (pauseSensLabel != null) pauseSensLabel.text = $"Sensitivity: {val:F1}"; }

    private void ApplyAudioVolumes()
    {
        float soundVol = PlayerPrefs.GetFloat("SoundVolume", 1f);
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);

        AudioSource[] allSources = FindObjectsOfType<AudioSource>(true);
        foreach (AudioSource src in allSources)
        {
            if (src == null) continue;
            bool isMusic = false;
            string n = src.gameObject.name.ToLower();
            if (n.Contains("music") || (n.Contains("sound") && src.loop)) isMusic = true;
            src.volume = isMusic ? musicVol : soundVol;
        }
    }
}