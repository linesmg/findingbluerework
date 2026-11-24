using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class Space_MissileBarrageClose : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Emit_0024947 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Space_MissileBarrageClose _0024self__0024948;

			public _0024(Space_MissileBarrageClose self_)
			{
				_0024self__0024948 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						num = (Yield(2, new WaitForSeconds(_0024self__0024948.secondsToDisperse)) ? 1 : 0);
						goto IL_007a;
					}
				}
				else
				{
					_0024self__0024948.turning = true;
					_0024self__0024948.StartCoroutine(_0024self__0024948.TurningTimer());
					YieldDefault(1);
				}
				num = 0;
				goto IL_007a;
				IL_007a:
				return (byte)num != 0;
			}
		}

		internal Space_MissileBarrageClose _0024self__0024949;

		public _0024Emit_0024947(Space_MissileBarrageClose self_)
		{
			_0024self__0024949 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024949);
		}
	}

	[Serializable]
	internal sealed class _0024TurningTimer_0024950 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024turningTimer_0024951;

			internal Space_MissileBarrageClose _0024self__0024952;

			public _0024(Space_MissileBarrageClose self_)
			{
				_0024self__0024952 = self_;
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
					if (_0024self__0024952.randomExplosion)
					{
						_0024turningTimer_0024951 = UnityEngine.Random.Range(0.2f, 0.5f);
						num = (Yield(2, new WaitForSeconds(_0024turningTimer_0024951)) ? 1 : 0);
						goto IL_0098;
					}
				}
				else
				{
					_0024self__0024952.turning = false;
					_0024self__0024952.Timer();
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

		internal Space_MissileBarrageClose _0024self__0024953;

		public _0024TurningTimer_0024950(Space_MissileBarrageClose self_)
		{
			_0024self__0024953 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024953);
		}
	}

	[Serializable]
	internal sealed class _0024NotTurningTimer_0024954 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024notTurningTimer_0024955;

			internal Space_MissileBarrageClose _0024self__0024956;

			public _0024(Space_MissileBarrageClose self_)
			{
				_0024self__0024956 = self_;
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
					if (_0024self__0024956.randomExplosion)
					{
						_0024notTurningTimer_0024955 = UnityEngine.Random.Range(0f, 0.2f);
						num = (Yield(2, new WaitForSeconds(_0024notTurningTimer_0024955)) ? 1 : 0);
						goto IL_0098;
					}
				}
				else
				{
					_0024self__0024956.turning = true;
					_0024self__0024956.Timer();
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

		internal Space_MissileBarrageClose _0024self__0024957;

		public _0024NotTurningTimer_0024954(Space_MissileBarrageClose self_)
		{
			_0024self__0024957 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024957);
		}
	}

	[Serializable]
	internal sealed class _0024MissileTimer_0024958 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Space_MissileBarrageClose _0024self__0024959;

			public _0024(Space_MissileBarrageClose self_)
			{
				_0024self__0024959 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						num = (Yield(2, new WaitForSeconds(_0024self__0024959.secondsToHomeIn)) ? 1 : 0);
						goto IL_0063;
					}
				}
				else
				{
					_0024self__0024959.randomExplosion = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_0063;
				IL_0063:
				return (byte)num != 0;
			}
		}

		internal Space_MissileBarrageClose _0024self__0024960;

		public _0024MissileTimer_0024958(Space_MissileBarrageClose self_)
		{
			_0024self__0024960 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024960);
		}
	}

	[Serializable]
	internal sealed class _0024ExpirationTimer_0024961 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal GameObject _0024fxProjectileSpaceExplosionCollision_Clone_0024962;

			internal Space_MissileBarrageClose _0024self__0024963;

			public _0024(Space_MissileBarrageClose self_)
			{
				_0024self__0024963 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						num = (Yield(2, new WaitForSeconds(UnityEngine.Random.Range(_0024self__0024963.secondsToExpireMin, _0024self__0024963.secondsToExpireMax))) ? 1 : 0);
						goto IL_00ad;
					}
				}
				else
				{
					_0024fxProjectileSpaceExplosionCollision_Clone_0024962 = UnityEngine.Object.Instantiate(_0024self__0024963.fxProjectileSpaceExplosionCollision, _0024self__0024963.transform.position, _0024self__0024963.transform.rotation);
					UnityEngine.Object.Destroy(_0024self__0024963.gameObject);
					YieldDefault(1);
				}
				num = 0;
				goto IL_00ad;
				IL_00ad:
				return (byte)num != 0;
			}
		}

		internal Space_MissileBarrageClose _0024self__0024964;

		public _0024ExpirationTimer_0024961(Space_MissileBarrageClose self_)
		{
			_0024self__0024964 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024964);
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

	public Space_MissileBarrageClose()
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
		return new _0024Emit_0024947(this).GetEnumerator();
	}

	public virtual IEnumerator TurningTimer()
	{
		return new _0024TurningTimer_0024950(this).GetEnumerator();
	}

	public virtual IEnumerator NotTurningTimer()
	{
		return new _0024NotTurningTimer_0024954(this).GetEnumerator();
	}

	public virtual IEnumerator MissileTimer()
	{
		return new _0024MissileTimer_0024958(this).GetEnumerator();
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
		return new _0024ExpirationTimer_0024961(this).GetEnumerator();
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
