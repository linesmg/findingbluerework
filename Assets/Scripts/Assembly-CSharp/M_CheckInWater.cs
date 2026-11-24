using UnityEngine;

public class M_CheckInWater : MonoBehaviour
{
	public Transform camObj;

	private O_CharacterMotor motor;

	private bool isInWater;

	private void Update()
	{
		if (motor == null)
		{
			return;
		}
		try
		{
			if (isInWater)
			{
				motor.waterControls.GetInWater();
			}
			else
			{
				motor.waterControls.GetOutOfWater();
			}
		}
		catch
		{
		}
	}

	private void ControllerChanged(O_CharacterMotor motorObj)
	{
		motor = motorObj;
		motor.waterControls.CamTrans = camObj;
	}

	private void OnEnable()
	{
		FPS_Events.OnChangeCharacterMotor += ControllerChanged;
	}

	private void OnDisable()
	{
		FPS_Events.OnChangeCharacterMotor -= ControllerChanged;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.name == "Water")
		{
			isInWater = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.name == "Water")
		{
			isInWater = false;
		}
	}
}
