using System;
using UnityEngine;

public class M_RegularBullet : M_GenericBullet
{
	[Serializable]
	public class BulletInfo
	{
		public float distance = 500f;

		public LayerMask layerMask;

		public float forceApplied = 3.5f;
	}

	public BulletInfo bulletInfo = new BulletInfo();

	public O_HandleImpact handleImpact = new O_HandleImpact();

	public O_DamageObj damageInfo = new O_DamageObj();

	private RaycastHit hitInfo;

	private Transform trans;

	private GameObject obj;

	private void Awake()
	{
		trans = base.transform;
		obj = base.gameObject;
	}

	public override void Shoot()
	{
		if (Physics.Raycast(new Ray(trans.position, trans.forward), out hitInfo, bulletInfo.distance, bulletInfo.layerMask))
		{
			try
			{
				handleImpact.Impact(hitInfo);
				hitInfo.transform.SendMessage("TakeDamage", damageInfo.SetObject(hitInfo, trans), SendMessageOptions.DontRequireReceiver);
				if (hitInfo.rigidbody != null)
				{
					hitInfo.rigidbody.AddForceAtPosition(trans.TransformDirection(Vector3.forward) * bulletInfo.forceApplied, hitInfo.point);
				}
			}
			catch
			{
			}
		}
		this.obj.SetActive(false);
	}

	private void ReachTarget()
	{
	}

	private void TakeDamage(O_DamageObj damageObj)
	{
	}

	private void OnDestroy()
	{
		S_ObjectSpawner<Transform>.ClearOutDictionary();
	}
}
