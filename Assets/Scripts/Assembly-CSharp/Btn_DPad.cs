using System;
using UnityEngine;

public class Btn_DPad : MonoBehaviour
{
	[Serializable]
	public class DPadBtn
	{
		public Transform joystickGraphic;

		public float radiusForDPad;
	}

	public FPS_Input.Button btnInfo = new FPS_Input.Button();

	public DPadBtn dPadBtn = new DPadBtn();

	private Vector3 fingerDown;

	private bool isComputerControlled;

	private Vector3 inputVec;

	public void Reset()
	{
	}

	public void Awake()
	{
		isComputerControlled = ((Application.platform != RuntimePlatform.IPhonePlayer && Application.platform != RuntimePlatform.Android) ? true : false);
		btnInfo.OnTouchDown = OnTouchDown;
		btnInfo.OnTouchHold = OnTouchHold;
		btnInfo.OnTouchUp = OnTouchUp;
		if (isComputerControlled)
		{
			try
			{
			}
			catch
			{
			}
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (isComputerControlled)
		{
			inputVec = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
			FPS_Events.InputMovementVector(inputVec);
		}
	}

	private void OnEnable()
	{
		FPS_Input.AddButton(btnInfo);
	}

	private void OnDisable()
	{
		FPS_Input.RemoveButton(btnInfo);
	}

	public void OnTouchDown(Touch touch)
	{
		btnInfo.fingerId = touch.fingerId;
		fingerDown = new Vector3(touch.position.x, touch.position.y, 0f);
		dPadBtn.joystickGraphic.gameObject.SetActive(true);
	}

	public void OnTouchHold(Touch touch)
	{
		FPS_Events.InputMovementVector(new Vector3(Mathf.Clamp((touch.position.x - fingerDown.x) / dPadBtn.radiusForDPad, -1f, 1f), 0f, Mathf.Clamp((touch.position.y - fingerDown.y) / dPadBtn.radiusForDPad, -1f, 1f)));
		dPadBtn.joystickGraphic.position = btnInfo.guiCam.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 50f));
	}

	public void OnTouchUp(Touch touch)
	{
		FPS_Events.InputMovementVector(Vector3.zero);
		btnInfo.fingerId = 1111;
		dPadBtn.joystickGraphic.gameObject.SetActive(false);
	}
}
