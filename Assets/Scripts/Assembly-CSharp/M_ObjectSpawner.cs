using System;
using System.Collections.Generic;
using UnityEngine;

public class M_ObjectSpawner : MonoBehaviour
{
	[Serializable]
	public class SpawnedObjectInfo
	{
		public Transform trans;

		public bool dontDestroyOnLoad;
	}

	public class ObjectPool
	{
		public class Pool
		{
			public GameObject obj;

			public Component[] comps;
		}

		private List<Pool> pool;

		private int indexCounter;

		public T GetNext<T>() where T : Component
		{
			return (T)null;
		}
	}

	public List<SpawnedObjectInfo> objectsToSpawn;

	private static Dictionary<string, ObjectPool> spawnedObjs;

	private void Start()
	{
	}
}
