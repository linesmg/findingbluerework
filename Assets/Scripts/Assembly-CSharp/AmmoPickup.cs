using System;
using UnityEngine;

[Serializable]
public class AmmoPickup : MonoBehaviour
{
	public string ammo;

	public int bullets;

	public AudioClip sound;

	private SaveTool stScript;

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
	}

	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		itemStatus itemStatus2 = null;
		itemStatus2 = (itemStatus)GameObject.Find("02ItemStatus").GetComponent("itemStatus");
		if (other.CompareTag("Player") || other.CompareTag("Vehicle"))
		{
			if (ammo == "a1")
			{
				itemStatus2.a1 += bullets;
			}
			if (ammo == "a2")
			{
				itemStatus2.a2 += bullets;
			}
			if (ammo == "a3")
			{
				itemStatus2.a3 += bullets;
			}
			if (ammo == "a4")
			{
				itemStatus2.a4 += bullets;
			}
			if (ammo == "a5")
			{
				itemStatus2.a5 += bullets;
			}
			if (ammo == "a6")
			{
				itemStatus2.a6 += bullets;
			}
			if (ammo == "a7")
			{
				itemStatus2.a7 += bullets;
			}
			if (ammo == "blueKey")
			{
				itemStatus2.blueKey++;
			}
			if (ammo == "redKey")
			{
				itemStatus2.redKey++;
			}
			if (ammo == "greenKey")
			{
				itemStatus2.greenKey++;
			}
			if (stScript.soundOn == 0 && sound != null)
			{
				AudioSource.PlayClipAtPoint(sound, base.transform.position);
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public virtual void Main()
	{
	}
}
