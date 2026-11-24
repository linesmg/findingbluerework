using System.Collections.Generic;
using UnityEngine;

public class PortMenuExtras : MonoBehaviour
{
	private enum SaveAction
	{
		None = 0,
		LockLevels = 1,
		UnlockLevels = 2,
		AddGold = 3,
		RemoveGold = 4,
		ResetAll = 5
	}

	private static PortMenuExtras instance;

	private static readonly string[] CreditLines = new string[3]
	{
		"Finding Blue Rework — Cross-Platform PC & Mobile Port by Lines",
		"Updated to Unity 2022.3 LTS with revamped weapon reload, mobile UI and cross-play multiplayer support.",
		"Finding Blue originally created by BigAirSoft. All original assets belong to BigAirSoft."
	};

	private static readonly string[,] Controls = new string[15, 2]
	{
		{ "W A S D / Arrows", "Move" },
		{ "Mouse", "Look around" },
		{ "Left Click / Ctrl", "Attack" },
		{ "Right Click (hold)", "Aim / Sniper zoom" },
		{ "R", "Reload weapon" },
		{ "Space", "Jump" },
		{ "Left Shift", "Run" },
		{ "Q / Mouse Wheel", "Switch weapon" },
		{ "1 - 9, 0", "Pick weapon 1 - 10" },
		{ "E", "Use / Open doors / Enter vehicle" },
		{ "F", "Missiles (vehicles)" },
		{ "Esc / P", "Pause" },
		{ "Hold Left Alt", "Show the mouse cursor" },
		{ "F4", "Info (FPS, PC, level)" },
		{ "F5", "Free cam (map view)" }
	};

	private static readonly Color White = Color.white;
	private static readonly Color Outline = new Color32(20, 24, 40, byte.MaxValue);
	private static readonly Color Caption = new Color32(200, 206, 225, byte.MaxValue);
	private static readonly Color PopupBack = new Color(0.08f, 0.1f, 0.16f, 0.98f);
	private static readonly Rect YesPx = new Rect(779f, 683f, 175f, 55f);
	private static readonly Rect NoPx = new Rect(427f, 625f, 175f, 55f);
	private static readonly Color DimColor = new Color(0f, 0f, 0f, 0.75f);

	// ----- главное меню -----
	private GameObject playBtn;
	private GameObject optionBtn;
	private GameObject quitBtn;
	private Vector2 cachedPlaySize;
	private float cachedButtonStep;
	private bool playInitialized;

	// ----- окно Options (Panel-Sound) -----
	private GameObject soundPanel;
	private GameObject soundBack;
	private GameObject musicBtn;
	private GameObject soundBtn;
	private GameObject soundOk;
	private GameObject quitPanelBack;

	// ----- состояние -----
	private bool mainMenuScene;
	private bool creditsOpen;
	private bool settingsOpen;
	private bool saveChanged;
	private SaveAction confirming;
	private string status = string.Empty;
	private bool popupOpen;
	private string popupMessage = string.Empty;

	// ----- пауза (уровень) -----
	private readonly List<PauseButton> pauseButtons = new List<PauseButton>();
	private readonly List<GameObject> pauseHiddenObjects = new List<GameObject>();
	private bool pauseScanned;
	private string mainMenuSceneName = "MainMenu";

	private class PauseButton
	{
		public GameObject go;
		public Rect rect;
		public string label;
		public bool isMainMenu;
	}

