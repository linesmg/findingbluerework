using System;
using UnityEngine;

[Serializable]
public class StabilizeKickback : MonoBehaviour
{
	public float returnSpeed;

	public StabilizeKickback()
	{
		returnSpeed = 2f;
	}

	public virtual void Update()
	{
		base.transform.localRotation = Quaternion.Slerp(base.transform.localRotation, Quaternion.identity, Time.deltaTime * returnSpeed);
	}

	public virtual void Main()
	{
	}
}
