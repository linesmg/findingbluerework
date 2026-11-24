using System;
using UnityEngine;

[Serializable]
public class DontGoThroughThingsJS : MonoBehaviour
{
	public LayerMask layerMask;

	public float skinWidth;

	private float minimumExtent;

	private float partialExtent;

	private float sqrMinimumExtent;

	private Vector3 previousPosition;

	private Rigidbody myRigidbody;

	public DontGoThroughThingsJS()
	{
		skinWidth = 0.1f;
	}

	public virtual void Awake()
	{
		myRigidbody = GetComponent<Rigidbody>();
		previousPosition = myRigidbody.position;
		minimumExtent = Mathf.Min(Mathf.Min(GetComponent<Collider>().bounds.extents.x, GetComponent<Collider>().bounds.extents.y), GetComponent<Collider>().bounds.extents.z);
		partialExtent = minimumExtent * (1f - skinWidth);
		sqrMinimumExtent = minimumExtent * minimumExtent;
	}

	public virtual void FixedUpdate()
	{
		Vector3 vector = myRigidbody.position - previousPosition;
		float sqrMagnitude = vector.sqrMagnitude;
		if (!(sqrMagnitude <= sqrMinimumExtent))
		{
			float num = Mathf.Sqrt(sqrMagnitude);
			RaycastHit hitInfo = default(RaycastHit);
			if (Physics.Raycast(previousPosition, vector, out hitInfo, num, layerMask.value))
			{
				myRigidbody.position = hitInfo.point - vector / num * partialExtent;
			}
		}
		previousPosition = myRigidbody.position;
	}

	public virtual void Main()
	{
	}
}
