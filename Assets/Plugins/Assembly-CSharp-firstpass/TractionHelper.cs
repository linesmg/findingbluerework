using UnityEngine;

public class TractionHelper : MonoBehaviour
{
	public Wheel[] front;

	public float compensationFactor = 0.1f;

	private float oldGrip;

	private float angle;

	private float angularVelo;

	private void Start()
	{
		oldGrip = front[0].grip;
	}

	private void Update()
	{
		Vector3 forward = base.transform.forward;
		Vector3 velocity = GetComponent<Rigidbody>().velocity;
		velocity -= base.transform.up * Vector3.Dot(velocity, base.transform.up);
		velocity.Normalize();
		angle = 0f - Mathf.Asin(Vector3.Dot(Vector3.Cross(forward, velocity), base.transform.up));
		angularVelo = GetComponent<Rigidbody>().angularVelocity.y;
		Wheel[] array = front;
		Wheel[] array2 = array;
		foreach (Wheel wheel in array2)
		{
			if (angle * wheel.steering < 0f)
			{
				wheel.grip = oldGrip * (1f - Mathf.Clamp01(compensationFactor * Mathf.Abs(angularVelo)));
			}
			else
			{
				wheel.grip = oldGrip;
			}
		}
	}
}
