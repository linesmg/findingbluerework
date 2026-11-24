using UnityEngine;

public class Wing : MonoBehaviour
{
	private Rigidbody body;

	public float liftCoefficient;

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
	}

	private void Update()
	{
		if (body != null)
		{
			float num = liftCoefficient * body.velocity.sqrMagnitude;
			body.AddForceAtPosition(num * base.transform.up, base.transform.position);
		}
	}
}
