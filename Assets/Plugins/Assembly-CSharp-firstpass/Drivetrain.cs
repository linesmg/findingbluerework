using System;
using UnityEngine;

public class Drivetrain : MonoBehaviour
{
	public EZButtoncs ttp;

	public Wheel[] poweredWheels;

	public float[] gearRatios;

	public float finalDriveRatio = 3.23f;

	public float minRPM = 800f;

	public float maxRPM = 6400f;

	public float maxTorque = 664f;

	public float torqueRPM = 4000f;

	public float maxPower = 317000f;

	public float powerRPM = 5000f;

	public float engineInertia = 0.3f;

	public float engineBaseFriction = 25f;

	public float engineRPMFriction = 0.02f;

	public Vector3 engineOrientation = Vector3.forward;

	public float differentialLockCoefficient;

	public float throttle;

	public float throttleInput;

	public bool automatic = true;

	public int gear = 2;

	public float rpm;

	public float slipRatio;

	private float engineAngularVelo;

	private float Sqr(float x)
	{
		return x * x;
	}

		private void Start()
	{
		GameObject ezObj = GameObject.Find("EZButtonController");
		if (ezObj != null) ttp = ezObj.GetComponent<EZButtoncs>();
	}



	private float CalcEngineTorque()
	{
		float num;
		if (rpm < torqueRPM)
		{
			num = maxTorque * (0f - Sqr(rpm / torqueRPM - 1f) + 1f);
		}
		else
		{
			float num2 = maxPower / (powerRPM * 2f * (float)Math.PI / 60f);
			float num3 = (maxTorque - num2) / (2f * torqueRPM * powerRPM - Sqr(powerRPM) - Sqr(torqueRPM));
			float num4 = num3 * Sqr(rpm - torqueRPM) + maxTorque;
			num = ((num4 > 0f) ? num4 : 0f);
		}
		if (rpm > maxRPM)
		{
			num *= 1f - (rpm - maxRPM) * 0.006f;
			if (num < 0f)
			{
				num = 0f;
			}
		}
		if (rpm < 0f)
		{
			num = 0f;
		}
		return num;
	}

	private void FixedUpdate()
	{
		float num = gearRatios[gear] * finalDriveRatio;
		float num2 = engineInertia * Sqr(num);
		float num3 = engineBaseFriction + rpm * engineRPMFriction;
		float num4 = (CalcEngineTorque() + Mathf.Abs(num3)) * throttle;
		slipRatio = 0f;
		if (num == 0f)
		{
			float num5 = (num4 - num3) / engineInertia;
			engineAngularVelo += num5 * Time.deltaTime;
			GetComponent<Rigidbody>().AddTorque(-engineOrientation * num4);
		}
		else
		{
			float num6 = 1f / (float)poweredWheels.Length;
			float num7 = 0f;
			Wheel[] array = poweredWheels;
			Wheel[] array2 = array;
			foreach (Wheel wheel in array2)
			{
				num7 += wheel.angularVelocity * num6;
			}
			Wheel[] array3 = poweredWheels;
			Wheel[] array4 = array3;
			foreach (Wheel wheel2 in array4)
			{
				float num8 = (num7 - wheel2.angularVelocity) * differentialLockCoefficient;
				wheel2.drivetrainInertia = num2 * num6;
				wheel2.driveFrictionTorque = num3 * Mathf.Abs(num) * num6;
				wheel2.driveTorque = num4 * num * num6 + num8;
				slipRatio += wheel2.slipRatio * num6;
			}
			engineAngularVelo = num7 * num;
		}
		slipRatio *= Mathf.Sign(num);
		rpm = engineAngularVelo * (30f / (float)Math.PI);
		float num9 = minRPM;
		if (gear == 2)
		{
			num9 += throttle * 3000f;
		}
		if (rpm < num9)
		{
			rpm = num9;
		}
		if (automatic)
		{
			if (rpm >= maxRPM * (0.5f + 0.5f * throttleInput) && (ttp == null || ttp.btactive88))
			{
				ShiftUp();
			}
			else if (rpm <= maxRPM * (0.25f + 0.4f * throttleInput) && gear > 2)
			{
				ShiftDown();
			}
			if (throttleInput < 0f && rpm <= minRPM)
			{
				gear = ((gear == 0) ? 2 : 0);
			}
		}
	}

	public void ShiftUp()
	{
		if (gear < gearRatios.Length - 1)
		{
			gear++;
		}
	}

	public void ShiftDown()
	{
		if (gear > 0)
		{
			gear--;
		}
	}
}
