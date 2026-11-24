using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class AIdamageHEAD : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024ApplyDamage_0024349 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024damage_0024350;

			internal AIdamageHEAD _0024self__0024351;

			public _0024(float damage, AIdamageHEAD self_)
			{
				_0024damage_0024350 = damage;
				_0024self__0024351 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1 || !(_0024self__0024351.hitPoints > 0f))
					{
						goto IL_009e;
					}
					_0024self__0024351.hitPoints -= _0024damage_0024350;
					if (!(_0024self__0024351.hitPoints > 0f))
					{
						num = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
						goto IL_00b2;
					}
				}
				else
				{
					_0024self__0024351.SendMessageUpwards("Replace");
				}
				YieldDefault(1);
				goto IL_009e;
				IL_009e:
				num = 0;
				goto IL_00b2;
				IL_00b2:
				return (byte)num != 0;
			}
		}

		internal float _0024damage_0024352;

		internal AIdamageHEAD _0024self__0024353;

		public _0024ApplyDamage_0024349(float damage, AIdamageHEAD self_)
		{
			_0024damage_0024352 = damage;
			_0024self__0024353 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024damage_0024352, _0024self__0024353);
		}
	}

	public float hitPoints;

	private SaveTool stScript;

	public AIdamageHEAD()
	{
		hitPoints = 100f;
	}

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
	}

	public virtual void Start()
	{
	}

	public virtual IEnumerator ApplyDamage(float damage)
	{
		return new _0024ApplyDamage_0024349(damage, this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
