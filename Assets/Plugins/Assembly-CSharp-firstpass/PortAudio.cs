using UnityEngine;
using UnityEngine.SceneManagement;

public static class PortAudio
{
	private static int sizedScene = -1;

	private static float maxDistance = 30f;

	public static void MakePositional(AudioSource source)
	{
		if (!(source == null) && !IsMusicPlayer(source.transform))
		{
			float num = LevelHearingRange();
			source.spatialBlend = 1f;
			source.rolloffMode = AudioRolloffMode.Linear;
			source.minDistance = Mathf.Max(1.5f, num * 0.12f);
			source.maxDistance = num;
			source.dopplerLevel = 0f;
		}
	}

	private static bool IsMusicPlayer(Transform t)
	{
		while (t != null)
		{
			if (t.name == "ScoreManager" || t.CompareTag("ScoreManager"))
			{
				return true;
			}
			t = t.parent;
		}
		return false;
	}

	private static float LevelHearingRange()
	{
		int buildIndex = SceneManager.GetActiveScene().buildIndex;
		if (buildIndex == sizedScene)
		{
			return maxDistance;
		}
		sizedScene = buildIndex;
		bool flag = false;
		Bounds bounds = default(Bounds);
		Renderer[] array = Object.FindObjectsOfType<Renderer>();
		foreach (Renderer renderer in array)
		{
			if (!(renderer is MeshRenderer))
			{
				continue;
			}
			Vector3 extents = renderer.bounds.extents;
			if (!(extents.x > 1500f) && !(extents.z > 1500f))
			{
				if (flag)
				{
					bounds.Encapsulate(renderer.bounds);
					continue;
				}
				bounds = renderer.bounds;
				flag = true;
			}
		}
		float num = ((!flag) ? 150f : Mathf.Sqrt(bounds.size.x * bounds.size.x + bounds.size.z * bounds.size.z));
		maxDistance = Mathf.Clamp(num * 0.2f, 12f, 40f);
		Debug.Log("PortAudio: level " + buildIndex + " is ~" + Mathf.RoundToInt(num) + "m across, hearing range " + Mathf.RoundToInt(maxDistance) + "m");
		return maxDistance;
	}
}
