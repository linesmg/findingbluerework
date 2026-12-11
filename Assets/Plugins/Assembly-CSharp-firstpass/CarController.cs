using System;
using UnityEngine;

[RequireComponent(typeof(Drivetrain))]
public class CarController : MonoBehaviour
{
	public EZButtoncs ttp;

	public Wheel[] wheels;

	public Transform centerOfMass;

	public float inertiaFactor = 1.5f;

	private float brake;

	private float throttle;

	private float throttleInput;

	private float steering;

	private float lastShiftTime = -1f;

	private float handbrake;

	private Drivetrain drivetrain;

	public float shiftSpeed = 0.8f;

	public float throttleTime = 1f;

	public float throttleTimeTraction = 10f;

	public float throttleReleaseTime = 0.5f;

	public float throttleReleaseTimeTraction = 0.1f;

	public bool tractionControl = true;

	public float steerTime = 1.2f;

	public float veloSteerTime = 0.1f;

	public float steerReleaseTime = 0.6f;

	public float veloSteerReleaseTime;

	public float steerCorrectionFactor = 4f;

	public bool controlsEnabled;

	public SoundController soundScript;

	public float slipVelo
	{
		get
		{
			float num = 0f;
			Wheel[] array = wheels;
			Wheel[] array2 = array;
			foreach (Wheel wheel in array2)
			{
				num += wheel.slipVelo / (float)wheels.Length;
			}
			return num;
		}
	}

		private void Start()
	{
		GameObject ezObj = GameObject.Find("EZButtonController");
		if (ezObj != null) ttp = ezObj.GetComponent<EZButtoncs>();
		if (centerOfMass != null)
		{
			GetComponent<Rigidbody>().centerOfMass = centerOfMass.localPosition;
		}
		GetComponent<Rigidbody>().inertiaTensor *= inertiaFactor;
		drivetrain = GetComponent(typeof(Drivetrain)) as Drivetrain;
	}



		private void Update()
	{
		if (soundScript != null)
			soundScript.playerIn = controlsEnabled;

		if (wheels == null || wheels.Length == 0 || drivetrain == null) return;

		Vector3 forward = base.transform.forward;
		float magnitude = GetComponent<Rigidbody>().velocity.magnitude;
		Vector3 lhs = magnitude > 0.001f ? (GetComponent<Rigidbody>().velocity * (1f / magnitude)) : forward;
		float num = 0f - Mathf.Asin(Mathf.Clamp(Vector3.Cross(lhs, forward).y, -1f, 1f));
		float num2 = num / (wheels[0].maxSteeringAngle * ((float)Math.PI / 180f));
		if (magnitude < 1f)
		{
			num2 = 0f;
		}
		float num3 = 0f;
		VCAnalogJoystickBase instance = null;
		try { instance = VCAnalogJoystickBase.GetInstance("ezstick"); } catch { }
		if (controlsEnabled && instance != null)
		{
			num3 = instance.AxisX;
		}
		if (Input.GetKey(KeyCode.A) && controlsEnabled)
		{
			num3 = -1f;
		}
		if (Input.GetKey(KeyCode.D) && controlsEnabled)
		{
			num3 = 1f;
		}
		if (num3 < steering)
		{
			float num4 = ((steering > 0f) ? (1f / (steerReleaseTime + veloSteerReleaseTime * magnitude)) : (1f / (steerTime + veloSteerTime * magnitude)));
			if (steering > num2)
			{
				num4 *= 1f + (steering - num2) * steerCorrectionFactor;
			}
			steering -= num4 * Time.deltaTime;
			if (num3 > steering)
			{
				steering = num3;
			}
		}
		else if (num3 > steering)
		{
			float num5 = ((steering < 0f) ? (1f / (steerReleaseTime + veloSteerReleaseTime * magnitude)) : (1f / (steerTime + veloSteerTime * magnitude)));
			if (steering < num2)
			{
				num5 *= 1f + (num2 - steering) * steerCorrectionFactor;
			}
			steering += num5 * Time.deltaTime;
			if (num3 < steering)
			{
				steering = num3;
			}
		}
		bool flag = (ttp != null && ttp.btactive88) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
		bool flag2 = (ttp != null && ttp.btactive99) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
		if (drivetrain.automatic && drivetrain.gear == 0 && controlsEnabled)
		{
			bool tmp = flag;
			flag = flag2;
			flag2 = tmp;
		}
		if (Input.GetKey(KeyCode.LeftShift) && controlsEnabled)
		{
			throttle += Time.deltaTime / throttleTime;
			throttleInput += Time.deltaTime / throttleTime;
		}
		else if (flag && controlsEnabled)
		{
			brake = 0f;
			if (drivetrain.slipRatio < 0.1f)
			{
				throttle += Time.deltaTime / throttleTime;
			}
			else if (!tractionControl)
			{
				throttle += Time.deltaTime / throttleTimeTraction;
			}
			else
			{
				throttle -= Time.deltaTime / throttleReleaseTime;
			}
			if (throttleInput < 0f)
			{
				throttleInput = 0f;
			}
			throttleInput += Time.deltaTime / throttleTime;
			brake = 0f;
		}
		else if (drivetrain.slipRatio < 0.2f)
		{
			throttle -= Time.deltaTime / throttleReleaseTime;
		}
		else
		{
			throttle -= Time.deltaTime / throttleReleaseTimeTraction;
		}
		throttle = Mathf.Clamp01(throttle);
		if (flag2 && controlsEnabled)
		{
			if (drivetrain.slipRatio < 0.2f)
			{
				brake += Time.deltaTime / throttleTime;
			}
			else
			{
				brake += Time.deltaTime / throttleTimeTraction;
			}
			throttle = 0f;
			throttleInput -= Time.deltaTime / throttleTime;
		}
		else if (drivetrain.slipRatio < 0.2f)
		{
			brake -= Time.deltaTime / throttleReleaseTime;
		}
		else
		{
			brake -= Time.deltaTime / throttleReleaseTimeTraction;
		}
		brake = Mathf.Clamp01(brake);
		throttleInput = Mathf.Clamp(throttleInput, -1f, 1f);
		handbrake = Mathf.Clamp01(handbrake + (Input.GetKey(KeyCode.Space) ? Time.deltaTime : (0f - Time.deltaTime)));
		float num6 = Mathf.Clamp01((Time.time - lastShiftTime) / shiftSpeed);
		drivetrain.throttle = throttle * num6;
		drivetrain.throttleInput = throttleInput;
		if (Input.GetKeyDown(KeyCode.X) && controlsEnabled)
		{
			lastShiftTime = Time.time;
			drivetrain.ShiftUp();
		}
		if (Input.GetKeyDown(KeyCode.Z) && controlsEnabled)
		{
			lastShiftTime = Time.time;
			drivetrain.ShiftDown();
		}
		Wheel[] array = wheels;
		Wheel[] array2 = array;
		foreach (Wheel wheel in array2)
		{
			wheel.brake = brake;
			wheel.handbrake = handbrake;
			wheel.steering = steering;
		}
	}
}