	[RuntimeInitializeOnLoadMethod]
	private static void Spawn()
	{
		if (instance == null)
		{
			new GameObject("PortMenuExtras").AddComponent<PortMenuExtras>();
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
		creditsOpen = false;
		settingsOpen = false;
		popupOpen = false;
		popupMessage = string.Empty;
		confirming = SaveAction.None;
		pauseButtons.Clear();
		pauseHiddenObjects.Clear();
		pauseScanned = false;
		playInitialized = false;
		cachedPlaySize = Vector2.zero;
		cachedButtonStep = 0f;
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

		DisableShopRealMoneyButtons(allObjects);

		playBtn = GameObject.Find("playbutton");
		optionBtn = GameObject.Find("optionbutton");
		quitBtn = GameObject.Find("quitbutton");

		mainMenuScene = (playBtn != null || optionBtn != null);

		// Центрируем Play и Options.
		if (playBtn != null && optionBtn != null)
		{
			Vector3 p = playBtn.transform.position;
			playBtn.transform.position = new Vector3(0f, p.y, p.z);
			Vector3 o = optionBtn.transform.position;
			optionBtn.transform.position = new Vector3(0f, o.y, o.z);
		}
		if (optionBtn != null)
		{
			RenameAllText(optionBtn, "Options");
		}
		if (quitBtn != null)
		{
			quitBtn.SetActive(false);
		}

		// Panel-Sound (окно Options). Мы полностью рисуем его сами,
		// поэтому скрываем рендереры исходных элементов.
		soundPanel = GameObject.Find("Panel-Sound");
		if (soundPanel != null) Object.Destroy(soundPanel);
		Transform transform = ((!(soundPanel != null)) ? null : soundPanel.transform);
		soundBack = ((!(transform != null) || !(transform.Find("pauseBack") != null)) ? null : transform.Find("pauseBack").gameObject);
		musicBtn = ((!(transform != null) || !(transform.Find("musicbutton") != null)) ? null : transform.Find("musicbutton").gameObject);
		soundBtn = ((!(transform != null) || !(transform.Find("soundbutton") != null)) ? null : transform.Find("soundbutton").gameObject);
		soundOk = ((!(transform != null) || !(transform.Find("yesbutton") != null)) ? null : transform.Find("yesbutton").gameObject);

		if (soundBack != null)
		{
			HidePauseLikeButton(soundBack);
		}
		if (musicBtn != null)
		{
			musicBtn.SetActive(false);
		}
		if (soundBtn != null)
		{
			soundBtn.SetActive(false);
		}
		if (soundOk != null)
		{
			soundOk.SetActive(false);
		}

		GameObject quitPanel = GameObject.Find("Panel-Quit");
		quitPanelBack = ((!(quitPanel != null) || !(quitPanel.transform.Find("pauseBack") != null)) ? null : quitPanel.transform.Find("pauseBack").gameObject);

		// Issue 1: запоминаем размер/шаг кнопок один раз (позиция будет считаться каждый кадр).
		InitPlayButtons();

		if (!mainMenuScene)
		{
			ScanPauseMenu(allObjects);
		}
	}

	// Issue 1: инициализируем размер кнопки Play и шаг между кнопками,
	// затем скрываем исходные запечённые рендереры playbutton/optionbutton.
	private void InitPlayButtons()
	{
		if (playInitialized || playBtn == null)
		{
			return;
		}
		Camera cam = Camera.main;
		if (cam == null)
		{
			Camera[] cams = Camera.allCameras;
			if (cams != null && cams.Length > 0)
			{
				cam = cams[0];
			}
		}
		if (cam == null)
		{
			return;
		}

		if (cachedPlaySize.x <= 1f)
		{
			Rect pr;
			if (PortUI.TryGetScreenRect(playBtn, out pr))
			{
				cachedPlaySize = new Vector2(pr.width, pr.height);
			}
			else
			{
				return;
			}
		}

		if (cachedButtonStep <= 1f && optionBtn != null)
		{
			Vector3 psp = cam.WorldToScreenPoint(playBtn.transform.position);
			Vector3 osp = cam.WorldToScreenPoint(optionBtn.transform.position);
			if (psp.z > 0f && osp.z > 0f)
			{
				cachedButtonStep = Mathf.Abs(osp.y - psp.y);
			}
			if (cachedButtonStep <= 1f)
			{
				cachedButtonStep = cachedPlaySize.y * 1.25f;
			}
		}

		HidePauseLikeButton(playBtn);
		if (optionBtn != null)
{
    optionBtn.SetActive(false);
}

		playInitialized = true;
	}

	// Issue 1: каждый кадр вычисляем экранный прямоугольник Play по его transform.position.
	// Возвращаем true, только если кнопка находится в центре экрана — т.е. мы на главном меню.
	// Если EZGui сдвинул Panel-Main (переход на Levels / Shop), кнопка уезжает — возвращаем false.
	private bool ComputePlayRect(out Rect rect)
	{
		rect = default(Rect);
		if (playBtn == null || !playBtn.activeInHierarchy)
		{
			return false;
		}
		if (!playInitialized || cachedPlaySize.x <= 1f || cachedPlaySize.y <= 1f)
		{
			InitPlayButtons();
			if (!playInitialized || cachedPlaySize.x <= 1f)
			{
				return false;
			}
		}

		Camera cam = Camera.main;
		if (cam == null)
		{
			Camera[] cams = Camera.allCameras;
			if (cams != null && cams.Length > 0)
			{
				cam = cams[0];
			}
		}
		if (cam == null)
		{
			return false;
		}

		Vector3 sp = cam.WorldToScreenPoint(playBtn.transform.position);
		if (sp.z <= 0f)
		{
			return false;
		}

		float x = sp.x - cachedPlaySize.x / 2f;
		float y = (Screen.height - sp.y) - cachedPlaySize.y / 2f;
		rect = new Rect(x, y, cachedPlaySize.x, cachedPlaySize.y);

		float centerX = sp.x;
		bool centered = Mathf.Abs(centerX - Screen.width / 2f) < Screen.width * 0.25f;
		bool onScreen = rect.xMax > 0f && rect.x < Screen.width && rect.yMax > 0f && rect.y < Screen.height;
		return centered && onScreen;
	}

	private static void HidePauseLikeButton(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
		for (int i = 0; i < rs.Length; i++)
		{
			if (rs[i] != null)
			{
				rs[i].enabled = false;
			}
		}
	}

	private static void RenameAllText(GameObject go, string text)
	{
		if (go == null)
		{
			return;
		}
		SpriteText[] spriteTexts = go.GetComponentsInChildren<SpriteText>(true);
		for (int i = 0; i < spriteTexts.Length; i++)
		{
			if (spriteTexts[i] != null)
			{
				spriteTexts[i].Text = text;
			}
		}
		TextMesh[] textMeshes = go.GetComponentsInChildren<TextMesh>(true);
		for (int i = 0; i < textMeshes.Length; i++)
		{
			if (textMeshes[i] != null)
			{
				textMeshes[i].text = text;
			}
		}
		UnityEngine.UI.Text[] uiTexts = go.GetComponentsInChildren<UnityEngine.UI.Text>(true);
		for (int i = 0; i < uiTexts.Length; i++)
		{
			if (uiTexts[i] != null)
			{
				uiTexts[i].text = text;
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

	// ---------------------------------------------------------------------
	// Поиск и перестройка меню паузы внутри уровня
	// ---------------------------------------------------------------------

	private void ScanPauseMenu(GameObject[] allObjects)
	{
		pauseScanned = true;
		pauseButtons.Clear();
		pauseHiddenObjects.Clear();

		for (int i = 0; i < allObjects.Length; i++)
		{
			GameObject go = allObjects[i];
			if (go == null || go == base.gameObject)
			{
				continue;
			}
			string lower = go.name.ToLowerInvariant();
			string text = GetChildText(go).ToLowerInvariant();

			bool looksPause = lower.Contains("pause") || lower.Contains("resume") || lower.Contains("replay")
				|| lower.Contains("level") || lower.Contains("rotation") || lower.Contains("option")
				|| text.Contains("resume") || text.Contains("replay") || text.Contains("level")
				|| text.Contains("rotation") || text.Contains("quit") || text.Contains("option");

			if (!looksPause)
			{
				continue;
			}

			bool hide = lower.Contains("rotation") || text.Contains("rotation")
				|| lower.Contains("quit") || text.Contains("quit");
			if (hide)
			{
				HidePauseLikeButton(go);
				go.SetActive(false);
				pauseHiddenObjects.Add(go);
				continue;
			}

			bool isMainMenu = lower.Contains("level") || text.Contains("level");
			if (isMainMenu)
			{
				RenameAllText(go, "Main Menu");
				HidePauseLikeButton(go);
			}

			Rect rect;
			if (!PortUI.TryGetScreenRect(go, out rect))
			{
				continue;
			}

			PauseButton pb = new PauseButton();
			pb.go = go;
			pb.rect = rect;
			pb.label = isMainMenu ? "Main Menu" : (lower.Contains("resume") || text.Contains("resume") ? "Resume" : (lower.Contains("replay") || text.Contains("replay") ? "Replay" : null));
			pb.isMainMenu = isMainMenu;
			if (pb.label != null)
			{
				pauseButtons.Add(pb);
			}
		}

		pauseButtons.Sort(delegate (PauseButton a, PauseButton b) { return b.rect.center.y.CompareTo(a.rect.center.y); });

		if (pauseButtons.Count == 0)
		{
			return;
		}

		float baseY = pauseButtons[0].rect.center.y;
		float step = 0f;
		if (pauseButtons.Count > 1)
		{
			step = Mathf.Abs(pauseButtons[0].rect.center.y - pauseButtons[1].rect.center.y);
		}
		if (step < 1f)
		{
			step = pauseButtons[0].rect.height * 1.4f;
		}

		for (int i = 0; i < pauseButtons.Count; i++)
		{
			float w = pauseButtons[i].rect.width;
			float h = pauseButtons[i].rect.height;
			float cy = baseY - step * i;
			pauseButtons[i].rect = new Rect(Screen.width / 2f - w / 2f, cy - h / 2f, w, h);
		}
	}

	private static string GetChildText(GameObject go)
	{
		if (go == null)
		{
			return string.Empty;
		}
		SpriteText[] st = go.GetComponentsInChildren<SpriteText>(true);
		if (st.Length > 0 && st[0] != null && st[0].Text != null)
		{
			return st[0].Text;
		}
		TextMesh[] tm = go.GetComponentsInChildren<TextMesh>(true);
		if (tm.Length > 0 && tm[0] != null)
		{
			return tm[0].text;
		}
		UnityEngine.UI.Text[] ut = go.GetComponentsInChildren<UnityEngine.UI.Text>(true);
		if (ut.Length > 0 && ut[0] != null)
		{
			return ut[0].text;
		}
		return string.Empty;
	}

	// ---------------------------------------------------------------------
	// Update / состояние
	// ---------------------------------------------------------------------

	private void Update()
	{
		if (!creditsOpen && !settingsOpen && !popupOpen && confirming == SaveAction.None)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (popupOpen)
			{
				ClosePopup();
			}
			else if (confirming != SaveAction.None)
			{
				confirming = SaveAction.None;
			}
			else if (creditsOpen)
			{
				SetCreditsOpen(false);
			}
			else if (settingsOpen)
			{
				CloseSettings();
			}
		}
	}

	private void SetCreditsOpen(bool open)
	{
		if (creditsOpen == open)
		{
			return;
		}
		creditsOpen = open;
		if (open)
		{
			settingsOpen = false;
		}
		confirming = SaveAction.None;
		status = string.Empty;
		ApplyInputLock();
		if (!open && saveChanged)
		{
			saveChanged = false;
			Application.LoadLevel(Application.loadedLevel);
		}
	}

	private void SetSettingsOpen(bool open)
	{
		if (settingsOpen == open)
		{
			return;
		}
		settingsOpen = open;
		if (open)
		{
			creditsOpen = false;
			if (soundPanel != null)
			{
				soundPanel.SetActive(true);
			}
		}
		confirming = SaveAction.None;
		status = string.Empty;
		ApplyInputLock();
	}

	private void ApplyInputLock()
	{
		if (UIManager.instance != null)
		{
			UIManager.instance.UnlockInput();
		}
	}

	// Issue 2: закрытие Options работает через наш флаг settingsOpen.
	// Мы НЕ трогаем позицию Panel-Sound; вместо этого просим EZGui вернуть Panel-Main
	// и гарантированно снимаем блокировку ввода UIManager.
			private void CloseSettings()
	{
		settingsOpen = false;
		creditsOpen = false;
		confirming = SaveAction.None;
		popupOpen = false;
		popupMessage = string.Empty;
	}


	private static void TryBringInPanel(string panelName)
	{
		try
		{
			System.Type t = null;
			System.Reflection.Assembly[] asms = System.AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < asms.Length; i++)
			{
				t = asms[i].GetType("UIPanelManager");
				if (t != null)
				{
					break;
				}
			}
			if (t == null)
			{
				return;
			}

			object inst = null;
			System.Reflection.PropertyInfo pi = t.GetProperty("instance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
			if (pi != null)
			{
				inst = pi.GetValue(null);
			}
			if (inst == null)
			{
				pi = t.GetProperty("Instance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
				if (pi != null)
				{
					inst = pi.GetValue(null);
				}
			}
			if (inst == null)
			{
				System.Reflection.FieldInfo fi = t.GetField("instance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
				if (fi != null)
				{
					inst = fi.GetValue(null);
				}
			}
			if (inst == null)
			{
				return;
			}

			System.Reflection.MethodInfo m = t.GetMethod("BringIn", new System.Type[] { typeof(string) });
			if (m != null)
			{
				m.Invoke(inst, new object[] { panelName });
			}
		}
		catch
		{
		}
	}

	private void ShowPopup(string message)
	{
		popupOpen = true;
		popupMessage = message;
		confirming = SaveAction.None;
		ApplyInputLock();
	}

	private void ClosePopup()
	{
		popupOpen = false;
		popupMessage = string.Empty;
		ApplyInputLock();
	}

	private void Run(SaveAction action)
	{
		switch (action)
		{
		case SaveAction.LockLevels:
			PortProgress.LockAllLevels();
			ShowPopup("All levels locked.");
			break;
		case SaveAction.UnlockLevels:
			PortProgress.UnlockAllLevels();
			ShowPopup("All levels unlocked!");
			break;
		case SaveAction.AddGold:
			PortProgress.AddGold(500);
			ShowPopup("Added 500 Gold! You now have " + PortProgress.Gold + " Gold.");
			break;
		case SaveAction.RemoveGold:
			{
				int newGold = PortProgress.Gold - 500;
				if (newGold < 0)
				{
					newGold = 0;
				}
				PortProgress.AddGold(newGold - PortProgress.Gold);
				ShowPopup("Removed 500 Gold. You now have " + PortProgress.Gold + " Gold.");
				break;
			}
		case SaveAction.ResetAll:
			PortProgress.ResetAll();
			ShowPopup("All progress was reset.");
			break;
		}
		saveChanged = true;
		confirming = SaveAction.None;
		RefreshProgressUI();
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

	// ---------------------------------------------------------------------
	// OnGUI
	// ---------------------------------------------------------------------

	private void OnGUI()
	{
		if (mainMenuScene)
		{
			DrawMainMenu();
			return;
		}
		DrawPauseMenu();
	}

	private void DrawMainMenu()
	{
		if (playBtn == null)
		{
			return;
		}
		GUI.depth = -500;

		bool modal = popupOpen || confirming != SaveAction.None;

		if (modal)
		{
			DrawDim();
			GUI.enabled = false;
		}

		// Issue 1: пересчитываем прямоугольник Play каждый кадр и рисуем все 3 кнопки только
		// пока Panel-Main на экране (главное меню). На Levels / Shop Panel-Main сдвинут — кнопки скрыты.
		Rect playRect;
		bool playVisible = ComputePlayRect(out playRect);

		if (playVisible && !settingsOpen && !creditsOpen)
		{
			float step = (cachedButtonStep > 1f) ? cachedButtonStep : (playRect.height * 1.25f);

			if (PortUI.Button(playRect, "Play"))
			{
				if (!modal)
				{
					playBtn.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
					playBtn.SendMessage("OnMouseDown", SendMessageOptions.DontRequireReceiver);
				}
			}


			Rect optionRect = new Rect(playRect.x, playRect.y + step, playRect.width, playRect.height);
			if (PortUI.Button(optionRect, "Options"))
			{
				if (!settingsOpen && !creditsOpen && !modal)
				{
					SetSettingsOpen(true);
				}
			}

			Rect creditsRect = new Rect(playRect.x, playRect.y + step * 2f, playRect.width, playRect.height);
			if (PortUI.Button(creditsRect, "Credits"))
			{
				if (!settingsOpen && !creditsOpen && !modal)
				{
					SetCreditsOpen(true);
				}
			}
		}

		// Issue 2: окно Settings полностью управляется нашим флагом settingsOpen,
		// исходная Panel-Sound больше не требуется для отрисовки.
		if (settingsOpen)
		{
			DrawSettingsWindow();
		}

		if (creditsOpen)
		{
			DrawCredits();
		}

		if (modal)
		{
			GUI.enabled = true;
		}

		if (confirming != SaveAction.None)
		{
			DrawConfirm();
		}
		else if (popupOpen)
		{
			DrawPopup();
		}
	}

	private void DrawPauseMenu()
	{
		if (!pauseScanned)
		{
			return;
		}
		GUI.depth = -500;

		for (int i = 0; i < pauseButtons.Count; i++)
		{
			PauseButton pb = pauseButtons[i];
			if (pb.go == null || !pb.go.activeInHierarchy)
			{
				continue;
			}
			if (PortUI.Button(pb.rect, pb.label))
			{
				if (pb.isMainMenu)
				{
					Application.LoadLevel(mainMenuSceneName);
				}
				else
				{
					pb.go.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
					pb.go.SendMessage("OnMouseDown", SendMessageOptions.DontRequireReceiver);
				}
			}
		}
	}

	private void DrawDim()
	{
		GUI.depth = -600;
		Color prev = GUI.color;
		GUI.color = DimColor;
		GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
		GUI.color = prev;
		GUI.depth = -500;
	}

	// ---------------------------------------------------------------------
	// Credits
	// ---------------------------------------------------------------------

	private void DrawCredits()
	{
		Rect rect = PortUI.CenteredRect((float)Screen.width / 2f, (float)Screen.height / 2f, (float)Screen.width * 0.92f, (float)Screen.height * 0.92f);
		DrawPopupBackdrop(rect);
		float num = rect.height / 24f;
		float num2 = num * 0.8f;
		Rect rect2 = new Rect(rect.x + num2 * 1.5f, rect.y + num2, rect.width - num2 * 3f, rect.height - num2 * 2f);
		GUI.enabled = confirming == SaveAction.None && !popupOpen;
		PortUI.Gold.DrawCentered("CREDITS", new Rect(rect2.x, rect2.y, rect2.width, num * 2f), num * 2f, White, Outline);
		float num3 = rect2.y + num * 2.4f;
		for (int i = 0; i < CreditLines.Length; i++)
		{
			Rect r = new Rect(rect2.x, num3, rect2.width, rect2.height);
			num3 += PortUI.White.DrawWrapped(CreditLines[i], r, (i != 0) ? (num * 0.72f) : (num * 0.95f), White, Outline, true) + num * 0.35f;
		}
		num3 += num * 0.3f;

		Rect col = new Rect(rect2.x, num3, rect2.width, rect2.yMax - num3);
		DrawControls(col, num);

		Rect r2 = PortUI.CenteredRect(rect.center.x, rect2.yMax - num * 0.8f, num * 5.1f, num * 1.6f);
		if (PortUI.BackButton(r2))
		{
			SetCreditsOpen(false);
		}
		GUI.enabled = true;
	}

	private void DrawControls(Rect col, float u)
	{
		PortUI.Gold.DrawOutlined("CONTROLS", new Vector2(col.x, col.y), u * 1.2f, White, Outline);
		float num = col.y + u * 1.5f;
		float size = u * 0.72f;
		float num2 = col.width * 0.42f;
		for (int i = 0; i < Controls.GetLength(0); i++)
		{
			PortUI.Gold.DrawOutlined(Controls[i, 0], new Vector2(col.x, num), size, White, Outline);
			PortUI.White.DrawOutlined("- " + Controls[i, 1], new Vector2(col.x + num2, num), size, White, Outline);
			num += u * 0.82f;
		}
	}

	// ---------------------------------------------------------------------
	// Settings (Panel-Sound)
	// ---------------------------------------------------------------------

	private void DrawSettingsWindow()
	{
		Rect overlay = PortUI.CenteredRect((float)Screen.width / 2f, (float)Screen.height / 2f, (float)Screen.width * 0.86f, (float)Screen.height * 0.86f);
		DrawPopupBackdrop(overlay);

		float u = overlay.height / 20f;
		float contentTop = overlay.y + u * 2.4f;
		float rowGap = u * 1.8f;
		float rowWidth = overlay.width * 0.8f;
		float rowX = overlay.center.x - rowWidth / 2f;

		PortUI.Gold.DrawCentered("SETTINGS", new Rect(overlay.x, contentTop, overlay.width, u * 1.8f), u * 1.6f, White, Outline);
		contentTop += u * 2.6f;

		float soundVal = PortSettings.SoundVolume;
		float newSound = DrawSliderRow(new Rect(rowX, contentTop, rowWidth, u * 1.4f), "Sound Volume", soundVal, 0f, 1f, u, true);
		if (!Mathf.Approximately(newSound, soundVal))
		{
			PortSettings.SoundVolume = newSound;
			ApplySoundVolume(newSound);
		}

		contentTop += rowGap;
		float musicVal = PortSettings.MusicVolume;
		float newMusic = DrawSliderRow(new Rect(rowX, contentTop, rowWidth, u * 1.4f), "Music Volume", musicVal, 0f, 1f, u, true);
		if (!Mathf.Approximately(newMusic, musicVal))
		{
			PortSettings.MusicVolume = newMusic;
			ApplyMusicVolume(newMusic);
		}

		contentTop += rowGap;
		float sensVal = PortSettings.MouseSensitivity;
		float newSens = DrawSliderRow(new Rect(rowX, contentTop, rowWidth, u * 1.4f), "Sensitivity", sensVal, 0.1f, 5f, u, false);
		if (!Mathf.Approximately(newSens, sensVal))
		{
			PortSettings.MouseSensitivity = newSens;
		}

		contentTop += rowGap + u * 0.2f;
		float toggleW = rowWidth * 0.48f;
		Rect mobileRect = new Rect(rowX, contentTop, toggleW, u * 1.4f);
		Rect crossRect = new Rect(rowX + rowWidth - toggleW, contentTop, toggleW, u * 1.4f);

		if (PortUI.Button(mobileRect, "Mobile UI - " + (PortSettings.ShowMobileUI ? "ON" : "OFF")))
		{
			PortSettings.ShowMobileUI = !PortSettings.ShowMobileUI;
		}
		if (PortUI.Button(crossRect, "Crosshair - " + (PortSettings.ShowCrosshair ? "ON" : "OFF")))
		{
			PortSettings.ShowCrosshair = !PortSettings.ShowCrosshair;
		}

		contentTop += rowGap + u * 0.2f;
		float smallW = (rowWidth - u * 0.6f) / 3f;
		Rect unlockRect = new Rect(rowX, contentTop, smallW, u * 1.3f);
		Rect goldRect = new Rect(rowX + smallW + u * 0.3f, contentTop, smallW, u * 1.3f);
		Rect removeGoldRect = new Rect(rowX + (smallW + u * 0.3f) * 2f, contentTop, smallW, u * 1.3f);

		if (PortUI.Button(unlockRect, "Unlock Progress"))
		{
			confirming = SaveAction.UnlockLevels;
		}
		if (PortUI.Button(goldRect, "Add 500 Gold"))
		{
			Run(SaveAction.AddGold);
		}
		if (PortUI.Button(removeGoldRect, "Remove 500 Gold"))
		{
			Run(SaveAction.RemoveGold);
		}

		contentTop += u * 1.6f;
		Rect resetRect = new Rect(rowX, contentTop, smallW, u * 1.3f);
		if (PortUI.Button(resetRect, "Reset Progress"))
		{
			confirming = SaveAction.LockLevels;
		}

		contentTop += u * 1.6f;
		if (status.Length > 0)
		{
			PortUI.White.DrawWrapped(status, new Rect(rowX, contentTop, rowWidth, u), u * 0.6f, White, Outline, false);
		}

		float backW = u * 5.1f;
		float backH = u * 1.6f;
		Rect backRect = PortUI.CenteredRect(overlay.center.x, overlay.yMax - u * 1.4f, backW, backH);
		if (PortUI.BackButton(backRect))
		{
			CloseSettings();
		}
	}

	private float DrawSliderRow(Rect row, string label, float value, float min, float max, float u, bool percent)
	{
		float labelW = row.width * 0.42f;
		float trackX = row.x + labelW;
		float trackW = row.width - labelW - u * 3.2f;

		PortUI.White.DrawOutlined(label, new Vector2(row.x, row.y + row.height * 0.5f - u * 0.36f), u * 0.72f, White, Outline);

		Rect trackRect = new Rect(trackX, row.y + row.height * 0.35f, trackW, row.height * 0.3f);
		PortUI.Panel(trackRect);

		float t = Mathf.InverseLerp(min, max, value);
		Rect fillRect = new Rect(trackRect.x, trackRect.y, trackRect.width * t, trackRect.height);
		PortUI.DrawAtlas(fillRect, new Rect(150f, 656f, 80f, 80f));

		float knobW = u * 0.7f;
		float knobX = Mathf.Clamp(trackRect.x + trackRect.width * t - knobW / 2f, trackRect.x - knobW / 2f, trackRect.xMax - knobW / 2f);
		Rect knobRect = new Rect(knobX, row.y + row.height * 0.1f, knobW, row.height * 0.8f);
		PortUI.DrawAtlas(knobRect, YesPx);

		string valText = percent ? Mathf.RoundToInt(value * 100f) + "%" : value.ToString("0.0");
		PortUI.Gold.DrawOutlined(valText, new Vector2(trackRect.xMax + u * 0.4f, row.y + row.height * 0.5f - u * 0.42f), u * 0.8f, White, Outline);

		Vector2 mouse = Event.current.mousePosition;
		bool insideTrack = trackRect.Contains(mouse) || knobRect.Contains(mouse);
		if (Event.current.type == EventType.MouseDown && insideTrack)
		{
			float newT = Mathf.Clamp01((mouse.x - trackRect.x) / trackRect.width);
			Event.current.Use();
			return Mathf.Lerp(min, max, newT);
		}
		if (Event.current.type == EventType.MouseDrag && insideTrack)
		{
			float newT = Mathf.Clamp01((mouse.x - trackRect.x) / trackRect.width);
			Event.current.Use();
			return Mathf.Lerp(min, max, newT);
		}
		return value;
	}

	// ---------------------------------------------------------------------
	// Модальные окна
	// ---------------------------------------------------------------------

	private void DrawPopupBackdrop(Rect r)
	{
		Color prev = GUI.color;
		GUI.color = PopupBack;
		GUI.DrawTexture(r, Texture2D.whiteTexture);
		GUI.color = prev;
		PortUI.Panel(r);
	}

	private void DrawConfirm()
	{
		float u = Screen.height / 20f;
		float w = Mathf.Min((float)Screen.width * 0.66f, u * 34f);
		float h = u * 9.5f;
		Rect r = PortUI.CenteredRect((float)Screen.width / 2f, (float)Screen.height / 2f, w, h);

		DrawPopupBackdrop(r);

		float pad = u * 0.9f;
		float x = r.x + pad;
		float cw = r.width - pad * 2f;

		string title;
		string body;
		if (confirming == SaveAction.UnlockLevels)
		{
			title = "Unlock Progress";
			body = "All levels will be unlocked.";
		}
		else if (confirming == SaveAction.ResetAll)
		{
			title = "Reset Progress";
			body = "All levels, weapons and Gold will be lost.";
		}
		else
		{
			title = "Reset Progress";
			body = "All levels will be locked again.";
		}

		PortUI.Gold.DrawCentered(title, new Rect(x, r.y + u * 0.8f, cw, u * 1.8f), u * 1.3f, White, Outline);
		PortUI.White.DrawWrapped(body, new Rect(x, r.y + u * 3.0f, cw, u * 2.6f), u * 0.9f, White, Outline, true);

		float btnW = Mathf.Min(u * 6.5f, cw * 0.4f);
		float btnH = u * 1.8f;
		float gap = u * 1.2f;
		Rect yesRect = new Rect(r.center.x - btnW - gap * 0.5f, r.yMax - btnH - u * 1.0f, btnW, btnH);
		Rect noRect = new Rect(r.center.x + gap * 0.5f, r.yMax - btnH - u * 1.0f, btnW, btnH);

		if (PortUI.Button(yesRect, "Yes"))
		{
			Run(confirming);
		}
		if (PortUI.Button(noRect, "No"))
		{
			confirming = SaveAction.None;
		}
	}

	private void DrawPopup()
	{
		float u = Screen.height / 20f;
		float w = Mathf.Min((float)Screen.width * 0.62f, u * 32f);
		float h = u * 8.5f;
		Rect r = PortUI.CenteredRect((float)Screen.width / 2f, (float)Screen.height / 2f, w, h);

		DrawPopupBackdrop(r);

		float pad = u * 0.9f;
		float x = r.x + pad;
		float cw = r.width - pad * 2f;

		PortUI.White.DrawWrapped(popupMessage, new Rect(x, r.y + u * 1.0f, cw, r.height - u * 4.5f), u * 0.95f, White, Outline, true);

		float okW = Mathf.Min(u * 6.5f, cw * 0.5f);
		float okH = u * 1.8f;
		Rect okRect = new Rect(r.center.x - okW / 2f, r.yMax - okH - u * 1.0f, okW, okH);
		if (PortUI.Button(okRect, "OK"))
		{
			ClosePopup();
		}
	}

	private static void ApplySoundVolume(float v)
	{
		AudioListener.volume = Mathf.Clamp01(v);
	}

	private static void ApplyMusicVolume(float v)
	{
		AudioSource[] sources = Object.FindObjectsOfType<AudioSource>();
		for (int i = 0; i < sources.Length; i++)
		{
			AudioSource src = sources[i];
			if (src == null || src.clip == null)
			{
				continue;
			}
			if (src.loop && src.volume <= 1f)
			{
				src.volume = Mathf.Clamp01(v);
			}
		}
	}
}