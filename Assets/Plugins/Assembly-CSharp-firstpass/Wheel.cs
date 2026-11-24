using System;
using UnityEngine;

public class Wheel : MonoBehaviour
{
	public float radius = 0.34f;

	public float suspensionTravel = 0.2f;

	public float damping = 5000f;

	public float inertia = 2.2f;

	public float grip = 1f;

	public float brakeFrictionTorque = 4000f;

	public float handbrakeFrictionTorque;

	public float frictionTorque = 10f;

	public float maxSteeringAngle = 28f;

	public GameObject model;

	public float massFraction = 0.25f;

	public float[] a = new float[15]
	{
		1f, -60f, 1688f, 4140f, 6.026f, 0f, -0.3589f, 1f, 0f, -0.006111f,
		-0.03244f, 0f, 0f, 0f, 0f
	};

	public float[] b = new float[11]
	{
		1f, -60f, 1588f, 0f, 229f, 0f, 0f, 0f, -10f, 0f,
		0f
	};

	public float driveTorque;

	public float driveFrictionTorque;

	public float brake;

	public float handbrake;

	public float steering;

	public float drivetrainInertia;

	public float suspensionForceInput;

	public float angularVelocity;

	public float slipRatio;

	public float slipVelo;

	public float compression;

	private float fullCompressionSpringForce;

	private Vector3 wheelVelo;

	private Vector3 localVelo;

	private Vector3 groundNormal;

	private float rotation;

	private float normalForce;

	private Vector3 suspensionForce;

	private Vector3 roadForce;

	private Vector3 up;

	private Vector3 right;

	private Vector3 forward;

	private Quaternion localRotation = Quaternion.identity;

	private Quaternion inverseLocalRotation = Quaternion.identity;

	private float slipAngle;

	private int lastSkid = -1;

	private Rigidbody body;

	private float maxSlip;

	private float maxAngle;

	private float oldAngle;

	private Skidmarks skid;

	private float CalcLongitudinalForce(float Fz, float slip)
	{
		Fz *= 0.001f;
		slip *= 100f;
		float num = b[1] * Fz + b[2];
		float num2 = num * Fz;
		float num3 = (b[3] * Fz + b[4]) * Mathf.Exp((0f - b[5]) * Fz) / (b[0] * num);
		float num4 = slip + b[9] * Fz + b[10];
		float num5 = b[6] * Fz * Fz + b[7] * Fz + b[8];
		return num2 * Mathf.Sin(b[0] * Mathf.Atan(num4 * num3 + num5 * (Mathf.Atan(num4 * num3) - num4 * num3)));
	}

	private float CalcLateralForce(float Fz, float slipAngle)
	{
		Fz *= 0.001f;
		slipAngle *= 180f / (float)Math.PI;
		float num = a[1] * Fz + a[2];
		float num2 = num * Fz;
		float num3 = a[3] * Mathf.Sin(2f * Mathf.Atan(Fz / a[4])) / (a[0] * num * Fz);
		float num4 = slipAngle + a[9] * Fz + a[10];
		float num5 = a[6] * Fz + a[7];
		float num6 = a[12] * Fz + a[13];
		return num2 * Mathf.Sin(a[0] * Mathf.Atan(num4 * num3 + num5 * (Mathf.Atan(num4 * num3) - num4 * num3))) + num6;
	}

	private float CalcLongitudinalForceUnit(float Fz, float slip)
	{
		return CalcLongitudinalForce(Fz, slip * maxSlip);
	}

	private float CalcLateralForceUnit(float Fz, float slipAngle)
	{
		return CalcLongitudinalForce(Fz, slipAngle * maxAngle);
	}

	private Vector3 CombinedForce(float Fz, float slip, float slipAngle)
	{
		float num = slip / maxSlip;
		float num2 = slipAngle / maxAngle;
		float num3 = Mathf.Sqrt(num * num + num2 * num2);
		if (num3 > float.Epsilon)
		{
			if (slip < -0.8f)
			{
				return -localVelo.normalized * (Mathf.Abs(num2 / num3 * CalcLateralForceUnit(Fz, num3)) + Mathf.Abs(num / num3 * CalcLongitudinalForceUnit(Fz, num3)));
			}
			Vector3 vector = new Vector3(0f, 0f - groundNormal.z, groundNormal.y);
			return Vector3.right * num2 / num3 * CalcLateralForceUnit(Fz, num3) + vector * num / num3 * CalcLongitudinalForceUnit(Fz, num3);
		}
		return Vector3.zero;
	}

	private void InitSlipMaxima()
	{
		float num = 0f;
		float num2 = 0.001f;
		while (true)
		{
			float num3 = CalcLongitudinalForce(4000f, num2);
			if (!(num < num3))
			{
				break;
			}
			num = num3;
			num2 += 0.001f;
		}
		maxSlip = num2 - 0.001f;
		num = 0f;
		float num4 = 0.001f;
		while (true)
		{
			float num5 = CalcLateralForce(4000f, num4);
			if (!(num < num5))
			{
				break;
			}
			num = num5;
			num4 += 0.001f;
		}
		maxAngle = num4 - 0.001f;
	}

	private void Start()
	{
		Transform parent = base.transform;
		while (parent != null && parent.GetComponent<Rigidbody>() == null)
		{
			parent = parent.parent;
		}
		if (parent != null)
		{
			body = parent.GetComponent<Rigidbody>();
		}
		InitSlipMaxima();
		skid = UnityEngine.Object.FindObjectOfType(typeof(Skidmarks)) as Skidmarks;
		fullCompressionSpringForce = body.mass * massFraction * 2f * (0f - Physics.gravity.y);
	}

