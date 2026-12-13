using System;
using UnityEngine;

[Serializable]
public class SprayScript : MonoBehaviour
{
    public string targetTag;

    private float trueDamage;

    public float trueForce;

    public float damage;

    public bool isActive;

    private ParticleEmitter[] emitters;

    private int i;

    public virtual void Awake()
    {
        EnsureEmitters();
        isActive = false;
    }

    private void EnsureEmitters()
    {
        if (emitters == null || emitters.Length == 0)
        {
            emitters = base.gameObject.GetComponentsInChildren<ParticleEmitter>(true);
        }
    }

    public virtual void OnParticleCollision(GameObject hitObj)
    {
        if (hitObj == null) return;

        float num = Vector3.Distance(hitObj.transform.position, base.transform.position);
        if (!(num <= 100f))
        {
            trueDamage = 75f * Mathf.Pow(0.99f, 22f) * Time.deltaTime;
        }
        else if (!(num >= 100f) && !(num <= 10f))
        {
            trueDamage = 75f * Mathf.Pow(0.99f, (num - 10f) / 4f) * Time.deltaTime;
        }

        Collider col = hitObj.GetComponent<Collider>();
        if (col != null)
        {
            if (targetTag == "enemy" && (hitObj.transform.tag == "Enemy" || hitObj.transform.tag == "Metal" || hitObj.transform.tag == "canBeUsed"))
            {
                col.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
            }
            if (targetTag == "player" && hitObj.transform.tag == "Player")
            {
                col.SendMessageUpwards("PlayerDamage", damage, SendMessageOptions.DontRequireReceiver);
            }
        }

        Rigidbody rigidbody = hitObj.GetComponent<Rigidbody>();
        if (rigidbody != null)
        {
            Vector3 force = -Vector3.Normalize(base.transform.position - hitObj.transform.position) * trueForce;
            rigidbody.AddForce(force);
        }
    }

    public virtual void ToggleActive(bool activate)
    {
        EnsureEmitters();
        isActive = activate;

        if (emitters != null)
        {
            for (int k = 0; k < emitters.Length; k++)
            {
                ParticleEmitter pe = emitters[k];
                if (pe == null) continue;

                if (activate)
                {
                    if (!pe.gameObject.activeSelf) pe.gameObject.SetActive(true);
                    Renderer r = pe.GetComponent<Renderer>();
                    if (r != null) r.enabled = true;
                    pe.emit = true;
                }
                else
                {
                    pe.emit = false;
                }
            }
        }

        ParticleSystem[] systems = base.gameObject.GetComponentsInChildren<ParticleSystem>(true);
        for (int k = 0; k < systems.Length; k++)
        {
            ParticleSystem ps = systems[k];
            if (ps == null) continue;

            if (activate)
            {
                if (!ps.gameObject.activeSelf) ps.gameObject.SetActive(true);
                Renderer r = ps.GetComponent<Renderer>();
                if (r != null) r.enabled = true;
                var emission = ps.emission;
                emission.enabled = true;
                if (!ps.isPlaying) ps.Play(true);
            }
            else
            {
                var emission = ps.emission;
                emission.enabled = false;
                ps.Stop(true);
            }
        }
    }

    public virtual void Main()
    {
    }
}