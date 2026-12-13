using System;
using UnityEngine;

[Serializable]
public class eqPickup : MonoBehaviour
{
	public int weaponNo;

	private WeaponManager bbb;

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
		bbb = (WeaponManager)UnityEngine.Object.FindObjectOfType(typeof(WeaponManager));
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			if (bbb != null)
			{
				if (weaponNo == 1) bbb.eqmt1 = true;
				if (weaponNo == 2) bbb.eqmt2 = true;
				if (weaponNo == 3) bbb.eqmt3 = true;
				if (weaponNo == 4) bbb.eqmt4 = true;
				if (weaponNo == 5) bbb.eqmt5 = true;
				if (weaponNo == 6) bbb.eqmt6 = true;
				if (weaponNo == 7) bbb.eqmt7 = true;
				if (weaponNo == 8) bbb.eqmt8 = true;
				if (weaponNo == 9) bbb.eqmt9 = true;
				if (weaponNo == 10) bbb.eqmt10 = true;
			}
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