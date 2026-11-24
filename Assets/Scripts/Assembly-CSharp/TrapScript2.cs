using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class TrapScript2 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Action_0024250 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal TrapScript2 _0024self__0024251;

			public _0024(TrapScript2 self_)
			{
				_0024self__0024251 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (!_0024self__0024251.canUse && !_0024self__0024251.IRuzspiests)
					{
						_0024self__0024251.Up();
						_0024self__0024251.canUse = true;
						_0024self__0024251.IRuzspiests = true;
						num = (Yield(2, new WaitForSeconds(_0024self__0024251.waitTime)) ? 1 : 0);
						break;
					}
					if (_0024self__0024251.canUse && !_0024self__0024251.IRuzspiests)
					{
						_0024self__0024251.Down();
						_0024self__0024251.canUse = false;
						_0024self__0024251.IRuzspiests = true;
						num = (Yield(3, new WaitForSeconds(_0024self__0024251.waitTime)) ? 1 : 0);
						break;
					}
					goto IL_0126;
				case 2:
					_0024self__0024251.IRuzspiests = false;
					goto IL_0126;
				case 3:
					_0024self__0024251.IRuzspiests = false;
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

		internal TrapScript2 _0024self__0024252;

		public _0024Action_0024250(TrapScript2 self_)
		{
			_0024self__0024252 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024252);
		}
	}

	public AudioClip liftSound;

	private bool canUse;

	public float waitTime;

	private bool IRuzspiests;

	public string clip;

	public float speed;

	public Transform Target;

	public Transform Center;

	public int Range;

	public TrapScript2()
	{
		clip = "MyAnimation";
		speed = 1f;
		Range = 20;
	}

	public virtual void Start()
	{
		if (Target == null)
		{
			Target = GameObject.FindWithTag("Player").transform;
		}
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
		return new _0024Action_0024250(this).GetEnumerator();
	}

	public virtual void Update()
	{
		if (CanSeeTarget())
		{
			StartCoroutine(Action());
		}
	}

	public virtual bool CanSeeTarget()
	{
		if (!(Target != null))
		{
			goto IL_00a2;
		}
		int num;
		if (!(Vector3.Distance(Target.position, Center.position) <= (float)Range))
		{
			num = 0;
		}
		else
		{
			RaycastHit hitInfo = default(RaycastHit);
			if (!Physics.Linecast(Center.position, Target.position, out hitInfo))
			{
				goto IL_00a2;
			}
			num = ((!(hitInfo.collider.gameObject.tag != "Player")) ? 1 : 0);
		}
		goto IL_00a9;
		IL_00a9:
		return (byte)num != 0;
		IL_00a2:
		num = 0;
		goto IL_00a9;
	}

	public virtual void Main()
	{
	}
}
