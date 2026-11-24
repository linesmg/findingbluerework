using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class LiftTriggerScript3 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Action_0024241 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal LiftTriggerScript3 _0024self__0024242;

			public _0024(LiftTriggerScript3 self_)
			{
				_0024self__0024242 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (!_0024self__0024242.canUse && !_0024self__0024242.IRuzspiests)
					{
						_0024self__0024242.Up();
						_0024self__0024242.canUse = true;
						_0024self__0024242.IRuzspiests = true;
						num = (Yield(2, new WaitForSeconds(_0024self__0024242.waitTime)) ? 1 : 0);
						break;
					}
					if (_0024self__0024242.canUse && !_0024self__0024242.IRuzspiests)
					{
						_0024self__0024242.Down();
						_0024self__0024242.canUse = false;
						_0024self__0024242.IRuzspiests = true;
						num = (Yield(3, new WaitForSeconds(_0024self__0024242.waitTime)) ? 1 : 0);
						break;
					}
					goto IL_0126;
				case 2:
					_0024self__0024242.IRuzspiests = false;
					goto IL_0126;
				case 3:
					_0024self__0024242.IRuzspiests = false;
					goto IL_0126;
				case 1:
					{
						num = 0;
						break;
					}
					IL_0126:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal LiftTriggerScript3 _0024self__0024243;

		public _0024Action_0024241(LiftTriggerScript3 self_)
		{
			_0024self__0024243 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024243);
		}
	}

	public AudioClip liftSound;

	private bool canUse;

	public float waitTime;

	private bool IRuzspiests;

	public string clip;

	public float speed;

	private SaveTool stScript;

	public LiftTriggerScript3()
	{
		clip = "MyAnimation";
		speed = 1f;
	}

	public virtual void Awake()
	{
		GameObject saveToolObj = GameObject.Find("SaveTool");
		if (saveToolObj != null)
		{
			stScript = (SaveTool)saveToolObj.GetComponent("SaveTool");
		}

		Animation anim = GetComponent<Animation>();
		if (anim != null && anim[clip] == null && anim.clip != null)
		{
			clip = anim.clip.name;
		}
	}

	public virtual void OnSignal()
	{
		FixTime();
		PlayWithSpeed();
	}

	public virtual void Up()
	{
		if (stScript != null && stScript.soundOn == 0 && liftSound != null)
		{
			AudioSource.PlayClipAtPoint(liftSound, base.transform.position);
		}
		FixTime();
		speed = Mathf.Abs(speed);
		PlayWithSpeed();
	}

	public virtual void Down()
	{
		if (stScript != null && stScript.soundOn == 0 && liftSound != null)
		{
			AudioSource.PlayClipAtPoint(liftSound, base.transform.position);
		}
		FixTime();
		speed = Mathf.Abs(speed) * -1f;
		PlayWithSpeed();
	}

	private void PlayWithSpeed()
	{
		Animation anim = GetComponent<Animation>();
		if (anim == null || anim[clip] == null) return;

		anim[clip].speed = speed;
		anim[clip].weight = 1f;
		anim[clip].enabled = true;
		speed = 0f - speed;
	}

	private void FixTime()
	{
		Animation anim = GetComponent<Animation>();
		if (anim == null || anim[clip] == null) return;

		if (!(speed >= 0f) && anim[clip].time == 0f)
		{
			anim[clip].normalizedTime = 1f;
		}
		else
		{
			anim[clip].normalizedTime = Mathf.Clamp01(anim[clip].normalizedTime);
		}
	}

	public virtual IEnumerator Action()
	{
		return new _0024Action_0024241(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
