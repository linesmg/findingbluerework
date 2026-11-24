using System;
using UnityEngine;

[Serializable]
public class O_AgentControls
{
	public enum ControlType
	{
		AutoSelect = 0,
		Computer = 1,
		Mobile = 2
	}

	[HideInInspector]
	public M_GenericCamera camComp;

	[HideInInspector]
	public M_CharacterMotor motor;

	[HideInInspector]
	public float rotationY;

	public ControlType controlType;

	public Transform camObj;

	public float minimumY = -60f;

	public float maximumY = 60f;

	[HideInInspector]
	public bool isJumping;

	[HideInInspector]
	public bool isPlayable;

	[HideInInspector]
	public bool isCrouching;

	private O_GeneralInfo info;

	public O_WeaponControls weaponControls = new O_WeaponControls();

	public void Init(O_GeneralInfo info)
	{
		this.info = info;
		weaponControls.Init(info);
		motor = info.agent.GetComponent<M_CharacterMotor>();
		camComp = info.agent.GetComponentInChildren<M_GenericCamera>();
		if (controlType == ControlType.AutoSelect)
		{
			if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
			{
				controlType = ControlType.Mobile;
			}
			else
			{
				controlType = ControlType.Computer;
			}
		}
		else if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
		{
			controlType = ControlType.Mobile;
		}
	}

	private void InputMovementVector(Vector3 movement)
	{
		Vector3 vector = movement;
		float num = 0f;
		if (vector != Vector3.zero)
		{
			num = vector.magnitude;
			vector /= num;
			num = Mathf.Min(1f, num);
			num *= num;
			vector *= num;
		}
		motor.inputMoveDirection = info.trans.rotation * vector;
		motor.actualInputMoveDirection = vector;
		if (weaponControls.currentGun != null)
		{
			weaponControls.currentGun.InputVectorMove(vector);
			weaponControls.currentGun.MovementSpeed(num);
		}
		if (camComp != null)
		{
			camComp.InputVectorMove(vector);
			camComp.MovementSpeed(num);
		}
	}

	private void InputRotationVector(Vector3 rotation)
	{
		info.trans.Rotate(0f, rotation.x, 0f);
		rotationY += rotation.y;
		rotationY = Mathf.Clamp(rotationY, minimumY, maximumY);
		Vector3 inputVector = new Vector3(rotation.y, rotation.x, 0f);
		camObj.localEulerAngles = new Vector3(0f - rotationY, 0f, 0f);
		if (weaponControls.currentGun != null)
		{
			weaponControls.currentGun.InputVectorRot(inputVector);
		}
		if (camComp != null)
		{
			camComp.InputVectorRot(inputVector);
		}
		motor.ladder.CamRot = 0f - rotationY;
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (hit.collider.name == "Ladder")
		{
			motor.ladder.GetOnLadder();
		}
		Rigidbody attachedRigidbody = hit.collider.attachedRigidbody;
		if (!(attachedRigidbody == null) && !attachedRigidbody.isKinematic && !(hit.moveDirection.y < -0.3f))
		{
			float num = 2f;
			Vector3 vector = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);
			attachedRigidbody.velocity = vector * num;
		}
	}
}
