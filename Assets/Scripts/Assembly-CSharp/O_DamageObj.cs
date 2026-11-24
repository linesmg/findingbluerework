using System;
using UnityEngine;

[Serializable]
public class O_DamageObj
{
	[Serializable]
	public class GiveDamage
	{
		public int damage;

		public TypeOfDamage typeOfDamage;

		public WeaponType weaponType;

		[HideInInspector]
		public RaycastHit hitInfo;

		[HideInInspector]
		public Transform trans;
	}

	public enum WeaponType
	{
		Laser = 0,
		Projectile = 1,
		Bomb = 2,
		Gas = 3,
		Dart = 4,
		Evil = 5,
		Heavenly = 6,
		Explosion = 7,
		Melee = 8
	}

	public enum TypeOfDamage
	{
		Heavy = 0,
		Regular = 1,
		Light = 2,
		None = 3
	}

	public GiveDamage damageInfo = new GiveDamage();

	public O_DamageObj SetObject(RaycastHit hit, Transform trans)
	{
		damageInfo.hitInfo = hit;
		damageInfo.trans = trans;
		return this;
	}
}
