using System.Collections;
using Mirror;
using UnityEngine;
using UnityEngine.UI;

public class PlayerDamageNew : MonoBehaviour
{
    public static bool IsLocalRespawning { get; private set; }
    public static float LocalRespawnRemaining { get; private set; }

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

    protected virtual void OnDisable()
    {
        if (isRespawning)
        {
            isRespawning = false;
            IsLocalRespawning = false;
            LocalRespawnRemaining = 0f;
            respawnTimer = 0f;
        }
    }

    public virtual void Update()
    {
        NetworkPlayerSetup netSetup = GetComponentInParent<NetworkPlayerSetup>();
        if (NetworkClient.active && netSetup != null && !netSetup.isLocalPlayer) return;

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
            float bar2Val = (hitPoints - 300f) / 150f;
            SetBar(progressBar2, bar2Val);
            SetBarVisible(progressBar2, bar2Val > 0f);
            SetBarVisible(progressBar3, false);
        }
        else if (Mathf.Approximately(totalHp, 600f))
        {
            SetBar(progressBar, hitPoints / 300f);
            float bar2Val = (hitPoints - 300f) / 300f;
            SetBar(progressBar2, bar2Val);
            SetBarVisible(progressBar2, bar2Val > 0f);
            SetBarVisible(progressBar3, false);
        }
        else if (Mathf.Approximately(totalHp, 900f))
        {
            SetBar(progressBar, hitPoints / 300f);
            float bar2Val = (hitPoints - 300f) / 300f;
            float bar3Val = (hitPoints - 600f) / 300f;
            SetBar(progressBar2, bar2Val);
            SetBarVisible(progressBar2, bar2Val > 0f);
            SetBar(progressBar3, bar3Val);
            SetBarVisible(progressBar3, bar3Val > 0f);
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

        NetworkPlayerSetup netSetup = GetComponentInParent<NetworkPlayerSetup>();
        if (NetworkClient.active && netSetup != null && !netSetup.isLocalPlayer)
        {
            if (netSetup.syncedIsRespawning) return;

            NetworkPlayerSetup localSetup = NetworkClient.localPlayer != null
                ? NetworkClient.localPlayer.GetComponent<NetworkPlayerSetup>()
                : null;
            if (localSetup != null)
            {
                string attackerNick = !string.IsNullOrEmpty(localSetup.syncedNickname)
                    ? localSetup.syncedNickname
                    : MultiplayerMenuUI.LocalMatchNickname;
                int attackerTeam = localSetup.GetEffectiveTeam();
                string weaponName = localSetup.GetActiveWeaponDisplayName();
                localSetup.CmdDealDamageToTarget(netSetup.netId, damage, attackerNick, attackerTeam, weaponName);
            }
            else
            {
                netSetup.CmdDealDamageToThisPlayer(
                    damage,
                    MultiplayerMenuUI.LocalMatchNickname,
                    MultiplayerMenuUI.LocalMatchTeam,
                    "WEAPON");
            }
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
            src.PlayOneShot(painSound, 1f);
        }

        yield return new WaitForSeconds(painTime);
        turnOn = false;
    }

    public virtual void Die()
    {
        if (NetworkClient.active)
        {
            NetworkPlayerSetup netSetup = GetComponentInParent<NetworkPlayerSetup>();
            if (netSetup != null && netSetup.isLocalPlayer && !isRespawning)
            {
                string killerNick = netSetup.lastAttackerNick;
                int killerTeam = netSetup.lastAttackerTeam;
                string weaponName = netSetup.lastAttackerWeapon;

                if (string.IsNullOrEmpty(killerNick) || (Time.time - netSetup.lastAttackTime) > 15f)
                {
                    killerNick = !string.IsNullOrEmpty(netSetup.syncedNickname)
                        ? netSetup.syncedNickname
                        : MultiplayerMenuUI.LocalMatchNickname;
                    killerTeam = netSetup.GetEffectiveTeam();
                    weaponName = "FALL";
                }

                netSetup.ClearLastAttacker();
                netSetup.CmdReportPlayerDeath(killerNick, killerTeam, weaponName);
                StartCoroutine(MultiplayerRespawnRoutine());
            }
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
        IsLocalRespawning = true;
        LocalRespawnRemaining = respawnTimer;

        NetworkPlayerSetup netSetup = GetComponentInParent<NetworkPlayerSetup>();
        if (netSetup != null && NetworkClient.ready)
            netSetup.CmdSetRespawning(true);

        RigidController rc = GetComponent<RigidController>();
        if (rc != null) rc.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            if (!rb.isKinematic)
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            rb.isKinematic = true;
        }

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
            LocalRespawnRemaining = Mathf.Max(0f, respawnTimer);
            yield return null;
        }
        LocalRespawnRemaining = 0f;

        int team = netSetup != null ? netSetup.GetEffectiveTeam() : MultiplayerMenuUI.LocalMatchTeam;

        if (netSetup != null)
            yield return StartCoroutine(netSetup.RespawnTeleportRoutine(team));

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.WakeUp();
        }

        hitPoints = totalHp > 0f ? totalHp : 300f;
        if (rc != null) rc.enabled = true;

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

        if (netSetup != null)
        {
            netSetup.ClearLastAttacker();
            if (NetworkClient.ready)
                netSetup.CmdSetRespawning(false);
        }

        isRespawning = false;
        IsLocalRespawning = false;
        LocalRespawnRemaining = 0f;
    }

    public virtual void Main() { }
}