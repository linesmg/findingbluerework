using UnityEngine;

public class CursorHit : MonoBehaviour
{
	public HeadLookController headLookVehicle;

	public HeadLookController headLookHelicopter;

	private void LateUpdate()
	{
		headLookVehicle.target = base.transform.position;
		headLookHelicopter.target = base.transform.position;
	}
}
