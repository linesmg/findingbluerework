using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class LevelLoadFade : MonoBehaviour
{
	private Texture2D fadeTex;
	private float currentAlpha;
	private bool destroyTex;

	public static void FadeAndLoadLevel(object level, Texture2D fadeTexture, float fadeLength)
	{
		if (fadeTexture == null)
		{
			FadeAndLoadLevel(level, Color.white, fadeLength);
			return;
		}
		GameObject gameObject = new GameObject("Fade");
		LevelLoadFade fader = gameObject.AddComponent<LevelLoadFade>();
		fader.fadeTex = fadeTexture;
		fader.destroyTex = false;
		fader.StartCoroutine(fader.DoFade(level, fadeLength, false));
	}

	public static void FadeAndLoadLevel(object level, Color color, float fadeLength)
	{
		Texture2D texture2D = new Texture2D(1, 1);
		texture2D.SetPixel(0, 0, color);
		texture2D.Apply();
		DontDestroyOnLoad(texture2D);

		GameObject gameObject = new GameObject("Fade");
		LevelLoadFade fader = gameObject.AddComponent<LevelLoadFade>();
		fader.fadeTex = texture2D;
		fader.destroyTex = true;
		fader.StartCoroutine(fader.DoFade(level, fadeLength, true));
	}

	public virtual IEnumerator DoFade(object level, float fadeLength, bool destroyTexture)
	{
		DontDestroyOnLoad(gameObject);
		destroyTex = destroyTexture;
		currentAlpha = 0f;

		float time = 0f;
		while (time < fadeLength)
		{
			time += Time.deltaTime;
			currentAlpha = Mathf.InverseLerp(0f, fadeLength, time);
			yield return null;
		}
		currentAlpha = 1f;
		yield return null;

		if (level is int idx)
		{
			SceneManager.LoadScene(idx);
		}
		else if (level is string sceneName && !string.IsNullOrEmpty(sceneName))
		{
			SceneManager.LoadScene(sceneName);
		}
		else
		{
			SceneManager.LoadScene(0);
		}

		time = 0f;
		while (time < fadeLength)
		{
			time += Time.deltaTime;
			currentAlpha = Mathf.InverseLerp(fadeLength, 0f, time);
			yield return null;
		}
		currentAlpha = 0f;
		yield return null;

		if (destroyTex && fadeTex != null)
		{
			Destroy(fadeTex);
		}
		Destroy(gameObject);
	}

	private void OnGUI()
	{
		if (fadeTex != null && currentAlpha > 0f)
		{
			Color prev = GUI.color;
			GUI.color = new Color(1f, 1f, 1f, currentAlpha);
			GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), fadeTex);
			GUI.color = prev;
		}
	}

	public virtual void Main()
	{
	}
}
