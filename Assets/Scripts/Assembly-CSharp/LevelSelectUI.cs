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
        if (stagesPanel != null) stagesPanel.SetActive(false);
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

        if (levelButtons != null)
        {
            for (int i = 0; i < levelButtons.Length; i++)
            {
                if (levelButtons[i] == null) continue;

                int levelNum = i + 1;
                TMP_Text label = levelButtons[i].GetComponentInChildren<TMP_Text>();
                if (label != null) label.text = "Level " + levelNum;

                levelButtons[i].onClick.AddListener(() => OpenLevel(levelNum));
            }
        }

        if (stageButtons != null)
        {
            for (int i = 0; i < stageButtons.Length; i++)
            {
                if (stageButtons[i] == null) continue;

                int stageNum = i + 1;
                TMP_Text label = stageButtons[i].GetComponentInChildren<TMP_Text>();
                if (label != null) label.text = "Stage " + stageNum;

                stageButtons[i].onClick.AddListener(() => LoadStage(stageNum));
                if (stageButtons[i].GetComponent<UIButtonJuicyAnimator>() == null)
                    stageButtons[i].gameObject.AddComponent<UIButtonJuicyAnimator>();
            }
        }

        if (stagesBackButton != null)
        {
            stagesBackButton.onClick.AddListener(() =>
            {
                if (stagesPanel != null) stagesPanel.SetActive(false);
                if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
            });
        }

        RefreshLevelLocks();
    }

    private int GetStageStars(int lvl, int stg)
    {
        int s1 = PlayerPrefs.GetInt($"Level_{lvl - 1}Stage{stg - 1}Stars", 0);
        int s2 = PlayerPrefs.GetInt($"Level_{lvl}_Stage_{stg}_Stars", 0);
        return Mathf.Clamp(Mathf.Max(s1, s2), 0, 3);
    }

    public void RefreshLevelLocks()
    {
        if (levelButtons == null) return;

        bool hasKey = PreviewLabs.PlayerPrefs.GetInt("openall", 0) == 1 || PlayerPrefs.GetInt("AllUnlocked", 0) == 1;
        int maxUnlockedLevel = Mathf.Max(
            PlayerPrefs.GetInt("MaxUnlockedLevel", 1),
            PreviewLabs.PlayerPrefs.GetInt("MaxUnlockedLevel", 1)
        );

        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (levelButtons[i] == null) continue;

            int levelNum = i + 1;
            bool isLocked = !hasKey && (levelNum > maxUnlockedLevel);

            TMP_Text label = levelButtons[i].GetComponentInChildren<TMP_Text>();
            if (label != null)
                label.text = "Level " + levelNum;

            SetButtonLocked(levelButtons[i], isLocked);
        }
    }

    private void OpenLevel(int levelNum)
    {
        selectedLevel = levelNum;
        if (levelTitleText != null)
            levelTitleText.text = "LEVEL " + levelNum;

        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
        if (stagesPanel != null) stagesPanel.SetActive(true);

        if (stageButtons == null) return;

        bool hasKey = PreviewLabs.PlayerPrefs.GetInt("openall", 0) == 1 || PlayerPrefs.GetInt("AllUnlocked", 0) == 1;
        int unlockedStage = Mathf.Max(
            PlayerPrefs.GetInt($"Level_{levelNum}_UnlockedStage", 1),
            PreviewLabs.PlayerPrefs.GetInt($"Level_{levelNum}_UnlockedStage", 1)
        );

        for (int i = 0; i < stageButtons.Length; i++)
        {
            if (stageButtons[i] == null) continue;

            int stageNum = i + 1;

            // На 11-м уровне этапа s116 не существует — прячем 6-ю кнопку
            if (levelNum == 11 && stageNum == 6)
            {
                stageButtons[i].gameObject.SetActive(false);
                continue;
            }
            stageButtons[i].gameObject.SetActive(true);

            int stars = GetStageStars(levelNum, stageNum);
            bool isLocked = !hasKey && (stageNum > unlockedStage) && (stars == 0);

            string stageTitle = (levelNum == 11 && stageNum == 5) ? "Final" : $"Stage {stageNum}";

            TMP_Text label = stageButtons[i].GetComponentInChildren<TMP_Text>();
            if (label != null)
            {
                string filled = new string('★', stars);
                string empty  = new string('☆', 3 - stars);
                label.text = $"{stageTitle}\n<size=75%><color=#FFD700>{filled}</color><color=#888888>{empty}</color></size>";
            }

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
        if (btn == null) return;

        btn.interactable = !isLocked;

        CanvasGroup cg = btn.GetComponent<CanvasGroup>();
        if (cg == null) cg = btn.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = isLocked ? 0.5f : 1f;

        Transform lockIcon = btn.transform.Find("LockIcon");
        if (lockIcon != null)
            lockIcon.gameObject.SetActive(isLocked);
    }

    public static void CompleteCurrentStage()
    {
        int lvl = PlayerPrefs.GetInt("CurrentLevel", 1);
        int stg = PlayerPrefs.GetInt("CurrentStage", 1);
        int maxStageForLevel = (lvl == 11) ? 5 : 6;

        if (stg < maxStageForLevel)
        {
            int savedStage = Mathf.Max(
                PlayerPrefs.GetInt($"Level_{lvl}_UnlockedStage", 1),
                PreviewLabs.PlayerPrefs.GetInt($"Level_{lvl}_UnlockedStage", 1)
            );
            if (stg + 1 > savedStage)
            {
                PlayerPrefs.SetInt($"Level_{lvl}_UnlockedStage", stg + 1);
                PreviewLabs.PlayerPrefs.SetInt($"Level_{lvl}_UnlockedStage", stg + 1);
            }
        }
        else if (lvl < 11)
        {
            int maxLvl = Mathf.Max(
                PlayerPrefs.GetInt("MaxUnlockedLevel", 1),
                PreviewLabs.PlayerPrefs.GetInt("MaxUnlockedLevel", 1)
            );
            if (lvl + 1 > maxLvl)
            {
                PlayerPrefs.SetInt("MaxUnlockedLevel", lvl + 1);
                PreviewLabs.PlayerPrefs.SetInt("MaxUnlockedLevel", lvl + 1);
            }
        }

        PlayerPrefs.Save();
        PreviewLabs.PlayerPrefs.Flush();
    }

    // ==========================================================
    // НОВЫЙ МЕТОД ДЛЯ МАГАЗИНА (Открывает всё за золото)
    // ==========================================================
    public void UnlockAllProgress()
    {
        PlayerPrefs.SetInt("MaxUnlockedLevel", 11);
        PreviewLabs.PlayerPrefs.SetInt("MaxUnlockedLevel", 11);

        for (int i = 1; i <= 11; i++)
        {
            PlayerPrefs.SetInt($"Level_{i}_UnlockedStage", 6);
            PreviewLabs.PlayerPrefs.SetInt($"Level_{i}_UnlockedStage", 6);
        }

        PlayerPrefs.Save();
        PreviewLabs.PlayerPrefs.Flush();
        RefreshLevelLocks();
    }
}