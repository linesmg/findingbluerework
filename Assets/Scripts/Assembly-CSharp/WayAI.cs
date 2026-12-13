using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class WayAI : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024exclamation_00241019 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WayAI _0024self__00241020;

			public _0024(WayAI self_)
			{
				_0024self__00241020 = self_;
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
					if (!_0024self__00241020.turnOn)
					{
						_0024self__00241020.turnOn = true;
						if (_0024self__00241020.ex != null)
						{
							_0024self__00241020.ex.Hide(false);
						}
						num = (Yield(2, new WaitForSeconds(0.4f)) ? 1 : 0);
						goto IL_0099;
					}
				}
				else
				{
					if (_0024self__00241020.ex != null)
					{
						_0024self__00241020.ex.Hide(true);
					}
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

		internal WayAI _0024self__00241021;

		public _0024exclamation_00241019(WayAI self_)
		{
			_0024self__00241021 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241021);
		}
	}

	public Waypoints wayPoint;

	public float waypointDistance;

	private Vector3 v3_moveDirection;

	public Transform target;

	private float moveSpeed;

	public float currentSpeed;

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

	private Transform myTransform;

	private SaveTool stScript;

	public UIButton ex;

	public bool turnOn;

	public SoundController1 sc;

	private Vector3 lastPosition;

	private float stuckTimer;

	private bool isReallyMoving;

	public WayAI()
	{
		waypointDistance = 10f;
		v3_moveDirection = Vector3.zero;
		currentSpeed = 2f;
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
	}

	public virtual void Awake()
	{
		GameObject saveToolObj = GameObject.Find("SaveTool");
		if (saveToolObj != null)
		{
			stScript = (SaveTool)saveToolObj.GetComponent("SaveTool");
		}
		myTransform = base.transform;
		Animation animComp = GetAnimationComponent();
		if (animComp != null)
		{
			animComp.wrapMode = WrapMode.Loop;
			AnimationState attackState = FindAnimationState(animComp, attackAnim);
			if (attackState != null)
			{
				attackState.wrapMode = WrapMode.Once;
				attackState.layer = 2;
			}
			animComp.Stop();
		}
		sc = (SoundController1)base.gameObject.GetComponent("SoundController1");
	}

	public virtual void Start()
	{
		if (stScript != null)
		{
			maximumHitPoints *= stScript.enemyA;
		}
		GameObject playerObj = GameObject.FindWithTag("Player");
		if (playerObj != null)
		{
			target = playerObj.transform;
		}
		if (wayPoint != null)
		{
			base.transform.position = wayPoint.StartPosition();
		}
		if (sc != null)
		{
			sc.playIn = false;
		}
		lastPosition = myTransform.position;
		stuckTimer = 0f;
		isReallyMoving = false;
	}

	public virtual void Update()
	{
		if (target == null || wayPoint == null)
		{
			if (sc != null)
			{
				sc.playIn = false;
			}
			return;
		}

		Vector3 previousPosition = myTransform.position;
		float magnitude = (target.position - myTransform.position).magnitude;
		bool nearPlayer = magnitude < (float)dontComeCloserRange;

		if (nearPlayer)
		{
			moveSpeed = 0f;
			PlayAnimSafe(idleAnim, 0.4f, true);
			if (sc != null)
			{
				sc.playIn = false;
			}
		}
		else
		{
			moveSpeed = currentSpeed;
			PlayAnimSafe(walkAnim, 1f, true);
		}

		if (chasing)
		{
			if (!nearPlayer)
			{
				myTransform.position += myTransform.forward * moveSpeed * Time.deltaTime;
			}
			myTransform.rotation = Quaternion.Slerp(myTransform.rotation, Quaternion.LookRotation(target.position - myTransform.position), (float)rotationSpeed * Time.deltaTime);
			base.transform.eulerAngles = new Vector3(0f, base.transform.eulerAngles.y, 0f);
			if (!(magnitude <= (float)giveUpRange))
			{
				turnOn = false;
				chasing = false;
			}
			if (!CanSeeTarget())
			{
				turnOn = false;
				chasing = false;
			}
			if (!(magnitude >= (float)attackRange) && !(Time.time <= attackTime))
			{
				if (sc != null)
				{
					sc.playIn = false;
				}
				PlayAnimSafe(attackAnim, 0.7f, true);
				if (target != null)
				{
					target.SendMessage("PlayerDamage", maximumHitPoints);
				}
				attackTime = Time.time + attackRepeatTime;
				AudioSource audioSource = GetComponent<AudioSource>();
				if (stScript != null && stScript.soundOn == 0 && audioSource != null && attack != null)
				{
					float volume = audioSource.volume;
					float volumeScale = (volume > 0f) ? (1f / volume) : 1f;
					audioSource.PlayOneShot(attack, volumeScale);
				}
			}
		}
		else
		{
			moveSpeed = currentSpeed;
			PlayAnimSafe(walkAnim, 1f, true);

			Vector3 direction = wayPoint.GetDirection(base.transform);
			bool blocked = direction.sqrMagnitude < 0.0001f;
			if (!blocked)
			{
				myTransform.position += myTransform.forward * moveSpeed * Time.deltaTime;
				myTransform.rotation = Quaternion.Slerp(myTransform.rotation, Quaternion.LookRotation(direction), (float)rotationSpeed * Time.deltaTime);
				base.transform.eulerAngles = new Vector3(0f, base.transform.eulerAngles.y, 0f);
			}

			if (!(magnitude >= (float)chaseRange) && CanSeeTarget())
			{
				chasing = true;
				StartCoroutine(exclamation());
			}
		}

		// Определяем, реально ли моб сдвинулся за этот кадр.
		float deltaMove = (myTransform.position - previousPosition).magnitude;
		if (deltaMove > 0.0005f)
		{
			isReallyMoving = true;
			stuckTimer = 0f;
		}
		else
		{
			isReallyMoving = false;
			stuckTimer += Time.deltaTime;
			if (stuckTimer >= 0.5f)
			{
				// Моб застрял (уперся в препятствие) — отключаем звук шагов.
				if (sc != null)
				{
					sc.playIn = false;
				}
			}
		}

		if (sc != null)
		{
			bool shouldPlayFootsteps = isReallyMoving && !nearPlayer;
			if (!chasing && isReallyMoving)
			{
				shouldPlayFootsteps = true;
			}
			if (chasing && isReallyMoving && !nearPlayer)
			{
				shouldPlayFootsteps = true;
			}
			sc.playIn = shouldPlayFootsteps;
		}

		lastPosition = myTransform.position;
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


	public virtual IEnumerator exclamation()
	{
		return new _0024exclamation_00241019(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}

	private Animation GetAnimationComponent()
	{
		if (anim == null)
		{
			return GetComponentInChildren<Animation>();
		}
		Animation direct = anim.GetComponent<Animation>();
		if (direct != null)
		{
			return direct;
		}
		return anim.GetComponentInChildren<Animation>();
	}

	private AnimationState FindAnimationState(Animation animComp, string clipName)
	{
		if (animComp == null || string.IsNullOrEmpty(clipName))
		{
			return null;
		}
		AnimationState exact = animComp[clipName];
		if (exact != null)
		{
			return exact;
		}
		foreach (AnimationState s in animComp)
		{
			if (s.name.StartsWith(clipName, StringComparison.OrdinalIgnoreCase))
			{
				return s;
			}
		}
		return null;
	}

	private void PlayAnimSafe(string clipName, float speed = 1f, bool crossFade = true)
	{
		Animation animComp = GetAnimationComponent();
		if (animComp == null)
		{
			return;
		}
		AnimationState state = FindAnimationState(animComp, clipName);
		if (state == null)
		{
			return;
		}
		state.speed = speed;
		if (crossFade)
		{
			animComp.CrossFade(state.name);
		}
		else
		{
			animComp.Play(state.name);
		}
	}
}