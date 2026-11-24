using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class LiftTriggerScript4 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Action_0024244 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal LiftTriggerScript4 _0024self__0024245;

			public _0024(LiftTriggerScript4 self_)
			{
				_0024self__0024245 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (!_0024self__0024245.canUse && !_0024self__0024245.IRuzspiests)
					{
						_0024self__0024245.Up();
						_0024self__0024245.canUse = true;
						_0024self__0024245.IRuzspiests = true;
						num = (Yield(2, new WaitForSeconds(_0024self__0024245.waitTime)) ? 1 : 0);
						break;
					}
					if (_0024self__0024245.canUse && !_0024self__0024245.IRuzspiests)
					{
						_0024self__0024245.Down();
						_0024self__0024245.canUse = false;
						_0024self__0024245.IRuzspiests = true;
						num = (Yield(3, new WaitForSeconds(_0024self__0024245.waitTime)) ? 1 : 0);
						break;
					}
					goto IL_0126;
				case 2:
					_0024self__0024245.IRuzspiests = false;
					goto IL_0126;
				case 3:
					_0024self__0024245.IRuzspiests = false;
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

		internal LiftTriggerScript4 _0024self__0024246;

		public _0024Action_0024244(LiftTriggerScript4 self_)
		{
			_0024self__0024246 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024246);
		}
	}

	public AudioClip liftSound;

	private bool canUse;

	public float waitTime;

	private bool IRuzspiests;

	public string clip;

	public float speed;

	public GameObject stObject;

	private SaveTool stScript;

	public LiftTriggerScript4()
	{
		clip = "MyAnimation";
		speed = 1f;
	}

	public virtual void Awake()
	{
		stScript = (SaveTool)stObject.GetComponent("SaveTool");
	}

	public virtual void OnSignal()
	{
		FixTime();
		PlayWithSpeed();
	}

	public virtual void Up()
	{
		if (stScript.soundOn == 0)
		{
			AudioSource.PlayClipAtPoint(liftSound, base.transform.position);
		}
		FixTime();
		speed = Mathf.Abs(speed);
		PlayWithSpeed();
	}

	public virtual void Down()
	{
		if (stScript.soundOn == 0)
		{
			AudioSource.PlayClipAtPoint(liftSound, base.transform.position);
		}
		FixTime();
		speed = Mathf.Abs(speed) * -1f;
		PlayWithSpeed();
	}

	private void PlayWithSpeed()
	{
		GetComponent<Animation>()[clip].speed = speed;
		GetComponent<Animation>()[clip].weight = 1f;
		GetComponent<Animation>()[clip].enabled = true;
		speed = 0f - speed;
	}

	private void FixTime()
	{
		if (!(speed >= 0f) && GetComponent<Animation>()[clip].time == 0f)
		{
			GetComponent<Animation>()[clip].normalizedTime = 1f;
		}
		else
		{
			GetComponent<Animation>()[clip].normalizedTime = Mathf.Clamp01(GetComponent<Animation>()[clip].normalizedTime);
		}
	}

	public virtual IEnumerator Action()
	{
		return new _0024Action_0024244(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
