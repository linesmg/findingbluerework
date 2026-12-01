using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
[ExecuteInEditMode]
public class ScoreManager : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024addPopup_0024451 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal SoundController1 _0024sc_0024452;

			internal ScoreManager _0024self__0024453;

			public _0024(ScoreManager self_)
			{
				_0024self__0024453 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (!_0024self__0024453.onOff)
					{
						_0024self__0024453.onOff = true;
						num = (Yield(2, new WaitForSeconds(2f)) ? 1 : 0);
						break;
					}
					goto IL_015a;
				case 2:
					_0024self__0024453.SaveScript.eventOn = true;
					_0024sc_0024452 = null;
					_0024sc_0024452 = (SoundController1)_0024self__0024453.gameObject.GetComponent("SoundController1");
					_0024sc_0024452.playIn = false;
					if (_0024self__0024453.SaveScript.musicOn == 0)
					{
						_0024sc_0024452.s3Source.Play();
					}
					_0024self__0024453.losetable.transform.position = new Vector3(0f, -486f, -10f);
					num = (Yield(3, new WaitForSeconds(0.3f)) ? 1 : 0);
					break;
				case 3:
					try
					{
						_0024self__0024453.ttp.pauseControllers.ActivatePauseProtocol();
					}
					catch (Exception ex)
					{
						Debug.LogWarning("PC port: pause failed: " + ex.Message);
					}
					goto IL_015a;
				case 1:
					{
						num = 0;
						break;
					}
					IL_015a:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal ScoreManager _0024self__0024454;

		public _0024addPopup_0024451(ScoreManager self_)
		{
			_0024self__0024454 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024454);
		}
	}

	[Serializable]
	internal sealed class _0024pausePopup_0024455 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ScoreManager _0024self__0024456;

			public _0024(ScoreManager self_)
			{
				_0024self__0024456 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_00e2;
					}
					if (!_0024self__0024456.onOff)
					{
						_0024self__0024456.onOff = true;
						_0024self__0024456.SaveScript.eventOn = true;
						_0024self__0024456.pausetable.transform.position = new Vector3(0f, -486f, -10f);
						num = (Yield(2, new WaitForSeconds(0.3f)) ? 1 : 0);
						goto IL_00f6;
					}
				}
				else
				{
					try
					{
						_0024self__0024456.ttp.pauseControllers.ActivatePauseProtocol();
					}
					catch (Exception ex)
					{
						Debug.LogWarning("PC port: pause failed: " + ex.Message);
					}
					_0024self__0024456.pauseStartTime = Time.time;
				}
				YieldDefault(1);
				goto IL_00e2;
				IL_00e2:
				num = 0;
				goto IL_00f6;
				IL_00f6:
				return (byte)num != 0;
			}
		}

		internal ScoreManager _0024self__0024457;

		public _0024pausePopup_0024455(ScoreManager self_)
		{
			_0024self__0024457 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024457);
		}
	}

	public static bool EscPaused;

	public bool onOff;

	public object leveltest;

	public object leveltest2;

	public int fieldScore;

	public int currentScore;

	public int currentCount;

	private float alphaHit;

	private float limitTime;

	public int pointsToNextRank;

	public EZButtoncs ttp;

	public Transform pausetable;

	public Transform wintable;

	public Transform losetable;

	public UIButton goldGet;

	public SpriteText txt;

	public SpriteText txt2;

	private float displayscore;

	private float tempscore;

	private float tempscore2;

	private bool pointcount;

	public GameObject star1;

	public Transform star1po;

	public Transform star2po;

	public Transform star3po;

	public SaveTool SaveScript;

	public float startTime;

	public float finishiTime;

	public float pauseStartTime;

	public float pauseFinishTime;

	public float pauseSpent;

	public float spentTime;

	public int timeScore;

	public virtual void Awake()
	{
		ttp = (EZButtoncs)GameObject.Find("EZButtonController").GetComponent("EZButtoncs");
		SaveScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
		pausetable = GameObject.Find("Panel1").transform;
		wintable = GameObject.Find("Panel2").transform;
		losetable = GameObject.Find("Panel3").transform;
		goldGet = (UIButton)GameObject.Find("EZ10goldGet").GetComponent("UIButton");
		txt = (SpriteText)GameObject.Find("EZLabelScore").GetComponent("SpriteText");
		txt2 = (SpriteText)GameObject.Find("EZLabel2").GetComponent("SpriteText");
		star1po = GameObject.Find("Star1").transform;
		star2po = GameObject.Find("Star2").transform;
		star3po = GameObject.Find("Star3").transform;
	}

	public virtual void Start()
	{
		QualitySettings.vSyncCount = 0;
		SaveScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
		limitTime = pointsToNextRank * 60;
		SoundController1 soundController = null;
		soundController = (SoundController1)base.gameObject.GetComponent("SoundController1");
		SaveScript.Loadsound();
		if (SaveScript.musicOn == 0)
		{
			soundController.playIn = true;
		}
		else
		{
			soundController.playIn = false;
		}
		startTime = Time.time;
	}

	public virtual void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) && (EscPaused || !onOff))
		{
			SetEscPause(!EscPaused);
		}
		txt2.Text = string.Empty + currentCount + "/" + pointsToNextRank;
		if (pointcount)
		{
			if (!(tempscore > 0f))
			{
				tempscore = 0f;
				displayscore = tempscore2;
			}
			if (!(tempscore <= 0f))
			{
				tempscore -= Mathf.RoundToInt(Time.deltaTime * 1000f);
				displayscore += Mathf.RoundToInt(Time.deltaTime * 1000f);
			}
			txt.Text = string.Empty + displayscore;
		}
		if (ttp.btpress8)
		{
			StartCoroutine(pausePopup());
		}
		if (ttp.btpressC)
		{
			pausePopupOff();
		}
	}

	public static void SetEscPause(bool pause)
	{
		EscPaused = pause;
		Time.timeScale = pause ? 0f : 1f;
		Cursor.lockState = pause ? CursorLockMode.None : CursorLockMode.Locked;
		Cursor.visible = pause;
	}

	public virtual void OnDestroy()
	{
		if (EscPaused)
		{
			SetEscPause(false);
		}
	}

	public virtual void addScore(int value)
	{
		fieldScore += value;
	}

	public virtual void addCount(int value)
	{
		SaveScript.LoadScore();
		int hiscoreC = SaveScript.hiscoreC;
		currentCount += value;
		if (currentCount < pointsToNextRank || onOff)
		{
			return;
		}
		onOff = true;
		LevelSelectUI.CompleteCurrentStage();
		SaveScript.eventOn = true;
		finishiTime = Time.time;
		spentTime = finishiTime - startTime - pauseSpent;
		if (!(spentTime >= limitTime / 3f))
		{
			timeScore = 3000;
		}
		if (!(spentTime >= limitTime / 2f) && !(spentTime < limitTime / 3f))
		{
			timeScore = 2000;
		}
		if (!(spentTime < limitTime / 2f))
		{
			timeScore = 1000;
		}
		currentScore = timeScore + fieldScore;
		if (wintable != null)
		{
			wintable.transform.position = new Vector3(0f, -486f, -10f);
		}
		SoundController1 soundController = null;
		soundController = (SoundController1)base.gameObject.GetComponent("SoundController1");
		if (soundController != null)
		{
			soundController.playIn = false;
			if (SaveScript.musicOn == 0 && soundController.s2Source != null)
			{
				soundController.s2Source.Play();
			}
		}
		try
		{
			if (ttp != null && ttp.pauseControllers != null)
			{
				ttp.pauseControllers.ActivatePauseProtocol();
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("PC port: pause failed: " + ex.Message);
		}
		pointcount = true;
		tempscore = currentScore;
		tempscore2 = currentScore;
		if (currentScore >= 2000)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(star1, star1po.position, base.transform.rotation);
			GameObject gameObject2 = UnityEngine.Object.Instantiate(star1, star2po.position, base.transform.rotation);
			GameObject gameObject3 = UnityEngine.Object.Instantiate(star1, star3po.position, base.transform.rotation);
			if (hiscoreC < 2000)
			{
				if (ttp != null)
				{
					ttp.getTen();
				}
				if (goldGet != null)
				{
					goldGet.Hide(false);
				}
			}
		}
		if (currentScore > 1000 && currentScore <= 2000)
		{
			GameObject gameObject4 = UnityEngine.Object.Instantiate(star1, star1po.position, base.transform.rotation);
			GameObject gameObject5 = UnityEngine.Object.Instantiate(star1, star2po.position, base.transform.rotation);
		}
		if (currentScore <= 1000)
		{
			GameObject gameObject6 = UnityEngine.Object.Instantiate(star1, star1po.position, base.transform.rotation);
		}
		if (currentScore > hiscoreC)
		{
			SaveScript.hiscoreC = currentScore;
			SaveScript.SaveScore();
			SaveScript.LoadScore();
			hiscoreC = SaveScript.hiscoreC;
			Debug.Log("New highscore saved!!" + hiscoreC);
		}
	}

	public virtual IEnumerator addPopup()
	{
		return new _0024addPopup_0024451(this).GetEnumerator();
	}

	public virtual IEnumerator pausePopup()
	{
		return new _0024pausePopup_0024455(this).GetEnumerator();
	}

	public virtual void pausePopupOff()
	{
		SaveScript.eventOn = false;
		if (pausetable != null)
		{
			pausetable.transform.position = new Vector3(-26f, -2000f, 0f);
		}
		if (ttp != null && ttp.pauseControllers != null)
		{
			ttp.pauseControllers.DeactivatePauseProtocol();
		}
		onOff = false;
		pauseFinishTime = Time.time;
		pauseSpent += pauseFinishTime - pauseStartTime;
	}

	public virtual AudioSource PlayAudioClip(AudioClip clip, Vector3 position, float volume)
	{
		GameObject gameObject = new GameObject("One shot audio");
		gameObject.transform.position = position;
		AudioSource audioSource = (AudioSource)gameObject.AddComponent(typeof(AudioSource));
		audioSource.clip = clip;
		audioSource.volume = volume;
		audioSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
		audioSource.Play();
		UnityEngine.Object.Destroy(gameObject, clip.length);
		return audioSource;
	}

	public virtual void Main()
	{
	}
}
