using UnityEngine;

public class pbVersionBridge
{
	public static int GetMajorVersion()
	{
		return 4;
	}

	public static bool IsPro()
	{
		return false;
	}

	public static bool StaticBatchingEnabled(GameObject go)
	{
		return true;
	}

	public static void SetActive(GameObject go, bool isActive)
	{
		go.SetActive(isActive);
	}
}
