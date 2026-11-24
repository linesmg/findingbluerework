using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class repalaceEffect : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Start_0024846 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal repalaceEffect _0024self__0024847;

			public _0024(repalaceEffect self_)
			{
				_0024self__0024847 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						if (_0024self__0024847.stScript.soundOn == 0)
						{
							_0024self__0024847.GetComponent<AudioSource>().PlayOneShot(_0024self__0024847.die, 1f / _0024self__0024847.GetComponent<AudioSource>().volume);
						}
						num = (Yield(2, new WaitForSeconds(_0024self__0024847.replaceTime)) ? 1 : 0);
						goto IL_00a8;
					}
				}
				else
				{
					_0024self__0024847.Replace();
					YieldDefault(1);
				}
				num = 0;
				goto IL_00a8;
				IL_00a8:
				return (byte)num != 0;
			}
		}

		internal repalaceEffect _0024self__0024848;

		public _0024Start_0024846(repalaceEffect self_)
		{
			_0024self__0024848 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024848);
		}
	}

	public GameObject deadReplacement;

	public GameObject GOPos;

	public float replaceTime;

	public AudioClip die;

	private SaveTool stScript;

	public repalaceEffect()
	{
		replaceTime = 5f;
	}

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
	}

	public virtual IEnumerator Start()
	{
		return new _0024Start_0024846(this).GetEnumerator();
	}

	public virtual void Update()
	{
	}

	public virtual void Replace()
	{
		if ((bool)deadReplacement)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(deadReplacement, GOPos.transform.position, Quaternion.identity);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public virtual void Main()
	{
	}
}
