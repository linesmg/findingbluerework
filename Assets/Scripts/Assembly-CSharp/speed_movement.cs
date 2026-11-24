using System;
using UnityEngine;

[Serializable]
public class speed_movement : MonoBehaviour
{
	public GameObject plant001;

	public float animation_speed;

	public speed_movement()
	{
		animation_speed = 1.01f;
	}

	public virtual void Start()
	{
		plant001.GetComponent<Animation>()["idle"].speed = animation_speed;
	}

	public virtual void Main()
	{
	}
}
