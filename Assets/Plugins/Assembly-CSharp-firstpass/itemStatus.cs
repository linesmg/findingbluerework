using PreviewLabs;
using UnityEngine;

public class itemStatus : MonoBehaviour
{
    public int a1 = 6;
    public int a2 = 20;
    public int a3 = 4;
    public int a4 = 3;
    public int a5 = 2;
    public int a6 = 2;
    public int a7 = 2;

    public int blueKey;
    public int redKey;
    public int greenKey;

    public int weapon0;
    public int weapon1;
    public int weapon2;
    public int weapon3;
    public int weapon4;
    public int weapon5;
    public int weapon6;
    public int weapon7;
    public int weapon8;
    public int weapon9;

    public UIButton btn1;
    public UIButton btn2;
    public UIButton btn3;

    private void Awake()
    {
        // Безопасный поиск кнопок EZGUI
        GameObject obj1 = GameObject.Find("EZblueKey");
        if (obj1 != null) btn1 = obj1.GetComponent<UIButton>();

        GameObject obj2 = GameObject.Find("EZredKey");
        if (obj2 != null) btn2 = obj2.GetComponent<UIButton>();

        GameObject obj3 = GameObject.Find("EZgreenKey");
        if (obj3 != null) btn3 = obj3.GetComponent<UIButton>();
    }

    private void Start()
    {
    }

    private void Update()
    {
        if (blueKey == 0)
        {
            if (btn1 != null) btn1.Hide(true);
        }
        else if (blueKey != 0)
        {
            if (btn1 != null) btn1.Hide(false);
        }

        if (redKey == 0)
        {
            if (btn2 != null) btn2.Hide(true);
        }
        else if (redKey != 0)
        {
            if (btn2 != null) btn2.Hide(false);
        }

        if (greenKey == 0)
        {
            if (btn3 != null) btn3.Hide(true);
        }
        else if (greenKey != 0)
        {
            if (btn3 != null) btn3.Hide(false);
        }
    }

    public void loadeqmt()
    {
        weapon0 = PreviewLabs.PlayerPrefs.GetInt("w0");
        weapon1 = PreviewLabs.PlayerPrefs.GetInt("w1");
        weapon2 = PreviewLabs.PlayerPrefs.GetInt("w2");
        weapon3 = PreviewLabs.PlayerPrefs.GetInt("w3");
        weapon4 = PreviewLabs.PlayerPrefs.GetInt("w4");
        weapon5 = PreviewLabs.PlayerPrefs.GetInt("w5");
        weapon6 = PreviewLabs.PlayerPrefs.GetInt("w6");
        weapon7 = PreviewLabs.PlayerPrefs.GetInt("w7");
        weapon8 = PreviewLabs.PlayerPrefs.GetInt("w8");
        weapon9 = PreviewLabs.PlayerPrefs.GetInt("w9");
        bulletSet();
    }

    public void resetEqmt()
    {
        PreviewLabs.PlayerPrefs.SetInt("w0", 0);
        PreviewLabs.PlayerPrefs.SetInt("w1", 0);
        PreviewLabs.PlayerPrefs.SetInt("w2", 0);
        PreviewLabs.PlayerPrefs.SetInt("w3", 0);
        PreviewLabs.PlayerPrefs.SetInt("w4", 0);
        PreviewLabs.PlayerPrefs.SetInt("w5", 0);
        PreviewLabs.PlayerPrefs.SetInt("w6", 0);
        PreviewLabs.PlayerPrefs.SetInt("w7", 0);
        PreviewLabs.PlayerPrefs.SetInt("w8", 0);
        PreviewLabs.PlayerPrefs.SetInt("w9", 0);
        PreviewLabs.PlayerPrefs.SetInt("energy", 0);
        PreviewLabs.PlayerPrefs.Flush();
    }

    private void bulletSet()
    {
        if (weapon0 == 0) a1 = 6;
        if (weapon1 == 0) a2 = 20;
        if (weapon2 == 0) a3 = 4;
        if (weapon3 == 0) a4 = 3;
        if (weapon4 == 0) a5 = 2;
        if (weapon5 == 0) a6 = 0;

        if (weapon0 == 2) a1 = 30;
        if (weapon1 == 2) a2 = 20;
        if (weapon2 == 2) a3 = 4;
        if (weapon3 == 2) a4 = 3;
        if (weapon4 == 2) a5 = 2;
        if (weapon5 == 2) a6 = 2;

        if (weapon1 == 3) a2 = 40;
        if (weapon2 == 3) a3 = 15;
        if (weapon3 == 3) a4 = 15;
        if (weapon4 == 3) a5 = 6;
        if (weapon5 == 3) a6 = 6;
    }
}