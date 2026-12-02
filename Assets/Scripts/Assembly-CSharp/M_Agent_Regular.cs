// M_Agent_Regular.cs
using System;
using UnityEngine;

public class M_Agent_Regular : MonoBehaviour
{
	[Serializable]
	public class CameraInfo
	{
		public Transform camObj;

		public Transform camObj2;

		private Vector2 minMaxRotation = new Vector2(-80f, 90f);

		[HideInInspector]
		public float rotationY;

		public void Rotate(float yRot)
		{
			rotationY += yRot;
			rotationY = Mathf.Clamp(rotationY, minMaxRotation.x, minMaxRotation.y);
			camObj.localEulerAngles = new Vector3(0f - rotationY, 0f, 0f);
			camObj2.localEulerAngles = new Vector3(0f - rotationY, 0f, 0f);
		}
	}

	[Serializable]
	public class RotatePlayerInfo
	{
		public Transform thisTrans;

		public Vector2 minMaxRotation;

		[HideInInspector]
		public float rotationY;

		public void Rotate(float yRot)
		{
			if (minMaxRotation != Vector2.zero)
			{
				rotationY += yRot;
				rotationY = Mathf.Clamp(rotationY, minMaxRotation.x, minMaxRotation.y);
				thisTrans.localEulerAngles = new Vector3(0f, rotationY, 0f);
			}
			else
			{
				thisTrans.Rotate(0f, yRot, 0f);
			}
		}
	}

	[Serializable]
	public class PlayerStats
	{
		public int healthPoints = 100;

		public void TakeDamage(O_DamageObj damageObj)
		{
			healthPoints -= damageObj.damageInfo.damage;
			FPS_Events.ChangePlayerHealth(healthPoints);
		}
	}

	public CameraInfo camInfo = new CameraInfo();

	public RotatePlayerInfo rotatePlayerInfo = new RotatePlayerInfo();

	public PlayerStats playerStats = new PlayerStats();

	public O_CharacterMotor motor = new O_CharacterMotor();

	private O_CharacterMotor currentMotor;

	private Transform trans;

	private CharacterController contr;

	private void Awake()
	{
		trans = base.transform;
		contr = trans.GetComponent<CharacterController>();
	}

	private void Start()
	{
		FPS_Events.ChangeCharacterMotor(motor);
	}

	private void Update()
	{
		if (currentMotor == null)
		{
			FPS_Events.ChangeCharacterMotor(motor);
		}
		try
		{
		}
		catch
		{
		}
	}

	private void OnEnable()
	{
		FPS_Events.OnChangeCharacterMotor += ChangeCharacterMotor;
		FPS_Events.OnInputMovementVector += InputMovementVector;
		FPS_Events.OnInputRotationVector += InputRotationVector;
	}

	private void OnDisable()
	{
		FPS_Events.OnChangeCharacterMotor -= ChangeCharacterMotor;
		FPS_Events.OnInputMovementVector -= InputMovementVector;
		FPS_Events.OnInputRotationVector -= InputRotationVector;
	}

	private void InputMovementVector(Vector3 movement)
	{
		try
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
			currentMotor.inputMoveDirection = trans.rotation * vector;
			currentMotor.actualInputMoveDirection = vector;
		}
		catch
		{
		}
	}

	private void InputRotationVector(Vector3 rotation)
	{
		// Прямой поворот без Lerp/SmoothDamp: мышь применяется в том же кадре.
		rotatePlayerInfo.Rotate(rotation.x);
		camInfo.Rotate(rotation.y);
		currentMotor.ladder.CamRot = 0f - camInfo.rotationY;
	}

	private void ChangeCharacterMotor(O_CharacterMotor motorObj)
	{
		if (currentMotor != motorObj)
		{
			currentMotor = motorObj;
			currentMotor.tr = trans;
			currentMotor.controller = contr;
		}
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		currentMotor.OnControllerColliderHit(hit);
		if (hit.collider.name == "Ladder")
		{
			try
			{
				currentMotor.ladder.GetOnLadder();
			}
			catch
			{
			}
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