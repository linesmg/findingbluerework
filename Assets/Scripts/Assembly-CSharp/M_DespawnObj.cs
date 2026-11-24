using UnityEngine;

public class M_DespawnObj : MonoBehaviour
{
	public float time;

	public bool dontDestroyThis;

	private float counter;

	private void OnEnable()
	{
		counter = Time.time;
	}

	private void Update()
	{
		if (Time.time - counter > time && time != 0f)
		{
			base.gameObject.SetActive(false);
			if (!dontDestroyThis)
			{
				Object.Destroy(this);
			}
		}
	}

	public static void Despawn(GameObject obj, float time)
	{
		M_DespawnObj m_DespawnObj = (M_DespawnObj)obj.AddComponent(typeof(M_DespawnObj));
		m_DespawnObj.time = time;
	}
}
