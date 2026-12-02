// PlayerDamageNew.cs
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
 					AudioSource src = _0024self__0024436.GetComponent<AudioSource>();
 					if (src != null)
 					{
 						src.PlayOneShot(_0024self__0024436.painSound, 1f / src.volume);
 					}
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
  private static void SetProgressValue(UIProgressBar bar, float value)
 {
 	if (bar == null) return;
 	bar.Value = value;
 	if (bar.TryGetComponent<Renderer>(out Renderer r)) r.enabled = true;
 }
 private static void SetProgressHidden(UIProgressBar bar, bool hidden)
 {
 	if (bar == null) return;
 	if (bar.TryGetComponent<Renderer>(out Renderer r)) r.enabled = !hidden;
 }
 public virtual void Awake()
 {
 	GameObject saveObj = GameObject.Find("SaveTool");
 	if (saveObj != null)
 	{
 		stScript = saveObj.GetComponent("SaveTool") as SaveTool;
 	}
 }
 public virtual void Start()
 {
 	GameObject gameObject = GameObject.FindWithTag("ScoreManager");
 	if (gameObject != null)
 	{
 		scoreManager = gameObject.GetComponent("ScoreManager") as ScoreManager;
 	}
 	alpha = 0f;
 	SetProgressValue(progressBar, (float)hitPoints / 300f);
 	hitPoints = 300;
 	if (stScript != null)
 	{
 		stScript.loadE();
 	}
 	energyCk();
 }
 public virtual void energyCk()
 {
 	int energyLvl = 0;
 	try { energyLvl = PreviewLabs.PlayerPrefs.GetInt("energy", 0); } catch { }
 	if (energyLvl == 1) Medic(150);
 	else if (energyLvl == 2) Medic(300);
 	else if (energyLvl == 3) Medic(600);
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
 			SetProgressValue(progressBar, (float)hitPoints / 300f);
 			SetProgressHidden(progressBar2, true);
 			SetProgressHidden(progressBar3, true);
 		}
 		if (hitPoints > 300 && hitPoints <= 600)
 		{
 			SetProgressValue(progressBar, (float)hitPoints / 300f);
 			SetProgressValue(progressBar2, (float)(hitPoints - 300) / 300f);
 			SetProgressHidden(progressBar2, false);
 			SetProgressHidden(progressBar3, true);
 		}
 		if (hitPoints > 600 && hitPoints <= 900)
 		{
 			SetProgressValue(progressBar, (float)hitPoints / 300f);
 			SetProgressValue(progressBar2, (float)(hitPoints - 300) / 300f);
 			SetProgressHidden(progressBar2, false);
 			SetProgressValue(progressBar3, (float)(hitPoints - 600) / 300f);
 			SetProgressHidden(progressBar3, false);
 		}
 		if (stScript != null && stScript.soundOn == 0)
 		{
 			StartCoroutine(PlaySound());
 		}
 		time = 2f;
 		if (!((float)hitPoints > 0f))
 		{
 			SetProgressValue(progressBar, (float)hitPoints / 300f);
 			if (scoreManager != null) StartCoroutine(scoreManager.addPopup());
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
 		SetProgressValue(progressBar, (float)hitPoints / 300f);
 		SetProgressHidden(progressBar2, true);
 		SetProgressHidden(progressBar3, true);
 	}
 	if (hitPoints > 300 && hitPoints <= 600)
 	{
 		SetProgressValue(progressBar, (float)hitPoints / 300f);
 		SetProgressValue(progressBar2, (float)(hitPoints - 300) / 300f);
 		SetProgressHidden(progressBar2, false);
 		SetProgressHidden(progressBar3, true);
 	}
 	if (hitPoints > 600 && hitPoints <= 900)
 	{
 		SetProgressValue(progressBar, (float)hitPoints / 300f);
 		SetProgressValue(progressBar2, (float)(hitPoints - 300) / 300f);
 		SetProgressHidden(progressBar2, false);
 		SetProgressValue(progressBar3, (float)(hitPoints - 600) / 300f);
 		SetProgressHidden(progressBar3, false);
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
 		Renderer renderer = array2[j] as Renderer;
 		if (renderer != null) renderer.enabled = false;
 	}
 	if (radar != null)
 	{
 		radar = GameObject.FindWithTag("Radar");
 		if (radar != null) radar.gameObject.SetActiveRecursively(false);
 	}
 	if (deadReplacement != null)
 	{
 		UnityEngine.Object.Instantiate(deadReplacement, base.transform.position, base.transform.rotation);
 	}
 }
 public virtual void OnGUI()
 {
 	if (mySkin == null) return;
 	GUI.skin = mySkin;
 	GUIStyle gUIStyle = mySkin.customStyles.Length > 0 ? mySkin.customStyles[0] : null;
 	GUI.color = new Color(1f, 1f, 1f, alpha);
 	if (damageTexture != null)
 	{
 		GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), damageTexture);
 	}
 }
 public virtual void Exploasion()
 {
 	if (explShake != null)
 	{
 		Animation anim = explShake.GetComponent<Animation>();
 		if (anim != null) anim.Play("exploasion");
 	}
 }
 public virtual IEnumerator PlaySound()
 {
 	return new _0024PlaySound_0024435(this).GetEnumerator();
 }
 public virtual void Main()
 {
 }
}