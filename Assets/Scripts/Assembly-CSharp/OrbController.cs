using System.Collections;
using UnityEngine;

public class OrbController : MonoBehaviour
{
	public SaveTool stScript;

	public AudioSource flySound;

	private float distance;

	private bool chaseOn;

	public float chaseRange;

	public GameObject player;

	public float aimSpeed = 50f;

	public float flyLerp;

	private bool unfolded;

	private Vector3 oldFlyTarget = Vector3.zero;

	private Vector3 flyTarget = Vector3.zero;

	private bool gotBehindYet;

	private LayerMask mask;

	private int hitsThisRound;

	private Vector3 aimTarget
	{
		get
		{
			return player.transform.position + new Vector3(0f, 1.4f, 0f);
		}
	}

	public bool IsUnfolded()
	{
		return unfolded;
	}

	private void Start()
	{
		mask = 1 << base.gameObject.layer;
		mask = (int)mask | (1 << (LayerMask.NameToLayer("Ignore Raycast") & 0x1F));
		mask = ~(int)mask;
		flyTarget = base.transform.position;
		oldFlyTarget = flyTarget;
		GetComponent<Animation>()["FightSequence"].layer = -1;
		GetComponent<Animation>().Play("FightSequence");
	}

	private void FixedUpdate()
	{
		distance = (base.transform.position - player.transform.position).magnitude;
		if (distance <= chaseRange)
		{
			chaseOn = true;
		}
		if (!chaseOn)
		{
			return;
		}
		if (stScript.soundOn != 0)
		{
			flySound.GetComponent<AudioSource>().volume = 0.3f;
		}
		if (Time.deltaTime != 0f && Time.timeScale != 0f)
		{
			float num = 0.35f;
			float num2 = 300f;
			float num3 = 100f;
			Vector3 vector = oldFlyTarget * (1f - flyLerp) + flyTarget * flyLerp;
			vector += Mathf.Sin(Time.time * 2f) * Vector3.up * 0.05f;
			Vector3 vector2 = vector - (base.transform.position + GetComponent<Rigidbody>().velocity * num);
			GetComponent<Rigidbody>().AddForce(vector2 * num2);
			Debug.DrawLine(vector, base.transform.position);
			Vector3 lhs = Quaternion.AngleAxis(GetComponent<Rigidbody>().angularVelocity.magnitude * 57.29578f * num, GetComponent<Rigidbody>().angularVelocity.normalized) * base.transform.up;
			Vector3 normalized = (Vector3.up + vector2 * 0.3f).normalized;
			GetComponent<Rigidbody>().AddTorque(Vector3.Cross(lhs, normalized) * num3);
			Vector3 rhs = aimTarget;
			rhs.y = 0f;
			rhs.Normalize();
			Vector3 lhs2 = Quaternion.AngleAxis(GetComponent<Rigidbody>().angularVelocity.magnitude * 57.29578f * num, GetComponent<Rigidbody>().angularVelocity.normalized) * base.transform.forward;
			GetComponent<Rigidbody>().AddTorque(Vector3.Cross(lhs2, rhs) * num3);
			if (unfolded)
			{
				Vector3 forward = base.transform.InverseTransformDirection(aimTarget);
				Quaternion quaternion = Quaternion.LookRotation(forward);
			}
		}
	}

	public bool TestPositionCloseToPlayer(float maxDist)
	{
		flyTarget = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * new Vector3(0f, Random.Range(1f, 5f), Random.Range(3f, maxDist));
		flyTarget += player.transform.position;
		float num = 1.5f;
		RaycastHit hitInfo;
		if (Physics.Raycast(flyTarget + 5f * Vector3.up, -Vector3.up, out hitInfo, 10f) && hitInfo.point.y > flyTarget.y - num)
		{
			flyTarget = hitInfo.point + Vector3.up * num;
		}
		int layermask = new LayerMask
		{
			value = 16
		};
		if (Physics.CheckCapsule(oldFlyTarget, flyTarget, 1.2f, layermask))
		{
			return false;
		}
		return true;
	}

	public IEnumerator FlyToRandomPosition()
	{
		oldFlyTarget = flyTarget;
		bool success = false;
		for (int i = 0; i < 100; i++)
		{
			if (TestPositionCloseToPlayer(5f + 0.1f * (float)i))
			{
				success = true;
				if (CanShootTargetFromPosition(flyTarget))
				{
					break;
				}
			}
			if (i % 10 == 0)
			{
				yield return 0;
			}
		}
		if (!success)
		{
			Debug.LogWarning("Couldn't find clear path");
			flyTarget = oldFlyTarget;
		}
		flyLerp = 0f;
	}

	public void FoldoutTurret()
	{
		unfolded = true;
		if (TargetIsInFront())
		{
			player.SendMessage("OnPanic");
			gotBehindYet = false;
			hitsThisRound = 0;
			StartCoroutine(MonitorPlayer());
		}
	}

	public bool TargetIsInFront()
	{
		Vector3 rhs = player.transform.position - base.transform.position;
		rhs.y = 0f;
		rhs.Normalize();
		return Vector3.Dot(base.transform.forward, rhs) > 0.4f;
	}

	public bool TargetIsBehind()
	{
		Vector3 rhs = player.transform.position - base.transform.position;
		rhs.y = 0f;
		rhs.Normalize();
		return Vector3.Dot(base.transform.forward, rhs) < 0f;
	}

	public bool CanShootTargetFromPosition(Vector3 fromPosition)
	{
		Vector3 vector = player.transform.position + new Vector3(0f, 1.4f, 0f);
		Vector3 normalized = (vector - fromPosition).normalized;
		Ray ray = new Ray(fromPosition, normalized);
		RaycastHit hitInfo;
		if (Physics.Raycast(ray, out hitInfo, 1000f, mask) && hitInfo.transform.root.gameObject == player)
		{
			return true;
		}
		return false;
	}

	private IEnumerator MonitorPlayer()
	{
		while (unfolded && !gotBehindYet)
		{
			if (TargetIsBehind())
			{
				if (hitsThisRound > 8)
				{
					player.SendMessage("OnPain", SendMessageOptions.DontRequireReceiver);
				}
				else
				{
					player.SendMessage("OnSafe", SendMessageOptions.DontRequireReceiver);
				}
				gotBehindYet = true;
				hitsThisRound = 0;
				yield return 1;
			}
			yield return new WaitForSeconds(1f / 6f);
		}
	}

	public static float TurnTowards(float current, float target, float maxDegreesDelta)
	{
		float f = Mathf.Repeat(target - current + 180f, 360f) - 180f;
		float num = maxDegreesDelta * Mathf.Sign(f);
		if (Mathf.Abs(num) > Mathf.Abs(f))
		{
			return target;
		}
		return current + num;
	}

	private IEnumerator ShowMuzzleFlash()
	{
		yield return new WaitForSeconds(0.05f);
	}
}
