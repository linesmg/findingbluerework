using UnityEngine;

public class DestroyAfter : MonoBehaviour
{
	public float destroyAfter = 15f;

	private float ctime;

	private void Start()
	{
	}

	private void Update()
	{
		ctime += Time.deltaTime * 1f;
		if (ctime > destroyAfter)
		{
			myDestroy();
		}
	}

	private void myDestroy()
	{
		Object.Destroy(base.gameObject);
	}
}
