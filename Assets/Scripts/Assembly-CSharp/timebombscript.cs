using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class timebombscript : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Action_0024253 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal timebombscript _0024self__0024254;

			public _0024(timebombscript self_)
			{
				_0024self__0024254 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_00d0;
					}
					if (_0024self__0024254.tb != null && !_0024self__0024254.turnOn)
					{
						_0024self__0024254.turnOn = true;
						_0024self__0024254.tb.ScheduleBomb(_0024self__0024254.waitTime);
					}
					if (_0024self__0024254.bomb != null)
					{
						num = (Yield(2, new WaitForSeconds(_0024self__0024254.waitTime)) ? 1 : 0);
						goto IL_00e4;
					}
				}
				else
				{
					_0024self__0024254.bomb.SendMessageUpwards("ApplyDamage", 500, SendMessageOptions.DontRequireReceiver);
				}
				YieldDefault(1);
				goto IL_00d0;
				IL_00e4:
				return (byte)num != 0;
				IL_00d0:
				num = 0;
				goto IL_00e4;
			}
		}

		internal timebombscript _0024self__0024255;

		public _0024Action_0024253(timebombscript self_)
		{
			_0024self__0024255 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024255);
		}
	}

	public GameObject bomb;

	private bool canUse;

	public float waitTime;

	public TimeBombS tb;

	private bool turnOn;

	public timebombscript()
	{
		canUse = true;
	}

	public virtual void Start()
	{
	}

	public virtual IEnumerator Action()
	{
		return new _0024Action_0024253(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
