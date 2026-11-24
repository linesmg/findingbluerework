using UnityEngine;
using UnityEngine.SceneManagement;

[ExecuteInEditMode]
public class LoadingComponent : MonoBehaviour
{
	private AsyncOperation asy;

	public Texture2D backgroundImage;

	public int levelName;

	public AudioClip loadingAudio;

	public float loadingBarHeight = 25f;

	public Texture2D loadingBarImage;

	public Vector2 loadingBarPosition;

	public string loadingText = "Loading Now...";

	public Color loadingTextColor;

	public FontStyle loadingTextFont;

	public int loadingTextSize = 5;

	public bool normalized;

	public bool showProgressPercentage = true;

	public float startDelay = 1f;

	private GUIStyle style;

	private GUIStyle textStyle;

	private bool showBackground;

	private void Start()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if ((bool)loadingAudio)
		{
			if (GetComponent<AudioSource>() == null)
			{
				base.gameObject.AddComponent<AudioSource>();
			}
			GetComponent<AudioSource>().loop = true;
			GetComponent<AudioSource>().playOnAwake = false;
			GetComponent<AudioSource>().clip = loadingAudio;
		}
	}

	private void Update()
	{
		if (normalized)
		{
			loadingBarPosition.x = Mathf.Clamp(loadingBarPosition.x, 0f, 1f);
			loadingBarPosition.y = Mathf.Clamp(loadingBarPosition.y, 0f, 1f);
		}
	}

	public void LoadNextLevel()
	{
		base.transform.position = new Vector3(0f, 0f, 100f);
		base.transform.localScale = Vector3.zero;
		showBackground = true;
		if ((bool)loadingAudio)
		{
			GetComponent<AudioSource>().Play();
		}
		Object.DontDestroyOnLoad(this);
		asy = SceneManager.LoadSceneAsync(levelName);
	}

	private void OnGUI()
	{
		if (asy == null)
		{
			return;
		}
		if (showBackground && backgroundImage != null)
		{
			GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), backgroundImage);
		}
		if (!asy.isDone)
		{
			style = new GUIStyle();
			style.normal.background = loadingBarImage;
			style.alignment = TextAnchor.MiddleCenter;
			style.normal.textColor = loadingTextColor;
			style.fontStyle = loadingTextFont;
			style.fontSize = loadingTextSize;
			textStyle = new GUIStyle();
			textStyle.alignment = TextAnchor.MiddleCenter;
			textStyle.fontStyle = loadingTextFont;
			textStyle.normal.textColor = loadingTextColor;
			textStyle.fontSize = loadingTextSize;
			if (!normalized)
			{
				GUI.Label(new Rect(Screen.width / 2, loadingBarPosition.y - 20f, 50f, 50f), loadingText, textStyle);
				if (showProgressPercentage)
				{
					GUI.Box(new Rect(loadingBarPosition.x, loadingBarPosition.y, ((float)Screen.width - loadingBarPosition.x * 2f) * (asy.progress * 100f) / 100f, loadingBarHeight), Mathf.RoundToInt(asy.progress * 100f) + "%", style);
				}
				else
				{
					GUI.Box(new Rect(loadingBarPosition.x, loadingBarPosition.y, ((float)Screen.width - loadingBarPosition.x * 2f) * (asy.progress * 100f) / 100f, loadingBarHeight), string.Empty, style);
				}
			}
			else
			{
				GUI.Label(new Rect(Screen.width / 2, loadingBarPosition.y * (float)Screen.height - 50f, 50f, 50f), loadingText, textStyle);
				if (showProgressPercentage)
				{
					GUI.Box(new Rect(loadingBarPosition.x * (float)Screen.width, loadingBarPosition.y * (float)Screen.height, ((float)Screen.width - loadingBarPosition.x * (float)Screen.width * 2f) * (asy.progress * 100f) / 100f, loadingBarHeight), Mathf.RoundToInt(asy.progress * 100f) + "%", style);
				}
				else
				{
					GUI.Box(new Rect(loadingBarPosition.x * (float)Screen.width, loadingBarPosition.y * (float)Screen.height, ((float)Screen.width - loadingBarPosition.x * (float)Screen.width * 2f) * (asy.progress * 100f) / 100f, loadingBarHeight), string.Empty, style);
				}
			}
			return;
		}
		if (!normalized)
		{
			GUI.Label(new Rect(Screen.width / 2, loadingBarPosition.y - 50f, 50f, 50f), loadingText, textStyle);
			if (showProgressPercentage)
			{
				GUI.Box(new Rect(loadingBarPosition.x, loadingBarPosition.y, ((float)Screen.width - loadingBarPosition.x * 2f) * (asy.progress * 100f) / 100f, loadingBarHeight), Mathf.RoundToInt(asy.progress * 100f) + "%", style);
			}
			else
			{
				GUI.Box(new Rect(loadingBarPosition.x, loadingBarPosition.y, ((float)Screen.width - loadingBarPosition.x * 2f) * (asy.progress * 100f) / 100f, loadingBarHeight), string.Empty, style);
			}
		}
		else
		{
			GUI.Label(new Rect(Screen.width / 2, loadingBarPosition.y * (float)Screen.height - 50f, 50f, 50f), loadingText, textStyle);
			if (showProgressPercentage)
			{
				GUI.Box(new Rect(loadingBarPosition.x * (float)Screen.width, loadingBarPosition.y * (float)Screen.height, ((float)Screen.width - loadingBarPosition.x * (float)Screen.width * 2f) * (asy.progress * 100f) / 100f, loadingBarHeight), Mathf.RoundToInt(asy.progress * 100f) + "%", style);
			}
			else
			{
				GUI.Box(new Rect(loadingBarPosition.x * (float)Screen.width, loadingBarPosition.y * (float)Screen.height, ((float)Screen.width - loadingBarPosition.x * (float)Screen.width * 2f) * (asy.progress * 100f) / 100f, loadingBarHeight), string.Empty, style);
			}
		}
		Object.Destroy(base.gameObject, startDelay);
	}
}
