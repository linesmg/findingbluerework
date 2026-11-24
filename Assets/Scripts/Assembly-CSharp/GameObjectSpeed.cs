using System;
using UnityEngine;

[Serializable]
public class GameObjectSpeed : MonoBehaviour
{
	public float speed;

	private Vector3 lastPosition;

	private float damage;

	public GameObjectSpeed()
	{
		lastPosition = Vector3.zero;
		damage = 200f;
	}

	public virtual void FixedUpdate()
	{
		speed = (base.transform.position - lastPosition).magnitude;
		lastPosition = base.transform.position;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (!(speed <= 0.3f) && (other.CompareTag("Enemy") || other.CompareTag("Metal") || other.CompareTag("canBeUsed")))
		{
			other.gameObject.BroadcastMessage("ApplyDamage", speed * damage, SendMessageOptions.DontRequireReceiver);
		}
	}

	public virtual void Main()
	{
	}
}
