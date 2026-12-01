using UnityEngine;

public class PortMenuExtras : MonoBehaviour
{
	private static PortMenuExtras instance;

	public static bool DebugForceMobileUI;

	[RuntimeInitializeOnLoadMethod]
	private static void Spawn()
	{
		if (instance == null)
		{
			new GameObject("PortMenuExtras").AddComponent<PortMenuExtras>();
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void EnsureSaveFile()
	{
		if (!ES2.Exists("file.es"))
		{
			ES2.Save(0, "file.es?tag=init");
		}
	}

	private void Awake()
	{
		if (instance != null && instance != this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		instance = this;
		Object.DontDestroyOnLoad(base.gameObject);
		FindMenu();
	}

	private void OnLevelWasLoaded(int level)
	{
		FindMenu();
	}

	// Issue 3: восстановление корректного значения GOLD после потери/возврата фокуса окна.
	private void OnApplicationFocus(bool focus)
	{
		if (focus)
		{
			RefreshProgressUI();
		}
	}

	private void FindMenu()
	{
		GameObject[] allObjects = Object.FindObjectsOfType<GameObject>();
		DisableSocialButtons(allObjects);
		DisableShopRealMoneyButtons(allObjects);
		ApplyMobileUI();
	}

	public static void ToggleDebugMobileUI()
	{
		DebugForceMobileUI = !DebugForceMobileUI;
		if (instance != null)
		{
			instance.ApplyMobileUI();
		}
	}

	private void ApplyMobileUI()
	{
		bool show = Application.isMobilePlatform || DebugForceMobileUI;
		MonoBehaviour[] behaviours = Object.FindObjectsOfType<MonoBehaviour>();
		for (int i = 0; i < behaviours.Length; i++)
		{
			MonoBehaviour mb = behaviours[i];
			if (mb == null || !mb.GetType().Name.StartsWith("Btn_"))
			{
				continue;
			}
			SetRenderersVisible(mb.gameObject, show);
		}

		VCAnalogJoystickBase[] joysticks = Object.FindObjectsOfType<VCAnalogJoystickBase>();
		for (int i = 0; i < joysticks.Length; i++)
		{
			if (joysticks[i] != null)
			{
				SetRenderersVisible(joysticks[i].gameObject, show);
			}
		}
	}

	private static void SetRenderersVisible(GameObject go, bool visible)
	{
		Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
		for (int i = 0; i < renderers.Length; i++)
		{
			renderers[i].enabled = visible;
		}
	}

	private static void DisableSocialButtons(GameObject[] allObjects)
	{
		for (int i = 0; i < allObjects.Length; i++)
		{
			GameObject go = allObjects[i];
			if (go == null)
			{
				continue;
			}
			string lower = go.name.ToLowerInvariant();
			if (lower.Contains("facebook") || lower.Contains("twitter") || lower == "fb" || lower == "tw" || lower.StartsWith("fb_") || lower.StartsWith("tw_"))
			{
				go.SetActive(false);
			}
		}
	}

	private void DisableShopRealMoneyButtons(GameObject[] allObjects)
	{
		for (int i = 0; i < allObjects.Length; i++)
		{
			GameObject go = allObjects[i];
			if (go == null || !go.activeInHierarchy)
			{
				continue;
			}
			string lower = go.name.ToLowerInvariant();
			if (lower.Contains("buy1000") || lower.Contains("buy3000") || lower.Contains("buy4000")
				|| lower.Contains("gold1000") || lower.Contains("gold3000") || lower.Contains("gold4000"))
			{
				go.SetActive(false);
				continue;
			}
			SpriteText[] texts = go.GetComponentsInChildren<SpriteText>(true);
			for (int t = 0; t < texts.Length; t++)
			{
				if (texts[t] != null && texts[t].Text != null && texts[t].Text.Contains("US$"))
				{
					go.SetActive(false);
					break;
				}
			}
		}
	}

	private void RefreshProgressUI()
	{
		GameObject[] allObjects = Object.FindObjectsOfType<GameObject>();
		for (int i = 0; i < allObjects.Length; i++)
		{
			GameObject go = allObjects[i];
			if (go == null || !go.activeInHierarchy)
			{
				continue;
			}
			string lower = go.name.ToLowerInvariant();
			if (lower.Contains("level") || lower.Contains("lock") || lower.Contains("gold") || lower.Contains("money") || lower.Contains("coin"))
			{
				go.SendMessage("Refresh", SendMessageOptions.DontRequireReceiver);
				go.SendMessage("UpdateUI", SendMessageOptions.DontRequireReceiver);
			}
		}

		// Issue 3: принудительно обновляем все SpriteText, содержащие "GOLD" — на случай
		// если стандартные Refresh/UpdateUI не трогают запечённое значение (например, 210).
		SpriteText[] allTexts = Object.FindObjectsOfType<SpriteText>();
		for (int i = 0; i < allTexts.Length; i++)
		{
			SpriteText st = allTexts[i];
			if (st == null || st.Text == null)
			{
				continue;
			}
			string t = st.Text;
			string tl = t.ToLowerInvariant();
			if (tl.Contains("gold"))
			{
				string newText = ReplaceFirstDigitGroup(t, PortProgress.Gold);
				if (newText != t)
				{
					st.Text = newText;
				}
			}
		}

		if (UIManager.instance != null)
		{
			UIManager.instance.SendMessage("Refresh", SendMessageOptions.DontRequireReceiver);
		}
	}

	private static string ReplaceFirstDigitGroup(string s, int value)
	{
		int start = -1;
		int end = -1;
		for (int i = 0; i < s.Length; i++)
		{
			if (char.IsDigit(s[i]))
			{
				if (start < 0)
				{
					start = i;
				}
				end = i + 1;
			}
			else if (start >= 0)
			{
				break;
			}
		}
		if (start < 0)
		{
			return s;
		}
		return s.Substring(0, start) + value + s.Substring(end);
	}
}

