using System;
using UnityEngine;

[Serializable]
public class LiftScript : MonoBehaviour
{
	public Transform platform;

	public GameObject player;

	public virtual void Start()
	{
		if (player == null)
		{
			player = GameObject.FindWithTag("Player");
		}
	}

	public virtual void OnTriggerEnter(Collider otherObj)
	{
		if (otherObj.tag == "Player")
		{
			Transform transform = platform;
			GameObject gameObject = player;
			gameObject.transform.parent = transform.transform;
		}
	}

	public virtual void OnTriggerExit(Collider otherObj)
	{
		if (otherObj.tag == "Player")
		{
			Transform transform = platform;
			GameObject gameObject = player;
			gameObject.transform.parent = null;
		}
	}

	public virtual void Main()
	{
	}
}
