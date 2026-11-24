using UnityEngine;

[AddComponentMenu("Camera-Control/Mouse Look")]
public class MouseLook1 : MonoBehaviour
{
	public enum RotationAxes
	{
		MouseXAndY = 0,
		MouseX = 1,
		MouseY = 2
	}

	public EZButtoncs asd;

	public bool controlsEnabled;

	public RotationAxes axes;

	public float sensitivityX = 15f;

	public float sensitivityY = 15f;

	public float minimumX = -60f;

	public float maximumX = 60f;

	public float minimumY = -60f;

	public float maximumY = 60f;

	public float offsetY;

	public float offsetX;

	public float rotationX;

	private GameObject cmra;

	public float rotationY;

	public float inputY;

	private Quaternion originalRotation;

	private void Start()
	{
		cmra = GameObject.FindWithTag("MainCamera");
		if ((bool)GetComponent<Rigidbody>())
		{
			GetComponent<Rigidbody>().freezeRotation = true;
		}
		originalRotation = base.transform.localRotation;
	}

	private void Update()
	{
		VCAnalogJoystickBase instance = VCAnalogJoystickBase.GetInstance("ezstick");
		if (controlsEnabled)
		{
			inputY = instance.AxisY;
			if (axes == RotationAxes.MouseXAndY)
			{
				rotationX += instance.AxisX * sensitivityX / 30f * cmra.GetComponent<Camera>().fieldOfView + offsetX;
				rotationY += inputY * sensitivityY / 30f * cmra.GetComponent<Camera>().fieldOfView + offsetY;
				rotationX = ClampAngle(rotationX, minimumX, maximumX);
				rotationY = ClampAngle(rotationY, minimumY, maximumY);
				Quaternion quaternion = Quaternion.AngleAxis(rotationX, Vector3.up);
				Quaternion quaternion2 = Quaternion.AngleAxis(rotationY, Vector3.left);
				base.transform.localRotation = originalRotation * quaternion * quaternion2;
			}
			else if (axes == RotationAxes.MouseX)
			{
				rotationX += instance.AxisX * sensitivityX / 60f * cmra.GetComponent<Camera>().fieldOfView + offsetX;
				rotationX = ClampAngle(rotationX, minimumX, maximumX);
				Quaternion quaternion3 = Quaternion.AngleAxis(rotationX, Vector3.up);
				base.transform.localRotation = originalRotation * quaternion3;
			}
			else
			{
				rotationY += inputY * sensitivityY / 60f * cmra.GetComponent<Camera>().fieldOfView + offsetY;
				rotationY = ClampAngle(rotationY, minimumY, maximumY);
				Quaternion quaternion4 = Quaternion.AngleAxis(rotationY, Vector3.left);
				base.transform.localRotation = originalRotation * quaternion4;
			}
			offsetY = 0f;
			offsetX = 0f;
		}
	}

	public static float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}
}
