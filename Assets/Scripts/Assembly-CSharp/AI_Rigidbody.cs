using System;
using UnityEngine;

[Serializable]
public class AI_Rigidbody : MonoBehaviour
{
	public float maxSpeed;

	public float force;

	public AI_Rigidbody()
	{
		maxSpeed = 7f;
		force = 8f;
	}

	public virtual void Awake()
	{
		GetComponent<Rigidbody>().freezeRotation = true;
	}

	public virtual void FixedUpdate()
	{
		if (!(GetComponent<Rigidbody>().velocity.magnitude >= maxSpeed))
		{
			GetComponent<Rigidbody>().AddForce(base.transform.rotation * Vector3.forward);
			GetComponent<Rigidbody>().AddForce(base.transform.rotation * Vector3.right);
		}
	}

	public virtual void Main()
	{
	}
}
