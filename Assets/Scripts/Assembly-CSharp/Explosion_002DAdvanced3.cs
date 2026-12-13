using System.Collections;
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

    private SaveTool stScript;

    private float SoundVolume => PlayerPrefs.GetFloat("SoundVolume", 1f);
    private bool SoundOn => SoundVolume > 0.01f && (stScript == null || stScript.soundOn != 0);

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

        foreach (Collider col in objectsInRange)
        {
            if (col == null) continue;

            if (Physics.Raycast(explosionPosition, col.transform.position - explosionPosition, out RaycastHit hit))
            {
                string tag = hit.transform.tag;
                Vector3 closestPoint = col.ClosestPointOnBounds(explosionPosition);
                float distance = Vector3.Distance(closestPoint, explosionPosition);
                float dmg = (1f - Mathf.Clamp01(distance / explosionRadius)) * explosionDamage;

                if (tag == "Enemy")
                {
                    col.SendMessageUpwards("ApplyDamage", dmg, SendMessageOptions.DontRequireReceiver);
                    col.SendMessageUpwards("Exploasion", dmg, SendMessageOptions.DontRequireReceiver);
                }
                else if (tag == "Player" && damagePlayers)
                {
                    col.SendMessageUpwards("PlayerDamage", Mathf.RoundToInt(dmg), SendMessageOptions.DontRequireReceiver);
                    col.SendMessageUpwards("ApplyDamage", dmg, SendMessageOptions.DontRequireReceiver);
                }
                else if (tag == "canBeUsed" || tag == "Wood" || tag == "Metal")
                {
                    col.SendMessageUpwards("ApplyDamage", dmg, SendMessageOptions.DontRequireReceiver);
                }
            }
        }

        foreach (Collider col in objectsInRange)
        {
            if (col == null) continue;
            Rigidbody rb = col.GetComponent<Rigidbody>();
            if (rb != null && !col.CompareTag("Pause") && !col.CompareTag("Missile"))
            {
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