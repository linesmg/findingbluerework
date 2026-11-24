using System;
using UnityEngine;

[Serializable]
[RequireComponent(typeof(Rigidbody))]
public class DamageReceiver : MonoBehaviour
{
	public float hitPoints;

	public float detonationDelay;

	public Transform explosion;

	public Rigidbody deadReplacement;

	public DamageReceiver()
	{
		hitPoints = 100f;
	}

	public virtual void ApplyDamage(float damage)
	{
		if (!(hitPoints > 0f))
		{
			return;
		}
		hitPoints -= damage;
		if (!(hitPoints > 0f))
		{
			ParticleEmitter particleEmitter = (ParticleEmitter)GetComponentInChildren(typeof(ParticleEmitter));
			if ((bool)particleEmitter)
			{
				particleEmitter.emit = true;
			}
			Invoke("DelayedDetonate", detonationDelay);
		}
	}

	public virtual void DelayedDetonate()
	{
		BroadcastMessage("Detonate");
	}

	public virtual void Detonate()
	{
		UnityEngine.Object.Destroy(base.gameObject);
		if ((bool)explosion)
		{
			UnityEngine.Object.Instantiate(explosion, base.transform.position, base.transform.rotation);
		}
		if ((bool)deadReplacement)
		{
			Rigidbody rigidbody = UnityEngine.Object.Instantiate(deadReplacement, base.transform.position, base.transform.rotation);
			rigidbody.GetComponent<Rigidbody>().velocity = GetComponent<Rigidbody>().velocity;
			rigidbody.angularVelocity = GetComponent<Rigidbody>().angularVelocity;
		}
		ParticleEmitter particleEmitter = (ParticleEmitter)GetComponentInChildren(typeof(ParticleEmitter));
		if ((bool)particleEmitter)
		{
			particleEmitter.emit = false;
			particleEmitter.transform.parent = null;
		}
	}

	public virtual void Main()
	{
	}
}
