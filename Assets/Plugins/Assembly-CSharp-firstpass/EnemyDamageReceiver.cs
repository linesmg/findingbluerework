using System;
using Boo.Lang.Runtime;
using UnityEngine;

[Serializable]
public class EnemyDamageReceiver : MonoBehaviour
{
	public float hitPoints;

	public Transform deathEffect;

	public float effectDelay;

	private GameObject[] gos;

	public Rigidbody deadReplacement;

	[HideInInspector]
	public GameObject playerObject;

	public bool useHitEffect;

	public EnemyDamageReceiver()
	{
		hitPoints = 100f;
		useHitEffect = true;
	}

	public virtual void ApplyDamage(object[] Arr)
	{
		if (RuntimeServices.EqualityOperator(Arr[1], true))
		{
			if (!playerObject)
			{
				playerObject = GameObject.FindWithTag("Player");
			}
			if (useHitEffect)
			{
				playerObject.BroadcastMessage("HitEffect");
			}
		}
		if (!(hitPoints > 0f))
		{
			return;
		}
		float num = 0f;
		num = RuntimeServices.UnboxSingle(Arr[0]);
		hitPoints -= num;
		if (!(hitPoints > 0f))
		{
			ParticleEmitter particleEmitter = (ParticleEmitter)GetComponentInChildren(typeof(ParticleEmitter));
			if ((bool)particleEmitter)
			{
				particleEmitter.emit = true;
			}
			Invoke("DelayedDetonate", effectDelay);
		}
	}

	public virtual void DelayedDetonate()
	{
		BroadcastMessage("Detonate");
	}

	public virtual void Detonate()
	{
		if ((bool)deathEffect)
		{
			UnityEngine.Object.Instantiate(deathEffect, base.transform.position, base.transform.rotation);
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
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public virtual void Main()
	{
	}
}
