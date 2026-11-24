using System;
using UnityEngine;

[Serializable]
public class SentryGun : MonoBehaviour
{
	public float attackRange;

	public float shootAngleDistance;

	public Transform target;

	public SentryGun()
	{
		attackRange = 30f;
		shootAngleDistance = 10f;
	}

	public virtual void Start()
	{
		if (target == null && (bool)GameObject.FindWithTag("Player"))
		{
			target = GameObject.FindWithTag("Player").transform;
		}
	}

	public virtual void Update()
	{
		if (!(target == null) && CanSeeTarget())
		{
			Vector3 position = target.position;
			Quaternion b = Quaternion.LookRotation(position - base.transform.position, Vector3.up);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, Time.deltaTime * 2f);
			Vector3 vector = base.transform.TransformDirection(Vector3.forward);
			Vector3 to = target.position - base.transform.position;
			if (!(Vector3.Angle(vector, to) >= shootAngleDistance))
			{
				SendMessage("Fire");
			}
		}
	}

	public virtual bool CanSeeTarget()
	{
		int num;
		if (!(Vector3.Distance(base.transform.position, target.position) <= attackRange))
		{
			num = 0;
		}
		else
		{
			RaycastHit hitInfo = default(RaycastHit);
			num = ((Physics.Linecast(base.transform.position, target.position, out hitInfo) && hitInfo.transform == target) ? 1 : 0);
		}
		return (byte)num != 0;
	}

	public virtual void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position, attackRange);
	}

	public virtual void Main()
	{
	}
}
