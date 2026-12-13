using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using Boo.Lang.Runtime;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class Space_MissileBarrageRandomS : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Emit_00241001 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Space_MissileBarrageRandomS _0024self__00241002;

			public _0024(Space_MissileBarrageRandomS self_)
			{
				_0024self__00241002 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						num = (Yield(2, new WaitForSeconds(_0024self__00241002.secondsToDisperse)) ? 1 : 0);
						goto IL_007a;
					}
				}
				else
				{
					_0024self__00241002.turning = true;
					_0024self__00241002.StartCoroutine(_0024self__00241002.TurningTimer());
					YieldDefault(1);
				}
				num = 0;
				goto IL_007a;
				IL_007a:
				return (byte)num != 0;
			}
		}

		internal Space_MissileBarrageRandomS _0024self__00241003;

		public _0024Emit_00241001(Space_MissileBarrageRandomS self_)
		{
			_0024self__00241003 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241003);
		}
	}

	[Serializable]
	internal sealed class _0024TurningTimer_00241004 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024turningTimer_00241005;

			internal Space_MissileBarrageRandomS _0024self__00241006;

			public _0024(Space_MissileBarrageRandomS self_)
			{
				_0024self__00241006 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_0084;
					}
					if (_0024self__00241006.randomExplosion)
					{
						_0024turningTimer_00241005 = UnityEngine.Random.Range(0.2f, 0.5f);
						num = (Yield(2, new WaitForSeconds(_0024turningTimer_00241005)) ? 1 : 0);
						goto IL_0098;
					}
				}
				else
				{
					_0024self__00241006.turning = false;
					_0024self__00241006.Timer();
				}
				YieldDefault(1);
				goto IL_0084;
				IL_0084:
				num = 0;
				goto IL_0098;
				IL_0098:
				return (byte)num != 0;
			}
		}

		internal Space_MissileBarrageRandomS _0024self__00241007;

		public _0024TurningTimer_00241004(Space_MissileBarrageRandomS self_)
		{
			_0024self__00241007 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241007);
		}
	}

	[Serializable]
	internal sealed class _0024NotTurningTimer_00241008 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024notTurningTimer_00241009;

			internal Space_MissileBarrageRandomS _0024self__00241010;

			public _0024(Space_MissileBarrageRandomS self_)
			{
				_0024self__00241010 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_0084;
					}
					if (_0024self__00241010.randomExplosion)
					{
						_0024notTurningTimer_00241009 = UnityEngine.Random.Range(0f, 0.2f);
						num = (Yield(2, new WaitForSeconds(_0024notTurningTimer_00241009)) ? 1 : 0);
						goto IL_0098;
					}
				}
				else
				{
					_0024self__00241010.turning = true;
					_0024self__00241010.Timer();
				}
				YieldDefault(1);
				goto IL_0084;
				IL_0084:
				num = 0;
				goto IL_0098;
				IL_0098:
				return (byte)num != 0;
			}
		}

		internal Space_MissileBarrageRandomS _0024self__00241011;

		public _0024NotTurningTimer_00241008(Space_MissileBarrageRandomS self_)
		{
			_0024self__00241011 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241011);
		}
	}

	[Serializable]
	internal sealed class _0024MissileTimer_00241012 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Space_MissileBarrageRandomS _0024self__00241013;

			public _0024(Space_MissileBarrageRandomS self_)
			{
				_0024self__00241013 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						num = (Yield(2, new WaitForSeconds(_0024self__00241013.secondsToHomeIn)) ? 1 : 0);
						goto IL_0063;
					}
				}
				else
				{
					_0024self__00241013.randomExplosion = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_0063;
				IL_0063:
				return (byte)num != 0;
			}
		}

		internal Space_MissileBarrageRandomS _0024self__00241014;

		public _0024MissileTimer_00241012(Space_MissileBarrageRandomS self_)
		{
			_0024self__00241014 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241014);
		}
	}

	[Serializable]
	internal sealed class _0024ExpirationTimer_00241015 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal GameObject _0024fxProjectileSpaceExplosionCollision_Clone_00241016;

			internal Space_MissileBarrageRandomS _0024self__00241017;

			public _0024(Space_MissileBarrageRandomS self_)
			{
				_0024self__00241017 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						num = (Yield(2, new WaitForSeconds(UnityEngine.Random.Range(_0024self__00241017.secondsToExpireMin, _0024self__00241017.secondsToExpireMax))) ? 1 : 0);
						goto IL_00ad;
					}
				}
				else
				{
					_0024fxProjectileSpaceExplosionCollision_Clone_00241016 = UnityEngine.Object.Instantiate(_0024self__00241017.fxProjectileSpaceExplosionCollision, _0024self__00241017.transform.position, _0024self__00241017.transform.rotation);
					UnityEngine.Object.Destroy(_0024self__00241017.gameObject);
					YieldDefault(1);
				}
				num = 0;
				goto IL_00ad;
				IL_00ad:
				return (byte)num != 0;
			}
		}

		internal Space_MissileBarrageRandomS _0024self__00241018;

		public _0024ExpirationTimer_00241015(Space_MissileBarrageRandomS self_)
		{
			_0024self__00241018 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241018);
		}
	}

	public int speed;

	public float secondsToHomeIn;

	public float secondsToDisperse;

	public float secondsToExpireMin;

	public float secondsToExpireMax;

	private Quaternion rotation;

	private bool turning;

	private bool randomExplosion;

	public float Y_Value;

	public float X_Value;

	public object target;

	public Vector3 targetV;

	public GameObject[] gos;

	public UnityScript.Lang.Array gos2;

	public object i;

	public GameObject fxProjectileSpaceExplosionCollision;

	private bool exploded;

	public AudioClip Sound;

	private SaveTool stScript;

	private GameObject rp;

	public Space_MissileBarrageRandomS()
	{
		speed = 20;
		secondsToHomeIn = 3f;
		secondsToDisperse = 0.5f;
		secondsToExpireMin = 13f;
		secondsToExpireMax = 15f;
		rotation = Quaternion.identity;
		randomExplosion = true;
	}

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
	}

	public virtual void Start()
	{
		PlaySound();
		gos2 = new UnityScript.Lang.Array();
		exploded = false;
		gos = GameObject.FindGameObjectsWithTag("Enemy");
		Vector3 position = base.transform.position;
		int i = 0;
		GameObject[] array = gos;
		for (int num = array.Length; i < num; i++)
		{
			float sqrMagnitude = (array[i].transform.position - position).sqrMagnitude;
			if (!(sqrMagnitude >= 8000f))
			{
				gos2.Add(array[i].gameObject);
			}
		}
		Debug.Log(gos2.length);
		this.i = gos2.length;
		int index = UnityEngine.Random.Range(0, RuntimeServices.UnboxInt32(this.i));
		if (!RuntimeServices.EqualityOperator(this.i, 0))
		{
			object obj = gos2[index];
			if (!(obj is GameObject))
			{
				obj = RuntimeServices.Coerce(obj, typeof(GameObject));
			}
			GameObject gameObject = (rp = (GameObject)obj);
			target = gameObject.transform.position;
			targetV = gameObject.transform.position;
		}
		turning = false;
		randomExplosion = true;
		StartCoroutine(Emit());
		StartCoroutine(MissileTimer());
		StartCoroutine(ExpirationTimer());
	}

	public virtual void Update()
	{
		float magnitude = (targetV - base.transform.position).magnitude;
		if (!(magnitude >= 2f))
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(fxProjectileSpaceExplosionCollision, base.transform.position, base.transform.rotation);
			UnityEngine.Object.Destroy(base.gameObject);
		}
		Vector3 worldPosition = default(Vector3);
		if (!RuntimeServices.EqualityOperator(i, 0))
		{
			worldPosition = targetV;
		}
		base.transform.position += base.transform.forward * speed * Time.deltaTime;
		if (randomExplosion)
		{
			if (!turning)
			{
				Y_Value = UnityEngine.Random.Range(-10, 10);
				X_Value = UnityEngine.Random.Range(-10, 10);
			}
			if (turning)
			{
				base.transform.Rotate(X_Value, Y_Value, 0f);
			}
		}
		if (!randomExplosion && !RuntimeServices.EqualityOperator(i, 0) && !RuntimeServices.EqualityOperator(gos, null))
		{
			base.transform.LookAt(worldPosition);
		}
	}

	public virtual IEnumerator Emit()
	{
		return new _0024Emit_00241001(this).GetEnumerator();
	}

	public virtual IEnumerator TurningTimer()
	{
		return new _0024TurningTimer_00241004(this).GetEnumerator();
	}

	public virtual IEnumerator NotTurningTimer()
	{
		return new _0024NotTurningTimer_00241008(this).GetEnumerator();
	}

	public virtual IEnumerator MissileTimer()
	{
		return new _0024MissileTimer_00241012(this).GetEnumerator();
	}

	public virtual void Timer()
	{
		if (randomExplosion)
		{
			if (turning)
			{
				StartCoroutine(TurningTimer());
			}
			if (!turning)
			{
				StartCoroutine(NotTurningTimer());
			}
		}
	}

	public virtual IEnumerator ExpirationTimer()
	{
		return new _0024ExpirationTimer_00241015(this).GetEnumerator();
	}

	public virtual void PlaySound()
	{
		if (stScript.soundOn != 0)
		{
			GetComponent<AudioSource>().PlayOneShot(Sound);
		}
	}

	public virtual void OnCollisionEnter(Collision collision)
	{
		if (!exploded && !(collision.gameObject.tag == "Missile") && !(collision.gameObject.tag == "Player"))
		{
			if (collision.gameObject.tag == "Enemy")
			{
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(fxProjectileSpaceExplosionCollision, base.transform.position, base.transform.rotation);
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public virtual void Main()
	{
	}
}