	private Vector3 SuspensionForce()
	{
		float num = (normalForce = compression * fullCompressionSpringForce);
		float num2 = Vector3.Dot(localVelo, groundNormal) * damping;
		return (num - num2 + suspensionForceInput) * up;
	}

	private float SlipRatio()
	{
		float num = Vector3.Dot(wheelVelo, forward);
		if (num == 0f)
		{
			return 0f;
		}
		float num2 = Mathf.Abs(num);
		float num3 = Mathf.Clamp01(num2 / 4f);
		float num4 = angularVelocity * radius;
		return (num4 - num) / num2 * num3;
	}

	private float SlipAngle()
	{
		Vector3 vector = localVelo;
		vector.y = 0f;
		if (vector.sqrMagnitude < float.Epsilon)
		{
			return 0f;
		}
		float x = vector.normalized.x;
		Mathf.Clamp(x, -1f, 1f);
		float num = Mathf.Clamp01(localVelo.magnitude / 2f);
		return (0f - Mathf.Asin(x)) * num * num;
	}

	private Vector3 RoadForce()
	{
		int num = (int)((100f - Mathf.Abs(angularVelocity)) / 10f);
		if (num < 1)
		{
			num = 1;
		}
		float num2 = 1f / (float)num;
		float num3 = inertia + drivetrainInertia;
		float num4 = driveTorque * Time.deltaTime * num2 / num3;
		float num5 = brakeFrictionTorque * brake + handbrakeFrictionTorque * handbrake + frictionTorque + driveFrictionTorque;
		float num6 = num5 * Time.deltaTime * num2 / num3;
		Vector3 zero = Vector3.zero;
		float num7 = maxSteeringAngle * steering;
		for (int i = 0; i < num; i++)
		{
			float num8 = (float)i * 1f / (float)num;
			localRotation = Quaternion.Euler(0f, oldAngle + (num7 - oldAngle) * num8, 0f);
			inverseLocalRotation = Quaternion.Inverse(localRotation);
			forward = base.transform.TransformDirection(localRotation * Vector3.forward);
			right = base.transform.TransformDirection(localRotation * Vector3.right);
			slipRatio = SlipRatio();
			slipAngle = SlipAngle();
			Vector3 vector = num2 * grip * CombinedForce(normalForce, slipRatio, slipAngle);
			Vector3 vector2 = base.transform.TransformDirection(localRotation * vector);
			angularVelocity -= vector.z * radius * Time.deltaTime / num3;
			angularVelocity += num4;
			if (Mathf.Abs(angularVelocity) > num6)
			{
				angularVelocity -= num6 * Mathf.Sign(angularVelocity);
			}
			else
			{
				angularVelocity = 0f;
			}
			wheelVelo += vector2 * (1f / body.mass) * Time.deltaTime * num2;
			zero += vector2;
		}
		float num9 = Mathf.Abs(angularVelocity * radius - Vector3.Dot(wheelVelo, forward));
		float num10 = Vector3.Dot(wheelVelo, right);
		slipVelo = Mathf.Sqrt(num9 * num9 + num10 * num10);
		oldAngle = num7;
		return zero;
	}

	private void FixedUpdate()
	{
		Vector3 position = base.transform.position;
		up = base.transform.up;
		RaycastHit hitInfo;
		bool flag = Physics.Raycast(position, -up, out hitInfo, suspensionTravel + radius);
		if (flag && hitInfo.collider.isTrigger)
		{
			flag = false;
			float num = suspensionTravel + radius;
			RaycastHit[] array = Physics.RaycastAll(position, -up, suspensionTravel + radius);
			RaycastHit[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				RaycastHit raycastHit = array2[i];
				if (!raycastHit.collider.isTrigger && raycastHit.distance <= num)
				{
					hitInfo = raycastHit;
					flag = true;
					num = raycastHit.distance;
				}
			}
		}
		if (flag)
		{
			groundNormal = base.transform.InverseTransformDirection(inverseLocalRotation * hitInfo.normal);
			compression = 1f - (hitInfo.distance - radius) / suspensionTravel;
			wheelVelo = body.GetPointVelocity(position);
			localVelo = base.transform.InverseTransformDirection(inverseLocalRotation * wheelVelo);
			suspensionForce = SuspensionForce();
			roadForce = RoadForce();
			body.AddForceAtPosition(suspensionForce + roadForce, position);
		}
		else
		{
			compression = 0f;
			suspensionForce = Vector3.zero;
			roadForce = Vector3.zero;
			float num2 = inertia + drivetrainInertia;
			float num3 = driveTorque * Time.deltaTime / num2;
			float num4 = brakeFrictionTorque * brake + handbrakeFrictionTorque * handbrake + frictionTorque + driveFrictionTorque;
			float num5 = num4 * Time.deltaTime / num2;
			angularVelocity += num3;
			if (Mathf.Abs(angularVelocity) > num5)
			{
				angularVelocity -= num5 * Mathf.Sign(angularVelocity);
			}
			else
			{
				angularVelocity = 0f;
			}
			slipRatio = 0f;
			slipVelo = 0f;
		}
		if (skid != null && (double)Mathf.Abs(slipRatio) > 0.2)
		{
			lastSkid = skid.AddSkidMark(hitInfo.point, hitInfo.normal, Mathf.Abs(slipRatio) - 0.2f, lastSkid);
		}
		else
		{
			lastSkid = -1;
		}
		compression = Mathf.Clamp01(compression);
		rotation += angularVelocity * Time.deltaTime;
		if (model != null)
		{
			model.transform.localPosition = Vector3.up * (compression - 1f) * suspensionTravel;
			model.transform.localRotation = Quaternion.Euler(57.29578f * rotation, maxSteeringAngle * steering, 0f);
		}
	}
}
