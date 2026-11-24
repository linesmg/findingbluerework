using System;
using UnityEngine;

public class M_RegularGun : M_GenericGun
{
	[Serializable]
	public class WeaponInfo
	{
		public float fireRate = 0.2f;

		[HideInInspector]
		public float fireCounter;

		public Transform bullet;

		[HideInInspector]
		public Action del;

		public I_Shoot muzzle;
	}

	[Serializable]
	public class O_WeaponAnimation
	{
		public Animation environmentAnimObj;

		public Animation movementAnimObj;

		public Animation weaponAnimObj;

		public Transform targetTrans;

		public Transform parentTargetTrans;

		public AnimationClip w_Idle;

		public AnimationClip w_Move;

		public AnimationClip w_Fire;

		public AnimationClip w_MoveIn;

		public AnimationClip w_MoveOut;

		public void Init(O_GeneralInfo info)
		{
			movementAnimObj.AddClip(w_Idle, w_Idle.name);
			movementAnimObj.AddClip(w_Move, w_Move.name);
			weaponAnimObj.AddClip(w_Fire, w_Fire.name);
		}

		public void InputVectorMove(Vector3 inputVector)
		{
			if (inputVector == Vector3.zero)
			{
				movementAnimObj.Blend(w_Idle.name, 0.5f);
			}
			else
			{
				movementAnimObj.Blend(w_Move.name, 0.2f);
			}
		}

		public void MovementSpeed(float speed)
		{
			movementAnimObj[w_Move.name].speed = speed;
		}
	}

	public WeaponInfo weaponInfo = new WeaponInfo();

	public O_WeaponAnimation weaponAnimationObj = new O_WeaponAnimation();

	public O_Spring.SimpleSpring simpleSpring = new O_Spring.SimpleSpring();

	private Vector3 startingPosition;

	private O_GeneralInfo info;

	private void Awake()
	{
		info = new O_GeneralInfo(this);
		startingPosition = info.trans.localPosition;
		weaponAnimationObj.Init(info);
		simpleSpring.Init();
		DisableWeapon();
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	public override void FireWeapon()
	{
		base.FireWeapon();
		if (Time.time - weaponInfo.fireCounter > weaponInfo.fireRate)
		{
			weaponInfo.fireCounter = Time.time;
		}
	}

	public override void InputVectorMove(Vector3 inputVector)
	{
		base.InputVectorMove(inputVector);
	}

	public override void InputVectorRot(Vector3 inputVector)
	{
		base.InputVectorRot(inputVector);
	}

	public override void MovementVector(Vector3 movement)
	{
	}

	public override void MovementSpeed(float speed)
	{
	}

	public override void Impact(Vector3 impact)
	{
	}

	public override void StringEvent(string namedEvent)
	{
	}

	public override void SwitchOutWeapon(Action del)
	{
		base.SwitchOutWeapon(del);
		weaponInfo.del = del;
		Invoke("TurnWeaponOn", weaponAnimationObj.w_MoveOut.length);
	}

	public override void SwitchInWeapon()
	{
		base.SwitchInWeapon();
	}

	private void TurnWeaponOn()
	{
		weaponInfo.del();
		TurnWeaponOff();
	}

	private void TurnWeaponOff()
	{
		DisableWeapon();
	}

	public override void DisableWeapon()
	{
	}

	public override void EnableWeapon()
	{
		weaponAnimationObj.parentTargetTrans.localPosition = startingPosition;
	}
}
