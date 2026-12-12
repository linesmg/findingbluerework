using System;
using System.Collections;
using UnityEngine;

[ExecuteInEditMode]
public class ScoreManager : MonoBehaviour
{
    public static bool EscPaused => Time.timeScale == 0f;
    public bool onOff;
    public object leveltest;
    public object leveltest2;
    public int fieldScore;
    public int killedWhitemons;
    public int currentScore;
    public int currentCount;
    private float alphaHit;
    private float limitTime;
    public int pointsToNextRank;
    public EZButtoncs ttp;
    public Transform pausetable;
    public Transform wintable;
    public Transform losetable;
    public UIButton goldGet;
    public SpriteText txt;
    public SpriteText txt2;
    private float displayscore;
    private float tempscore;
    private float tempscore2;
    private bool pointcount;
    public GameObject star1;
    public Transform star1po;
    public Transform star2po;
    public Transform star3po;
    public SaveTool SaveScript;
    public float startTime;
    public float finishiTime;
    public float pauseStartTime;
    public float pauseFinishTime;
    public float pauseSpent;
    public float spentTime;
    public int timeScore;

    public virtual void Awake()
    {
        GameObject ttpObj = GameObject.Find("EZButtonController");
        if (ttpObj != null) ttp = ttpObj.GetComponent<EZButtoncs>();
        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) SaveScript = saveObj.GetComponent<SaveTool>();
        GameObject panel1 = GameObject.Find("Panel1");
        if (panel1 != null) pausetable = panel1.transform;
        GameObject panel2 = GameObject.Find("Panel2");
        if (panel2 != null) wintable = panel2.transform;
        GameObject panel3 = GameObject.Find("Panel3");
        if (panel3 != null) losetable = panel3.transform;
        GameObject goldObj = GameObject.Find("EZ10goldGet");
        if (goldObj != null) goldGet = goldObj.GetComponent<UIButton>();
        GameObject scoreObj = GameObject.Find("EZLabelScore");
        if (scoreObj != null) txt = scoreObj.GetComponent<SpriteText>();
        GameObject label2Obj = GameObject.Find("EZLabel2");
        if (label2Obj != null) txt2 = label2Obj.GetComponent<SpriteText>();
        GameObject star1Obj = GameObject.Find("Star1");
        if (star1Obj != null) star1po = star1Obj.transform;
        GameObject star2Obj = GameObject.Find("Star2");
        if (star2Obj != null) star2po = star2Obj.transform;
        GameObject star3Obj = GameObject.Find("Star3");
        if (star3Obj != null) star3po = star3Obj.transform;
    }

    public virtual void Start()
    {
        QualitySettings.vSyncCount = 0;
        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) SaveScript = saveObj.GetComponent<SaveTool>();
        limitTime = pointsToNextRank * 60;
        SoundController1 soundController = GetComponent<SoundController1>();
        if (SaveScript != null) SaveScript.Loadsound();
        if (soundController != null)
        {
            soundController.playIn = SaveScript != null && SaveScript.musicOn == 0;
        }
        startTime = Time.time;
    }

    public virtual void Update()
    {
        if (txt2 != null) txt2.Text = currentCount + "/" + pointsToNextRank;
        if (pointcount)
        {
            if (tempscore <= 0f)
            {
                tempscore = 0f;
                displayscore = tempscore2;
            }
            if (tempscore > 0f)
            {
                tempscore -= Mathf.RoundToInt(Time.deltaTime * 1000f);
                displayscore += Mathf.RoundToInt(Time.deltaTime * 1000f);
            }
            if (txt != null) txt.Text = displayscore.ToString();
        }
        if (ttp != null && ttp.btpress8)
        {
            StartCoroutine(pausePopup());
        }
        if (ttp != null && ttp.btpressC)
        {
            pausePopupOff();
        }
    }

    public virtual void OnDestroy()
    {
        if (EscPaused)
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public virtual void addScore(int value)
    {
        fieldScore += value;
        if (value < 0) killedWhitemons++;
    }

    public virtual void addCount(int value)
    {
        if (SaveScript != null) SaveScript.LoadScore();
        int hiscoreC = SaveScript != null ? SaveScript.hiscoreC : 0;
        currentCount += value;
        if (currentCount < pointsToNextRank || onOff) return;

        onOff = true;
        LevelSelectUI.CompleteCurrentStage();
        if (SaveScript != null) SaveScript.eventOn = true;

        finishiTime = Time.time;
        spentTime = finishiTime - startTime - pauseSpent;
        if (spentTime < limitTime / 3f) timeScore = 3000;
        else if (spentTime >= limitTime / 3f && spentTime < limitTime / 2f) timeScore = 2000;
        else timeScore = 1000;

        currentScore = timeScore + fieldScore;
        if (wintable != null) wintable.transform.position = new Vector3(0f, -486f, -10f);

        SoundController1 soundController = GetComponent<SoundController1>();
        if (soundController != null)
        {
            soundController.playIn = false;
            if (SaveScript != null && SaveScript.musicOn == 0 && soundController.s2Source != null)
                soundController.s2Source.Play();
        }

        try
        {
            if (ttp != null && ttp.pauseControllers != null)
                ttp.pauseControllers.ActivatePauseProtocol();
        }
        catch (Exception ex) { Debug.LogWarning("PC port: pause failed: " + ex.Message); }

        pointcount = true;
        tempscore = currentScore;
        tempscore2 = currentScore;

        if (currentScore >= 2000)
        {
            if (star1 != null && star1po != null) Instantiate(star1, star1po.position, transform.rotation);
            if (star1 != null && star2po != null) Instantiate(star1, star2po.position, transform.rotation);
            if (star1 != null && star3po != null) Instantiate(star1, star3po.position, transform.rotation);
            if (hiscoreC < 2000)
            {
                if (ttp != null) ttp.getTen();
                if (goldGet != null) goldGet.Hide(false);
            }
        }
        else if (currentScore > 1000)
        {
            if (star1 != null && star1po != null) Instantiate(star1, star1po.position, transform.rotation);
            if (star1 != null && star2po != null) Instantiate(star1, star2po.position, transform.rotation);
        }
        else
        {
            if (star1 != null && star1po != null) Instantiate(star1, star1po.position, transform.rotation);
        }

        if (SaveScript != null && currentScore > hiscoreC)
        {
            SaveScript.hiscoreC = currentScore;
            SaveScript.SaveScore();
            SaveScript.LoadScore();
            hiscoreC = SaveScript.hiscoreC;
            Debug.Log("New highscore saved!!" + hiscoreC);
        }
    }

    public virtual IEnumerator addPopup()
    {
        if (onOff) yield break;
        onOff = true;
        yield return new WaitForSeconds(2f);

        if (SaveScript != null) SaveScript.eventOn = true;
        SoundController1 sc = GetComponent<SoundController1>();
        if (sc != null)
        {
            sc.playIn = false;
            if (SaveScript != null && SaveScript.musicOn == 0 && sc.s3Source != null)
            {
                sc.s3Source.Play();
            }
        }

        if (losetable != null) losetable.transform.position = new Vector3(0f, -486f, -10f);
        yield return new WaitForSeconds(0.3f);

        try
        {
            if (ttp != null && ttp.pauseControllers != null)
                ttp.pauseControllers.ActivatePauseProtocol();
        }
        catch (Exception ex) { Debug.LogWarning("PC port: pause failed: " + ex.Message); }
    }

    public virtual IEnumerator pausePopup()
    {
        if (onOff) yield break;
        onOff = true;
        if (SaveScript != null) SaveScript.eventOn = true;
        if (pausetable != null) pausetable.transform.position = new Vector3(0f, -486f, -10f);

        yield return new WaitForSeconds(0.3f);

        try
        {
            if (ttp != null && ttp.pauseControllers != null)
                ttp.pauseControllers.ActivatePauseProtocol();
        }
        catch (Exception ex) { Debug.LogWarning("PC port: pause failed: " + ex.Message); }

        pauseStartTime = Time.time;
    }

    public virtual void pausePopupOff()
    {
        if (SaveScript != null) SaveScript.eventOn = false;
        if (pausetable != null) pausetable.transform.position = new Vector3(-26f, -2000f, 0f);
        if (ttp != null && ttp.pauseControllers != null) ttp.pauseControllers.DeactivatePauseProtocol();
        onOff = false;
        pauseFinishTime = Time.time;
        pauseSpent += pauseFinishTime - pauseStartTime;
    }

    public virtual AudioSource PlayAudioClip(AudioClip clip, Vector3 position, float volume)
    {
        GameObject go = new GameObject("One shot audio");
        go.transform.position = position;
        AudioSource audioSource = go.AddComponent<AudioSource>();
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
        audioSource.Play();
        Destroy(go, clip.length);
        return audioSource;
    }

    public virtual void Main() { }
}
