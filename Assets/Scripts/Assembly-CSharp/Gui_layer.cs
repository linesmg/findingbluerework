using System;
using UnityEngine;

[Serializable]
public class Gui_layer : MonoBehaviour
{
	private string textAreaString;

	private int Xpos;

	private int Ypos;

	private int Ypomak;

	private int Xsirina;

	private int Ysirina;

	private int GUIvisible;

	private int bla;

	private string GUIstat;

	private string TexName;

	private string TexRes;

	private bool TexBool;

	private int ResInt;

	private string[] ResString;

	private string LvlButton;

	public Texture2D[] WhiteTex;

	public Texture2D[] RedTex;

	public Texture2D rotateTex;

	public Texture2D heightTex;

	public Texture2D zoomTex;

	public Texture2D ASicon;

	public Material WTmaterial;

	public GameObject WTobj;

	public Gui_layer()
	{
		textAreaString = "ANIMATIONS";
		Xpos = 30;
		Ypos = 50;
		Ypomak = 20;
		Xsirina = 130;
		Ysirina = 30;
		GUIvisible = 1;
		GUIstat = "Hide GUI";
		ResString = new string[3];
	}

	public virtual void Start()
	{
		StartSetup(0);
		if (Application.loadedLevel == 0)
		{
			LvlButton = "Isolate";
			GUIvisible = 1;
			GUIstat = "Hide GUI";
		}
		else
		{
			LvlButton = "Back";
			GUIvisible = 0;
			GUIstat = "Show GUI";
		}
	}

	public virtual void OnGUI()
	{
		Ypos = 50;
		if (GUIvisible > 0)
		{
			GUI.Label(new Rect(Screen.width - 120, 20f, 100f, 100f), rotateTex);
			GUI.Label(new Rect(Screen.width - 120, 135f, 100f, 100f), heightTex);
			GUI.Label(new Rect(Screen.width - 120, 240f, 100f, 100f), zoomTex);
			GUI.Box(new Rect(110f, Screen.height - 95, 155f, 75f), "Texture");
			if (GUI.Button(new Rect(115f, Screen.height - 75, 70f, 50f), TexName))
			{
				TexBool = !TexBool;
				if (TexBool)
				{
					TexName = "White";
					WTmaterial.mainTexture = WhiteTex[ResInt];
				}
				else
				{
					TexName = "Red";
					WTmaterial.mainTexture = RedTex[ResInt];
				}
			}
			if (GUI.Button(new Rect(190f, Screen.height - 75, 70f, 50f), TexRes))
			{
				ResInt++;
				if (ResInt >= 3)
				{
					ResInt = 0;
				}
				TexRes = ResString[ResInt];
				if (TexBool)
				{
					WTmaterial.mainTexture = WhiteTex[ResInt];
				}
				else
				{
					WTmaterial.mainTexture = RedTex[ResInt];
				}
			}
			if (GUI.Button(new Rect(275f, Screen.height - 95, 75f, 75f), ASicon))
			{
				Application.OpenURL("http://www.google.com");
			}
			if (GUI.Button(new Rect(20f, Screen.height - 95, 80f, 36f), LvlButton))
			{
				if (LvlButton == "Isolate")
				{
					Application.LoadLevel(1);
				}
				else
				{
					Application.LoadLevel(0);
				}
			}
		}
		else if (Application.loadedLevel == 1 && GUI.Button(new Rect(20f, Screen.height - 95, 80f, 36f), LvlButton))
		{
			Application.LoadLevel(0);
		}
		if (GUI.Button(new Rect(20f, Screen.height - 56, 80f, 36f), GUIstat))
		{
			if (GUIvisible == 0)
			{
				GUIvisible = 1;
				GUIstat = "Hide GUI";
			}
			else
			{
				GUIvisible = 0;
				GUIstat = "Show GUI";
			}
		}
	}

	public virtual void StartSetup(int SInt)
	{
		for (SInt = 0; SInt < ResString.Length; SInt++)
		{
			if (WTmaterial.mainTexture == WhiteTex[SInt])
			{
				TexName = "White";
				TexRes = ResString[SInt];
				TexBool = true;
				ResInt = SInt;
				break;
			}
			if (WTmaterial.mainTexture == RedTex[SInt])
			{
				TexName = "Red";
				TexBool = false;
				TexRes = ResString[SInt];
				ResInt = SInt;
				break;
			}
		}
	}

	public virtual void Main()
	{
		ResString[0] = "512x";
		ResString[1] = "256x";
		ResString[2] = "128x";
	}
}
