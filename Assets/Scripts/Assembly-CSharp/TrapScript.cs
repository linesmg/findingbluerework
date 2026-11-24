using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class TrapScript : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Action_0024247 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal TrapScript _0024self__0024248;

			public _0024(TrapScript self_)
			{
				_0024self__0024248 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (!_0024self__0024248.canUse && !_0024self__0024248.IRuzspiests)
					{
						_0024self__0024248.Up();
						_0024self__0024248.canUse = true;
						_0024self__0024248.IRuzspiests = true;
						num = (Yield(2, new WaitForSeconds(_0024self__0024248.waitTime)) ? 1 : 0);
						break;
					}
					if (_0024self__0024248.canUse && !_0024self__0024248.IRuzspiests)
					{
						_0024self__0024248.Down();
						_0024self__0024248.canUse = false;
						_0024self__0024248.IRuzspiests = true;
						num = (Yield(3, new WaitForSeconds(_0024self__0024248.waitTime)) ? 1 : 0);
						break;
					}
					goto IL_0126;
				case 2:
					_0024self__0024248.IRuzspiests = false;
					goto IL_0126;
				case 3:
					_0024self__0024248.IRuzspiests = false;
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

		internal TrapScript _0024self__0024249;

		public _0024Action_0024247(TrapScript self_)
		{
			_0024self__0024249 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024249);
		}
	}

	public AudioClip liftSound;

	private bool canUse;

	public float waitTime;

	private bool IRuzspiests;

	public string clip;

	public float speed;

	public TrapScript()
	{
		clip = "MyAnimation";
		speed = 1f;
	}

	public virtual void OnSignal()
	{
		FixTime();
		PlayWithSpeed();
	}

	public virtual void Up()
	{
		FixTime();
		speed = Mathf.Abs(speed);
		PlayWithSpeed();
	}

	public virtual void Down()
	{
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

	public virtual void ApplyDamage()
	{
		StartCoroutine(Action());
	}

	public virtual IEnumerator Action()
	{
		return new _0024Action_0024247(this).GetEnumerator();
	}

	public virtual void Update()
	{
		StartCoroutine(Action());
	}

	public virtual void Main()
	{
	}
}
