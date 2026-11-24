using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class DoorTrigger : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Action_0024857 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal DoorTrigger _0024self__0024858;

			public _0024(DoorTrigger self_)
			{
				_0024self__0024858 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (!_0024self__0024858.opened && !_0024self__0024858.IRuzspiests)
					{
						_0024self__0024858.Open();
						_0024self__0024858.opened = true;
						_0024self__0024858.IRuzspiests = true;
						num = (Yield(2, new WaitForSeconds(_0024self__0024858.waitTime)) ? 1 : 0);
						break;
					}
					if (_0024self__0024858.opened && !_0024self__0024858.IRuzspiests)
					{
						_0024self__0024858.Close();
						_0024self__0024858.opened = false;
						_0024self__0024858.IRuzspiests = true;
						num = (Yield(3, new WaitForSeconds(_0024self__0024858.waitTime)) ? 1 : 0);
						break;
					}
					goto IL_0126;
				case 2:
					_0024self__0024858.IRuzspiests = false;
					goto IL_0126;
				case 3:
					_0024self__0024858.IRuzspiests = false;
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

		internal DoorTrigger _0024self__0024859;

		public _0024Action_0024857(DoorTrigger self_)
		{
			_0024self__0024859 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024859);
		}
	}

	public GameObject door;

	private bool opened;

	public float waitTime;

	private bool IRuzspiests;

	public virtual void Close()
	{
		door.GetComponent<Animation>().CrossFade("Close");
	}

	public virtual void Open()
	{
		door.GetComponent<Animation>().CrossFade("Open");
	}

	public virtual IEnumerator Action()
	{
		return new _0024Action_0024857(this).GetEnumerator();
	}

	public virtual void ApplyDamage()
	{
		StartCoroutine(Action());
	}

	public virtual void Main()
	{
	}
}
