using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class RandomSound : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024PlaySounds_0024312 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal RandomSound _0024self__0024313;

			public _0024(RandomSound self_)
			{
				_0024self__0024313 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024313.GetComponent<AudioSource>().clip = _0024self__0024313.bulletSounds[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024313.bulletSounds))];
						_0024self__0024313.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(10f)) ? 1 : 0);
						goto IL_00a3;
					}
				}
				else
				{
					UnityEngine.Object.Destroy(_0024self__0024313.gameObject);
					YieldDefault(1);
				}
				num = 0;
				goto IL_00a3;
				IL_00a3:
				return (byte)num != 0;
			}
		}

		internal RandomSound _0024self__0024314;

		public _0024PlaySounds_0024312(RandomSound self_)
		{
			_0024self__0024314 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024314);
		}
	}

	public AudioClip[] bulletSounds;

	public float audioRicochetteLength;

	private SaveTool stScript;

	public RandomSound()
	{
		audioRicochetteLength = 0.2f;
	}

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
	}

	public virtual void Start()
	{
		if (stScript.soundOn != 0)
		{
			StartCoroutine(PlaySounds());
		}
	}

	public virtual IEnumerator PlaySounds()
	{
		return new _0024PlaySounds_0024312(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
