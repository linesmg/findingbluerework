using UnityEngine;

public class LockOn : MonoBehaviour
{
	private Vector3 currentScale = new Vector3(0.3f, 0.3f, 0.3f);

	private GameObject theTarget;

	public float theSpeed = 15f;

	public float rotateSpeed = 180f;

	private string state = "follow";

	public float scaleSpeed = 0.05f;

	public float lockOnScale = 0.5f;

	private void Start()
	{
		base.transform.position = GameObject.Find("Main Camera").transform.position;
	}

	private void Update()
	{
		LockOnMovement();
	}

	private void LockOnMovement()
	{
		if (state == "follow" && theTarget != null && theTarget.GetComponent<Renderer>().isVisible)
		{
			base.transform.LookAt(theTarget.transform.position, base.transform.up);
			base.transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
			base.transform.Translate(0f, 0f, theSpeed * Time.deltaTime);
			float num = Vector3.Distance(theTarget.transform.position, base.transform.position);
			Shrink(num);
			if (num < 1f)
			{
				state = "attatch";
			}
		}
		if (state == "attatch")
		{
			base.transform.LookAt(GameObject.Find("Main Camera").transform.position, base.transform.up);
			base.transform.position = theTarget.transform.position;
			base.transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
			base.transform.localScale = new Vector3(lockOnScale, lockOnScale, lockOnScale);
		}
	}

	private void Shrink(float dist)
	{
		base.transform.localScale = new Vector3(dist, dist, dist);
	}

	public void SetTarget(GameObject newTarget)
	{
		theTarget = newTarget;
	}
}
