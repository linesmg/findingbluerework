using System;
using UnityEngine;

[Serializable]
public class LiftTrapAttack : MonoBehaviour
{
	public float hitPoints;

	private bool callFunction;

	public LiftTrapAttack()
	{
		hitPoints = 300f;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Enemy"))
		{
			other.SendMessageUpwards("ApplyDamage", hitPoints, SendMessageOptions.DontRequireReceiver);
		}
		if (other.CompareTag("Player"))
		{
			other.SendMessageUpwards("PlayerDamage", hitPoints, SendMessageOptions.DontRequireReceiver);
		}
	}

	public virtual void Main()
	{
	}
}
