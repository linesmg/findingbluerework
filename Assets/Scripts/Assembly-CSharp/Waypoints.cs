using System;
using Boo.Lang.Runtime;
using UnityEngine;

[Serializable]
public class Waypoints : MonoBehaviour
{
	public string iconName;

	public float radius;

	public bool orderDirection;

	private Transform[] waypoints;

	private int int_wayIndex;

	private int int_nextIndex;

	private int int_wayLength;

	private Vector3 v3_direction;

	public bool b_isHitRadius;

	public Waypoints()
	{
		iconName = "wayIcon.psd";
		radius = 1f;
	}

	public virtual void Awake()
	{
		waypoints = base.gameObject.GetComponentsInChildren<Transform>();
		int_wayLength = waypoints.Length;
		int_wayIndex = 0;
		int_nextIndex = 1;
		if (!orderDirection)
		{
			int num = (int)Mathf.Floor(UnityEngine.Random.value * (float)int_wayLength);
			while (int_wayIndex == num)
			{
				num = (int)Mathf.Floor(UnityEngine.Random.value * (float)int_wayLength);
			}
			int_nextIndex = num;
		}
		v3_direction = Vector3.zero;
		b_isHitRadius = true;
	}

	public virtual Vector3 StartPosition()
	{
		return waypoints[0].position;
	}

	public virtual Vector3 GetDirection(Transform _AI)
	{
		if (!(Vector3.Distance(_AI.position, waypoints[int_nextIndex].position) > radius))
		{
			if (!b_isHitRadius)
			{
				b_isHitRadius = true;
				int_wayIndex = int_nextIndex;
				if (orderDirection)
				{
					int_nextIndex = (int_nextIndex + 1) % int_wayLength;
				}
				else
				{
					int num = (int)Mathf.Floor(UnityEngine.Random.value * (float)int_wayLength);
					if (int_wayLength > 1)
					{
						while (int_wayIndex == num)
						{
							num = (int)Mathf.Floor(UnityEngine.Random.value * (float)int_wayLength);
						}
					}
					int_nextIndex = num;
				}
			}
		}
		else
		{
			b_isHitRadius = false;
		}
		Vector3 vector = new Vector3(_AI.position.x, waypoints[int_nextIndex].position.y, _AI.position.z);
		v3_direction = (waypoints[int_nextIndex].position - vector).normalized;
		return v3_direction;
	}

	public virtual Vector3 GetDirectionToPlayer(Transform _AI, Transform _player)
	{
		Vector3 vector = new Vector3(_AI.position.x, waypoints[int_wayIndex].position.y, _AI.position.z);
		Vector3 vector2 = new Vector3(_player.position.x, waypoints[int_wayIndex].position.y, _player.position.z);
		v3_direction = (vector2 - vector).normalized;
		return v3_direction;
	}

	public virtual bool AwayFromWaypoint(Transform _AI, float _distance)
	{
		float num = Vector3.Distance(_AI.position, waypoints[int_nextIndex].position);
		return !(num < _distance);
	}

	public virtual void OnDrawGizmos()
	{
		Transform[] componentsInChildren = base.gameObject.GetComponentsInChildren<Transform>();
		if (RuntimeServices.EqualityOperator(componentsInChildren, null))
		{
			return;
		}
		if (orderDirection)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Gizmos.color = Color.red;
				if (i == componentsInChildren.Length - 1)
				{
					Gizmos.DrawLine(componentsInChildren[i].position, componentsInChildren[0].position);
				}
				else
				{
					Gizmos.DrawLine(componentsInChildren[i].position, componentsInChildren[i + 1].position);
				}
				Gizmos.DrawIcon(componentsInChildren[i].position, iconName);
				Gizmos.color = Color.green;
				Gizmos.DrawWireSphere(componentsInChildren[i].position, radius);
			}
			return;
		}
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			for (int k = j; k < componentsInChildren.Length; k++)
			{
				Gizmos.color = Color.red;
				Gizmos.DrawLine(componentsInChildren[j].position, componentsInChildren[k].position);
			}
			Gizmos.DrawIcon(componentsInChildren[j].position, iconName);
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(componentsInChildren[j].position, radius);
		}
	}

	public virtual void Main()
	{
	}
}
