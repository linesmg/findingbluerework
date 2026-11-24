using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class LiftTriggerScript2 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Action_0024238 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal LiftTriggerScript2 _0024self__0024239;

			public _0024(LiftTriggerScript2 self_)
			{
				_0024self__0024239 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (!_0024self__0024239.canUse && !_0024self__0024239.IRuzspiests)
					{
						_0024self__0024239.Up();
						_0024self__0024239.canUse = true;
						_0024self__0024239.IRuzspiests = true;
						num = (Yield(2, new WaitForSeconds(_0024self__0024239.waitTime)) ? 1 : 0);
						break;
					}
					if (_0024self__0024239.canUse && !_0024self__0024239.IRuzspiests)
					{
						_0024self__0024239.Down();
						_0024self__0024239.canUse = false;
						_0024self__0024239.IRuzspiests = true;
						num = (Yield(3, new WaitForSeconds(_0024self__0024239.waitTime)) ? 1 : 0);
						break;
					}
					goto IL_0126;
				case 2:
					_0024self__0024239.IRuzspiests = false;
					goto IL_0126;
				case 3:
					_0024self__0024239.IRuzspiests = false;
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

		internal LiftTriggerScript2 _0024self__0024240;

		public _0024Action_0024238(LiftTriggerScript2 self_)
		{
			_0024self__0024240 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024240);
		}
	}

	public GameObject lift;

	public GameObject lift2;

	public AudioClip liftSound;

	private bool canUse;

	public float waitTime;

	private bool IRuzspiests;

	public virtual void Down()
	{
		lift.GetComponent<Animation>().Play("Close");
		lift2.GetComponent<Animation>().Play("Close");
		GetComponent<AudioSource>().PlayOneShot(liftSound, 1f / GetComponent<AudioSource>().volume);
	}

	public virtual void Up()
	{
		lift.GetComponent<Animation>().Play("Open");
		lift2.GetComponent<Animation>().Play("Open");
		GetComponent<AudioSource>().PlayOneShot(liftSound, 1f / GetComponent<AudioSource>().volume);
	}

	public virtual void ApplyDamage()
	{
		StartCoroutine(Action());
	}

	public virtual IEnumerator Action()
	{
		return new _0024Action_0024238(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
