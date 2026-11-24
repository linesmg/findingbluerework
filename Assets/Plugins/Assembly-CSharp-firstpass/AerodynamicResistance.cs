using UnityEngine;

public class AerodynamicResistance : MonoBehaviour
{
	public Vector3 coefficients = new Vector3(3f, 4f, 0.5f);

	private void Update()
	{
		Vector3 a = base.transform.InverseTransformDirection(GetComponent<Rigidbody>().velocity);
		Vector3 b = new Vector3(Mathf.Abs(a.x), Mathf.Abs(a.y), Mathf.Abs(a.z));
		Vector3 direction = Vector3.Scale(Vector3.Scale(a, b), -2f * coefficients);
		GetComponent<Rigidbody>().AddForce(base.transform.TransformDirection(direction));
	}
}
