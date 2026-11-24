using System;
using UnityEngine;

[Serializable]
public class rotor_speed : MonoBehaviour
{
	public float windspeed;

	private float WSc;

	public rotor_speed()
	{
		windspeed = 60f;
	}

	public virtual void Update()
	{
		WSc = windspeed * Time.deltaTime;
		base.transform.Rotate(0f, WSc, 0f, Space.Self);
	}

	public virtual void Main()
	{
		base.transform.Rotate(0f, UnityEngine.Random.Range(0f, 180f), 0f, Space.Self);
	}
}
