using System;
using System.Collections.Generic;

public class FPS_Weapons : FPS_Root
{
	[Serializable]
	public class Weapon
	{
		public string name;

		public int index;

		public Action Fire;

		public Action HideWeapon;

		public Action ShowWeapon;

		public Action Reload;
	}

	private static List<Weapon> weaponList = new List<Weapon>();

	private static int currentWeaponIndex;

	private static int i;

	public static void AddWeapon(Weapon weapon)
	{
		weaponList.Add(weapon);
	}

	public static void RemoveWeapon(Weapon weapon)
	{
		weaponList.Remove(weapon);
	}

	public static void SwitchWeapon(int index)
	{
		for (i = 0; i < weaponList.Count; i++)
		{
			if (weaponList[i].index == index)
			{
				weaponList[currentWeaponIndex].HideWeapon();
				currentWeaponIndex = i;
			}
		}
	}

	public static void SwitchWeapon(string name)
	{
		for (i = 0; i < weaponList.Count; i++)
		{
			if (weaponList[i].name == name)
			{
				weaponList[currentWeaponIndex].HideWeapon();
				currentWeaponIndex = i;
			}
		}
	}

	public static void SwitchWeapon()
	{
		weaponList[currentWeaponIndex].HideWeapon();
		if (currentWeaponIndex + 1 >= weaponList.Count)
		{
			currentWeaponIndex = 0;
		}
		else
		{
			currentWeaponIndex++;
		}
	}

	public static void ForceSwitchWeapon(int index)
	{
		for (i = 0; i < weaponList.Count; i++)
		{
			if (weaponList[i].index == index)
			{
				currentWeaponIndex = i;
				FinishedHiding();
			}
		}
	}

	public static void FinishedHiding()
	{
		weaponList[currentWeaponIndex].ShowWeapon();
	}

	public static List<Weapon> GetWeaponList()
	{
		return weaponList;
	}

	public static Weapon GetCurrentWeapon()
	{
		return weaponList[currentWeaponIndex];
	}
}
