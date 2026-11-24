using System;
using UnityEngine;

[Serializable]
public class rotation_universal : MonoBehaviour
{
	public Vector3 mySpeed;

	public rotation_universal()
	{
		mySpeed = new Vector3(0f, 0f, 0f);
	}

	public virtual void Update()
	{
		base.transform.Rotate(mySpeed);
	}

	public virtual void Main()
	{
	}
}
