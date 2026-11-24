using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class Explosion_002DAdvanced2 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Start_0024256 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Vector3 _0024explosionPosition_0024257;

			internal Collider[] _0024objectsInRange_0024258;

			internal Collider _0024col_0024259;

			internal RaycastHit _0024hittt_0024260;

			internal bool _0024exposed_0024261;

			internal bool _0024exposed2_0024262;

			internal bool _0024exposed3_0024263;

			internal bool _0024exposed4_0024264;

			internal bool _0024exposed5_0024265;

			internal Vector3 _0024closestPoint_0024266;

			internal float _0024distance_0024267;

			internal float _0024hitPoints_0024268;

			internal Collider _0024hit_0024269;

			internal int _0024_002435_0024270;

			internal Collider[] _0024_002436_0024271;

			internal int _0024_002437_0024272;

			internal int _0024_002439_0024273;

			internal Collider[] _0024_002440_0024274;

			internal int _0024_002441_0024275;

			internal Explosion_002DAdvanced2 _0024self__0024276;

			public _0024(Explosion_002DAdvanced2 self_)
			{
				_0024self__0024276 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					_0024self__0024276.PlaySounds();
					_0024explosionPosition_0024257 = _0024self__0024276.transform.position;
					_0024objectsInRange_0024258 = Physics.OverlapSphere(_0024explosionPosition_0024257, _0024self__0024276.explosionRadius);
					_0024_002435_0024270 = 0;
					_0024_002436_0024271 = _0024objectsInRange_0024258;
					for (_0024_002437_0024272 = _0024_002436_0024271.Length; _0024_002435_0024270 < _0024_002437_0024272; _0024_002435_0024270++)
					{
						if (_0024_002436_0024271[_0024_002435_0024270] != null)
						{
							_0024hittt_0024260 = default(RaycastHit);
							_0024exposed_0024261 = false;
							_0024exposed2_0024262 = false;
							_0024exposed3_0024263 = false;
							_0024exposed4_0024264 = false;
							_0024exposed5_0024265 = false;
							if (Physics.Raycast(_0024explosionPosition_0024257, _0024_002436_0024271[_0024_002435_0024270].transform.position - _0024explosionPosition_0024257, out _0024hittt_0024260))
							{
								_0024exposed_0024261 = _0024hittt_0024260.transform.tag == "Enemy";
								_0024exposed2_0024262 = _0024hittt_0024260.transform.tag == "Player";
								_0024exposed3_0024263 = _0024hittt_0024260.transform.tag == "canBeUsed";
								_0024exposed4_0024264 = _0024hittt_0024260.transform.tag == "Wood";
								_0024exposed5_0024265 = _0024hittt_0024260.transform.tag == "Metal";
							}
							_0024closestPoint_0024266 = _0024_002436_0024271[_0024_002435_0024270].ClosestPointOnBounds(_0024explosionPosition_0024257);
							_0024distance_0024267 = Vector3.Distance(_0024closestPoint_0024266, _0024explosionPosition_0024257);
							_0024hitPoints_0024268 = 1f - Mathf.Clamp01(_0024distance_0024267 / _0024self__0024276.explosionRadius);
							_0024hitPoints_0024268 *= _0024self__0024276.explosionDamage;
							if (_0024exposed_0024261)
							{
								_0024_002436_0024271[_0024_002435_0024270].SendMessageUpwards("ApplyDamage", _0024hitPoints_0024268, SendMessageOptions.DontRequireReceiver);
								_0024_002436_0024271[_0024_002435_0024270].SendMessageUpwards("Exploasion", _0024hitPoints_0024268, SendMessageOptions.DontRequireReceiver);
							}
							if (_0024exposed2_0024262)
							{
								_0024_002436_0024271[_0024_002435_0024270].SendMessageUpwards("PlayerDamage", _0024hitPoints_0024268, SendMessageOptions.DontRequireReceiver);
							}
							if (_0024exposed3_0024263)
							{
								_0024_002436_0024271[_0024_002435_0024270].SendMessageUpwards("ApplyDamage", _0024hitPoints_0024268, SendMessageOptions.DontRequireReceiver);
							}
							if (_0024exposed4_0024264)
							{
								_0024_002436_0024271[_0024_002435_0024270].SendMessageUpwards("ApplyDamage", _0024hitPoints_0024268, SendMessageOptions.DontRequireReceiver);
							}
							if (_0024exposed5_0024265)
							{
								_0024_002436_0024271[_0024_002435_0024270].SendMessageUpwards("ApplyDamage", _0024hitPoints_0024268, SendMessageOptions.DontRequireReceiver);
							}
						}
					}
					_0024objectsInRange_0024258 = Physics.OverlapSphere(_0024explosionPosition_0024257, _0024self__0024276.explosionRadius);
					_0024_002439_0024273 = 0;
					_0024_002440_0024274 = _0024objectsInRange_0024258;
					for (_0024_002441_0024275 = _0024_002440_0024274.Length; _0024_002439_0024273 < _0024_002441_0024275; _0024_002439_0024273++)
					{
						if ((bool)_0024_002440_0024274[_0024_002439_0024273].GetComponent<Rigidbody>() && _0024_002440_0024274[_0024_002439_0024273].transform.tag != "Pause" && _0024_002440_0024274[_0024_002439_0024273].transform.tag != "Missile")
						{
							_0024_002440_0024274[_0024_002439_0024273].GetComponent<Rigidbody>().AddExplosionForce(_0024self__0024276.explosionPower, _0024explosionPosition_0024257, _0024self__0024276.explosionRadius, 3f);
						}
					}
					if ((bool)_0024self__0024276.GetComponent<ParticleEmitter>())
					{
						_0024self__0024276.GetComponent<ParticleEmitter>().emit = true;
						num = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_04cb;
				case 2:
					_0024self__0024276.GetComponent<ParticleEmitter>().emit = false;
					goto IL_04cb;
				case 3:
					UnityEngine.Object.Destroy(_0024self__0024276.gameObject);
					goto IL_04be;
				case 1:
					{
						num = 0;
						break;
					}
					IL_04cb:
					if ((bool)_0024self__0024276.GetComponent<AudioSource>() && Extensions.get_length((System.Array)_0024self__0024276.explosionSounds) > 0)
					{
						num = (Yield(3, new WaitForSeconds(_0024self__0024276.GetComponent<AudioSource>().clip.length)) ? 1 : 0);
						break;
					}
					if (_0024self__0024276.destryObject)
					{
						UnityEngine.Object.Destroy(_0024self__0024276.gameObject, _0024self__0024276.explosionTimeout);
					}
					goto IL_04be;
					IL_04be:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal Explosion_002DAdvanced2 _0024self__0024277;

		public _0024Start_0024256(Explosion_002DAdvanced2 self_)
		{
			_0024self__0024277 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024277);
		}
	}

	[Serializable]
	internal sealed class _0024ApplyForce_0024278 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Vector3 _0024direction_0024279;

			internal Rigidbody _0024body_0024280;

			internal Explosion_002DAdvanced2 _0024self__0024281;

			public _0024(Rigidbody body, Explosion_002DAdvanced2 self_)
			{
				_0024body_0024280 = body;
				_0024self__0024281 = self_;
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
					_0024direction_0024279 = _0024body_0024280.transform.position - _0024self__0024281.transform.position;
					_0024body_0024280.AddForceAtPosition(_0024direction_0024279.normalized, _0024self__0024281.transform.position);
					YieldDefault(1);
				}
				num = 0;
				goto IL_00a2;
				IL_00a2:
				return (byte)num != 0;
			}
		}

		internal Rigidbody _0024body_0024282;

		internal Explosion_002DAdvanced2 _0024self__0024283;

		public _0024ApplyForce_0024278(Rigidbody body, Explosion_002DAdvanced2 self_)
		{
			_0024body_0024282 = body;
			_0024self__0024283 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024body_0024282, _0024self__0024283);
		}
	}

	public float explosionRadius;

	public float explosionPower;

	public float explosionDamage;

	public float explosionTimeout;

	public bool destryObject;

	public AudioClip[] explosionSounds;

	private SaveTool stScript;

	public Explosion_002DAdvanced2()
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
		return new _0024Start_0024256(this).GetEnumerator();
	}

	public virtual IEnumerator ApplyForce(Rigidbody body)
	{
		return new _0024ApplyForce_0024278(body, this).GetEnumerator();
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
