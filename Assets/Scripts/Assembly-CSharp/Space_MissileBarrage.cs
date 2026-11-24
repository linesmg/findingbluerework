using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using Boo.Lang.Runtime;
using UnityEngine;

[Serializable]
public class Space_MissileBarrage : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Emit_0024929 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Space_MissileBarrage _0024self__0024930;

			public _0024(Space_MissileBarrage self_)
			{
				_0024self__0024930 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						num = (Yield(2, new WaitForSeconds(_0024self__0024930.secondsToDisperse)) ? 1 : 0);
						goto IL_007a;
					}
				}
				else
				{
					_0024self__0024930.turning = true;
					_0024self__0024930.StartCoroutine(_0024self__0024930.TurningTimer());
					YieldDefault(1);
				}
				num = 0;
				goto IL_007a;
				IL_007a:
				return (byte)num != 0;
			}
		}

		internal Space_MissileBarrage _0024self__0024931;

		public _0024Emit_0024929(Space_MissileBarrage self_)
		{
			_0024self__0024931 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024931);
		}
	}

	[Serializable]
	internal sealed class _0024TurningTimer_0024932 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024turningTimer_0024933;

			internal Space_MissileBarrage _0024self__0024934;

			public _0024(Space_MissileBarrage self_)
			{
				_0024self__0024934 = self_;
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
					if (_0024self__0024934.randomExplosion)
					{
						_0024turningTimer_0024933 = UnityEngine.Random.Range(0.2f, 0.5f);
						num = (Yield(2, new WaitForSeconds(_0024turningTimer_0024933)) ? 1 : 0);
						goto IL_0098;
					}
				}
				else
				{
					_0024self__0024934.turning = false;
					_0024self__0024934.Timer();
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

		internal Space_MissileBarrage _0024self__0024935;

		public _0024TurningTimer_0024932(Space_MissileBarrage self_)
		{
			_0024self__0024935 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024935);
		}
	}

	[Serializable]
	internal sealed class _0024NotTurningTimer_0024936 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024notTurningTimer_0024937;

			internal Space_MissileBarrage _0024self__0024938;

			public _0024(Space_MissileBarrage self_)
			{
				_0024self__0024938 = self_;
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
					if (_0024self__0024938.randomExplosion)
					{
						_0024notTurningTimer_0024937 = UnityEngine.Random.Range(0f, 0.2f);
						num = (Yield(2, new WaitForSeconds(_0024notTurningTimer_0024937)) ? 1 : 0);
						goto IL_0098;
					}
				}
				else
				{
					_0024self__0024938.turning = true;
					_0024self__0024938.Timer();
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

		internal Space_MissileBarrage _0024self__0024939;

		public _0024NotTurningTimer_0024936(Space_MissileBarrage self_)
		{
			_0024self__0024939 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024939);
		}
	}

	[Serializable]
	internal sealed class _0024MissileTimer_0024940 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Space_MissileBarrage _0024self__0024941;

			public _0024(Space_MissileBarrage self_)
			{
				_0024self__0024941 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						num = (Yield(2, new WaitForSeconds(_0024self__0024941.secondsToHomeIn)) ? 1 : 0);
						goto IL_0063;
					}
				}
				else
				{
					_0024self__0024941.randomExplosion = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_0063;
				IL_0063:
				return (byte)num != 0;
			}
		}

		internal Space_MissileBarrage _0024self__0024942;

		public _0024MissileTimer_0024940(Space_MissileBarrage self_)
		{
			_0024self__0024942 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024942);
		}
	}

	[Serializable]
	internal sealed class _0024ExpirationTimer_0024943 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal GameObject _0024fxProjectileSpaceExplosionCollision_Clone_0024944;

			internal Space_MissileBarrage _0024self__0024945;

			public _0024(Space_MissileBarrage self_)
			{
				_0024self__0024945 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						num = (Yield(2, new WaitForSeconds(UnityEngine.Random.Range(_0024self__0024945.secondsToExpireMin, _0024self__0024945.secondsToExpireMax))) ? 1 : 0);
						goto IL_00ad;
					}
				}
				else
				{
					_0024fxProjectileSpaceExplosionCollision_Clone_0024944 = UnityEngine.Object.Instantiate(_0024self__0024945.fxProjectileSpaceExplosionCollision, _0024self__0024945.transform.position, _0024self__0024945.transform.rotation);
					UnityEngine.Object.Destroy(_0024self__0024945.gameObject);
					YieldDefault(1);
				}
				num = 0;
				goto IL_00ad;
				IL_00ad:
				return (byte)num != 0;
			}
		}

		internal Space_MissileBarrage _0024self__0024946;

		public _0024ExpirationTimer_0024943(Space_MissileBarrage self_)
		{
			_0024self__0024946 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024946);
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

	public GameObject[] gos;

	public object i;

	public GameObject fxProjectileSpaceExplosionCollision;

	private bool exploded;

	public AudioClip Sound;

	private SaveTool stScript;

	public Space_MissileBarrage()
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
		exploded = false;
		gos = GameObject.FindGameObjectsWithTag("Enemy");
		i = gos.Length;
		int num = UnityEngine.Random.Range(0, RuntimeServices.UnboxInt32(i));
		if (!RuntimeServices.EqualityOperator(i, 0))
		{
			GameObject gameObject = gos[num];
			target = gameObject.transform.position + new Vector3(0f, -5f, 0f);
		}
		turning = false;
		randomExplosion = true;
		StartCoroutine(Emit());
		StartCoroutine(MissileTimer());
		StartCoroutine(ExpirationTimer());
	}

	public virtual void Update()
	{
		Vector3 worldPosition = default(Vector3);
		if (!RuntimeServices.EqualityOperator(i, 0))
		{
			worldPosition = (Vector3)target;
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
		return new _0024Emit_0024929(this).GetEnumerator();
	}

	public virtual IEnumerator TurningTimer()
	{
		return new _0024TurningTimer_0024932(this).GetEnumerator();
	}

	public virtual IEnumerator NotTurningTimer()
	{
		return new _0024NotTurningTimer_0024936(this).GetEnumerator();
	}

	public virtual IEnumerator MissileTimer()
	{
		return new _0024MissileTimer_0024940(this).GetEnumerator();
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
		return new _0024ExpirationTimer_0024943(this).GetEnumerator();
	}

	public virtual void PlaySound()
	{
		if (stScript.soundOn == 0)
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
