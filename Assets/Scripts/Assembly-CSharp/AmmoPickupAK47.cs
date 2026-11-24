using System;
using UnityEngine;

[Serializable]
public class AmmoPickupAK47 : MonoBehaviour
{
	public int id;

	public WeaponManager bbb;

	public AudioClip sound;

	public virtual void Start()
	{
		bbb = (WeaponManager)UnityEngine.Object.FindObjectOfType(typeof(WeaponManager));
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			WeaponScriptNEW weaponScriptNEW = (WeaponScriptNEW)bbb.weaponsInUse[id].gameObject.transform.GetComponent("WeaponScriptNEW");
			weaponScriptNEW.bulletsLeft += 12;
			AudioSource.PlayClipAtPoint(sound, base.transform.position);
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public virtual void Main()
	{
	}
}
