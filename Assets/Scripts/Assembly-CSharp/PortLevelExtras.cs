using System.Collections.Generic;
using PreviewLabs;
using UnityEngine;

public class PortLevelExtras : MonoBehaviour
{
	private static PortLevelExtras instance;

	private SoundController1 musicCtl;

	private float nextMusicCheck;

	private int musicChecksLeft;

	private readonly List<Renderer> mobileControls = new List<Renderer>();

	private bool hiddenLastFrame;

	private EZButtoncs ez;

	[RuntimeInitializeOnLoadMethod]
	private static void Spawn()
	{
		if (instance == null)
		{
			new GameObject("PortLevelExtras").AddComponent<PortLevelExtras>();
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
		Setup();
	}

	private void OnLevelWasLoaded(int level)
	{
		Setup();
	}

	private void OnApplicationQuit()
	{
		PreviewLabs.PlayerPrefs.Flush();
	}

	private void Setup()
	{
		mobileControls.Clear();
		hiddenLastFrame = false;
		ez = Object.FindObjectOfType<EZButtoncs>();
		musicCtl = null;
		if (ez == null)
		{
			return;
		}
		AddSunFlare();
		GameObject gameObject = GameObject.Find("ScoreManager");
		musicCtl = ((!(gameObject != null)) ? null : gameObject.GetComponent<SoundController1>());
		nextMusicCheck = Time.time + 1.5f;
		musicChecksLeft = 10;
		Component[] array = new Component[10] { ez.button3, ez.button4, ez.button5, ez.button6, ez.button7, ez.button8, ez.button9, ez.runBtn, ez.toggleBtn1, ez.toggleBtn };
		foreach (Component component in array)
		{
			if (component != null)
			{
				Collect(component.gameObject);
			}
		}
		VCAnalogJoystickBase[] array2 = Object.FindObjectsOfType<VCAnalogJoystickBase>();
		foreach (VCAnalogJoystickBase vCAnalogJoystickBase in array2)
		{
			Collect(vCAnalogJoystickBase.gameObject);
			Collect(vCAnalogJoystickBase.movingPart);
			Collect(vCAnalogJoystickBase.basePart);
		}
		Collect(GameObject.Find("analog_under"));
		VCDPadWithButtons[] array3 = Object.FindObjectsOfType<VCDPadWithButtons>();
		foreach (VCDPadWithButtons vCDPadWithButtons in array3)
		{
			Collect(vCDPadWithButtons.gameObject);
			Collect(vCDPadWithButtons.leftVCButtonObject);
			Collect(vCDPadWithButtons.rightVCButtonObject);
			Collect(vCDPadWithButtons.upVCButtonObject);
			Collect(vCDPadWithButtons.downVCButtonObject);
		}
	}

	private static void AddSunFlare()
	{
		Camera[] allCameras = Camera.allCameras;
		foreach (Camera camera in allCameras)
		{
			if ((camera.name == "Main Camera" || camera.CompareTag("MainCamera")) && camera.GetComponent<FlareLayer>() == null)
			{
				camera.gameObject.AddComponent<FlareLayer>();
			}
		}
	}

	private void Collect(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer item in componentsInChildren)
		{
			if (!mobileControls.Contains(item))
			{
				mobileControls.Add(item);
			}
		}
	}

	private void Update()
	{
		if (musicCtl != null && musicChecksLeft > 0 && Time.time >= nextMusicCheck)
		{
			nextMusicCheck = Time.time + 1f;
			musicChecksLeft--;
			if (CheckMusic())
			{
				musicChecksLeft = 0;
			}
		}
	}

	private AudioSource MusicSource()
	{
		if (musicCtl == null || musicCtl.s1 == null)
		{
			return null;
		}
		AudioSource[] componentsInChildren = musicCtl.GetComponentsInChildren<AudioSource>(true);
		foreach (AudioSource audioSource in componentsInChildren)
		{
			if (audioSource.clip == musicCtl.s1)
			{
				return audioSource;
			}
		}
		return null;
	}

	private bool CheckMusic()
	{
		AudioSource audioSource = MusicSource();
		if (audioSource == null)
		{
			return false;
		}
		if (audioSource.isPlaying)
		{
			return true;
		}
		if (audioSource.time > 0f)
		{
			return true;
		}
		AudioClip clip = audioSource.clip;
		Debug.Log(string.Concat("PC port: level music '", clip.name, "' was not playing (loadState ", clip.loadState, ", enabled ", audioSource.enabled, "), starting it"));
		if (clip.loadState != AudioDataLoadState.Loaded)
		{
			clip.LoadAudioData();
		}
		if (!audioSource.enabled)
		{
			audioSource.enabled = true;
		}
		audioSource.Play();
		return false;
	}

	public static string MusicStatus()
	{
		if (instance == null || instance.musicCtl == null)
		{
			return "-";
		}
		AudioSource audioSource = instance.MusicSource();
		if (audioSource == null)
		{
			return "no music source";
		}
		if (audioSource.isPlaying)
		{
			return audioSource.clip.name + "  (playing, volume " + audioSource.volume.ToString("0.0") + ")";
		}
		if (audioSource.time > 0f)
		{
			return audioSource.clip.name + "  (paused)";
		}
		return string.Concat(audioSource.clip.name, "  (not playing, ", audioSource.clip.loadState, ")");
	}

	private void LateUpdate()
	{
		if (ez == null)
		{
			return;
		}
		bool flag = !PortSettings.ShowMobileUI;
		if (flag)
		{
			foreach (Renderer mobileControl in mobileControls)
			{
				if (mobileControl != null)
				{
					mobileControl.enabled = false;
				}
			}
		}
		else if (hiddenLastFrame)
		{
			foreach (Renderer mobileControl2 in mobileControls)
			{
				if (!(mobileControl2 == null))
				{
					SpriteRoot component = mobileControl2.GetComponent<SpriteRoot>();
					mobileControl2.enabled = component == null || !component.IsHidden();
				}
			}
		}
		hiddenLastFrame = flag;
	}

	private void OnGUI()
	{
		if (!(ez == null) && PortSettings.ShowCrosshair && Time.timeScale != 0f && !PortFreeCam.Active)
		{
			GUI.depth = -900;
			float num = Mathf.Max(1f, (float)Screen.height / 720f);
			float len = 7f * num;
			float thick = Mathf.Round(2f * num);
			float gap = 4f * num;
			Vector2 c = new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f);
			DrawCross(c, len, thick, gap, new Color(0f, 0f, 0f, 0.6f), num);
			DrawCross(c, len, thick, gap, Color.white, 0f);
		}
	}

	private static void DrawCross(Vector2 c, float len, float thick, float gap, Color color, float grow)
	{
		Color color2 = GUI.color;
		GUI.color = color;
		float num = thick + grow * 2f;
		float num2 = len + grow * 2f;
		GUI.DrawTexture(new Rect(c.x - num / 2f, c.y - gap - len - grow, num, num2), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(c.x - num / 2f, c.y + gap - grow, num, num2), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(c.x - gap - len - grow, c.y - num / 2f, num2, num), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(c.x + gap - grow, c.y - num / 2f, num2, num), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(c.x - num / 2f, c.y - num / 2f, num, num), Texture2D.whiteTexture);
		GUI.color = color2;
	}
}
