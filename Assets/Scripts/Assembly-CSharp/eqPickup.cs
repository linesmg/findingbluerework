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
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
	}

	public virtual void Start()
	{
		bbb = (WeaponManager)UnityEngine.Object.FindObjectOfType(typeof(WeaponManager));
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			if (weaponNo == 1)
			{
				bbb.eqmt1 = true;
			}
			if (weaponNo == 2)
			{
				bbb.eqmt2 = true;
			}
			if (weaponNo == 3)
			{
				bbb.eqmt3 = true;
			}
			if (weaponNo == 4)
			{
				bbb.eqmt4 = true;
			}
			if (weaponNo == 5)
			{
				bbb.eqmt5 = true;
			}
			if (weaponNo == 6)
			{
				bbb.eqmt6 = true;
			}
			if (weaponNo == 7)
			{
				bbb.eqmt7 = true;
			}
			if (weaponNo == 8)
			{
				bbb.eqmt8 = true;
			}
			if (weaponNo == 9)
			{
				bbb.eqmt9 = true;
			}
			if (weaponNo == 10)
			{
				bbb.eqmt10 = true;
			}
			if (stScript.soundOn == 0)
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
