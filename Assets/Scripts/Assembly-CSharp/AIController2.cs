using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
[RequireComponent(typeof(CharacterController))]
public class AIController2 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024WaitForShot_0024334 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal SoundController1 _0024sc_0024335;

			internal AIController2 _0024self__0024336;

			public _0024(AIController2 self_)
			{
				_0024self__0024336 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					_0024self__0024336._animation[_0024self__0024336.shotAnimation.name].speed = _0024self__0024336.shotAnimationSpeed;
					_0024self__0024336._animation[_0024self__0024336.shotAnimation.name].wrapMode = WrapMode.ClampForever;
					_0024self__0024336._animation.PlayQueued(_0024self__0024336.shotAnimation.name, QueueMode.PlayNow);
					_0024sc_0024335 = null;
					_0024sc_0024335 = (SoundController1)_0024self__0024336.gameObject.GetComponent("SoundController1");
					_0024sc_0024335.playIn = false;
					num = (Yield(2, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024336.BroadcastMessage("fireLauncher", 1);
					num = (Yield(3, new WaitForSeconds(0.1f)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024336.b_isShot = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					num = 0;
					break;
				}
				return (byte)num != 0;
			}
		}

		internal AIController2 _0024self__0024337;

		public _0024WaitForShot_0024334(AIController2 self_)
		{
			_0024self__0024337 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024337);
		}
	}

	[Serializable]
	internal sealed class _0024exclamation_0024338 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal AIController2 _0024self__0024339;

			public _0024(AIController2 self_)
			{
				_0024self__0024339 = self_;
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
					if (!_0024self__0024339.turnOn)
					{
						_0024self__0024339.turnOn = true;
						_0024self__0024339.ex.Hide(false);
						num = (Yield(2, new WaitForSeconds(0.4f)) ? 1 : 0);
						goto IL_0099;
					}
				}
				else
				{
					_0024self__0024339.ex.Hide(true);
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

		internal AIController2 _0024self__0024340;

		public _0024exclamation_0024338(AIController2 self_)
		{
			_0024self__0024340 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024340);
		}
	}

	private Transform myTransform;

	public int rotationSpeed;

	public GameObject aiRagdoll;

	public Waypoints wayPoint;

	public Transform player;

	public Animation _animation;

	public AnimationClip idleAnimation;

	public AnimationClip walkAnimation;

	public AnimationClip runAnimation;

	public AnimationClip shotAnimation;

	public float walkAnimationSpeed;

	public float idleAnimationSpeed;

	public float runAnimationSpeed;

	public float shotAnimationSpeed;

	public int runSpeed;

	public int walkSpeed;

	public float jumpSpeed;

	public float gravity;

	public float shotRange;

	public float getPlayerRange;

	public float waypointDistance;

	public float walkingTime;

	public float thinkingTime;

	public float aiHP;

	public int killScore;

	public UIButton ex;

	private bool turnOn;

	private float aiMaxHP;

	private CharacterController controller;

	private CollisionFlags c_collisionFlags;

	private float f_verticalSpeed;

	private float f_moveSpeed;

	private Vector3 v3_moveDirection;

	private bool b_isRun;

	private bool b_isAiming;

	private bool b_isJumping;

	private bool b_isStop;

	private bool b_isGotHit;

	private bool b_isPrepare;

	private bool b_isShot;

	private Quaternion q_currentRotation;

	private Quaternion q_rot;

	private float f_rotateSpeed;

	private float f_lastTime;

	private int int_intdex;

	private bool b_isGameOver;

	public AIController2()
	{
		rotationSpeed = 8;
		walkAnimationSpeed = 1.5f;
		idleAnimationSpeed = 1f;
		runAnimationSpeed = 2f;
		shotAnimationSpeed = 0.5f;
		runSpeed = 6;
		walkSpeed = 2;
		jumpSpeed = 8f;
		gravity = 20f;
		shotRange = 15f;
		getPlayerRange = 5f;
		waypointDistance = 10f;
		walkingTime = 4f;
		thinkingTime = 2f;
		aiHP = 100f;
		killScore = 1000;
		v3_moveDirection = Vector3.zero;
		f_rotateSpeed = 1f;
	}

	public virtual int GetIndex()
	{
		return int_intdex;
	}

	public virtual void SetIndex(int _index)
	{
		int_intdex = _index;
	}

	public virtual void Awake()
	{
		player = GameObject.FindWithTag("Player").transform;
		myTransform = base.transform;
		controller = (CharacterController)GetComponent(typeof(CharacterController));
		b_isRun = false;
		b_isAiming = false;
		b_isJumping = false;
		b_isGotHit = false;
		f_moveSpeed = walkSpeed;
		c_collisionFlags = CollisionFlags.Below;
		f_moveSpeed = walkSpeed;
		f_lastTime = Time.time;
		b_isStop = false;
		aiMaxHP = aiHP;
		_animation[walkAnimation.name].speed = walkAnimationSpeed;
		_animation[walkAnimation.name].wrapMode = WrapMode.Loop;
		_animation[runAnimation.name].speed = runAnimationSpeed;
		_animation[runAnimation.name].wrapMode = WrapMode.Loop;
		_animation[idleAnimation.name].speed = idleAnimationSpeed;
		_animation[idleAnimation.name].wrapMode = WrapMode.Loop;
	}

	public virtual void Start()
	{
		base.transform.position = wayPoint.StartPosition();
	}

	public virtual bool IsGrounded()
	{
		return (c_collisionFlags & CollisionFlags.Below) != 0;
	}

	public virtual bool GetHit()
	{
		return b_isGotHit;
	}

	public virtual bool SetHit(bool _isHit)
	{
		b_isGotHit = _isHit;
		return false;
	}

	public virtual float GetHpPercent()
	{
		return aiHP / aiMaxHP;
	}

	public virtual bool Shoot(Vector3 _direction)
	{
		RaycastHit hitInfo = default(RaycastHit);
		if (!(Vector3.Distance(base.transform.position, player.position) > shotRange) && Physics.Linecast(base.transform.position, new Vector3(player.position.x, base.transform.position.y, player.position.z), out hitInfo) && hitInfo.collider.gameObject.tag == "Player")
		{
			b_isAiming = true;
			return b_isAiming;
		}
		b_isAiming = false;
		return b_isAiming;
	}

	public virtual bool Jump(Vector3 _direction)
	{
		RaycastHit hitInfo = default(RaycastHit);
		Vector3 origin = base.transform.position + controller.center + Vector3.up * ((0f - controller.height) * 0.5f);
		float maxDistance = controller.radius * 2f;
		return (Physics.Raycast(origin, _direction, out hitInfo, maxDistance) && (c_collisionFlags & CollisionFlags.Sides) != CollisionFlags.None && hitInfo.transform.tag == "Wall") ? true : false;
	}

	public virtual bool Run()
	{
		if (!(Vector3.Distance(base.transform.position, player.position) > getPlayerRange + shotRange) && !(Vector3.Distance(base.transform.position, player.position) <= shotRange))
		{
			b_isRun = true;
		}
		else
		{
			b_isRun = false;
		}
		return b_isRun;
	}

	public virtual bool IsThinking()
	{
		float num = (b_isStop ? thinkingTime : walkingTime);
		if (!(Time.time < f_lastTime + num))
		{
			if (b_isStop)
			{
				b_isStop = false;
			}
			else
			{
				b_isStop = true;
			}
			f_lastTime = Time.time;
		}
		return b_isStop;
	}

	public virtual void Update()
	{
		SoundController1 soundController = null;
		soundController = (SoundController1)base.gameObject.GetComponent("SoundController1");
		if (!(player != null) || aiHP <= 0f)
		{
			return;
		}
		if (!b_isGameOver)
		{
			Vector3 normalized = (player.position - base.transform.position).normalized;
			if (wayPoint.AwayFromWaypoint(base.transform, waypointDistance))
			{
				b_isAiming = false;
				b_isRun = false;
			}
			else if (!Shoot(normalized))
			{
				Run();
			}
			if (Shoot(normalized))
			{
				b_isAiming = true;
			}
			float num = 0f;
			if (!b_isAiming)
			{
				turnOn = false;
				Vector3 vector = (b_isRun ? wayPoint.GetDirectionToPlayer(base.transform, player) : ((thinkingTime <= 0f) ? wayPoint.GetDirection(base.transform) : ((!IsThinking()) ? wayPoint.GetDirection(base.transform) : Vector3.zero)));
				if (vector != Vector3.zero)
				{
					v3_moveDirection = Vector3.Slerp(v3_moveDirection, vector, f_rotateSpeed * Time.deltaTime);
					v3_moveDirection = v3_moveDirection.normalized;
				}
				else
				{
					v3_moveDirection = Vector3.zero;
				}
				if (!b_isJumping)
				{
					if (b_isRun)
					{
						b_isRun = true;
						f_moveSpeed = runSpeed;
					}
					else
					{
						b_isRun = false;
						f_moveSpeed = walkSpeed;
					}
					if (Jump(v3_moveDirection) && !b_isJumping)
					{
						b_isJumping = true;
						f_verticalSpeed = jumpSpeed;
					}
				}
				if (IsGrounded())
				{
					f_verticalSpeed = 0f;
					b_isJumping = false;
					float num2 = 0f;
					num = Time.time;
				}
				else
				{
					f_verticalSpeed -= gravity * Time.deltaTime;
					float num3 = Time.time - num;
				}
				Vector3 motion = v3_moveDirection * f_moveSpeed + new Vector3(0f, f_verticalSpeed, 0f);
				motion *= Time.deltaTime;
				b_isPrepare = false;
				if (v3_moveDirection != Vector3.zero)
				{
					if (f_moveSpeed == (float)walkSpeed)
					{
						_animation.CrossFade(walkAnimation.name);
						soundController.playIn = true;
					}
					else
					{
						_animation.CrossFade(runAnimation.name);
						soundController.playIn = true;
					}
				}
				else
				{
					_animation.CrossFade(idleAnimation.name);
					soundController.playIn = false;
				}
				c_collisionFlags = controller.Move(motion);
				if (v3_moveDirection != Vector3.zero && !b_isAiming)
				{
					myTransform.rotation = Quaternion.Slerp(myTransform.rotation, Quaternion.LookRotation(v3_moveDirection), (float)rotationSpeed * Time.deltaTime);
					base.transform.eulerAngles = new Vector3(0f, base.transform.eulerAngles.y, 0f);
				}
			}
			else
			{
				v3_moveDirection = Vector3.MoveTowards(v3_moveDirection, normalized, 0.1f);
				v3_moveDirection = v3_moveDirection.normalized;
				if (IsGrounded())
				{
					f_verticalSpeed = 0f;
					b_isJumping = false;
					float num4 = 0f;
					num = Time.time;
				}
				else
				{
					f_verticalSpeed -= gravity * Time.deltaTime;
					float num5 = Time.time - num;
				}
				Vector3 vector2 = new Vector3(0f, f_verticalSpeed, 0f);
				vector2 *= Time.deltaTime;
				if (!b_isPrepare)
				{
					b_isShot = false;
					StartCoroutine(WaitForPrepare());
					StartCoroutine(exclamation());
				}
				else if (!b_isShot)
				{
					b_isShot = true;
					StartCoroutine(WaitForShot());
				}
				c_collisionFlags = controller.Move(new Vector3(0f, vector2.y, 0f));
				myTransform.rotation = Quaternion.Slerp(myTransform.rotation, Quaternion.LookRotation(player.position - myTransform.position), (float)rotationSpeed * Time.deltaTime);
				base.transform.eulerAngles = new Vector3(0f, base.transform.eulerAngles.y, 0f);
			}
		}
		else
		{
			_animation.CrossFade(idleAnimation.name);
			soundController.playIn = false;
		}
	}

	private IEnumerator WaitForShot()
	{
		return new _0024WaitForShot_0024334(this).GetEnumerator();
	}

	private IEnumerator WaitForPrepare()
	{
		_animation[shotAnimation.name].speed = shotAnimationSpeed * 2f;
		_animation[shotAnimation.name].wrapMode = WrapMode.ClampForever;
		_animation.CrossFade(shotAnimation.name, 0.6f);
		SoundController1 soundController = null;
		soundController = (SoundController1)base.gameObject.GetComponent("SoundController1");
		soundController.playIn = false;
		b_isPrepare = true;
		return UnityRuntimeServices.EmptyEnumerator;
	}

	public virtual IEnumerator exclamation()
	{
		return new _0024exclamation_0024338(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
