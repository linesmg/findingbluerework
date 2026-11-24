using UnityEngine;

public class Btn_EnterVehicle : MonoBehaviour
{
	public FPS_Input.Button btnInfo = new FPS_Input.Button();

	private void Awake()
	{
		btnInfo.OnTouchDown = OnTouchDown;
		btnInfo.OnTouchHold = OnTouchHold;
		btnInfo.OnTouchUp = OnTouchUp;
	}

	private void Update()
	{
	}

	private void OnTouchDown(Touch touch)
	{
	}

	private void OnTouchHold(Touch touch)
	{
	}

	private void OnTouchUp(Touch touch)
	{
	}

	private void OnEnable()
	{
		FPS_Input.AddButton(btnInfo);
	}

	private void OnDisable()
	{
		FPS_Input.RemoveButton(btnInfo);
	}
}
