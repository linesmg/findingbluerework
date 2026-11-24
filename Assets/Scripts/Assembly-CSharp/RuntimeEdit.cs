using UnityEngine;

public class RuntimeEdit : MonoBehaviour
{
	private pb_Face quad;

	private pb_Object pb;

	private Vector2 mousePosition_initial = Vector2.zero;

	private bool dragging;

	public float rotateSpeed = 100f;

	private void Awake()
	{
		pb = ProBuilder.CreateCube().GetComponent<pb_Object>();
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(5f, Screen.height - 25, 80f, 20f), "Reset"))
		{
			if (pb != null)
			{
				Object.Destroy(pb.gameObject);
			}
			pb = ProBuilder.CreateCube().GetComponent<pb_Object>();
		}
	}

	public void LateUpdate()
	{
		if (!(pb == null))
		{
			if (Input.GetMouseButtonDown(1) || (Input.GetMouseButtonDown(0) && Input.GetKey(KeyCode.LeftAlt)))
			{
				mousePosition_initial = Input.mousePosition;
				dragging = true;
			}
			if (dragging)
			{
				Vector2 vector = (Vector3)mousePosition_initial - Input.mousePosition;
				Vector3 axis = new Vector3(vector.y, vector.x, 0f);
				pb.gameObject.transform.RotateAround(Vector3.zero, axis, rotateSpeed * Time.deltaTime);
			}
			if (Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(0))
			{
				dragging = false;
			}
		}
	}

	public void Update()
	{
		if (Input.GetMouseButtonUp(0) && !Input.GetKey(KeyCode.LeftAlt) && FaceCheck(Input.mousePosition) && pb != null && quad != null)
		{
			Vector3 vector = pbUtil.PlaneNormal(pb.VerticesInWorldSpace(quad));
			if (Input.GetKey(KeyCode.LeftShift))
			{
				pb.TranslateVertices(quad.DistinctIndices(), vector.normalized * -0.5f);
			}
			else
			{
				pb.TranslateVertices(quad.DistinctIndices(), vector.normalized * 0.5f);
			}
		}
	}

	public bool FaceCheck(Vector3 pos)
	{
		Ray ray = Camera.main.ScreenPointToRay(pos);
		RaycastHit hitInfo;
		if (Physics.Raycast(ray.origin, ray.direction, out hitInfo))
		{
			pb_Object component = hitInfo.transform.gameObject.GetComponent<pb_Object>();
			if (component == null)
			{
				return false;
			}
			Mesh msh = component.msh;
			int[] tri = new int[3]
			{
				msh.triangles[hitInfo.triangleIndex * 3],
				msh.triangles[hitInfo.triangleIndex * 3 + 1],
				msh.triangles[hitInfo.triangleIndex * 3 + 2]
			};
			pb = component;
			quad = component.QuadWithTriangle(tri);
			return true;
		}
		return false;
	}
}
