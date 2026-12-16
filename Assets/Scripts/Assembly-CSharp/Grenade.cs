using Mirror;
using UnityEngine;

public class Grenade : MonoBehaviour
{
    private Transform thisTransform;
    public float minY = -10f;
    public GameObject smoke;
    public GameObject explosionEmitter;
    public float explosionTime;
    public float explosionRadius;
    public float power = 3200f;
    private float timer;
    public AudioClip nearSounds;
    public float farSoundDistance = 25f;
    private bool exploded;
    private SaveTool stScript;

    [HideInInspector] public bool isLocalOwner = true;

    public void SetLocalOwner(bool localOwner)
    {
        isLocalOwner = localOwner;
    }

    public virtual void Awake()
    {
        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();
    }

    public virtual void Start()
    {
        PlaySound();
        exploded = false;
        timer = 0f;
        thisTransform = transform;
    }

    public virtual void Detonate()
    {
        if (exploded) return;
        exploded = true;

        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            rend.enabled = false;
            if (smoke != null && smoke.scene.IsValid()) Destroy(smoke);
        }
        else
        {
            foreach (Renderer r in GetComponentsInChildren<Renderer>())
            {
                if (r != null) r.enabled = false;
            }
        }

        bool canApplyImpact = !NetworkClient.active || isLocalOwner;
        if (canApplyImpact && explosionRadius > 0f)
        {
            Vector3 position = thisTransform.position;
            Collider[] colliders = Physics.OverlapSphere(position, explosionRadius);

            if (colliders != null)
            {
                foreach (Collider col in colliders)
                {
                    if (col == null) continue;
                    if (NetworkClient.active && col.GetComponentInParent<NetworkPlayerSetup>() != null)
                        continue;

                    col.gameObject.SendMessage("Destruct", SendMessageOptions.DontRequireReceiver);

                    Rigidbody rb = col.GetComponent<Rigidbody>();
                    if (rb == null && col.transform.parent != null)
                        rb = col.transform.parent.GetComponent<Rigidbody>();

                    if (rb != null)
                    {
                        rb.isKinematic = false;
                        rb.AddExplosionForce(power, position, explosionRadius, 3f);
                    }

                    if (col.CompareTag("glass"))
                    {
                        col.gameObject.SendMessage("BreakAll", SendMessageOptions.DontRequireReceiver);
                    }
                }
            }
        }

        gameObject.SendMessage("Explode", SendMessageOptions.DontRequireReceiver);
        if (explosionEmitter != null)
        {
            GameObject exp = Instantiate(explosionEmitter, transform.position, Quaternion.identity);
            exp.BroadcastMessage("SetLocalOwner", isLocalOwner, SendMessageOptions.DontRequireReceiver);
        }
    }

    public virtual void PlaySound()
    {
        AudioSource audio = GetComponent<AudioSource>();
        float vol = PlayerPrefs.GetFloat("SoundVolume", 1f);
        if (audio != null && nearSounds != null && vol > 0.01f && (stScript == null || stScript.soundOn != 0))
        {
            audio.PlayOneShot(nearSounds, vol);
        }
    }

    public virtual void Update()
    {
        if (thisTransform.position.y < minY)
        {
            Destroy(gameObject);
            return;
        }

        if (exploded && timer > 0f)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                Destroy(gameObject);
            }
        }
    }

    public virtual void OnCollisionEnter(Collision c)
    {
        if (!exploded)
        {
            Detonate();
            Destroy(gameObject);
        }
    }

    public virtual void OnCollisionStay(Collision c)
    {
        if (!exploded)
        {
            Detonate();
            Destroy(gameObject);
        }
    }

    public virtual void OnCollisionExit(Collision c)
    {
        if (!exploded)
        {
            Detonate();
            Destroy(gameObject);
        }
    }
}