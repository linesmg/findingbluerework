using System;
using UnityEngine;

public class M_TracerBullet : MonoBehaviour, I_Shoot
{
	[Serializable]
	public class BulletInfo
	{
		public float distance = 500f;
	}

	public BulletInfo bulletInfo = new BulletInfo();

	public O_HandleImpact handleImpact = new O_HandleImpact();

	private RaycastHit hitInfo;

	private Transform trans;

	private void Awake()
	{
		trans = base.transform;
	}

	public void Shoot()
	{
		if (Physics.Raycast(new Ray(trans.position, trans.forward), out hitInfo, bulletInfo.distance))
		{
			try
			{
				handleImpact.Impact(hitInfo);
			}
			catch
			{
			}
		}
	}

	private void ReachTarget()
	{
	}
}
