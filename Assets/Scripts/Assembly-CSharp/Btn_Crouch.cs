using System;
using UnityEngine;

public class Btn_Crouch : MonoBehaviour
{
	[Serializable]
	public class CrouchButton
	{
		public Material crouchingGraphic;

		public Material standingGraphic;
	}

	public CrouchButton crouchBtn = new CrouchButton();

	public FPS_Input.Button btnInfo = new FPS_Input.Button();

	public O_CrouchControl crouchControl = new O_CrouchControl();

	public O_CharacterMotor crouchMotor = new O_CharacterMotor();

	private O_CharacterMotor previousMotor;

	private bool isComputerControlled;

	private Renderer rend;

	private MeshRenderer meshRend;

	private void Awake()
	{
		isComputerControlled = ((Application.platform != RuntimePlatform.IPhonePlayer && Application.platform != RuntimePlatform.Android) ? true : false);
		btnInfo.OnTouchDown = OnTouchDown;
		btnInfo.OnTouchHold = OnTouchHold;
		btnInfo.OnTouchUp = OnTouchUp;
		rend = base.gameObject.GetComponent<Renderer>();
		if (isComputerControlled)
		{
		}
	}

	private void Update()
	{
		crouchControl.UpdateCrouch();
		if (isComputerControlled && Input.GetButtonDown("Crouch"))
		{
			SwitchCrouch();
		}
	}

	private void OnTouchDown(Touch touch)
	{
		SwitchCrouch();
	}

	private void OnTouchHold(Touch touch)
	{
	}

	private void OnTouchUp(Touch touch)
	{
	}

	private void SwitchCrouch()
	{
		crouchControl.SwitchCrouch();
		if (crouchControl.isCrouching)
		{
			FPS_Events.ChangeCharacterMotor(crouchMotor);
			crouchMotor.inputMoveDirection = Vector3.zero;
			rend.material = crouchBtn.crouchingGraphic;
		}
		else
		{
			FPS_Events.ChangeCharacterMotor(previousMotor);
			previousMotor.inputMoveDirection = Vector3.zero;
			rend.material = crouchBtn.standingGraphic;
		}
	}

	private void OnChangeCharacterMotor(O_CharacterMotor motor)
	{
		if (motor != crouchMotor)
		{
			previousMotor = motor;
		}
	}

	private void OnEnable()
	{
		FPS_Input.AddButton(btnInfo);
		FPS_Events.OnChangeCharacterMotor += OnChangeCharacterMotor;
	}

	private void OnDisable()
	{
		FPS_Input.RemoveButton(btnInfo);
		FPS_Events.OnChangeCharacterMotor -= OnChangeCharacterMotor;
	}
}
