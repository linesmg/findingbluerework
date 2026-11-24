using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class LiftTriggerScript : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Action_0024235 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal LiftTriggerScript _0024self__0024236;

			public _0024(LiftTriggerScript self_)
			{
				_0024self__0024236 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (!_0024self__0024236.canUse && !_0024self__0024236.IRuzspiests)
					{
						_0024self__0024236.Up();
						_0024self__0024236.canUse = true;
						_0024self__0024236.IRuzspiests = true;
						num = (Yield(2, new WaitForSeconds(_0024self__0024236.waitTime)) ? 1 : 0);
						break;
					}
					if (_0024self__0024236.canUse && !_0024self__0024236.IRuzspiests)
					{
						_0024self__0024236.Down();
						_0024self__0024236.canUse = false;
						_0024self__0024236.IRuzspiests = true;
						num = (Yield(3, new WaitForSeconds(_0024self__0024236.waitTime)) ? 1 : 0);
						break;
					}
					goto IL_0126;
				case 2:
					_0024self__0024236.IRuzspiests = false;
					goto IL_0126;
				case 3:
					_0024self__0024236.IRuzspiests = false;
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

		internal LiftTriggerScript _0024self__0024237;

		public _0024Action_0024235(LiftTriggerScript self_)
		{
			_0024self__0024237 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024237);
		}
	}

	public GameObject lift;

	public AudioClip liftSound;

	private bool canUse;

	public float waitTime;

	private bool IRuzspiests;

	public virtual void Down()
	{
		lift.GetComponent<Animation>().Play("Close");
		GetComponent<AudioSource>().PlayOneShot(liftSound, 1f / GetComponent<AudioSource>().volume);
	}

	public virtual void Up()
	{
		lift.GetComponent<Animation>().Play("Open");
		GetComponent<AudioSource>().PlayOneShot(liftSound, 1f / GetComponent<AudioSource>().volume);
	}

	public virtual void ApplyDamage()
	{
		StartCoroutine(Action());
	}

	public virtual IEnumerator Action()
	{
		return new _0024Action_0024235(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
