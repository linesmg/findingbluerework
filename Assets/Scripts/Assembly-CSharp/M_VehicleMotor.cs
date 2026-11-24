using System;
using UnityEngine;

public class M_VehicleMotor : MonoBehaviour
{
	[Serializable]
	public class VehicleControls
	{
		public enum DriveAxle
		{
			FourWheel = 0,
			TwoWheel = 1
		}

		public float motorTorque = 1f;

		public float brakeTorque = 1000f;

		public Vector2 minMaxSteerAngle = new Vector2(-20f, 20f);

		public DriveAxle driveAxle = DriveAxle.TwoWheel;
	}

	[Serializable]
	public class Wheel
	{
		public WheelCollider wheel;

		public Transform trans;
	}

	[NonSerialized]
	public Vector3 inputMoveDirection = Vector3.zero;

	private float inputRotation;

	[NonSerialized]
	public bool inputBrake;

	public VehicleControls vehicleControls = new VehicleControls();

	public Wheel[] frontWheels;

	public Wheel[] backWheels;

	public float InputRotation
	{
		get
		{
			return inputRotation;
		}
		set
		{
			inputRotation = Mathf.Clamp(value, -1f, 1f);
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
		if (vehicleControls.driveAxle == VehicleControls.DriveAxle.FourWheel)
		{
			ApplyMotorTorque(frontWheels);
			ApplyMotorTorque(backWheels);
		}
		else
		{
			ApplyMotorTorque(frontWheels);
		}
	}

	private void ApplyMotorTorque(Wheel[] wheels)
	{
		foreach (Wheel wheel in wheels)
		{
			wheel.wheel.motorTorque = vehicleControls.motorTorque;
			wheel.trans.localEulerAngles = new Vector3(wheel.wheel.rpm, 0f, 0f);
		}
	}
}
