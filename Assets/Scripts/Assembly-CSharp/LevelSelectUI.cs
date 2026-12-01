using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectUI : MonoBehaviour
{
    [Header("Панели")]
    public GameObject levelSelectPanel;
    public GameObject stagesPanel;
    public TMP_Text levelTitleText;

    [Header("Главное меню и другие панели")]
    public GameObject mainMenuPanel;      // Ссылка на главное меню
    public GameObject shopPanel;          // Ссылка на магазин
    public GameObject optionsPanel;       // Ссылка на настройки
    public GameObject multiplayerPanel;   // Ссылка на новую панель Multiplayer

    [Header("Кнопки в LevelSelectPanel")]
    public Button tutorialButton;
    public Button[] levelButtons; // 11 кнопок (LevelBtn_1 .. LevelBtn_11)
    public Button multiplayerButton; // Новая кнопка Multiplayer

    [Header("Кнопки возврата (Back) для панелей")]
    public Button shopBackButton;
    public Button optionsBackButton;
    public Button multiplayerBackButton; // Новая кнопка Back для Multiplayer

    [Header("Кнопки в StagesPanel")]
    public Button[] stageButtons; // 6 кнопок (StageBtn_1 .. StageBtn_6)
    public Button stagesBackButton;

    private int selectedLevel = 1;

    private void Start()
    {
        // --- Настройка панелей ---
        if (multiplayerPanel != null) multiplayerPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(false);

        // --- Привязка кнопки открытия Multiplayer ---
        if (multiplayerButton != null)
        {
            multiplayerButton.onClick.AddListener(() =>
            {
                if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
                if (multiplayerPanel != null) multiplayerPanel.SetActive(true);
            });
        }

        // --- Настройка кнопок Back для каждой панели ---
        if (multiplayerBackButton != null)
        {
            multiplayerBackButton.onClick.AddListener(() =>
            {
                if (multiplayerPanel != null) multiplayerPanel.SetActive(false);
                if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
            });
        }

        if (shopBackButton != null)
        {
            shopBackButton.onClick.AddListener(() =>
            {
                if (shopPanel != null) shopPanel.SetActive(false);
                if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
            });
        }

        if (optionsBackButton != null)
        {
            optionsBackButton.onClick.AddListener(() =>
            {
                if (optionsPanel != null) optionsPanel.SetActive(false);
                if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
            });
        }

        // --- Настройка LevelSelect ---
        if (tutorialButton != null)
            tutorialButton.onClick.AddListener(() => SceneManager.LoadScene("instruction"));

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNum = i + 1;
            TMP_Text label = levelButtons[i].GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = "Level " + levelNum;

            levelButtons[i].onClick.AddListener(() => OpenLevel(levelNum));
        }

        for (int i = 0; i < stageButtons.Length; i++)
        {
            int stageNum = i + 1;
            TMP_Text label = stageButtons[i].GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = "Stage " + stageNum;

            stageButtons[i].onClick.AddListener(() => LoadStage(stageNum));
        }

        if (stagesBackButton != null)
        {
            stagesBackButton.onClick.AddListener(() =>
            {
                stagesPanel.SetActive(false);
                levelSelectPanel.SetActive(true);
            });
        }

        RefreshLevelLocks();
    }

    public void RefreshLevelLocks()
    {
        int maxUnlockedLevel = PlayerPrefs.GetInt("MaxUnlockedLevel", 1);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNum = i + 1;
            bool isLocked = levelNum > maxUnlockedLevel;
            SetButtonLocked(levelButtons[i], isLocked);
        }
    }

    private void OpenLevel(int levelNum)
    {
        selectedLevel = levelNum;
        if (levelTitleText != null)
            levelTitleText.text = "LEVEL " + levelNum;

        levelSelectPanel.SetActive(false);
        stagesPanel.SetActive(true);

        int unlockedStage = PlayerPrefs.GetInt($"Level_{levelNum}_UnlockedStage", 1);

        for (int i = 0; i < stageButtons.Length; i++)
        {
            int stageNum = i + 1;
            bool isLocked = stageNum > unlockedStage;
            SetButtonLocked(stageButtons[i], isLocked);
        }
    }

    private void LoadStage(int stageNum)
    {
        PlayerPrefs.SetInt("CurrentLevel", selectedLevel);
        PlayerPrefs.SetInt("CurrentStage", stageNum);
        PlayerPrefs.Save();

        SceneManager.LoadScene("s" + selectedLevel + stageNum);
    }

    private void SetButtonLocked(Button btn, bool isLocked)
    {
        btn.interactable = !isLocked;

        CanvasGroup cg = btn.GetComponent<CanvasGroup>();
        if (cg == null) cg = btn.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = isLocked ? 0.45f : 1f;

        Transform lockIcon = btn.transform.Find("LockIcon");
        if (lockIcon != null)
            lockIcon.gameObject.SetActive(isLocked);
    }

    public static void CompleteCurrentStage()
    {
        int lvl = PlayerPrefs.GetInt("CurrentLevel", 1);
        int stg = PlayerPrefs.GetInt("CurrentStage", 1);

        if (stg < 6)
        {
            int savedStage = PlayerPrefs.GetInt($"Level_{lvl}_UnlockedStage", 1);
            if (stg + 1 > savedStage)
                PlayerPrefs.SetInt($"Level_{lvl}_UnlockedStage", stg + 1);
        }
        else if (lvl < 11)
        {
            int maxLvl = PlayerPrefs.GetInt("MaxUnlockedLevel", 1);
            if (lvl + 1 > maxLvl)
                PlayerPrefs.SetInt("MaxUnlockedLevel", lvl + 1);
        }
        PlayerPrefs.Save();
    }

    // ==========================================================
    // НОВЫЙ МЕТОД ДЛЯ МАГАЗИНА (Открывает всё за золото)
    // ==========================================================
    public void UnlockAllProgress()
    {
        PlayerPrefs.SetInt("MaxUnlockedLevel", 11);
        for (int i = 1; i <= 11; i++)
        {
            PlayerPrefs.SetInt($"Level_{i}_UnlockedStage", 6);
        }
        PlayerPrefs.Save();
        RefreshLevelLocks();
    }
}