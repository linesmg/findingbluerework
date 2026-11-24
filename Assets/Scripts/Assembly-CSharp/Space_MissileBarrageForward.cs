using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class Space_MissileBarrageForward : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Emit_0024965 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Space_MissileBarrageForward _0024self__0024966;

			public _0024(Space_MissileBarrageForward self_)
			{
				_0024self__0024966 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						num = (Yield(2, new WaitForSeconds(_0024self__0024966.secondsToDisperse)) ? 1 : 0);
						goto IL_007a;
					}
				}
				else
				{
					_0024self__0024966.turning = true;
					_0024self__0024966.StartCoroutine(_0024self__0024966.TurningTimer());
					YieldDefault(1);
				}
				num = 0;
				goto IL_007a;
				IL_007a:
				return (byte)num != 0;
			}
		}

		internal Space_MissileBarrageForward _0024self__0024967;

		public _0024Emit_0024965(Space_MissileBarrageForward self_)
		{
			_0024self__0024967 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024967);
		}
	}

	[Serializable]
	internal sealed class _0024TurningTimer_0024968 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024turningTimer_0024969;

			internal Space_MissileBarrageForward _0024self__0024970;

			public _0024(Space_MissileBarrageForward self_)
			{
				_0024self__0024970 = self_;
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
					if (_0024self__0024970.randomExplosion)
					{
						_0024turningTimer_0024969 = UnityEngine.Random.Range(0.2f, 0.5f);
						num = (Yield(2, new WaitForSeconds(_0024turningTimer_0024969)) ? 1 : 0);
						goto IL_0098;
					}
				}
				else
				{
					_0024self__0024970.turning = false;
					_0024self__0024970.Timer();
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

		internal Space_MissileBarrageForward _0024self__0024971;

		public _0024TurningTimer_0024968(Space_MissileBarrageForward self_)
		{
			_0024self__0024971 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024971);
		}
	}

	[Serializable]
	internal sealed class _0024NotTurningTimer_0024972 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024notTurningTimer_0024973;

			internal Space_MissileBarrageForward _0024self__0024974;

			public _0024(Space_MissileBarrageForward self_)
			{
				_0024self__0024974 = self_;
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
					if (_0024self__0024974.randomExplosion)
					{
						_0024notTurningTimer_0024973 = UnityEngine.Random.Range(0f, 0.2f);
						num = (Yield(2, new WaitForSeconds(_0024notTurningTimer_0024973)) ? 1 : 0);
						goto IL_0098;
					}
				}
				else
				{
					_0024self__0024974.turning = true;
					_0024self__0024974.Timer();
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

		internal Space_MissileBarrageForward _0024self__0024975;

		public _0024NotTurningTimer_0024972(Space_MissileBarrageForward self_)
		{
			_0024self__0024975 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024975);
		}
	}

	[Serializable]
	internal sealed class _0024MissileTimer_0024976 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Space_MissileBarrageForward _0024self__0024977;

			public _0024(Space_MissileBarrageForward self_)
			{
				_0024self__0024977 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						num = (Yield(2, new WaitForSeconds(_0024self__0024977.secondsToHomeIn)) ? 1 : 0);
						goto IL_0063;
					}
				}
				else
				{
					_0024self__0024977.randomExplosion = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_0063;
				IL_0063:
				return (byte)num != 0;
			}
		}

		internal Space_MissileBarrageForward _0024self__0024978;

		public _0024MissileTimer_0024976(Space_MissileBarrageForward self_)
		{
			_0024self__0024978 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024978);
		}
	}

	[Serializable]
	internal sealed class _0024ExpirationTimer_0024979 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal GameObject _0024fxProjectileSpaceExplosionCollision_Clone_0024980;

			internal Space_MissileBarrageForward _0024self__0024981;

			public _0024(Space_MissileBarrageForward self_)
			{
				_0024self__0024981 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						num = (Yield(2, new WaitForSeconds(UnityEngine.Random.Range(_0024self__0024981.secondsToExpireMin, _0024self__0024981.secondsToExpireMax))) ? 1 : 0);
						goto IL_00ad;
					}
				}
				else
				{
					_0024fxProjectileSpaceExplosionCollision_Clone_0024980 = UnityEngine.Object.Instantiate(_0024self__0024981.fxProjectileSpaceExplosionCollision, _0024self__0024981.transform.position, _0024self__0024981.transform.rotation);
					UnityEngine.Object.Destroy(_0024self__0024981.gameObject);
					YieldDefault(1);
				}
				num = 0;
				goto IL_00ad;
				IL_00ad:
				return (byte)num != 0;
			}
		}

		internal Space_MissileBarrageForward _0024self__0024982;

		public _0024ExpirationTimer_0024979(Space_MissileBarrageForward self_)
		{
			_0024self__0024982 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024982);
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

	private GameObject rp;

	public GameObject fxProjectileSpaceExplosionCollision;

	public Space_MissileBarrageForward()
	{
		speed = 20;
		secondsToHomeIn = 3f;
		secondsToDisperse = 0.5f;
		secondsToExpireMin = 13f;
		secondsToExpireMax = 15f;
		rotation = Quaternion.identity;
		randomExplosion = true;
	}

	public virtual void Start()
	{
		GameObject[] array = null;
		array = GameObject.FindGameObjectsWithTag("Enemy");
		GameObject gameObject = null;
		float num = float.PositiveInfinity;
		Vector3 position = base.transform.position;
		int i = 0;
		GameObject[] array2 = array;
		for (int num2 = array2.Length; i < num2; i++)
		{
			float sqrMagnitude = (array2[i].transform.position - position).sqrMagnitude;
			if (!(sqrMagnitude >= num))
			{
				gameObject = array2[i];
				num = sqrMagnitude;
			}
		}
		rp = gameObject;
		Transform transform = null;
		target = gameObject.transform.position;
		targetV = gameObject.transform.position;
		turning = false;
		randomExplosion = true;
	}

	public virtual void Update()
	{
		float magnitude = (targetV - base.transform.position).magnitude;
		if (!(magnitude >= 2f))
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(fxProjectileSpaceExplosionCollision, base.transform.position, base.transform.rotation);
			UnityEngine.Object.Destroy(base.gameObject);
		}
		Vector3 worldPosition = targetV;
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
		if (!randomExplosion)
		{
			base.transform.LookAt(worldPosition);
		}
	}

	public virtual IEnumerator Emit()
	{
		return new _0024Emit_0024965(this).GetEnumerator();
	}

	public virtual IEnumerator TurningTimer()
	{
		return new _0024TurningTimer_0024968(this).GetEnumerator();
	}

	public virtual IEnumerator NotTurningTimer()
	{
		return new _0024NotTurningTimer_0024972(this).GetEnumerator();
	}

	public virtual IEnumerator MissileTimer()
	{
		return new _0024MissileTimer_0024976(this).GetEnumerator();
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
		return new _0024ExpirationTimer_0024979(this).GetEnumerator();
	}

	public virtual void OnCollisionEnter(Collision collision)
	{
		if (!(collision.gameObject.tag == "Missile") && !(collision.gameObject.tag == "Player"))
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
