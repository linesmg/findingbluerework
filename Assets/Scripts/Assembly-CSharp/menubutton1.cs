using PreviewLabs;
using UnityEngine;

public class menubutton1 : MonoBehaviour
{
	public UIButton facebook;

	public UIButton twitter;

	public UIButton button1;

	public UIButton button2;

	public UIButton quitBtn;

	public UIButton soundBtn;

	public UIButton yesBtn;

	public UIButton noBtn;

	public UIButton checkBtn;

	public Transform quitPanel;

	public Transform soundPanel;

	public UIStateToggleBtn toggleBtn1;

	public UIStateToggleBtn toggleBtn2;

	public int soundOn;

	public int musicOn;

	public Transform mainCamera;

	public Transform levelCamPos;

	public SoundController2 scScript;

	public levelcontrol1 levelsc;

	private void Start()
	{
		facebook.AddInputDelegate(InputFace);
		twitter.AddInputDelegate(InputTwit);
		button1.AddInputDelegate(Inputcheck1);
		button2.AddInputDelegate(Inputcheck2);
		quitBtn.AddInputDelegate(Inputcheck3);
		yesBtn.AddInputDelegate(Inputcheck4);
		noBtn.AddInputDelegate(Inputcheck5);
		soundBtn.AddInputDelegate(Inputcheck6);
		checkBtn.AddInputDelegate(Inputcheck7);
		toggleBtn1.AddInputDelegate(ToggleDelegate1);
		toggleBtn2.AddInputDelegate(ToggleDelegate2);
		soundOn = PreviewLabs.PlayerPrefs.GetInt("soundOn");
		musicOn = PreviewLabs.PlayerPrefs.GetInt("musicOn");
		//Debug.Log("soundON=" + soundOn);
		//Debug.Log("musicON=" + musicOn);
		if (soundOn == 1)
		{
			toggleBtn1.SetToggleState(1);
			scScript.s2volume = 0f;
		}
		if (soundOn == 0)
		{
			scScript.s2volume = 0.3f;
		}
		if (musicOn == 1)
		{
			toggleBtn2.SetToggleState(1);
		}
		if (musicOn == 0)
		{
			scScript.playIn = true;
		}
	}

	private void InputFace(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
		}
	}

	private void InputTwit(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
		}
	}

	private void Inputcheck1(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			mainCamera.position = levelCamPos.position;
		}
	}

	private void Inputcheck2(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
		}
	}

	private void Inputcheck3(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Debug.Log("quitPanel");
			quitPanel.transform.position = new Vector3(0f, 18f, -6f);
			scScript.s2Source.Play();
		}
	}

	private void Inputcheck4(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			Debug.Log("quit");
			Application.Quit();
		}
	}

	private void Inputcheck5(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			Debug.Log("no");
			quitPanel.transform.position = new Vector3(0f, -280f, -6f);
		}
	}

	private void Inputcheck6(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			levelsc.onoffA = true;
			scScript.s2Source.Play();
			soundPanel.transform.position = new Vector3(0f, -18f, -6f);
		}
	}

	private void Inputcheck7(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			levelsc.onoffA = false;
			scScript.s2Source.Play();
			soundPanel.transform.position = new Vector3(0f, -280f, -6f);
		}
	}

	private void ToggleDelegate1(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			if (toggleBtn1.StateNum == 0)
			{
				PreviewLabs.PlayerPrefs.SetInt("soundOn", 1);
				PreviewLabs.PlayerPrefs.Flush();
				Debug.Log("1soundOff");
				scScript.s2volume = 0f;
			}
			else
			{
				PreviewLabs.PlayerPrefs.SetInt("soundOn", 0);
				PreviewLabs.PlayerPrefs.Flush();
				Debug.Log("1soundOn");
				scScript.s2volume = 0.3f;
			}
		}
	}

	private void ToggleDelegate2(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			if (toggleBtn2.StateNum == 0)
			{
				PreviewLabs.PlayerPrefs.SetInt("musicOn", 1);
				PreviewLabs.PlayerPrefs.Flush();
				Debug.Log("2musicOff");
				scScript.playIn = false;
			}
			else
			{
				PreviewLabs.PlayerPrefs.SetInt("musicOn", 0);
				PreviewLabs.PlayerPrefs.Flush();
				Debug.Log("2musicOn");
				scScript.playIn = true;
			}
		}
	}
}
