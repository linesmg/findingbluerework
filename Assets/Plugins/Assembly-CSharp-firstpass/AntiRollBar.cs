using UnityEngine;

public class AntiRollBar : MonoBehaviour
{
	public Wheel wheel1;

	public Wheel wheel2;

	public float coefficient = 10000f;

	private void FixedUpdate()
	{
		float num = (wheel1.compression - wheel2.compression) * coefficient;
		wheel1.suspensionForceInput = num;
		wheel2.suspensionForceInput = 0f - num;
	}
}
