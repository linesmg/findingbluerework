using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class AIforBomberman : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024exclamation_0024354 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal AIforBomberman _0024self__0024355;

			public _0024(AIforBomberman self_)
			{
				_0024self__0024355 = self_;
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
					if (!_0024self__0024355.turnOn)
					{
						_0024self__0024355.turnOn = true;
						_0024self__0024355.ex.Hide(false);
						num = (Yield(2, new WaitForSeconds(0.4f)) ? 1 : 0);
						goto IL_0099;
					}
				}
				else
				{
					_0024self__0024355.ex.Hide(true);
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

		internal AIforBomberman _0024self__0024356;

		public _0024exclamation_0024354(AIforBomberman self_)
		{
			_0024self__0024356 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024356);
		}
	}

	public Transform target;

	public int moveSpeed;

	public int rotationSpeed;

	public int attackRange;

	public int chaseRange;

	public int giveUpRange;

	public float attackRepeatTime;

	public GameObject anim;

	public float maximumHitPoints;

	public AudioClip attack;

	private bool chasing;

	private float attackTime;

	public bool checkRay;

	public string idleAnim;

	public string walkAnim;

	public string attackAnim;

	public int dontComeCloserRange;

	public float idleSpeed;

	public float attackSpeed;

	public UIButton ex;

	public bool turnOn;

	private Transform myTransform;

	public GameObject stObject;

	private SaveTool stScript;

	public EnemyDamage damageSC;

	public SoundController1 sc;

	public AIforBomberman()
	{
		moveSpeed = 3;
		rotationSpeed = 3;
		attackRange = 3;
		chaseRange = 10;
		giveUpRange = 20;
		attackRepeatTime = 1.5f;
		maximumHitPoints = 5f;
		idleAnim = "idle";
		walkAnim = "walk";
		attackAnim = "attack";
		dontComeCloserRange = 4;
		idleSpeed = 0.4f;
		attackSpeed = 0.7f;
	}

	public virtual void Awake()
	{
		target = GameObject.FindWithTag("Player").transform;
		myTransform = base.transform;
		anim.GetComponent<Animation>().wrapMode = WrapMode.Loop;
		anim.GetComponent<Animation>().Stop();
		sc = (SoundController1)base.gameObject.GetComponent("SoundController1");
	}

	public virtual void Start()
	{
		stScript = (SaveTool)stObject.GetComponent("SaveTool");
	}

	public virtual void Update()
	{
		float magnitude = (target.position - myTransform.position).magnitude;
		if (!(magnitude >= (float)dontComeCloserRange))
		{
			moveSpeed = 0;
			anim.GetComponent<Animation>()[idleAnim].speed = idleSpeed;
			anim.GetComponent<Animation>().CrossFade(idleAnim);
			sc.playIn = false;
		}
		else
		{
			moveSpeed = UnityEngine.Random.Range(4, 6);
			anim.GetComponent<Animation>().CrossFade(walkAnim);
			sc.playIn = true;
		}
		if (chasing)
		{
			myTransform.position += myTransform.forward * moveSpeed * Time.deltaTime;
			myTransform.rotation = Quaternion.Slerp(myTransform.rotation, Quaternion.LookRotation(target.position - myTransform.position), (float)rotationSpeed * Time.deltaTime);
			base.transform.eulerAngles = new Vector3(0f, base.transform.eulerAngles.y, 0f);
			if (!(magnitude <= (float)giveUpRange))
			{
				turnOn = false;
				chasing = false;
			}
			if (!CanSeeTarget())
			{
				chasing = false;
				turnOn = false;
			}
			if (!(magnitude >= (float)attackRange) && !(Time.time <= attackTime))
			{
				sc.playIn = false;
				damageSC.ApplyDamage(500f);
			}
		}
		else
		{
			anim.GetComponent<Animation>()[idleAnim].speed = idleSpeed;
			anim.GetComponent<Animation>().CrossFade(idleAnim);
			sc.playIn = false;
			if (!(magnitude >= (float)chaseRange) && CanSeeTarget())
			{
				chasing = true;
				StartCoroutine(exclamation());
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

	public virtual bool CanSeeTarget()
	{
		if (!(target != null))
		{
			goto IL_00d7;
		}
		int num;
		if (!(Vector3.Distance(target.position, base.transform.position) <= (float)chaseRange))
		{
			num = 0;
		}
		else
		{
			RaycastHit hitInfo = default(RaycastHit);
			if (!Physics.Linecast(base.transform.position, new Vector3(target.position.x, base.transform.position.y, target.position.z), out hitInfo))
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

	public virtual IEnumerator exclamation()
	{
		return new _0024exclamation_0024354(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
