using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using PreviewLabs;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PortStatsOverlay : MonoBehaviour
{
	private struct ProcessMemoryCounters
	{
		public uint cb;

		public uint PageFaultCount;

		public UIntPtr PeakWorkingSetSize;

		public UIntPtr WorkingSetSize;

		public UIntPtr QuotaPeakPagedPoolUsage;

		public UIntPtr QuotaPagedPoolUsage;

		public UIntPtr QuotaPeakNonPagedPoolUsage;

		public UIntPtr QuotaNonPagedPoolUsage;

		public UIntPtr PagefileUsage;

		public UIntPtr PeakPagefileUsage;
	}

	public const string Version = "PC Port Build v2.0";

	private static PortStatsOverlay instance;

	private const float HoldToPeek = 0.35f;

	private bool shown;

	private bool wasShown;

	private float pressedAt;

	private float smoothDelta = 1f / 60f;

	private float nextRefresh;

	private static readonly Color White = Color.white;

	private static readonly Color Outline = new Color32(20, 24, 40, byte.MaxValue);

	private readonly List<KeyValuePair<string, string>> rows = new List<KeyValuePair<string, string>>();

	private static List<string> stageKeys;

	private Ping ping;

	private string lastPing = "measuring...";

	private float nextPing;

	[RuntimeInitializeOnLoadMethod]
	private static void Spawn()
	{
		if (instance == null)
		{
			new GameObject("PortStatsOverlay").AddComponent<PortStatsOverlay>();
		}
	}

	private void Awake()
	{
		if (instance != null && instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Update()
	{
		smoothDelta = Mathf.Lerp(smoothDelta, Time.unscaledDeltaTime, 0.05f);
		if (Input.GetKeyDown(KeyCode.F4))
		{
			pressedAt = Time.unscaledTime;
			wasShown = shown;
			shown = true;
			nextRefresh = 0f;
		}
		if (Input.GetKeyUp(KeyCode.F4))
		{
			bool flag = Time.unscaledTime - pressedAt >= 0.35f;
			if (wasShown)
			{
				shown = flag;
			}
			else
			{
				shown = !flag;
			}
		}
		if (shown && Time.unscaledTime >= nextRefresh)
		{
			nextRefresh = Time.unscaledTime + 0.25f;
			Refresh();
		}
	}

	private void Refresh()
	{
		rows.Clear();
		float f = 1f / Mathf.Max(0.0001f, smoothDelta);
		Add("FPS", Mathf.RoundToInt(f) + "  (" + (smoothDelta * 1000f).ToString("0.0") + " ms)");
		Add("Graphics Card", SystemInfo.graphicsDeviceName);
		Add("CPU", SystemInfo.processorType + "  (" + SystemInfo.processorCount + " threads)");
		int vSyncCount = QualitySettings.vSyncCount;
		object value;
		switch (vSyncCount)
		{
		case 0:
			value = "Off";
			break;
		case 1:
			value = "On";
			break;
		default:
			value = "On (every " + vSyncCount + " frames)";
			break;
		}
		Add("VSync", (string)value);
		Add("Resolution", Screen.width + " x " + Screen.height);
		Add("Memory", MemoryText());
		Add("Ping", PingText());
		Add("Discord Presence", PortDiscord.StatusText());
		Add("Current Level", LevelName(SceneManager.GetActiveScene().name));
		Add("Mode", SkyMode());
		Add("Music", PortLevelExtras.MusicStatus());
		ScoreManager scoreManager = UnityEngine.Object.FindObjectOfType<ScoreManager>();
		if (scoreManager != null)
		{
			int num = Mathf.Max(0, scoreManager.pointsToNextRank - scoreManager.currentCount);
			Add("BlueMons Left", num + "  (" + scoreManager.currentCount + " / " + scoreManager.pointsToNextRank + " defeated)");
		}
		else
		{
			Add("BlueMons Left", "-");
		}
		Add("Entities", CountEntities().ToString());
		int total;
		int done;
		CountLevels(out total, out done);
		Add("Levels Left", total - done + "  (" + done + " / " + total + " cleared)");
		Add("Equipped Gun", EquippedGun());
	}

	[DllImport("kernel32.dll")]
	private static extern IntPtr GetCurrentProcess();

	[DllImport("kernel32.dll", EntryPoint = "K32GetProcessMemoryInfo")]
	private static extern bool GetProcessMemoryInfo(IntPtr process, out ProcessMemoryCounters counters, uint size);

	private static string MemoryText()
	{
		long num = 1048576L;
		long num2 = GC.GetTotalMemory(false) / num;
		try
		{
			ProcessMemoryCounters counters = default(ProcessMemoryCounters);
			if (GetProcessMemoryInfo(size: counters.cb = (uint)Marshal.SizeOf(typeof(ProcessMemoryCounters)), process: GetCurrentProcess(), counters: out counters))
			{
				return (long)counters.WorkingSetSize.ToUInt64() / num + " MB  (scripts " + num2 + " MB)";
			}
		}
		catch (Exception)
		{
		}
		return num2 + " MB (scripts)";
	}

	private string PingText()
	{
		if (ping != null && ping.isDone)
		{
			lastPing = ((ping.time < 0) ? "no connection" : (ping.time + " ms  (internet, 1.1.1.1)"));
			ping.DestroyPing();
			ping = null;
		}
		if (ping == null && Time.unscaledTime >= nextPing)
		{
			nextPing = Time.unscaledTime + 3f;
			try
			{
				ping = new Ping("1.1.1.1");
			}
			catch (Exception)
			{
				lastPing = "unavailable";
			}
		}
		return lastPing;
	}

	private static string SkyMode()
	{
		Material skybox = RenderSettings.skybox;
		if (skybox == null)
		{
			return "-";
		}
		Texture texture = ((!skybox.HasProperty("_FrontTex")) ? null : skybox.GetTexture("_FrontTex"));
		if (skybox.name.Contains("ColdSpringDay"))
		{
			return "Day";
		}
		if (texture != null && texture.name == "Front")
		{
			return "Night";
		}
		return skybox.name;
	}

	private void Add(string label, string value)
	{
		rows.Add(new KeyValuePair<string, string>(label, value));
	}

	public static string LevelName(string scene)
	{
		if (scene == "instruction")
		{
			return "Instructions (Tutorial)";
		}
		if (scene.StartsWith("TotalMenu"))
		{
			return "Main Menu";
		}
		if (scene.Length >= 3 && scene[0] == 's')
		{
			string text = scene.Substring(1);
			int result;
			if (int.TryParse(text, out result))
			{
				return "Chapter " + text.Substring(0, text.Length - 1) + " - Stage " + text.Substring(text.Length - 1);
			}
		}
		return scene;
	}

	private static int CountEntities()
	{
		HashSet<GameObject> hashSet = new HashSet<GameObject>();
		SoundController1[] array = UnityEngine.Object.FindObjectsOfType<SoundController1>();
		foreach (SoundController1 soundController in array)
		{
			if (soundController.GetComponent<ScoreManager>() == null)
			{
				hashSet.Add(soundController.gameObject);
			}
		}
		SoundController3[] array2 = UnityEngine.Object.FindObjectsOfType<SoundController3>();
		foreach (SoundController3 soundController2 in array2)
		{
			hashSet.Add(soundController2.gameObject);
		}
		return hashSet.Count;
	}

	private static void CountLevels(out int total, out int done)
	{
		if (stageKeys == null)
		{
			stageKeys = new List<string>();
			for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
				int result;
				if (fileNameWithoutExtension.Length >= 3 && fileNameWithoutExtension[0] == 's' && int.TryParse(fileNameWithoutExtension.Substring(1), out result))
				{
					stageKeys.Add("hiscore" + result);
				}
			}
		}
		total = stageKeys.Count;
		done = 0;
		foreach (string stageKey in stageKeys)
		{
			if (PreviewLabs.PlayerPrefs.GetInt(stageKey) > 1)
			{
				done++;
			}
		}
	}

	private static string EquippedGun()
	{
		WeaponManager weaponManager = UnityEngine.Object.FindObjectOfType<WeaponManager>();
		if (weaponManager == null || weaponManager.weaponsInUse == null)
		{
			return "-";
		}
		GameObject[] weaponsInUse = weaponManager.weaponsInUse;
		foreach (GameObject gameObject in weaponsInUse)
		{
			if (gameObject != null && gameObject.activeInHierarchy)
			{
				return gameObject.name;
			}
		}
		return "None";
	}

	private void OnGUI()
	{
		if (!shown || rows.Count == 0)
		{
			return;
		}
		GUI.depth = -950;
		float num = Mathf.Max(12f, (float)Screen.height / 36f);
		float num2 = 0f;
		float num3 = 0f;
		foreach (KeyValuePair<string, string> row in rows)
		{
			num2 = Mathf.Max(num2, PortUI.Gold.Width(row.Key, num * 0.7f));
			num3 = Mathf.Max(num3, PortUI.White.Width(row.Value, num * 0.7f));
		}
		float num4 = num * 0.6f;
		string s = "FINDING BLUE  -  PC Port Build v2.0";
		float a = PortUI.Gold.Width(s, num * 0.9f);
		float width = Mathf.Min((float)Screen.width - num, Mathf.Max(a, num2 + num + num3) + num4 * 2f);
		float height = num4 * 2f + num * 1.4f + (float)rows.Count * num;
		Rect r = new Rect(num * 0.5f, num * 0.5f, width, height);
		PortUI.Panel(r);
		PortUI.Panel(r);
		PortUI.Gold.DrawOutlined(s, new Vector2(r.x + num4, r.y + num4), num * 0.9f, White, Outline);
		float num5 = r.y + num4 + num * 1.4f;
		foreach (KeyValuePair<string, string> row2 in rows)
		{
			PortUI.Gold.DrawOutlined(row2.Key, new Vector2(r.x + num4, num5), num * 0.7f, White, Outline);
			PortUI.White.DrawOutlined(row2.Value, new Vector2(r.x + num4 + num2 + num, num5), num * 0.7f, White, Outline);
			num5 += num;
		}
	}
}
