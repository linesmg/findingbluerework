using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerDamageNew : MonoBehaviour
{
    public float hitPoints = 300f;
    public AudioClip painSound;
    public float painTime = 1f;
    private bool turnOn;
    private float totalHp;

    // Стандартные Unity UI Image (тип Image Type = Filled) вместо EZ GUI UIProgressBar
    public Image progressBar;
    public Image progressBar2;
    public Image progressBar3;

    public GameObject scoreManager;
    private SaveTool stScript;

    public virtual void Awake()
    {
        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();
    }

    public virtual void Start()
    {
        if (stScript != null)
        {
            stScript.loadE();
            if (stScript.playerE == 1) hitPoints += 150f;
            else if (stScript.playerE == 2) hitPoints += 300f;
            else if (stScript.playerE == 3) hitPoints += 600f;
        }

        if (scoreManager == null)
            scoreManager = GameObject.FindWithTag("ScoreManager");

        totalHp = hitPoints;
    }

    public virtual void Update()
    {
        if (totalHp <= 0f) return;

        if (Mathf.Approximately(totalHp, 300f))
        {
            SetBar(progressBar, hitPoints / totalHp);
            SetBarVisible(progressBar2, false);
            SetBarVisible(progressBar3, false);
        }
        else if (Mathf.Approximately(totalHp, 450f))
        {
            SetBar(progressBar, hitPoints / 300f);
            SetBar(progressBar2, (hitPoints - 300f) / 150f);
            SetBarVisible(progressBar3, false);
        }
        else if (Mathf.Approximately(totalHp, 600f))
        {
            SetBar(progressBar, hitPoints / 300f);
            SetBar(progressBar2, (hitPoints - 300f) / 300f);
            SetBarVisible(progressBar3, false);
        }
        else if (Mathf.Approximately(totalHp, 900f))
        {
            SetBar(progressBar, hitPoints / 300f);
            SetBar(progressBar2, (hitPoints - 300f) / 300f);
            SetBar(progressBar3, (hitPoints - 600f) / 300f);
        }
        else
        {
            SetBar(progressBar, hitPoints / totalHp);
        }
    }

    private void SetBar(Image bar, float value)
    {
        if (bar == null) return;
        bar.gameObject.SetActive(true);
        bar.fillAmount = Mathf.Clamp01(value);
    }

    private void SetBarVisible(Image bar, bool visible)
    {
        if (bar != null && bar.gameObject.activeSelf != visible)
            bar.gameObject.SetActive(visible);
    }

    // Принимает урон от оружия, мечей и взрывов (в том числе в PvP)
    public virtual void ApplyDamage(float damage)
    {
        PlayerDamage(Mathf.RoundToInt(damage));
    }

    // Принимает дробный урон от падения из RigidController
    public virtual void PlayerDamage(float damage)
    {
        PlayerDamage(Mathf.RoundToInt(damage));
    }

    public virtual void PlayerDamage(int damage)
    {
        if (hitPoints <= 0f) return;

        hitPoints -= damage;
        if (stScript == null || stScript.soundOn != 0)
        {
            StartCoroutine(PlaySound());
        }

        if (hitPoints <= 0f)
        {
            hitPoints = 0f;
            Die();
        }
    }

    public virtual IEnumerator PlaySound()
    {
        if (turnOn) yield break;
        turnOn = true;

        AudioSource src = GetComponent<AudioSource>();
        if (src != null && painSound != null)
        {
            src.PlayOneShot(painSound, src.volume > 0f ? 1f / src.volume : 1f);
        }

        yield return new WaitForSeconds(painTime);
        turnOn = false;
    }

    public virtual void Die()
    {
        if (scoreManager != null)
        {
            ScoreManager sm = scoreManager.GetComponent<ScoreManager>();
            if (sm != null) StartCoroutine(sm.addPopup());
        }

        foreach (MonoBehaviour mb in GetComponentsInChildren<MonoBehaviour>())
        {
            if (mb != null && mb != this) mb.enabled = false;
        }
    }

    public virtual void Main() { }
}
