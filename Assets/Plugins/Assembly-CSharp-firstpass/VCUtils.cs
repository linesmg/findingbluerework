using UnityEngine;

public class VCUtils
{
	public static bool GetActive(GameObject go)
	{
		return go.activeSelf;
	}

	public static void SetActive(GameObject go, bool active)
	{
		go.SetActive(active);
	}

	public static float GetSign(float val)
	{
		if (val < 0f)
		{
			return -1f;
		}
		return 1f;
	}

	public static Camera GetCamera(GameObject go)
	{
		Object[] array = Object.FindObjectsOfType(typeof(Camera));
		for (int i = 0; i < array.Length; i++)
		{
			Camera camera = (Camera)array[i];
			if ((camera.cullingMask & (1 << go.layer)) != 0)
			{
				return camera;
			}
		}
		return null;
	}

	public static void ScaleRect(ref Rect r, Vector2 scale)
	{
		ScaleRect(ref r, scale.x, scale.y);
	}

	public static void ScaleRect(ref Rect r, float scaleX, float scaleY)
	{
		Vector2 center = r.center;
		r.width *= scaleX;
		r.height *= scaleY;
		r.center = center;
	}

	public static void DestroyWithError(GameObject go, string message)
	{
		Debug.LogError(message);
		if (VCTouchController.Instance != null && VCTouchController.Instance.gameObject == go)
		{
			VCTouchController.ResetInstance();
		}
		Object.Destroy(go);
	}

	public static void AddTouchController(GameObject go)
	{
		go.AddComponent<VCTouchController>();
	}
}
