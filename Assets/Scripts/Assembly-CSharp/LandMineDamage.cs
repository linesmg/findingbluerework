using System;
using UnityEngine;

[Serializable]
public class LandMineDamage : MonoBehaviour
{
	public float hitPoints;

	public Transform explosion;

	private bool callFunction;

	public LandMineDamage()
	{
		hitPoints = 300f;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Enemy"))
		{
			other.SendMessageUpwards("ApplyDamage", hitPoints, SendMessageOptions.DontRequireReceiver);
			Explosion();
		}
		if (other.CompareTag("Player"))
		{
			other.SendMessageUpwards("PlayerDamage", hitPoints, SendMessageOptions.DontRequireReceiver);
			Explosion();
		}
	}

	public virtual void ApplyDamage()
	{
		Explosion();
	}

	public virtual void Explosion()
	{
		if (!callFunction)
		{
			callFunction = true;
			UnityEngine.Object.Instantiate(explosion, base.transform.position, base.transform.rotation);
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public virtual void Main()
	{
	}
}
