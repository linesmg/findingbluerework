using System;
using UnityEngine;

public class Btn_Jump : MonoBehaviour
{
	[Serializable]
	public class JumpButton
	{
		public MeshRenderer renderer;
	}

	public JumpButton jumpBtn = new JumpButton();

	public FPS_Input.Button btnInfo = new FPS_Input.Button();

	private O_CharacterMotor currentMotor;

	private bool isComputerControlled;

	private void Awake()
	{
		isComputerControlled = ((Application.platform != RuntimePlatform.IPhonePlayer && Application.platform != RuntimePlatform.Android) ? true : false);
		btnInfo.OnTouchDown = OnTouchDown;
		btnInfo.OnTouchHold = OnTouchHold;
		btnInfo.OnTouchUp = OnTouchUp;
		if (isComputerControlled)
		{
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (isComputerControlled)
		{
			if (Input.GetButton("Jump"))
			{
				InputJump(true);
			}
			else
			{
				InputJump(false);
			}
		}
	}

	private void InputJump(bool jump)
	{
		currentMotor.inputJump = jump;
	}

	private void OnTouchDown(Touch touch)
	{
		InputJump(true);
		btnInfo.fingerId = touch.fingerId;
	}

	private void OnTouchHold(Touch touch)
	{
		InputJump(true);
	}

	private void OnTouchUp(Touch touch)
	{
		InputJump(false);
		btnInfo.fingerId = 1111;
	}

	private void OnChangeMotor(O_CharacterMotor motor)
	{
		currentMotor = motor;
	}

	private void OnEnable()
	{
		FPS_Input.AddButton(btnInfo);
		FPS_Events.OnChangeCharacterMotor += OnChangeMotor;
	}

	private void OnDisable()
	{
		FPS_Input.RemoveButton(btnInfo);
		InputJump(false);
		FPS_Events.OnChangeCharacterMotor -= OnChangeMotor;
	}
}
