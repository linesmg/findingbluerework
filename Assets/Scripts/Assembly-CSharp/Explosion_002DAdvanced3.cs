using System.Collections;
using System.Collections.Generic;
using Mirror;
using UnityEngine;

public class Explosion_002DAdvanced3 : MonoBehaviour
{
    public float explosionRadius = 5f;
    public float explosionPower = 10f;
    public float explosionDamage = 100f;
    public float explosionTimeout = 2f;
    public bool destryObject = true;
    public bool damagePlayers = false;
    public AudioClip[] explosionSounds;

    [HideInInspector] public bool isLocalOwner = true;
    [HideInInspector] public string attackerNick = "";
    [HideInInspector] public int attackerTeam = -1;
    [HideInInspector] public string weaponName = "RPG";

    private SaveTool stScript;

    private float SoundVolume => PlayerPrefs.GetFloat("SoundVolume", 1f);
    private bool SoundOn => SoundVolume > 0.01f && (stScript == null || stScript.soundOn != 0);

    public void SetLocalOwner(bool localOwner)
    {
        isLocalOwner = localOwner;
    }

    public void SetOwnerInfo(bool localOwner, string nick, int team, string weapon)
    {
        isLocalOwner = localOwner;
        attackerNick = nick;
        attackerTeam = team;
        weaponName = weapon;
    }

    public virtual void Awake()
    {
        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();
    }

    public virtual IEnumerator Start()
    {
        PlaySounds();

        Vector3 explosionPosition = transform.position;
        Collider[] objectsInRange = Physics.OverlapSphere(explosionPosition, explosionRadius);

        bool canDealDamage = !NetworkClient.active || isLocalOwner;
        if (canDealDamage)
        {
            HashSet<NetworkPlayerSetup> damagedNetPlayers = new HashSet<NetworkPlayerSetup>();
            HashSet<Transform> damagedTransforms = new HashSet<Transform>();

            string safeNick = !string.IsNullOrEmpty(attackerNick) ? attackerNick : MultiplayerMenuUI.LocalMatchNickname;
            int safeTeam = attackerTeam >= 0 ? attackerTeam : MultiplayerMenuUI.LocalMatchTeam;
            string safeWeapon = !string.IsNullOrEmpty(weaponName) ? weaponName : "RPG";

            foreach (Collider col in objectsInRange)
            {
                if (col == null) continue;

                Vector3 targetPoint = col.bounds.center;
                Vector3 dir = targetPoint - explosionPosition;
                float rayDist = dir.magnitude;
                bool hasLineOfSight = true;

                if (rayDist > 0.01f && Physics.Raycast(explosionPosition, dir.normalized, out RaycastHit hit, rayDist, ~0, QueryTriggerInteraction.Ignore))
                {
                    if (hit.collider != col && hit.transform.root != col.transform.root)
                        hasLineOfSight = false;
                }

                if (!hasLineOfSight) continue;

                Vector3 closestPoint = col.ClosestPointOnBounds(explosionPosition);
                float distance = Vector3.Distance(closestPoint, explosionPosition);
                float dmg = (1f - Mathf.Clamp01(distance / explosionRadius)) * explosionDamage;
                if (dmg <= 0f) continue;

                NetworkPlayerSetup netPlayer = NetworkClient.active ? col.GetComponentInParent<NetworkPlayerSetup>() : null;
                if (netPlayer != null)
                {
                    if (damagedNetPlayers.Contains(netPlayer)) continue;
                    damagedNetPlayers.Add(netPlayer);

                    if (netPlayer.syncedIsRespawning) continue;

                    if (!netPlayer.isLocalPlayer)
                    {
                        int intDmg = Mathf.RoundToInt(dmg);
                        if (intDmg > 0)
                        {
                            netPlayer.CmdDealDamageToThisPlayer(intDmg, safeNick, safeTeam, safeWeapon);
                            GameHUDController.TriggerHitmarker();
                        }
                    }
                    else if (damagePlayers)
                    {
                        col.SendMessageUpwards("PlayerDamage", Mathf.RoundToInt(dmg), SendMessageOptions.DontRequireReceiver);
                        col.SendMessageUpwards("ApplyDamage", dmg, SendMessageOptions.DontRequireReceiver);
                    }
                    continue;
                }

                if (damagedTransforms.Contains(col.transform)) continue;

                string tag = col.transform.tag;
                if (tag == "Enemy")
                {
                    damagedTransforms.Add(col.transform);
                    col.SendMessageUpwards("ApplyDamage", dmg, SendMessageOptions.DontRequireReceiver);
                    col.SendMessageUpwards("Exploasion", dmg, SendMessageOptions.DontRequireReceiver);
                }
                else if (tag == "Player" && damagePlayers)
                {
                    damagedTransforms.Add(col.transform);
                    col.SendMessageUpwards("PlayerDamage", Mathf.RoundToInt(dmg), SendMessageOptions.DontRequireReceiver);
                    col.SendMessageUpwards("ApplyDamage", dmg, SendMessageOptions.DontRequireReceiver);
                }
                else if (tag == "canBeUsed" || tag == "Wood" || tag == "Metal")
                {
                    damagedTransforms.Add(col.transform);
                    col.SendMessageUpwards("ApplyDamage", dmg, SendMessageOptions.DontRequireReceiver);
                }
            }
        }

        foreach (Collider col in objectsInRange)
        {
            if (col == null) continue;
            Rigidbody rb = col.GetComponent<Rigidbody>();
            if (rb != null && !rb.isKinematic && !col.CompareTag("Pause") && !col.CompareTag("Missile"))
            {
                if (NetworkClient.active && !isLocalOwner && col.GetComponentInParent<NetworkPlayerSetup>() != null)
                    continue;

                rb.AddExplosionForce(explosionPower, explosionPosition, explosionRadius, 3f);
            }
        }

        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null && audio.clip != null && explosionSounds != null && explosionSounds.Length > 0)
        {
            yield return new WaitForSeconds(audio.clip.length);
            Destroy(gameObject);
        }
        else if (destryObject)
        {
            Destroy(gameObject, explosionTimeout);
        }
    }

    public virtual IEnumerator ApplyForce(Rigidbody body)
    {
        yield return new WaitForSeconds(0.4f);
        if (body != null)
        {
            Vector3 direction = body.transform.position - transform.position;
            body.AddForceAtPosition(direction.normalized, transform.position);
        }
    }

    public virtual void PlaySounds()
    {
        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null && explosionSounds != null && explosionSounds.Length > 0)
        {
            AudioClip clip = explosionSounds[Random.Range(0, explosionSounds.Length)];
            audio.clip = clip;
            if (SoundOn && clip != null)
            {
                audio.volume = SoundVolume;
                if (audio.minDistance < 8f) audio.minDistance = 8f;
                audio.Play();
            }
        }
    }

    public virtual void Main() { }
}