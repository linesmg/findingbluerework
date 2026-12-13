using PreviewLabs;
using UnityEngine;

public class SaveTool : MonoBehaviour
{
    public int idLevel;

    public int hiscoreC;
    public int soundOn;
    public int musicOn;
    public bool eventOn;

    public int playerE;
    public float enemyE;
    public float enemyA;
    public float enemyF;

    private void Awake()
    {
        if (idLevel >= 10 && idLevel < 20)
        {
            enemyE = 1f; enemyA = 1f; enemyF = 1f;
        }
        else if (idLevel >= 20 && idLevel < 30)
        {
            enemyE = 1.5f; enemyA = 1.5f; enemyF = 1.5f;
        }
        else if (idLevel >= 30 && idLevel < 40)
        {
            enemyE = 2f; enemyA = 2f; enemyF = 1.5f;
        }
        else if (idLevel >= 40 && idLevel < 50)
        {
            enemyE = 2.5f; enemyA = 2.5f; enemyF = 2f;
        }
        else if (idLevel >= 50 && idLevel < 60)
        {
            enemyE = 3f; enemyA = 3f; enemyF = 2f;
        }
        else if (idLevel >= 60 && idLevel < 70)
        {
            enemyE = 3f; enemyA = 3f; enemyF = 2f;
        }
        else if (idLevel >= 70 && idLevel < 80)
        {
            enemyE = 3f; enemyA = 3f; enemyF = 2.5f;
        }
        else if (idLevel >= 80 && idLevel < 90)
        {
            enemyE = 3f; enemyA = 3f; enemyF = 2.5f;
        }
        else if (idLevel >= 90 && idLevel < 100)
        {
            enemyE = 3f; enemyA = 3f; enemyF = 2.5f;
        }
        else if (idLevel >= 100 && idLevel < 110)
        {
            enemyE = 3f; enemyA = 3f; enemyF = 3f;
        }
        else if (idLevel >= 110 && idLevel < 210)
        {
            enemyE = 3f; enemyA = 3f; enemyF = 3.5f;
        }
    }

    private void Start()
    {
        eventOn = false;
    }

    private static int SafeGetInt(string key, int defaultValue)
    {
        try
        {
            return PreviewLabs.PlayerPrefs.GetInt(key, defaultValue);
        }
        catch
        {
            return defaultValue;
        }
    }

    public void loadE()
    {
        playerE = SafeGetInt("energy", 0);
    }

    public void Loadsound()
    {
        soundOn = SafeGetInt("soundOn", 1);
        musicOn = SafeGetInt("musicOn", 1);
    }

    public void LoadScore()
    {
        hiscoreC = SafeGetInt("hiscore" + idLevel, 0);
    }

    public void SaveScore()
    {
        try
        {
            PreviewLabs.PlayerPrefs.SetInt("hiscore" + idLevel, hiscoreC);
            PreviewLabs.PlayerPrefs.Flush();
        }
        catch { }
    }
}