using System;
using UnityEngine;

[Serializable]
public class rotation : MonoBehaviour
{
	public float rotationSpeed;

	public rotation()
	{
		rotationSpeed = 100f;
	}

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		base.transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
	}

	public virtual void Main()
	{
	}
}
