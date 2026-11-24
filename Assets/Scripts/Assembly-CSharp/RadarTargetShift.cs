using System;
using UnityEngine;

[Serializable]
public class RadarTargetShift : MonoBehaviour
{
	public Transform player;

	public Transform car;

	public Transform car2;

	public Transform car3;

	public Transform heli;

	public bool pt;

	public bool ct;

	public bool ct2;

	public bool ct3;

	public bool ht;

	public Transform radar;

	public Transform radarCamera;

	private Vector3 cPos;

	public float targetHeight;

	private float x;

	public virtual void Awake()
	{
		player = GameObject.FindWithTag("Player").transform;
	}

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (pt && !ct && !ht && !ct2 && !ct3)
		{
			x = player.eulerAngles.y;
			cPos = player.position + new Vector3(0f, targetHeight, 0f);
			if (radar != null)
			{
				radar.position = cPos;
				radarCamera.rotation = Quaternion.Euler(90f, x, 0f);
			}
		}
		if (pt && ct && !ht && !ct2 && !ct3)
		{
			x = car.eulerAngles.y;
			cPos = car.position + new Vector3(0f, targetHeight, 0f);
			if (radar != null)
			{
				radar.position = cPos;
				radarCamera.rotation = Quaternion.Euler(90f, x, 0f);
			}
		}
		if (pt && !ct && ht && !ct2 && !ct3)
		{
			x = heli.eulerAngles.y;
			cPos = heli.position + new Vector3(0f, targetHeight, 0f);
			if (radar != null)
			{
				radar.position = cPos;
				radarCamera.rotation = Quaternion.Euler(90f, x, 0f);
			}
		}
		if (pt && !ct && !ht && ct2 && !ct3)
		{
			x = car2.eulerAngles.y;
			cPos = car2.position + new Vector3(0f, targetHeight, 0f);
			if (radar != null)
			{
				radar.position = cPos;
				radarCamera.rotation = Quaternion.Euler(90f, x, 0f);
			}
		}
		if (pt && !ct && !ht && !ct2 && ct3)
		{
			x = car3.eulerAngles.y;
			cPos = car3.position + new Vector3(0f, targetHeight, 0f);
			if (radar != null)
			{
				radar.position = cPos;
				radarCamera.rotation = Quaternion.Euler(90f, x, 0f);
			}
		}
	}

	public virtual void Main()
	{
	}
}
