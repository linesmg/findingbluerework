using System.Collections.Generic;
using UnityEngine;

public class S_ObjectSpawner<T> where T : Component
{
	public class ObjectSpawner
	{
		private List<T> aList = new List<T>();

		public T obj;

		public ObjectSpawner(T gObj, int howMany)
		{
			obj = gObj;
			for (int i = 0; i < howMany; i++)
			{
				AddToList();
			}
		}

		public T Next()
		{
			for (int i = 0; i < aList.Count; i++)
			{
				T val = aList[i];
				if (val.gameObject == null)
				{
					aList.Remove(aList[i]);
					return AddToList();
				}
				T val2 = aList[i];
				if (!val2.gameObject.activeSelf)
				{
					return aList[i];
				}
			}
			M_SpawnerHelper.GetHelperComp();
			return AddToList();
		}

		private T AddToList()
		{
			T val = Object.Instantiate(obj);
			val.gameObject.SetActive(false);
			val.name = obj.name;
			aList.Add(val);
			return val;
		}
	}

	private static Dictionary<string, ObjectSpawner> spawnedObjs = new Dictionary<string, ObjectSpawner>();

	public static T SpawnObject(T obj)
	{
		T result = ReturnObj(obj);
		result.gameObject.SetActive(true);
		return result;
	}

	public static T SpawnObject(T obj, Vector3 position, Quaternion rotation)
	{
		T result = ReturnObj(obj);
		result.transform.position = position;
		result.transform.rotation = rotation;
		result.gameObject.SetActive(true);
		return result;
	}

	public static void DespawnObject(T obj)
	{
		obj.gameObject.SetActive(false);
	}

	private static T ReturnObj(T obj)
	{
		if (spawnedObjs.ContainsKey(obj.name))
		{
			if (typeof(T) == spawnedObjs[obj.name].obj.GetType())
			{
				return spawnedObjs[obj.name].Next();
			}
			Debug.Log(string.Concat("Wrong Type Called For; ", spawnedObjs[obj.name].obj.GetType(), " :converting now to; ", typeof(T)));
			return spawnedObjs[obj.name].Next();
		}
		MakeList(obj, 1);
		return SpawnObject(obj);
	}

	public static void MakeList(T obj, int howMany)
	{
		if (howMany <= 0)
		{
			howMany = 1;
		}
		if (!spawnedObjs.ContainsKey(obj.name))
		{
			spawnedObjs.Add(obj.name, new ObjectSpawner(obj, howMany));
		}
	}

	public static void ClearOutDictionary()
	{
		spawnedObjs.Clear();
	}
}
public class S_ObjectSpawner<T, S> where T : Component where S : Component
{
	public class ObjectSpawner
	{
		private List<T> aList = new List<T>();

		private List<S> sList = new List<S>();

		public T obj;

		public ObjectSpawner(T gObj, int howMany)
		{
			obj = gObj;
			for (int i = 0; i < howMany; i++)
			{
				AddToList();
			}
		}

		public T Next()
		{
			for (int i = 0; i < aList.Count; i++)
			{
				T val = aList[i];
				if (!val.gameObject.activeSelf)
				{
					return aList[i];
				}
			}
			M_SpawnerHelper.GetHelperComp();
			return AddToList();
		}

		private T AddToList()
		{
			T val = Object.Instantiate(obj);
			val.gameObject.SetActive(false);
			val.name = obj.name;
			aList.Add(val);
			sList.Add(val.GetComponent<S>());
			return val;
		}

		public S GetSavedComp(T obj)
		{
			for (int i = 0; i <= aList.Count; i++)
			{
				if (aList[i] == obj)
				{
					return sList[i];
				}
			}
			Debug.Log("No such saved comp; " + obj.name);
			return (S)null;
		}
	}

	private static Dictionary<string, ObjectSpawner> spawnedObjs = new Dictionary<string, ObjectSpawner>();

	public static T SpawnObject(T obj)
	{
		T result = ReturnObj(obj);
		result.gameObject.SetActive(true);
		return result;
	}

	public static T SpawnObject(T obj, Vector3 position, Quaternion rotation)
	{
		T result = ReturnObj(obj);
		result.transform.position = position;
		result.transform.rotation = rotation;
		result.gameObject.SetActive(true);
		return result;
	}

	public static void DespawnObject(T obj)
	{
		obj.gameObject.SetActive(false);
	}

	public static S GetSavedComp(T obj)
	{
		if (spawnedObjs.ContainsKey(obj.name))
		{
			return spawnedObjs[obj.name].GetSavedComp(obj);
		}
		Debug.Log("No such saved object; " + obj.name);
		return (S)null;
	}

	private static T ReturnObj(T obj)
	{
		if (spawnedObjs.ContainsKey(obj.name))
		{
			if (typeof(T) == spawnedObjs[obj.name].obj.GetType())
			{
				return spawnedObjs[obj.name].Next();
			}
			Debug.Log(string.Concat("Wrong Type Called For; ", spawnedObjs[obj.name].obj.GetType(), " :converting now to; ", typeof(T)));
			return spawnedObjs[obj.name].Next();
		}
		MakeList(obj, 1);
		return SpawnObject(obj);
	}

	public static void MakeList(T obj, int howMany)
	{
		if (howMany <= 0)
		{
			howMany = 1;
		}
		if (!spawnedObjs.ContainsKey(obj.name))
		{
			spawnedObjs.Add(obj.name, new ObjectSpawner(obj, howMany));
		}
	}

	public static void ClearOutDictionary()
	{
		spawnedObjs.Clear();
	}
}
