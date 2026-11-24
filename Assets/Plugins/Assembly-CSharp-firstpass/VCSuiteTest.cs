using UnityEngine;

public class VCSuiteTest : MonoBehaviour
{
	public GameObject cube;

	public GameObject cubeContainer;

	public float moveSpeed = 5f;

	private void Start()
	{
	}

	private void Update()
	{
		if ((bool)cubeContainer)
		{
			VCDPadBase instance = VCDPadBase.GetInstance("dpad");
			if ((bool)instance)
			{
				if (instance.Left)
				{
					cubeContainer.transform.Translate((0f - moveSpeed) * Time.deltaTime, 0f, 0f);
				}
				if (instance.Right)
				{
					cubeContainer.transform.Translate(moveSpeed * Time.deltaTime, 0f, 0f);
				}
				if (instance.Up)
				{
					cubeContainer.transform.Translate(0f, moveSpeed * Time.deltaTime, 0f);
				}
				if (instance.Down)
				{
					cubeContainer.transform.Translate(0f, (0f - moveSpeed) * Time.deltaTime, 0f);
				}
			}
			VCAnalogJoystickBase instance2 = VCAnalogJoystickBase.GetInstance("stick");
			if (instance2 != null)
			{
				cubeContainer.transform.Translate(moveSpeed * Time.deltaTime * instance2.AxisX, moveSpeed * Time.deltaTime * instance2.AxisY, 0f);
			}
		}
		if ((bool)cube)
		{
			cube.transform.RotateAroundLocal(new Vector3(1f, 1f, 0f), Time.deltaTime);
		}
		VCButtonBase instance3 = VCButtonBase.GetInstance("A");
		if (instance3 != null && (bool)cubeContainer)
		{
			ParticleSystem componentInChildren = cubeContainer.GetComponentInChildren<ParticleSystem>();
			if (componentInChildren != null)
			{
				componentInChildren.emissionRate = instance3.HoldTime * 50f;
			}
			VCAnalogJoystickBase instance4 = VCAnalogJoystickBase.GetInstance("stick");
			if (instance4 != null && componentInChildren != null && instance4.TapCount > 1)
			{
				componentInChildren.emissionRate = 150f;
			}
		}
		if (instance3 != null)
		{
			if (instance3.PressBeganThisFrame)
			{
				Debug.Log("Press began on frame " + Time.frameCount);
			}
			if (instance3.PressEndedThisFrame)
			{
				Debug.Log("Press ended on frame " + Time.frameCount);
			}
		}
	}

	private void OnGUI()
	{
		if (VCAnalogJoystickBase.GetInstance("stick") != null)
		{
			GUI.Label(new Rect(10f, 10f, 300f, 20f), "Joystick Axes: " + VCAnalogJoystickBase.GetInstance("stick").AxisX + " " + VCAnalogJoystickBase.GetInstance("stick").AxisY);
		}
		if (VCButtonBase.GetInstance("A") != null)
		{
			GUI.Label(new Rect(10f, 30f, 300f, 20f), "Button Hold (s): " + VCButtonBase.GetInstance("A").HoldTime);
		}
		VCDPadBase instance = VCDPadBase.GetInstance("dpad");
		if (instance != null)
		{
			string text = "DPad: ";
			if (instance.Left)
			{
				text += "Left ";
			}
			if (instance.Right)
			{
				text += "Right ";
			}
			if (instance.Up)
			{
				text += "Up ";
			}
			if (instance.Down)
			{
				text += "Down ";
			}
			if (instance.Pressed(VCDPadBase.EDirection.None))
			{
				text += "(No Direction)";
			}
			GUI.Label(new Rect(10f, 50f, 300f, 20f), text);
		}
		GUI.Label(new Rect(10f, 70f, 300f, 20f), "Move cube using controls");
		GUI.Label(new Rect(10f, 90f, 300f, 20f), "Double tap joystick / Press A for particles");
	}
}
