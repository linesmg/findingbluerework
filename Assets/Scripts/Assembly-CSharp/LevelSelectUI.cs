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

    [Header("Кнопки в LevelSelectPanel")]
    public Button tutorialButton;
    public Button[] levelButtons; // 11 кнопок (LevelBtn_1 .. LevelBtn_11)

    [Header("Кнопки в StagesPanel")]
    public Button[] stageButtons; // 6 кнопок (StageBtn_1 .. StageBtn_6)
    public Button stagesBackButton;

    private int selectedLevel = 1;

    private void Start()
    {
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
        // 1. Открываем все уровни
        PlayerPrefs.SetInt("MaxUnlockedLevel", 11);
        
        // 2. Открываем все этапы (6 штук) для каждого из 11 уровней
        for (int i = 1; i <= 11; i++)
        {
            PlayerPrefs.SetInt($"Level_{i}_UnlockedStage", 6);
        }
        
        // 3. Сохраняем изменения
        PlayerPrefs.Save();
        
        // 4. Мгновенно обновляем визуал (убираем замки на экране)
        RefreshLevelLocks();
    }
}