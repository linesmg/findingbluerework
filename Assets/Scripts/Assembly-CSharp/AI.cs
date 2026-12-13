using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class AI : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024DamageCall_0024315 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal AI _0024self__0024316;

			public _0024(AI self_)
			{
				_0024self__0024316 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_0130;
					}
					if (!_0024self__0024316.turnOn2)
					{
						_0024self__0024316.turnOn2 = true;
						_0024self__0024316.PlayAnimSafe(_0024self__0024316.attackAnim, false, _0024self__0024316.attackSpeed, true);
						num = (Yield(2, new WaitForSeconds(_0024self__0024316.damageDelay)) ? 1 : 0);
						goto IL_0144;
					}
				}
				else
				{
					float soundVol = PlayerPrefs.GetFloat("SoundVolume", 1f);
					bool soundOn = soundVol > 0.01f && (_0024self__0024316.stScript == null || _0024self__0024316.stScript.soundOn != 0);
					if (soundOn)
					{
						AudioSource audioSource = _0024self__0024316.GetComponent<AudioSource>();
						if (audioSource != null && _0024self__0024316.attack != null)
						{
							float volume = audioSource.volume;
							float volumeScale = (volume > 0f) ? (soundVol / volume) : soundVol;
							audioSource.PlayOneShot(_0024self__0024316.attack, volumeScale);
						}
					}
					if (_0024self__0024316.target != null)
					{
						_0024self__0024316.target.SendMessage("PlayerDamage", _0024self__0024316.maximumHitPoints);
					}
					_0024self__0024316.turnOn2 = false;
				}
				YieldDefault(1);
				goto IL_0130;
				IL_0130:
				num = 0;
				goto IL_0144;
				IL_0144:
				return (byte)num != 0;
			}
		}

		internal AI _0024self__0024317;

		public _0024DamageCall_0024315(AI self_)
		{
			_0024self__0024317 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024317);
		}
	}

	[Serializable]
	internal sealed class _0024exclamation_0024318 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal AI _0024self__0024319;

			public _0024(AI self_)
			{
				_0024self__0024319 = self_;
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
					if (!_0024self__0024319.turnOn)
					{
						_0024self__0024319.turnOn = true;
						if (_0024self__0024319.ex != null)
						{
							_0024self__0024319.ex.Hide(false);
						}
						num = (Yield(2, new WaitForSeconds(0.4f)) ? 1 : 0);
						goto IL_0099;
					}
				}
				else
				{
					if (_0024self__0024319.ex != null)
					{
						_0024self__0024319.ex.Hide(true);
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

		internal AI _0024self__0024320;

		public _0024exclamation_0024318(AI self_)
		{
			_0024self__0024320 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024320);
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

	public string attackIdleAnim;

	public string walkAnim;

	public string attackAnim;

	public int dontComeCloserRange;

	public float idleSpeed;

	public float attackSpeed;

	public UIButton ex;

	public bool turnOn;

	private bool turnOn2;

	private Transform myTransform;

	private SaveTool stScript;

	public float damageDelay;

	public SoundController1 sc;

	public AI()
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
		damageDelay = 0.2f;
	}

	public virtual void Awake()
	{
		GameObject playerObj = GameObject.FindWithTag("Player");
		if (playerObj != null)
		{
			target = playerObj.transform;
		}
		sc = (SoundController1)base.gameObject.GetComponent("SoundController1");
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
	}

	public virtual void Start()
	{
		if (stScript != null)
		{
			maximumHitPoints *= stScript.enemyA;
		}
		if (string.IsNullOrEmpty(attackIdleAnim))
		{
			attackIdleAnim = idleAnim;
		}
	}

	public virtual void Update()
	{
		if (target == null)
		{
			return;
		}
		float magnitude = (target.position - myTransform.position).magnitude;
		bool nearPlayer = magnitude < (float)dontComeCloserRange;
		bool isMoving = chasing && !nearPlayer;

		if (nearPlayer)
		{
			moveSpeed = 0;
			PlayAnimSafe(attackIdleAnim, false, idleSpeed, true);
			if (sc != null)
			{
				sc.playIn = false;
			}
		}
		else if (isMoving)
		{
			moveSpeed = UnityEngine.Random.Range(4, 6);
			PlayAnimSafe(walkAnim, false, 1f, true);
			if (sc != null)
			{
				sc.playIn = true;
			}
		}
		else
		{
			moveSpeed = 0;
			PlayAnimSafe(idleAnim, false, idleSpeed, true);
			if (sc != null)
			{
				sc.playIn = false;
			}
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
				if (sc != null)
				{
					sc.playIn = false;
				}
				StartCoroutine(DamageCall());
				attackTime = Time.time + attackRepeatTime;
			}
		}
		else
		{
			PlayAnimSafe(idleAnim, false, idleSpeed, true);
			if (sc != null)
			{
				sc.playIn = false;
			}
			if (!(magnitude >= (float)chaseRange) && CanSeeTarget())
			{
				chasing = true;
				StartCoroutine(exclamation());
			}
		}
	}

	public virtual IEnumerator DamageCall()
	{
		return new _0024DamageCall_0024315(this).GetEnumerator();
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
		return new _0024exclamation_0024318(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}

	private Animation GetAnimationComponent()
	{
		if (anim != null)
		{
			Animation direct = anim.GetComponent<Animation>();
			if (direct != null)
			{
				return direct;
			}
		}
		return GetComponentInChildren<Animation>();
	}

	private AnimationState FindAnimationState(Animation animComp, string clipName)
	{
		if (animComp == null || string.IsNullOrEmpty(clipName))
		{
			return null;
		}
		AnimationState state = animComp[clipName];
		if (state != null)
		{
			return state;
		}
		foreach (AnimationState animState in animComp)
		{
			if (animState.name.StartsWith(clipName, StringComparison.OrdinalIgnoreCase))
			{
				return animState;
			}
		}
		return null;
	}

	private void PlayAnimSafe(string clipName, bool rewind, float speed = 1f, bool crossFade = false)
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
		if (rewind && !crossFade)
		{
			animComp.Rewind(state.name);
		}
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