using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class Explosion_002DAdvanced3 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Start_0024284 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Vector3 _0024explosionPosition_0024285;

			internal Collider[] _0024objectsInRange_0024286;

			internal Collider _0024col_0024287;

			internal RaycastHit _0024hittt_0024288;

			internal bool _0024exposed_0024289;

			internal bool _0024exposed2_0024290;

			internal bool _0024exposed3_0024291;

			internal bool _0024exposed4_0024292;

			internal bool _0024exposed5_0024293;

			internal Vector3 _0024closestPoint_0024294;

			internal float _0024distance_0024295;

			internal float _0024hitPoints_0024296;

			internal Collider _0024hit_0024297;

			internal int _0024_002443_0024298;

			internal Collider[] _0024_002444_0024299;

			internal int _0024_002445_0024300;

			internal int _0024_002447_0024301;

			internal Collider[] _0024_002448_0024302;

			internal int _0024_002449_0024303;

			internal Explosion_002DAdvanced3 _0024self__0024304;

			public _0024(Explosion_002DAdvanced3 self_)
			{
				_0024self__0024304 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					_0024self__0024304.PlaySounds();
					_0024explosionPosition_0024285 = _0024self__0024304.transform.position;
					_0024objectsInRange_0024286 = Physics.OverlapSphere(_0024explosionPosition_0024285, _0024self__0024304.explosionRadius);
					_0024_002443_0024298 = 0;
					_0024_002444_0024299 = _0024objectsInRange_0024286;
					for (_0024_002445_0024300 = _0024_002444_0024299.Length; _0024_002443_0024298 < _0024_002445_0024300; _0024_002443_0024298++)
					{
						if (_0024_002444_0024299[_0024_002443_0024298] != null)
						{
							_0024hittt_0024288 = default(RaycastHit);
							_0024exposed_0024289 = false;
							_0024exposed2_0024290 = false;
							_0024exposed3_0024291 = false;
							_0024exposed4_0024292 = false;
							_0024exposed5_0024293 = false;
							if (Physics.Raycast(_0024explosionPosition_0024285, _0024_002444_0024299[_0024_002443_0024298].transform.position - _0024explosionPosition_0024285, out _0024hittt_0024288))
							{
								_0024exposed_0024289 = _0024hittt_0024288.transform.tag == "Enemy";
								_0024exposed2_0024290 = _0024hittt_0024288.transform.tag == "Player";
								_0024exposed3_0024291 = _0024hittt_0024288.transform.tag == "canBeUsed";
								_0024exposed4_0024292 = _0024hittt_0024288.transform.tag == "Wood";
								_0024exposed5_0024293 = _0024hittt_0024288.transform.tag == "Metal";
							}
							_0024closestPoint_0024294 = _0024_002444_0024299[_0024_002443_0024298].ClosestPointOnBounds(_0024explosionPosition_0024285);
							_0024distance_0024295 = Vector3.Distance(_0024closestPoint_0024294, _0024explosionPosition_0024285);
							_0024hitPoints_0024296 = 1f - Mathf.Clamp01(_0024distance_0024295 / _0024self__0024304.explosionRadius);
							_0024hitPoints_0024296 *= _0024self__0024304.explosionDamage;
							if (_0024exposed_0024289)
							{
								_0024_002444_0024299[_0024_002443_0024298].SendMessageUpwards("ApplyDamage", _0024hitPoints_0024296, SendMessageOptions.DontRequireReceiver);
								_0024_002444_0024299[_0024_002443_0024298].SendMessageUpwards("Exploasion", _0024hitPoints_0024296, SendMessageOptions.DontRequireReceiver);
							}
							if (_0024exposed3_0024291)
							{
								_0024_002444_0024299[_0024_002443_0024298].SendMessageUpwards("ApplyDamage", _0024hitPoints_0024296, SendMessageOptions.DontRequireReceiver);
							}
							if (_0024exposed4_0024292)
							{
								_0024_002444_0024299[_0024_002443_0024298].SendMessageUpwards("ApplyDamage", _0024hitPoints_0024296, SendMessageOptions.DontRequireReceiver);
							}
							if (_0024exposed5_0024293)
							{
								_0024_002444_0024299[_0024_002443_0024298].SendMessageUpwards("ApplyDamage", _0024hitPoints_0024296, SendMessageOptions.DontRequireReceiver);
							}
						}
					}
					_0024objectsInRange_0024286 = Physics.OverlapSphere(_0024explosionPosition_0024285, _0024self__0024304.explosionRadius);
					_0024_002447_0024301 = 0;
					_0024_002448_0024302 = _0024objectsInRange_0024286;
					for (_0024_002449_0024303 = _0024_002448_0024302.Length; _0024_002447_0024301 < _0024_002449_0024303; _0024_002447_0024301++)
					{
						if ((bool)_0024_002448_0024302[_0024_002447_0024301].GetComponent<Rigidbody>() && _0024_002448_0024302[_0024_002447_0024301].transform.tag != "Pause" && _0024_002448_0024302[_0024_002447_0024301].transform.tag != "Missile")
						{
							_0024_002448_0024302[_0024_002447_0024301].GetComponent<Rigidbody>().AddExplosionForce(_0024self__0024304.explosionPower, _0024explosionPosition_0024285, _0024self__0024304.explosionRadius, 3f);
						}
					}
					if ((bool)_0024self__0024304.GetComponent<ParticleEmitter>())
					{
						_0024self__0024304.GetComponent<ParticleEmitter>().emit = true;
						num = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_049d;
				case 2:
					_0024self__0024304.GetComponent<ParticleEmitter>().emit = false;
					goto IL_049d;
				case 3:
					UnityEngine.Object.Destroy(_0024self__0024304.gameObject);
					goto IL_0490;
				case 1:
					{
						num = 0;
						break;
					}
					IL_049d:
					if ((bool)_0024self__0024304.GetComponent<AudioSource>() && Extensions.get_length((System.Array)_0024self__0024304.explosionSounds) > 0)
					{
						num = (Yield(3, new WaitForSeconds(_0024self__0024304.GetComponent<AudioSource>().clip.length)) ? 1 : 0);
						break;
					}
					if (_0024self__0024304.destryObject)
					{
						UnityEngine.Object.Destroy(_0024self__0024304.gameObject, _0024self__0024304.explosionTimeout);
					}
					goto IL_0490;
					IL_0490:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal Explosion_002DAdvanced3 _0024self__0024305;

		public _0024Start_0024284(Explosion_002DAdvanced3 self_)
		{
			_0024self__0024305 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024305);
		}
	}

	[Serializable]
	internal sealed class _0024ApplyForce_0024306 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Vector3 _0024direction_0024307;

			internal Rigidbody _0024body_0024308;

			internal Explosion_002DAdvanced3 _0024self__0024309;

			public _0024(Rigidbody body, Explosion_002DAdvanced3 self_)
			{
				_0024body_0024308 = body;
				_0024self__0024309 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						num = (Yield(2, new WaitForSeconds(0.4f)) ? 1 : 0);
						goto IL_00a2;
					}
				}
				else
				{
					_0024direction_0024307 = _0024body_0024308.transform.position - _0024self__0024309.transform.position;
					_0024body_0024308.AddForceAtPosition(_0024direction_0024307.normalized, _0024self__0024309.transform.position);
					YieldDefault(1);
				}
				num = 0;
				goto IL_00a2;
				IL_00a2:
				return (byte)num != 0;
			}
		}

		internal Rigidbody _0024body_0024310;

		internal Explosion_002DAdvanced3 _0024self__0024311;

		public _0024ApplyForce_0024306(Rigidbody body, Explosion_002DAdvanced3 self_)
		{
			_0024body_0024310 = body;
			_0024self__0024311 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024body_0024310, _0024self__0024311);
		}
	}

	public float explosionRadius;

	public float explosionPower;

	public float explosionDamage;

	public float explosionTimeout;

	public bool destryObject;

	public AudioClip[] explosionSounds;

	private SaveTool stScript;

	public Explosion_002DAdvanced3()
	{
		explosionRadius = 5f;
		explosionPower = 10f;
		explosionDamage = 100f;
		explosionTimeout = 2f;
		destryObject = true;
	}

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
	}

	public virtual IEnumerator Start()
	{
		return new _0024Start_0024284(this).GetEnumerator();
	}

	public virtual IEnumerator ApplyForce(Rigidbody body)
	{
		return new _0024ApplyForce_0024306(body, this).GetEnumerator();
	}

	public virtual void PlaySounds()
	{
		if (Extensions.get_length((System.Array)explosionSounds) > 0)
		{
			GetComponent<AudioSource>().clip = explosionSounds[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)explosionSounds))];
			if (stScript.soundOn == 0)
			{
				GetComponent<AudioSource>().Play();
			}
		}
	}

	public virtual void Main()
	{
	}
}
