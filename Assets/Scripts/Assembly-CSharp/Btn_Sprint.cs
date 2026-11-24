using UnityEngine;

public class Btn_Sprint : MonoBehaviour
{
	public FPS_Input.Button btnInfo = new FPS_Input.Button();

	public M_Agent_Regular agent;

	public float newSprintSpeed;

	private float oldSpeed;

	private void Awake()
	{
		btnInfo.OnTouchDown = OnTouchDown;
		btnInfo.OnTouchHold = OnTouchHold;
		btnInfo.OnTouchUp = OnTouchUp;
		oldSpeed = agent.motor.movement.maxForwardSpeed;
	}

	private void Update()
	{
	}

	private void OnTouchDown(Touch touch)
	{
		agent.motor.movement.maxForwardSpeed = newSprintSpeed;
	}

	private void OnTouchHold(Touch touch)
	{
	}

	private void OnTouchUp(Touch touch)
	{
		agent.motor.movement.maxForwardSpeed = oldSpeed;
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
