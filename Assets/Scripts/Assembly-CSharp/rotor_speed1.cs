using System;
using UnityEngine;

[Serializable]
public class rotor_speed1 : MonoBehaviour
{
	public float windspeed;

	private float WSc;

	public rotor_speed1()
	{
		windspeed = 60f;
	}

	public virtual void Update()
	{
		WSc = windspeed * Time.deltaTime;
		base.transform.Rotate(0f, 0f, 0f - WSc, Space.Self);
	}

	public virtual void Main()
	{
	}
}
