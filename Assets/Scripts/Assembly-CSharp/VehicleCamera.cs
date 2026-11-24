using System;
using UnityEngine;

[Serializable]
public class VehicleCamera : MonoBehaviour
{
	public Transform target;

	private Transform myTransform;

	public float targetHeight;

	public float targetRight;

	public float distance;

	public bool prevButtonRight;

	public float maxDistance;

	public float minDistance;

	public float xSpeed;

	public float ySpeed;

	public float yMinLimit;

	public float yMaxLimit;

	public float zoomRate;

	public float rotationDampening;

	public float theta2;

	private float x;

	private float y;

	private Vector3 fwd;

	private Vector3 rightVector;

	private Vector3 upVector;

	private Vector3 movingVector;

	private Vector3 collisionVector;

	private bool isColliding;

	private float distmod;

	public VehicleCamera()
	{
		targetHeight = 2f;
		distance = 6f;
		maxDistance = 20f;
		minDistance = 5f;
		xSpeed = 250f;
		ySpeed = 120f;
		yMinLimit = -20f;
		yMaxLimit = 80f;
		zoomRate = 1f;
		rotationDampening = 3f;
		theta2 = 0.5f;
		fwd = default(Vector3);
		rightVector = default(Vector3);
		upVector = default(Vector3);
		movingVector = default(Vector3);
		collisionVector = default(Vector3);
	}

	public virtual void Start()
	{
		myTransform = base.transform;
		Vector3 eulerAngles = myTransform.eulerAngles;
		x = eulerAngles.y;
		y = eulerAngles.x;
		if ((bool)GetComponent<Rigidbody>())
		{
			GetComponent<Rigidbody>().freezeRotation = true;
		}
	}

	public virtual void LateUpdate()
	{
		if ((bool)target)
		{
			if (prevButtonRight)
			{
				float b = target.eulerAngles.y;
				float a = myTransform.eulerAngles.y;
				x = Mathf.LerpAngle(a, b, rotationDampening * Time.deltaTime);
			}
			distance -= Input.GetAxis("Mouse ScrollWheel") * zoomRate * Mathf.Abs(distance);
			distance = Mathf.Clamp(distance, minDistance, maxDistance);
			y = ClampAngle(y, yMinLimit, yMaxLimit);
			Quaternion quaternion = Quaternion.Euler(y, x, 0f);
			Vector3 vector = new Vector3(0f, 0f - targetHeight, 0f) - quaternion * Vector3.right * targetRight;
			int num = 256;
			num = ~num;
			Vector3 position = target.position - (quaternion * Vector3.forward * (distance - distmod) + vector);
			Vector3 vector2 = target.position - (quaternion * Vector3.forward * 0.1f + vector);
			myTransform.rotation = quaternion;
			myTransform.position = position;
		}
	}

	public static float ClampAngle(float angle, float min, float max)
	{
		if (!(angle >= -360f))
		{
			angle += 360f;
		}
		if (!(angle <= 360f))
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}

	public virtual void Main()
	{
	}
}
