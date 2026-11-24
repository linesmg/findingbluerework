using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class RayAiZero5 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Patrol_0024385 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024ran_0024386;

			internal float _0024x_0024387;

			internal RayAiZero5 _0024self__0024388;

			public _0024(RayAiZero5 self_)
			{
				_0024self__0024388 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_025e;
					}
					if (!_0024self__0024388.turnOn2)
					{
						_0024self__0024388.turnOn2 = true;
						_0024self__0024388.anim.GetComponent<Animation>()[_0024self__0024388.idleAnim].speed = 0.4f;
						_0024self__0024388.anim.GetComponent<Animation>()[_0024self__0024388.idleAnim2].speed = 0.4f;
						_0024ran_0024386 = UnityEngine.Random.Range(-1, 1);
						if (_0024ran_0024386 == 0f)
						{
							_0024self__0024388.anim.GetComponent<Animation>().CrossFade(_0024self__0024388.idleAnim);
						}
						else if (_0024ran_0024386 == -1f)
						{
							_0024self__0024388.anim.GetComponent<Animation>().CrossFade(_0024self__0024388.idleAnim2);
						}
						num = (Yield(2, new WaitForSeconds(3f)) ? 1 : 0);
						goto IL_0272;
					}
				}
				else
				{
					_0024self__0024388.NextPos = new Vector3(_0024self__0024388.myTransform.position.x + (float)UnityEngine.Random.Range(-_0024self__0024388.patrolRangeMax, _0024self__0024388.patrolRangeMax), _0024self__0024388.myTransform.position.y, _0024self__0024388.myTransform.position.z + (float)UnityEngine.Random.Range(-_0024self__0024388.patrolRangeMax, _0024self__0024388.patrolRangeMax));
					if (_0024self__0024388.Seek)
					{
						_0024x_0024387 = UnityEngine.Random.Range(0f, 10f * _0024self__0024388.seekMod);
						if (_0024x_0024387 == 0f)
						{
							_0024self__0024388.NextPos.x = _0024self__0024388.target.position.x;
							_0024self__0024388.NextPos.z = _0024self__0024388.target.position.z;
						}
					}
					_0024self__0024388.turnOn2 = false;
				}
				YieldDefault(1);
				goto IL_025e;
				IL_025e:
				num = 0;
				goto IL_0272;
				IL_0272:
				return (byte)num != 0;
			}
		}

		internal RayAiZero5 _0024self__0024389;

		public _0024Patrol_0024385(RayAiZero5 self_)
		{
			_0024self__0024389 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024389);
		}
	}

	[Serializable]
	internal sealed class _0024exclamation_0024390 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal RayAiZero5 _0024self__0024391;

			public _0024(RayAiZero5 self_)
			{
				_0024self__0024391 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_0085;
					}
					if (!_0024self__0024391.turnOn)
					{
						_0024self__0024391.turnOn = true;
						_0024self__0024391.ex.Hide(false);
						num = (Yield(2, new WaitForSeconds(0.4f)) ? 1 : 0);
						goto IL_0099;
					}
				}
				else
				{
					_0024self__0024391.ex.Hide(true);
				}
				YieldDefault(1);
				goto IL_0085;
				IL_0085:
				num = 0;
				goto IL_0099;
				IL_0099:
				return (byte)num != 0;
			}
		}

		internal RayAiZero5 _0024self__0024392;

		public _0024exclamation_0024390(RayAiZero5 self_)
		{
			_0024self__0024392 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024392);
		}
	}

	public SoundController1 sc;

	public Transform target;

	public int movementSpeed;

	private int moveSpeed;

	public int rotationSpeed;

	public int chaseRange;

	public int attackRange;

	public int patrolRangeMax;

	public int patrolRangeMin;

	public int dontComeCloserRange;

	public float attackRepeatTime;

	public GameObject anim;

	public float maximumHitPoints;

	public float hitPoints;

	public AudioClip attack;

	private bool chasing;

	private float attackTime;

	public string idleAnim;

	public string idleAnim2;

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

	public UIButton ex;

	public bool turnOn;

	private bool turnOn2;

	public EnemyDamage damageSC;

	public RayAiZero5()
	{
		movementSpeed = 3;
		rotationSpeed = 3;
		chaseRange = 10;
		attackRange = 2;
		patrolRangeMax = 50;
		patrolRangeMin = 5;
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
		StartCoroutine(Patrol());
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
			turnOn = false;
			if (!(Vector3.Distance(myTransform.position, NextPos) > (float)patrolRangeMin))
			{
				moveSpeed = 0;
				sc.playIn = false;
				StartCoroutine(Patrol());
			}
			if (!(Vector3.Distance(myTransform.position, NextPos) <= (float)patrolRangeMin))
			{
				RaycastHit hitInfo = default(RaycastHit);
				for (int i = 0; i < 1; i++)
				{
					Debug.DrawRay(myTransform.localPosition, myTransform.forward * 5f, Color.green);
					if (Physics.Linecast(myTransform.localPosition, NextPos, out hitInfo))
					{
						if (hitInfo.collider.gameObject.tag != "Player")
						{
							StartCoroutine(Patrol());
						}
					}
					else if (myTransform.rotation.x == 0f)
					{
						moveSpeed = movementSpeed;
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
			StartCoroutine(exclamation());
			float magnitude = (target.position - myTransform.position).magnitude;
			if (!(magnitude > (float)dontComeCloserRange))
			{
				moveSpeed = 0;
				anim.GetComponent<Animation>()[idleAnim].speed = 0.4f;
				anim.GetComponent<Animation>().CrossFade(idleAnim);
				anim.GetComponent<Animation>().Stop(walkAnim);
				sc.playIn = false;
			}
			else
			{
				moveSpeed = movementSpeed;
				anim.GetComponent<Animation>()[walkAnim].speed = 4f;
				anim.GetComponent<Animation>().CrossFade(walkAnim);
				sc.playIn = true;
			}
			myTransform.position += myTransform.forward * moveSpeed * Time.deltaTime;
			myTransform.rotation = Quaternion.Slerp(myTransform.rotation, Quaternion.LookRotation(target.position - myTransform.position), (float)rotationSpeed * Time.deltaTime);
			myTransform.eulerAngles = new Vector3(0f, myTransform.eulerAngles.y, 0f);
			if (!(magnitude >= (float)attackRange) && !(Time.time <= attackTime))
			{
				damageSC.ApplyDamage(500f);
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

	public virtual IEnumerator Patrol()
	{
		return new _0024Patrol_0024385(this).GetEnumerator();
	}

	public virtual void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(base.transform.position, attackRange);
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position, chaseRange);
	}

	public virtual IEnumerator exclamation()
	{
		return new _0024exclamation_0024390(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
