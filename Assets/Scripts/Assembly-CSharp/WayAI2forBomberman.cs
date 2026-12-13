using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class WayAI2forBomberman : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024onOffTimer_00241031 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WayAI2forBomberman _0024self__00241032;

			public _0024(WayAI2forBomberman self_)
			{
				_0024self__00241032 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__00241032.onOff = true;
						_0024self__00241032.SafeCrossFade(_0024self__00241032.idleAnim);
						_0024self__00241032.sc.playIn = false;
						num = (Yield(2, new WaitForSeconds(_0024self__00241032.idleTime)) ? 1 : 0);
						goto IL_00d1;
					}
				}
				else
				{
					_0024self__00241032.SafeCrossFade(_0024self__00241032.walkAnim);
					_0024self__00241032.sc.playIn = true;
					_0024self__00241032.onOff = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00d1;
				IL_00d1:
				return (byte)num != 0;
			}
		}

		internal WayAI2forBomberman _0024self__00241033;

		public _0024onOffTimer_00241031(WayAI2forBomberman self_)
		{
			_0024self__00241033 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241033);
		}
	}

	[Serializable]
	internal sealed class _0024exclamation_00241034 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WayAI2forBomberman _0024self__00241035;

			public _0024(WayAI2forBomberman self_)
			{
				_0024self__00241035 = self_;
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
					if (!_0024self__00241035.turnOn)
					{
						_0024self__00241035.turnOn = true;
						if (_0024self__00241035.ex != null) _0024self__00241035.ex.Hide(false);
						num = (Yield(2, new WaitForSeconds(0.4f)) ? 1 : 0);
						goto IL_0099;
					}
				}
				else
				{
					if (_0024self__00241035.ex != null) _0024self__00241035.ex.Hide(true);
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

		internal WayAI2forBomberman _0024self__00241036;

		public _0024exclamation_00241034(WayAI2forBomberman self_)
		{
			_0024self__00241036 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241036);
		}
	}

	public Transform target;

	public SoundController1 sc;

	public Waypoints wayPoint;

	public float waypointDistance;

	private Vector3 v3_moveDirection;

	private float moveSpeed;

	public int walkSpeed;

	public int runSpeed;

	public int rotationSpeed;

	public int attackRange;

	public int chaseRange;

	public int giveUpRange;

	public int dontComeCloserRange;

	public float attackRepeatTime;

	public float idleTime;

	public float idleInterval;

	public GameObject anim;

	public float hitPoints;

	public AudioClip attack;

	private bool chasing;

	private float attackTime;

	private float idleTerm;

	public string idleAnim;

	public string walkAnim;

	public string attackAnim;

	public bool onOff;

	private Transform myTransform;

	public UIButton ex;

	public bool turnOn;

	public EnemyDamage damageSC;

	public WayAI2forBomberman()
	{
		waypointDistance = 10f;
		v3_moveDirection = Vector3.zero;
		walkSpeed = 2;
		runSpeed = 6;
		rotationSpeed = 3;
		attackRange = 3;
		chaseRange = 10;
		giveUpRange = 20;
		dontComeCloserRange = 4;
		attackRepeatTime = 1.5f;
		idleTime = 3f;
		idleInterval = 5f;
		hitPoints = 5f;
		idleAnim = "idle";
		walkAnim = "walk";
		attackAnim = "attack";
	}

	public virtual void Awake()
	{
		GameObject p = GameObject.Find("Player");
		if (p != null) target = p.transform;
		myTransform = base.transform;
		if (anim != null && anim.GetComponent<Animation>() != null)
		{
			anim.GetComponent<Animation>().wrapMode = WrapMode.Loop;
		}
	}

	public virtual void Start()
	{
		if (wayPoint != null) myTransform.position = wayPoint.StartPosition();
		EnsureClips();
	}

	private void EnsureClips()
	{
		if (anim == null) return;
		Animation a = anim.GetComponent<Animation>();
		if (a == null) return;
		if (a.GetClip(walkAnim) == null) walkAnim = FindFallbackClip(a);
		if (a.GetClip(attackAnim) == null) attackAnim = FindFallbackClip(a);
	}

	private string FindFallbackClip(Animation a)
	{
		string[] fallbacks = { "Run", "Walk", "walk", "run" };
		foreach (string fb in fallbacks)
		{
			if (a.GetClip(fb) != null) return fb;
		}
		foreach (AnimationState state in a)
		{
			if (state != null && !string.IsNullOrEmpty(state.name)) return state.name;
		}
		if (a.clip != null) return a.clip.name;
		return idleAnim;
	}

	private void SafeCrossFade(string clipName)
	{
		if (anim == null || string.IsNullOrEmpty(clipName)) return;
		Animation a = anim.GetComponent<Animation>();
		if (a != null && a.GetClip(clipName) != null) a.CrossFade(clipName);
	}

	public virtual void Update()
	{
		if (target == null) return;
		float magnitude = (target.position - myTransform.position).magnitude;
		if (chasing)
		{
			if (!(magnitude <= (float)giveUpRange))
			{
				chasing = false;
				turnOn = false;
			}
			if (!(magnitude <= (float)dontComeCloserRange))
			{
				moveSpeed = runSpeed;
				SafeCrossFade(walkAnim);
				sc.playIn = true;
			}
			else
			{
				moveSpeed = 0f;
				if (anim != null)
				{
					Animation a = anim.GetComponent<Animation>();
					if (a != null && a.GetClip(idleAnim) != null) a[idleAnim].speed = 0.4f;
				}
				SafeCrossFade(idleAnim);
				sc.playIn = false;
			}
			myTransform.position += myTransform.forward * moveSpeed * Time.deltaTime;
			myTransform.rotation = Quaternion.Slerp(myTransform.rotation, Quaternion.LookRotation(target.position - myTransform.position), (float)rotationSpeed * Time.deltaTime);
			myTransform.eulerAngles = new Vector3(0f, myTransform.eulerAngles.y, 0f);
			if (!(magnitude >= (float)attackRange) && !(Time.time <= attackTime))
			{
				sc.playIn = false;
				damageSC.ApplyDamage(500f);
			}
		}
		else
		{
			if (CanSeeTarget())
			{
				chasing = true;
				StartCoroutine(exclamation());
			}
			if (!(Time.time <= idleTerm))
			{
				StartCoroutine(onOffTimer());
				idleTerm = Time.time + idleInterval;
			}
			if (!onOff)
			{
				moveSpeed = walkSpeed;
				myTransform.position += myTransform.forward * moveSpeed * Time.deltaTime;
				myTransform.rotation = Quaternion.Slerp(myTransform.rotation, Quaternion.LookRotation(wayPoint.GetDirection(myTransform)), (float)rotationSpeed * Time.deltaTime);
				myTransform.eulerAngles = new Vector3(0f, myTransform.eulerAngles.y, 0f);
			}
		}
	}

	public virtual IEnumerator onOffTimer()
	{
		return new _0024onOffTimer_00241031(this).GetEnumerator();
	}

		public virtual bool CanSeeTarget()
	{
		if (target == null) return false;
		if (Vector3.Distance(target.position, myTransform.position) > (float)chaseRange) return false;

		Collider targetCol = target.GetComponent<Collider>();
		Vector3 aimPoint = targetCol != null ? targetCol.bounds.center : target.position;
		Vector3 eyeOrigin = myTransform.position + Vector3.up * 0.5f;

		RaycastHit hitInfo;
		if (Physics.Linecast(eyeOrigin, aimPoint, out hitInfo))
		{
			return hitInfo.collider != null && (hitInfo.collider.CompareTag("Player") || hitInfo.collider.transform.root == target.root);
		}
		return false;
	}


	public virtual void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(base.transform.position, attackRange);
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position, chaseRange);
		Gizmos.color = Color.green;
		Gizmos.DrawWireSphere(base.transform.position, giveUpRange);
	}

	public virtual IEnumerator exclamation()
	{
		return new _0024exclamation_00241034(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
