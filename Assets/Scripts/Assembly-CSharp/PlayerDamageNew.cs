using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
[ExecuteInEditMode]
public class PlayerDamageNew : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024PlaySound_0024435 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal PlayerDamageNew _0024self__0024436;

			public _0024(PlayerDamageNew self_)
			{
				_0024self__0024436 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_00a6;
					}
					if (!_0024self__0024436.turnOn)
					{
						_0024self__0024436.turnOn = true;
						_0024self__0024436.GetComponent<AudioSource>().PlayOneShot(_0024self__0024436.painSound, 1f / _0024self__0024436.GetComponent<AudioSource>().volume);
						num = (Yield(2, new WaitForSeconds(_0024self__0024436.painTime)) ? 1 : 0);
						goto IL_00ba;
					}
				}
				else
				{
					_0024self__0024436.turnOn = false;
				}
				YieldDefault(1);
				goto IL_00a6;
				IL_00a6:
				num = 0;
				goto IL_00ba;
				IL_00ba:
				return (byte)num != 0;
			}
		}

		internal PlayerDamageNew _0024self__0024437;

		public _0024PlaySound_0024435(PlayerDamageNew self_)
		{
			_0024self__0024437 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024437);
		}
	}

	public int hitPoints;

	private int maxHitPoints;

	public AudioClip painSound;

	public Transform deadReplacement;

	public GUISkin mySkin;

	public GameObject explShake;

	private GameObject radar;

	public Texture damageTexture;

	private float time;

	private float alpha;

	private bool callFunction;

	private bool turnOn;

	public float painTime;

	private ScoreManager scoreManager;

	public UIProgressBar progressBar;

	public UIProgressBar progressBar2;

	public UIProgressBar progressBar3;

	public SaveTool stScript;

	public PlayerDamageNew()
	{
		hitPoints = 300;
		maxHitPoints = 900;
	}

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
	}

	public virtual void Start()
	{
		GameObject gameObject = GameObject.FindWithTag("ScoreManager");
		scoreManager = (ScoreManager)gameObject.GetComponent("ScoreManager");
		alpha = 0f;
		progressBar.Value = (float)hitPoints / 300f;
		hitPoints = 300;
		stScript.loadE();
		energyCk();
	}

	public virtual void energyCk()
	{
		if (stScript.playerE == 1)
		{
			Medic(150);
		}
		if (stScript.playerE == 2)
		{
			Medic(300);
		}
		if (stScript.playerE == 3)
		{
			Medic(600);
		}
	}

	public virtual void Update()
	{
		if (!(time <= 0f))
		{
			time -= Time.deltaTime;
		}
		alpha = time;
	}

	public virtual void PlayerDamage(int damage)
	{
		if ((float)hitPoints >= 0f)
		{
			hitPoints -= damage;
			if (hitPoints <= 300)
			{
				progressBar.Value = (float)hitPoints / 300f;
				progressBar2.Hide(true);
				progressBar3.Hide(true);
			}
			if (hitPoints > 300 && hitPoints <= 600)
			{
				progressBar.Value = (float)hitPoints / 300f;
				progressBar2.Value = (float)(hitPoints - 300) / 300f;
				progressBar2.Hide(false);
				progressBar3.Hide(true);
			}
			if (hitPoints > 600 && hitPoints <= 900)
			{
				progressBar.Value = (float)hitPoints / 300f;
				progressBar2.Value = (float)(hitPoints - 300) / 300f;
				progressBar3.Value = (float)(hitPoints - 600) / 300f;
				progressBar2.Hide(false);
				progressBar3.Hide(false);
			}
			if (stScript.soundOn == 0)
			{
				StartCoroutine(PlaySound());
			}
			time = 2f;
			if (!((float)hitPoints > 0f))
			{
				progressBar.Value = (float)hitPoints / 300f;
				StartCoroutine(scoreManager.addPopup());
				Die();
			}
		}
	}

	public virtual void Medic(int medic)
	{
		hitPoints += medic;
		if (hitPoints > maxHitPoints)
		{
			hitPoints = maxHitPoints;
		}
		if (hitPoints <= 300)
		{
			progressBar.Value = (float)hitPoints / 300f;
			progressBar2.Hide(true);
			progressBar3.Hide(true);
		}
		if (hitPoints > 300 && hitPoints <= 600)
		{
			progressBar.Value = (float)hitPoints / 300f;
			progressBar2.Value = (float)(hitPoints - 300) / 300f;
			progressBar2.Hide(false);
			progressBar3.Hide(true);
		}
		if (hitPoints > 600 && hitPoints <= 900)
		{
			progressBar.Value = (float)hitPoints / 300f;
			progressBar2.Value = (float)(hitPoints - 300) / 300f;
			progressBar3.Value = (float)(hitPoints - 600) / 300f;
			progressBar2.Hide(false);
			progressBar3.Hide(false);
		}
	}

	public virtual void Die()
	{
		if (callFunction)
		{
			return;
		}
		callFunction = true;
		Component[] componentsInChildren = GetComponentsInChildren(typeof(MonoBehaviour));
		int i = 0;
		Component[] array = componentsInChildren;
		for (int num = array.Length; i < num; i++)
		{
			MonoBehaviour monoBehaviour = array[i] as MonoBehaviour;
			if ((bool)monoBehaviour)
			{
				monoBehaviour.enabled = false;
			}
		}
		Component[] componentsInChildren2 = GetComponentsInChildren(typeof(Renderer));
		int j = 0;
		Component[] array2 = componentsInChildren2;
		for (int num2 = array2.Length; j < num2; j++)
		{
			((Renderer)array2[j]).enabled = false;
		}
		if (radar != null)
		{
			radar = GameObject.FindWithTag("Radar");
			radar.gameObject.SetActiveRecursively(false);
		}
		UnityEngine.Object.Instantiate(deadReplacement, base.transform.position, base.transform.rotation);
	}

	public virtual void OnGUI()
	{
		GUI.skin = mySkin;
		GUIStyle gUIStyle = mySkin.customStyles[0];
		GUI.color = new Color(1f, 1f, 1f, alpha);
		GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), damageTexture);
	}

	public virtual void Exploasion()
	{
		explShake.GetComponent<Animation>().Play("exploasion");
	}

	public virtual IEnumerator PlaySound()
	{
		return new _0024PlaySound_0024435(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
