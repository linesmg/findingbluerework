using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class RayAiZero3 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024DamageCall_0024368 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal RayAiZero3 _0024self__0024369;

			public _0024(RayAiZero3 self_)
			{
				_0024self__0024369 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_00e0;
					}
					if (!_0024self__0024369.turnOn2)
					{
						_0024self__0024369.turnOn2 = true;
						num = (Yield(2, new WaitForSeconds(_0024self__0024369.damageDelay)) ? 1 : 0);
						goto IL_00f4;
					}
				}
				else
				{
					_0024self__0024369.target.SendMessage("PlayerDamage", _0024self__0024369.maximumHitPoints);
					if (_0024self__0024369.stScript.soundOn == 0)
					{
						_0024self__0024369.GetComponent<AudioSource>().PlayOneShot(_0024self__0024369.attack, 1f / _0024self__0024369.GetComponent<AudioSource>().volume);
					}
					_0024self__0024369.turnOn2 = false;
				}
				YieldDefault(1);
				goto IL_00e0;
				IL_00e0:
				num = 0;
				goto IL_00f4;
				IL_00f4:
				return (byte)num != 0;
			}
		}

		internal RayAiZero3 _0024self__0024370;

		public _0024DamageCall_0024368(RayAiZero3 self_)
		{
			_0024self__0024370 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024370);
		}
	}

	[Serializable]
	internal sealed class _0024exclamation_0024371 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal RayAiZero3 _0024self__0024372;

			public _0024(RayAiZero3 self_)
			{
				_0024self__0024372 = self_;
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
					if (!_0024self__0024372.turnOn)
					{
						_0024self__0024372.turnOn = true;
						_0024self__0024372.ex.Hide(false);
						num = (Yield(2, new WaitForSeconds(0.4f)) ? 1 : 0);
						goto IL_0099;
					}
				}
				else
				{
					_0024self__0024372.ex.Hide(true);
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

		internal RayAiZero3 _0024self__0024373;

		public _0024exclamation_0024371(RayAiZero3 self_)
		{
			_0024self__0024373 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024373);
		}
	}

	public Transform meck;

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

	public UIButton ex;

	public bool turnOn;

	public float damageDelay;

	private bool turnOn2;

	private SaveTool stScript;

	public RayAiZero3()
	{
		moveSpeed = 3;
		rotationSpeed = 3;
		chaseRange = 10;
		attackRange = 2;
		patrolRange = 50;
		dontComeCloserRange = 2;
		attackRepeatTime = 3f;
		maximumHitPoints = 5f;
		idleAnim = "idle";
		walkAnim = "walk";
		attackAnim = "attack";
		Seek = true;
		Damage = 1;
		seekMod = 0.8f;
		fwd = Vector3.forward;
		Speed = 5f;
		damageDelay = 0.2f;
	}

	public virtual void Awake()
	{
		target = GameObject.FindWithTag("Player").transform;
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
		myTransform = base.transform;
		anim.GetComponent<Animation>().wrapMode = WrapMode.Loop;
		anim.GetComponent<Animation>()[attackAnim].wrapMode = WrapMode.Once;
		anim.GetComponent<Animation>()[attackAnim].layer = 2;
		anim.GetComponent<Animation>().Stop();
	}

	public virtual void Start()
	{
		maximumHitPoints *= stScript.enemyA;
		if (meck != null)
		{
			myTransform.position = meck.position;
			myTransform.rotation = meck.rotation;
		}
		Patrol();
	}

	public virtual void Update()
	{
		if (meck != null)
		{
			myTransform.position = meck.position;
			myTransform.rotation = meck.rotation;
			return;
		}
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
		myTransform.eulerAngles = new Vector3(0f, myTransform.eulerAngles.y, 0f);
		if (!CanSeeTarget())
		{
			turnOn = false;
			if (!(Vector3.Distance(myTransform.position, NextPos) > 5f))
			{
				moveSpeed = 0;
				anim.GetComponent<Animation>()[idleAnim].speed = 0.4f;
				anim.GetComponent<Animation>().CrossFade(idleAnim);
				sc.playIn = false;
				Patrol();
			}
			if (!(Vector3.Distance(myTransform.position, NextPos) <= 5f))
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
			StartCoroutine(exclamation());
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
				StartCoroutine(DamageCall());
				attackTime = Time.time + attackRepeatTime;
			}
		}
	}

	public virtual IEnumerator DamageCall()
	{
		return new _0024DamageCall_0024368(this).GetEnumerator();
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
		NextPos = new Vector3(myTransform.position.x + (float)UnityEngine.Random.Range(-patrolRange, patrolRange), myTransform.position.y, myTransform.position.z + (float)UnityEngine.Random.Range(-patrolRange, patrolRange));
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

	public virtual IEnumerator exclamation()
	{
		return new _0024exclamation_0024371(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
