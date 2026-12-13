using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class WayAI2withWeapon : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024damageCall_00241037 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WayAI2withWeapon _0024self__00241038;

			public _0024(WayAI2withWeapon self_)
			{
				_0024self__00241038 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (!_0024self__00241038.turnOn2)
					{
						_0024self__00241038.turnOn2 = true;
						num = (Yield(2, new WaitForSeconds(0.3f)) ? 1 : 0);
						break;
					}
					goto IL_00bb;
				case 2:
					_0024self__00241038.BroadcastMessage("fireSemi2", 1);
					num = (Yield(3, new WaitForSeconds(_0024self__00241038.damageDelay)) ? 1 : 0);
					break;
				case 3:
					_0024self__00241038.turnOn2 = false;
					goto IL_00bb;
				case 1:
					{
						num = 0;
						break;
					}
					IL_00bb:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal WayAI2withWeapon _0024self__00241039;

		public _0024damageCall_00241037(WayAI2withWeapon self_)
		{
			_0024self__00241039 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241039);
		}
	}

	[Serializable]
	internal sealed class _0024damageCall2_00241040 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WayAI2withWeapon _0024self__00241041;

			public _0024(WayAI2withWeapon self_)
			{
				_0024self__00241041 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (!_0024self__00241041.turnOn2)
					{
						_0024self__00241041.turnOn2 = true;
						num = (Yield(2, new WaitForSeconds(0.3f)) ? 1 : 0);
						break;
					}
					goto IL_00bb;
				case 2:
					_0024self__00241041.BroadcastMessage("fireSemi2", 1);
					num = (Yield(3, new WaitForSeconds(_0024self__00241041.damageDelay)) ? 1 : 0);
					break;
				case 3:
					_0024self__00241041.turnOn2 = false;
					goto IL_00bb;
				case 1:
					{
						num = 0;
						break;
					}
					IL_00bb:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal WayAI2withWeapon _0024self__00241042;

		public _0024damageCall2_00241040(WayAI2withWeapon self_)
		{
			_0024self__00241042 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241042);
		}
	}

	[Serializable]
	internal sealed class _0024onOffTimer_00241043 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WayAI2withWeapon _0024self__00241044;

			public _0024(WayAI2withWeapon self_)
			{
				_0024self__00241044 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__00241044.onOff = true;
						_0024self__00241044.anim.GetComponent<Animation>().CrossFadeSafe(_0024self__00241044.idleAnim);
						_0024self__00241044.sc.playIn = false;
						num = (Yield(2, new WaitForSeconds(_0024self__00241044.idleTime)) ? 1 : 0);
						goto IL_00d1;
					}
				}
				else
				{
					_0024self__00241044.anim.GetComponent<Animation>().CrossFadeSafe(_0024self__00241044.walkAnim);
					_0024self__00241044.sc.playIn = true;
					_0024self__00241044.onOff = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00d1;
				IL_00d1:
				return (byte)num != 0;
			}
		}

		internal WayAI2withWeapon _0024self__00241045;

		public _0024onOffTimer_00241043(WayAI2withWeapon self_)
		{
			_0024self__00241045 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241045);
		}
	}

	[Serializable]
	internal sealed class _0024exclamation_00241046 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WayAI2withWeapon _0024self__00241047;

			public _0024(WayAI2withWeapon self_)
			{
				_0024self__00241047 = self_;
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
					if (!_0024self__00241047.turnOn)
					{
						_0024self__00241047.turnOn = true;
						_0024self__00241047.ex.Hide(false);
						num = (Yield(2, new WaitForSeconds(0.4f)) ? 1 : 0);
						goto IL_0099;
					}
				}
				else
				{
					_0024self__00241047.ex.Hide(true);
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

		internal WayAI2withWeapon _0024self__00241048;

		public _0024exclamation_00241046(WayAI2withWeapon self_)
		{
			_0024self__00241048 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241048);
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

	public string attackIdleAnim;

	public string walkAnim;

	public string attackAnim;

	public float idleSpeed;

	public float attackSpeed;

	public bool onOff;

	private Transform myTransform;

	public UIButton ex;

	public bool turnOn;

	public float damageDelay;

	private bool turnOn2;

	private SaveTool stScript;

	public bool launcher;

	public WayAI2withWeapon()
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
		idleSpeed = 0.4f;
		attackSpeed = 0.7f;
		damageDelay = 0.2f;
	}

	public virtual void Awake()
	{
		target = GameObject.FindWithTag("Player").transform;
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
		myTransform = base.transform;
		anim.GetComponent<Animation>().wrapMode = WrapMode.Loop;
	}

	public virtual void Start()
	{
		if (string.IsNullOrEmpty(attackIdleAnim))
		{
			attackIdleAnim = idleAnim;
		}
		myTransform.position = wayPoint.StartPosition();
		if (wayPoint != null)
		{
			myTransform.position = wayPoint.StartPosition();
		}

	}

	public virtual void Update()
	{
		if (CanSeeTarget())
		{
			chasing = true;
		}
		else if (!CanSeeTarget())
		{
			chasing = false;
		}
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
				if (anim != null) anim.GetComponent<Animation>().CrossFadeSafe(walkAnim);
				if (sc != null) sc.playIn = true;
			}
			else
			{
				moveSpeed = 0f;
				Animation aIdle = anim != null ? anim.GetComponent<Animation>() : null;
				if (aIdle != null && aIdle[attackIdleAnim] != null)
					aIdle[attackIdleAnim].speed = idleSpeed;
				if (aIdle != null) aIdle.CrossFadeSafe(attackIdleAnim);
				if (sc != null) sc.playIn = false;
			}
			myTransform.position += myTransform.forward * moveSpeed * Time.deltaTime;
			myTransform.rotation = Quaternion.Slerp(myTransform.rotation, Quaternion.LookRotation(target.position - myTransform.position), (float)rotationSpeed * Time.deltaTime);
			myTransform.eulerAngles = new Vector3(0f, myTransform.eulerAngles.y, 0f);
			if (!(magnitude >= (float)attackRange))
			{
				if (sc != null) sc.playIn = false;
				Animation aAtk = anim != null ? anim.GetComponent<Animation>() : null;
				if (aAtk != null && aAtk[attackAnim] != null)
					aAtk[attackAnim].speed = attackSpeed;
				if (aAtk != null) aAtk.CrossFadeSafe(attackAnim);
				if (!launcher)
				{
					StartCoroutine(damageCall());
				}
				if (launcher)
				{
					StartCoroutine(damageCall2());
				}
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
				anim.GetComponent<Animation>().CrossFadeSafe(walkAnim);
				sc.playIn = true;
				myTransform.position += myTransform.forward * moveSpeed * Time.deltaTime;
				Vector3 dir = wayPoint != null ? wayPoint.GetDirection(myTransform) : myTransform.forward;
				if (dir.sqrMagnitude > 0.001f)
				{
					myTransform.rotation = Quaternion.Slerp(myTransform.rotation, Quaternion.LookRotation(dir), (float)rotationSpeed * Time.deltaTime);
					myTransform.eulerAngles = new Vector3(0f, myTransform.eulerAngles.y, 0f);
				}

			}
		}
	}

	public virtual IEnumerator damageCall()
	{
		return new _0024damageCall_00241037(this).GetEnumerator();
	}

	public virtual IEnumerator damageCall2()
	{
		return new _0024damageCall2_00241040(this).GetEnumerator();
	}

	public virtual IEnumerator onOffTimer()
	{
		return new _0024onOffTimer_00241043(this).GetEnumerator();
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
		return new _0024exclamation_00241046(this).GetEnumerator();
	}

		private void SafeCrossFade(string clipName, float speed = -1f)
	{
		if (anim == null || string.IsNullOrEmpty(clipName)) return;
		Animation a = anim.GetComponent<Animation>();
		if (a == null || a[clipName] == null) return;
		if (speed > 0f) a[clipName].speed = speed;
		a.CrossFadeSafe(clipName);
	}


	public virtual void Main()
	{
	}
}
