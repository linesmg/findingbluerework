using System;
using UnityEngine;

[Serializable]
public class RotorHit : MonoBehaviour
{
	public GameObject hitPrefab;

	public virtual void OnTriggerEnter()
	{
		UnityEngine.Object.Instantiate(hitPrefab, base.transform.position, base.transform.rotation);
	}

	public virtual void OnCollisionEnter(Collision collision)
	{
		ContactPoint contactPoint = collision.contacts[0];
	}

	public virtual void Main()
	{
	}
}
