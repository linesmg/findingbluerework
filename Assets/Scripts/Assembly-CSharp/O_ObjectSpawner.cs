using System.Collections.Generic;
using UnityEngine;

public class O_ObjectSpawner<S> where S : Component
{
	public static class SuperDespawner
	{
		private static void Update()
		{
			Debug.Log("update static");
		}
	}

	private List<Transform> list = new List<Transform>();

	private List<GameObject> gList = new List<GameObject>();

	private List<S> altList = new List<S>();

	private int counter;

	private Transform prefab;

	public O_ObjectSpawner(Transform obj, int howMany)
	{
		if (!(obj == null))
		{
			prefab = obj;
			for (int i = 0; i < howMany; i++)
			{
				AddToList();
			}
			counter = 0;
		}
	}

	public Transform GetNext()
	{
		for (int i = 0; i < list.Count; i++)
		{
			if (!gList[i].activeSelf)
			{
				gList[i].SetActive(true);
				counter = i;
				return list[i];
			}
		}
		return AddToList();
	}

	public S GetComponent()
	{
		return altList[counter];
	}

	public GameObject GetGameObject()
	{
		return gList[counter];
	}

	public Transform GetTransform()
	{
		return list[counter];
	}

	private Transform AddToList()
	{
		list.Add(Object.Instantiate(prefab));
		gList.Add(list[list.Count - 1].gameObject);
		altList.Add(list[list.Count - 1].GetComponent<S>());
		counter = list.Count - 1;
		return list[list.Count - 1];
	}

	public void FillPrefab(Transform prefab)
	{
		this.prefab = prefab;
	}

	public void Despawn(float secs)
	{
	}

	private void Despawn(Transform tranT)
	{
		tranT.gameObject.SetActive(false);
	}
}
