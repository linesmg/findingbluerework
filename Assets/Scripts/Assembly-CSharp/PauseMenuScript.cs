using System;
using UnityEngine;

[Serializable]
public class PauseMenuScript : MonoBehaviour
{
	public GUISkin skin;

	private float gldepth;

	private float startTime;

	public float nativeVerticalResolution;

	public float scaledResolutionWidth;

	public Material mat;

	private int tris;

	private int verts;

	private float savedTimeScale;

	private object pauseFilter;

	private bool showfps;

	private bool showtris;

	private bool showvtx;

	private bool showfpsgraph;

	private int killNum;

	public Color lowFPSColor;

	public Color highFPSColor;

	public int lowFPS;

	public int highFPS;

	public string url;

	public Color statColor;

	public Color GuiColor;

	public string[] credits;

	public Texture[] crediticons;

	public Page currentPage;

	private int[] fpsarray;

	private float fps;

	public PauseMenuScript()
	{
		gldepth = -0.5f;
		startTime = 0.1f;
		nativeVerticalResolution = 1200f;
		scaledResolutionWidth = nativeVerticalResolution / (float)Screen.height * (float)Screen.width;
		lowFPSColor = Color.red;
		highFPSColor = Color.green;
		lowFPS = 30;
		highFPS = 50;
		url = "WebPlayer.html";
		statColor = Color.yellow;
		GuiColor = Color.white;
		credits = new string[4] { "Credits:", "armedunity.com", "bbb", "aaa" };
	}

	public virtual void Start()
	{
		fpsarray = new int[(int)scaledResolutionWidth];
		Time.timeScale = 1f;
	}

	public virtual void AddKill()
	{
		killNum++;
		Debug.Log(killNum);
	}

	public virtual void Main()
	{
	}
}
