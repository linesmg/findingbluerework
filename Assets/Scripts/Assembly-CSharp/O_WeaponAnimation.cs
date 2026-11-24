using System;
using UnityEngine;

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

	private bool enabled;

	public void Init()
	{
		movementAnimObj.AddClip(w_Idle, w_Idle.name);
		movementAnimObj.AddClip(w_Move, w_Move.name);
		weaponAnimObj.AddClip(w_Fire, w_Fire.name);
		weaponAnimObj.AddClip(w_MoveIn, w_Fire.name);
		weaponAnimObj.AddClip(w_MoveOut, w_Fire.name);
	}

	public void ShowWeapon()
	{
		weaponAnimObj.Blend(w_MoveIn.name, 0.1f);
	}

	public void HideWeapon()
	{
		weaponAnimObj.Blend(w_MoveOut.name, 0.1f);
	}

	public void Enable()
	{
		if (!enabled)
		{
			try
			{
				FPS_Events.OnInputMovementVector += InputVectorMove;
				FPS_Events.OnWeaponFire += WeaponFire;
			}
			catch
			{
			}
			enabled = true;
		}
	}

	public void Disable()
	{
		if (enabled)
		{
			try
			{
				FPS_Events.OnInputMovementVector -= InputVectorMove;
				FPS_Events.OnWeaponFire -= WeaponFire;
			}
			catch
			{
			}
			enabled = false;
		}
	}

	public void WeaponFire()
	{
		weaponAnimObj.Blend(w_Fire.name, 0.01f);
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
		MovementSpeed(inputVector.magnitude);
	}

	public void MovementSpeed(float speed)
	{
		movementAnimObj[w_Move.name].speed = speed;
	}
}
