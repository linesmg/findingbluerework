using UnityEngine;

[ExecuteInEditMode]
public class J_OrganizeOnScreen : MonoBehaviour
{
	public float xPercent;

	public float yPercent;

	public float length;

	public Camera cam;

	private Transform tran;

	private float scrnX;

	private float scrnY;

	private void Awake()
	{
		tran = base.transform;
		scrnX = 0f;
		scrnY = 0f;
	}

	private void Update()
	{
		if (cam != null && (scrnX != (float)Screen.width || scrnY != (float)Screen.height))
		{
			tran.position = cam.ViewportToWorldPoint(new Vector3(xPercent, yPercent, length));
			scrnX = Screen.width;
			scrnY = Screen.height;
		}
	}
}
