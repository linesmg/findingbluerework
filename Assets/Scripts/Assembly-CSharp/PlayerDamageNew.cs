using System.Collections;
using Mirror;
using UnityEngine;
using UnityEngine.UI;

public class PlayerDamageNew : MonoBehaviour
{
    public float hitPoints = 300f;
    public AudioClip painSound;
    public float painTime = 1f;
    private bool turnOn;
    private bool isRespawning;
    private float totalHp;
    private float respawnTimer = 0f;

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
        if (!NetworkClient.active && stScript != null)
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
            SetBarVisible(progressBar2, (hitPoints - 300f) / 150f > 0f);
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

    public virtual void ApplyDamage(float damage)
    {
        PlayerDamage(Mathf.RoundToInt(damage));
    }

    public virtual void PlayerDamage(float damage)
    {
        PlayerDamage(Mathf.RoundToInt(damage));
    }

    public virtual void PlayerDamage(int damage)
    {
        if (hitPoints <= 0f || isRespawning) return;

        NetworkPlayerSetup netSetup = GetComponent<NetworkPlayerSetup>();
        if (NetworkClient.active && netSetup != null && !netSetup.isLocalPlayer)
        {
            // Если мы попали по вражескому игроку — отправляем урон на сервер
            netSetup.CmdDealDamageToThisPlayer(damage);
            return;
        }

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
        if (NetworkClient.active)
        {
            NetworkPlayerSetup netSetup = GetComponent<NetworkPlayerSetup>();
            if (netSetup != null && netSetup.isLocalPlayer && !isRespawning)
                StartCoroutine(MultiplayerRespawnRoutine());
            return;
        }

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

            private IEnumerator MultiplayerRespawnRoutine()
    {
        isRespawning = true;
        respawnTimer = 3f;

        RigidController rc = GetComponent<RigidController>();
        if (rc != null) rc.enabled = false;

        // Выключаем WeaponManager и все активные скрипты оружия/ближнего боя на время смерти
        WeaponManager wm = GetComponentInChildren<WeaponManager>(true);
        if (wm != null)
        {
            wm.canSwitch = false;
            wm.enabled = false;
        }
        MonoBehaviour[] childScripts = GetComponentsInChildren<MonoBehaviour>(true);
        for (int i = 0; i < childScripts.Length; i++)
        {
            if (childScripts[i] == null) continue;
            string tName = childScripts[i].GetType().Name;
            if (tName.Contains("Weapon") || tName.Contains("Sniper") || tName.Contains("ShotGun") ||
                tName.Contains("Grenade") || tName.Contains("Melee") || tName.Contains("Flame"))
            {
                childScripts[i].enabled = false;
            }
        }

        while (respawnTimer > 0f)
        {
            respawnTimer -= Time.deltaTime;
            yield return null;
        }

        NetworkPlayerSetup netSetup = GetComponent<NetworkPlayerSetup>();
        string targetSpawnName = (netSetup != null && netSetup.syncedTeam == 1) ? "RedSpawn" : "BlueSpawn";
        GameObject spawnObj = GameObject.Find(targetSpawnName);

        if (spawnObj != null)
        {
            transform.position = spawnObj.transform.position;
            transform.rotation = spawnObj.transform.rotation;
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.velocity = Vector3.zero;

        hitPoints = totalHp > 0f ? totalHp : 300f;
        if (rc != null) rc.enabled = true;

        // Возвращаем оружие и возможность переключать слоты после респавна
        for (int i = 0; i < childScripts.Length; i++)
        {
            if (childScripts[i] == null) continue;
            string tName = childScripts[i].GetType().Name;
            if (tName.Contains("Weapon") || tName.Contains("Sniper") || tName.Contains("ShotGun") ||
                tName.Contains("Grenade") || tName.Contains("Melee") || tName.Contains("Flame"))
            {
                childScripts[i].enabled = true;
            }
        }
        if (wm != null)
        {
            wm.enabled = true;
            wm.canSwitch = true;
            wm.DeselectWeapon();
        }

        isRespawning = false;
    }


    private void OnGUI()
    {
        if (!isRespawning) return;

        Color prevColor = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.82f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 44,
            fontStyle = FontStyle.Bold
        };
        titleStyle.normal.textColor = new Color(0.95f, 0.25f, 0.25f);

        GUIStyle subStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 26
        };
        subStyle.normal.textColor = Color.white;

        int secLeft = Mathf.CeilToInt(Mathf.Max(0.1f, respawnTimer));
        GUI.color = Color.white;
        GUI.Label(new Rect(0f, Screen.height * 0.42f, Screen.width, 60f), "YOU WERE ELIMINATED", titleStyle);
        GUI.Label(new Rect(0f, Screen.height * 0.50f, Screen.width, 50f), "Respawning in " + secLeft + "...", subStyle);
        GUI.color = prevColor;
    }

    public virtual void Main() { }
}
