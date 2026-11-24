using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class tk : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Tt_0024234 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						num = (Yield(2, new WaitForSeconds(10f)) ? 1 : 0);
						goto IL_0057;
					}
				}
				else
				{
					Application.LoadLevel(1);
					YieldDefault(1);
				}
				num = 0;
				goto IL_0057;
				IL_0057:
				return (byte)num != 0;
			}
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024();
		}
	}

	public virtual void Start()
	{
		Time.timeScale = 1f;
	}

	public virtual void Update()
	{
		StartCoroutine(Tt());
	}

	public virtual IEnumerator Tt()
	{
		return new _0024Tt_0024234().GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
