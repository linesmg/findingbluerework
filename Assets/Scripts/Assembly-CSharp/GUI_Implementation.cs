using UnityEngine;

public class GUI_Implementation : MonoBehaviour
{
	public Vector3[] points;

	public int[] triangles;

	public Vector2[] uvs;

	public Vector3[] normals;

	private void Awake()
	{
		GameObject gameObject = base.gameObject;
		MeshFilter component = gameObject.GetComponent<MeshFilter>();
		GUI_Implementation component2 = gameObject.GetComponent<GUI_Implementation>();
		component.mesh.vertices = component2.points;
		component.mesh.triangles = component2.triangles;
		component.mesh.uv = component2.uvs;
		component.mesh.normals = component2.normals;
	}
}
