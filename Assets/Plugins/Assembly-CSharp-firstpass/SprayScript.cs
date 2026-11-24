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
		emitters = base.gameObject.GetComponentsInChildren<ParticleEmitter>();
		isActive = false;
	}

	public virtual void OnParticleCollision(GameObject hitObj)
	{
		float num = Vector3.Distance(hitObj.transform.position, base.transform.position);
		if (!(num <= 100f))
		{
			trueDamage = 75f * Mathf.Pow(0.99f, 22f) * Time.deltaTime;
		}
		else if (!(num >= 100f) && !(num <= 10f))
		{
			trueDamage = 75f * Mathf.Pow(0.99f, (num - 10f) / 4f) * Time.deltaTime;
		}
		object[] array = new object[2] { trueDamage, true };
		if (targetTag == "enemy" && (hitObj.transform.tag == "Enemy" || hitObj.transform.tag == "Metal" || hitObj.transform.tag == "canBeUsed"))
		{
			hitObj.GetComponent<Collider>().SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
			Debug.Log("trueDamage=" + damage);
		}
		if (targetTag == "player" && hitObj.transform.tag == "Player")
		{
			hitObj.GetComponent<Collider>().SendMessageUpwards("PlayerDamage", damage, SendMessageOptions.DontRequireReceiver);
			Debug.Log("PlayerDamage=" + damage);
		}
		if ((bool)(Rigidbody)hitObj.GetComponent(typeof(Rigidbody)))
		{
			Rigidbody rigidbody = (Rigidbody)hitObj.GetComponent(typeof(Rigidbody));
			Vector3 force = -Vector3.Normalize(base.transform.position - hitObj.transform.position) * trueForce;
			rigidbody.AddForce(force);
		}
	}

	public virtual void ToggleActive(bool activate)
	{
		if (!activate)
		{
			isActive = false;
			int i = 0;
			ParticleEmitter[] array = emitters;
			for (int num = array.Length; i < num; i++)
			{
				array[i].emit = false;
			}
		}
		else
		{
			isActive = true;
			int j = 0;
			ParticleEmitter[] array2 = emitters;
			for (int num2 = array2.Length; j < num2; j++)
			{
				array2[j].emit = true;
			}
		}
	}

	public virtual void Main()
	{
	}
}
