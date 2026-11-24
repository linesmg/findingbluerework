using System;
using UnityEngine;

[Serializable]
public class RotateGrenade : MonoBehaviour
{
	public Transform explosionPrefab;

	public float rotationSpeed;

	public RotateGrenade()
	{
		rotationSpeed = 100f;
	}

	public virtual void Update()
	{
		base.transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
	}

	public virtual void OnCollisionEnter(Collision collision)
	{
		ContactPoint contactPoint = collision.contacts[0];
		Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, contactPoint.normal);
		Vector3 point = contactPoint.point;
		UnityEngine.Object.Instantiate(explosionPrefab, point, quaternion);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public virtual void Main()
	{
	}
}
