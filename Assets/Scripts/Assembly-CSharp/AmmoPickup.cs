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
		GameObject saveObj = GameObject.Find("SaveTool");
		if (saveObj != null)
		{
			stScript = saveObj.GetComponent<SaveTool>();
		}
	}

	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		GameObject itemObj = GameObject.Find("02ItemStatus");
		itemStatus itemStatus2 = itemObj != null ? itemObj.GetComponent<itemStatus>() : null;
		if (itemStatus2 == null)
		{
			return;
		}
		if (other.CompareTag("Player") || other.CompareTag("Vehicle"))
		{
			if (ammo == "a1") itemStatus2.a1 += bullets;
			if (ammo == "a2") itemStatus2.a2 += bullets;
			if (ammo == "a3") itemStatus2.a3 += bullets;
			if (ammo == "a4") itemStatus2.a4 += bullets;
			if (ammo == "a5") itemStatus2.a5 += bullets;
			if (ammo == "a6") itemStatus2.a6 += bullets;
			if (ammo == "a7") itemStatus2.a7 += bullets;
			if (ammo == "blueKey") itemStatus2.blueKey++;
			if (ammo == "redKey") itemStatus2.redKey++;
			if (ammo == "greenKey") itemStatus2.greenKey++;

			float vol = PlayerPrefs.GetFloat("SoundVolume", 1f);
			bool soundOn = vol > 0.01f && (stScript == null || stScript.soundOn != 0);
			if (soundOn && sound != null)
			{
				AudioSource.PlayClipAtPoint(sound, base.transform.position, vol);
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public virtual void Main()
	{
	}
}