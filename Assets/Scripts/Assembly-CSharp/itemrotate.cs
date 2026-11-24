using UnityEngine;

public class itemrotate : MonoBehaviour
{
	public int rotateSpeed;

	private int index;

	private void Start()
	{
	}

	private void Update()
	{
		base.transform.Rotate(0f, (float)rotateSpeed * Time.deltaTime, 0f);
	}
}
