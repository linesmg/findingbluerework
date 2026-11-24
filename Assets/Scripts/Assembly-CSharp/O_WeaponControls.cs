using System;
using System.Collections.Generic;
using UnityEngine;

public class O_WeaponControls
{
	[HideInInspector]
	public List<M_GenericGun> guns = new List<M_GenericGun>();

	[HideInInspector]
	public M_GenericGun currentGun;

	[HideInInspector]
	public int currentGunNum;

	private Action del;

	public int SwitchWeapon()
	{
		currentGunNum++;
		if (currentGunNum >= guns.Count)
		{
			currentGunNum = 0;
		}
		del = WeaponJustSwitchedOut;
		currentGun.SwitchOutWeapon(del);
		return currentGunNum;
	}

	public int SwitchWeapon(int weaponNum)
	{
		if (weaponNum < guns.Count && weaponNum >= 0)
		{
			currentGunNum = weaponNum;
		}
		del = WeaponJustSwitchedOut;
		currentGun.SwitchOutWeapon(del);
		return currentGunNum;
	}

	public void WeaponJustSwitchedOut()
	{
		currentGun = guns[currentGunNum];
		currentGun.SwitchInWeapon();
	}

	public void Init(O_GeneralInfo info)
	{
		guns.AddRange(info.agent.GetComponentsInChildren<M_GenericGun>());
		currentGun = guns[0];
	}
}
