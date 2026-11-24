using System;
using UnityEngine;

[Serializable]
public class O_HandleImpact
{
	[Serializable]
	public class DefaultImpact
	{
		public Transform explosionObj;

		public Transform markObj;

		[HideInInspector]
		public O_ObjectSpawner<Transform> objsImpacts;

		[HideInInspector]
		public O_ObjectSpawner<Transform> objsMarks;
	}

	[Serializable]
	public class ImpactObject
	{
		public string name;

		public Transform explosionObj;

		public Transform markObj;

		public M_Surface.Surface surfaceType;

		[HideInInspector]
		public O_ObjectSpawner<Transform> objsImpacts;

		[HideInInspector]
		public O_ObjectSpawner<Transform> objsMarks;
	}

	public DefaultImpact defaultImpact;

	public ImpactObject[] impactObjs;

	private Transform tTrans;

	private int i;

	public void Init()
	{
	}

	public void Impact(RaycastHit hitInfo)
	{
		Quaternion quaternion = Quaternion.LookRotation(hitInfo.normal);
		M_Surface component = hitInfo.transform.GetComponent<M_Surface>();
		bool flag = false;
		if (component != null)
		{
			for (i = 0; i < impactObjs.Length; i++)
			{
				if (impactObjs[i].surfaceType == component.surfaceProp)
				{
					try
					{
						if (impactObjs[i].explosionObj != null)
						{
							S_ObjectSpawner<Transform>.SpawnObject(impactObjs[i].explosionObj, hitInfo.point, quaternion);
						}
						if (impactObjs[i].markObj != null)
						{
							tTrans = S_ObjectSpawner<Transform>.SpawnObject(impactObjs[i].markObj, hitInfo.point, quaternion);
							tTrans.parent = hitInfo.transform;
						}
					}
					catch
					{
					}
					flag = true;
				}
			}
		}
		if (flag)
		{
			return;
		}
		try
		{
			if (defaultImpact.explosionObj != null)
			{
				S_ObjectSpawner<Transform>.SpawnObject(defaultImpact.explosionObj, hitInfo.point, quaternion);
			}
			if (defaultImpact.markObj != null)
			{
				tTrans = S_ObjectSpawner<Transform>.SpawnObject(defaultImpact.markObj, hitInfo.point, quaternion);
				tTrans.parent = hitInfo.transform;
			}
		}
		catch
		{
		}
	}
}
