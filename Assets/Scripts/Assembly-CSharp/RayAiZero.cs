using System;
using UnityEngine;

[Serializable]
public class RayAiZero : MonoBehaviour
{
	public SoundController1 sc;

	public Transform target;

	public int moveSpeed;

	public int rotationSpeed;

	public int chaseRange;

	public int attackRange;

	public int patrolRange;

	public int dontComeCloserRange;

	public float attackRepeatTime;

	public GameObject anim;

	public float maximumHitPoints;

	public float hitPoints;

	public AudioClip attack;

	private bool chasing;

	private float attackTime;

	public string idleAnim;

	public string walkAnim;

	public string attackAnim;

	private Transform myTransform;

	public bool Seek;

	public int Damage;

	public float seekMod;

	private Vector3 fwd;

	public float Speed;

	private Quaternion Rot;

	private Vector3 NextPos;

	public RayAiZero()
	{
		moveSpeed = 3;
		rotationSpeed = 3;
		chaseRange = 10;
		attackRange = 2;
		patrolRange = 50;
		dontComeCloserRange = 2;
		attackRepeatTime = 3f;
		maximumHitPoints = 5f;
		hitPoints = 5f;
		idleAnim = "idle";
		walkAnim = "walk";
		attackAnim = "attack";
		Seek = true;
		Damage = 1;
		seekMod = 0.8f;
		fwd = Vector3.forward;
		Speed = 5f;
	}

	public virtual void Awake()
	{
		myTransform = base.transform;
		anim.GetComponent<Animation>().wrapMode = WrapMode.Loop;
		anim.GetComponent<Animation>()[attackAnim].wrapMode = WrapMode.Once;
		anim.GetComponent<Animation>()[attackAnim].layer = 2;
		anim.GetComponent<Animation>().Stop();
	}

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (Seek)
		{
			Quaternion b = Quaternion.LookRotation(target.position - myTransform.position, Vector3.up);
			myTransform.rotation = Quaternion.Slerp(myTransform.rotation, b, Time.deltaTime * seekMod);
		}
		int num = 0;
		Quaternion quaternion = myTransform.rotation;
		float num2 = (quaternion.x = num);
		Quaternion quaternion2 = quaternion;
		myTransform.rotation = quaternion2;
		Quaternion quaternion3 = quaternion2;
		if (!CanSeeTarget())
		{
			if (!(Vector3.Distance(myTransform.position, NextPos) > 5f))
			{
				moveSpeed = 0;
				anim.GetComponent<Animation>()[idleAnim].speed = 0.4f;
				anim.GetComponent<Animation>().CrossFade(idleAnim);
				sc.playIn = false;
				Patrol();
			}
			if (!(Vector3.Distance(myTransform.position, NextPos) <= 0.5f))
			{
				RaycastHit hitInfo = default(RaycastHit);
				for (int i = 0; i < 1; i++)
				{
					Debug.DrawRay(myTransform.localPosition, myTransform.forward * 5f, Color.green);
					if (Physics.Linecast(myTransform.localPosition, NextPos, out hitInfo))
					{
						if (hitInfo.collider.gameObject.tag != "Player")
						{
							Patrol();
						}
					}
					else if (myTransform.rotation.x == 0f)
					{
						moveSpeed = 3;
						Rot = Quaternion.LookRotation(NextPos - myTransform.position, Vector3.up);
						myTransform.rotation = Quaternion.Slerp(myTransform.rotation, Rot, Time.deltaTime);
						myTransform.Translate(fwd * Time.deltaTime * moveSpeed);
						anim.GetComponent<Animation>()[walkAnim].speed = 2f;
						anim.GetComponent<Animation>().CrossFade(walkAnim);
						sc.playIn = true;
					}
				}
			}
		}
		if (CanSeeTarget())
		{
			float magnitude = (target.position - myTransform.position).magnitude;
			if (!(magnitude >= (float)dontComeCloserRange))
			{
				moveSpeed = 0;
				anim.GetComponent<Animation>()[idleAnim].speed = 0.4f;
				anim.GetComponent<Animation>().CrossFade(idleAnim);
				sc.playIn = false;
			}
			else
			{
				moveSpeed = 6;
				anim.GetComponent<Animation>()[walkAnim].speed = 4f;
				anim.GetComponent<Animation>().CrossFade(walkAnim);
				sc.playIn = true;
			}
			myTransform.position += myTransform.forward * moveSpeed * Time.deltaTime;
			myTransform.rotation = Quaternion.Slerp(myTransform.rotation, Quaternion.LookRotation(target.position - myTransform.position), (float)rotationSpeed * Time.deltaTime);
			myTransform.eulerAngles = new Vector3(0f, myTransform.eulerAngles.y, 0f);
			if (!(magnitude >= (float)attackRange) && !(Time.time <= attackTime))
			{
				sc.playIn = false;
				anim.GetComponent<Animation>()[attackAnim].speed = 0.7f;
				anim.GetComponent<Animation>().CrossFade(attackAnim);
				target.SendMessage("PlayerDamage", maximumHitPoints);
				attackTime = Time.time + attackRepeatTime;
				GetComponent<AudioSource>().PlayOneShot(attack, 1f / GetComponent<AudioSource>().volume);
			}
		}
	}

	public virtual bool CanSeeTarget()
	{
		if (!(target != null))
		{
			goto IL_00d7;
		}
		int num;
		if (!(Vector3.Distance(target.position, myTransform.position) <= (float)chaseRange))
		{
			num = 0;
		}
		else
		{
			RaycastHit hitInfo = default(RaycastHit);
			if (!Physics.Linecast(myTransform.position, new Vector3(target.position.x, myTransform.position.y, target.position.z), out hitInfo))
			{
				goto IL_00d7;
			}
			num = ((!(hitInfo.collider.gameObject.tag != "Player")) ? 1 : 0);
		}
		goto IL_00de;
		IL_00de:
		return (byte)num != 0;
		IL_00d7:
		num = 0;
		goto IL_00de;
	}

	public virtual void Patrol()
	{
		Vector2 vector = UnityEngine.Random.insideUnitCircle * patrolRange * 2f;
		NextPos = new Vector3(vector.x, myTransform.position.y, vector.y);
		if (Seek)
		{
			float num = UnityEngine.Random.Range(0f, 10f * seekMod);
			if (num == 0f)
			{
				NextPos.x = target.position.x;
				NextPos.z = target.position.z;
			}
		}
	}

	public virtual void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(base.transform.position, attackRange);
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position, chaseRange);
	}

	public virtual void Main()
	{
	}
}
