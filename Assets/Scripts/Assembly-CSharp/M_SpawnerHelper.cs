using UnityEngine;

public class M_SpawnerHelper : MonoBehaviour
{
	private static M_SpawnerHelper helperComp;

	public static M_SpawnerHelper GetHelperComp()
	{
		if (helperComp == null)
		{
			GameObject gameObject = GameObject.Find("M_SpawnerHelper");
			if (gameObject == null)
			{
				gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
				gameObject.GetComponent<Renderer>().enabled = false;
				gameObject.name = "M_SpawnerHelper";
				helperComp = gameObject.AddComponent<M_SpawnerHelper>();
				Object.DontDestroyOnLoad(gameObject);
			}
		}
		return helperComp;
	}

	private void OnLevelWasLoaded(int num)
	{
		S_ObjectSpawner<Transform, M_GenericBullet>.ClearOutDictionary();
		S_ObjectSpawner<Transform>.ClearOutDictionary();
	}
}
