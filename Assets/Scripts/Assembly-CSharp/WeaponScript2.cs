using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class WeaponScript2 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024FirstFireMode_0024683 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScript2 _0024self__0024684;

			public _0024(WeaponScript2 self_)
			{
				_0024self__0024684 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024684.canSwicthMode = false;
						_0024self__0024684.selected = false;
						_0024self__0024684.GetComponent<AudioSource>().clip = _0024self__0024684.switchModeSound;
						_0024self__0024684.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_00d8;
					}
				}
				else
				{
					_0024self__0024684.currentMode = _0024self__0024684.firstMode;
					_0024self__0024684.fireRate = _0024self__0024684.fireRateFirstMode;
					_0024self__0024684.selected = true;
					_0024self__0024684.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00d8;
				IL_00d8:
				return (byte)num != 0;
			}
		}

		internal WeaponScript2 _0024self__0024685;

		public _0024FirstFireMode_0024683(WeaponScript2 self_)
		{
			_0024self__0024685 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024685);
		}
	}

	[Serializable]
	internal sealed class _0024SecondFireMode_0024686 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScript2 _0024self__0024687;

			public _0024(WeaponScript2 self_)
			{
				_0024self__0024687 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024687.canSwicthMode = false;
						_0024self__0024687.selected = false;
						_0024self__0024687.GetComponent<AudioSource>().clip = _0024self__0024687.switchModeSound;
						_0024self__0024687.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_00d8;
					}
				}
				else
				{
					_0024self__0024687.currentMode = _0024self__0024687.secondMode;
					_0024self__0024687.fireRate = _0024self__0024687.fireRateSecondMode;
					_0024self__0024687.selected = true;
					_0024self__0024687.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00d8;
				IL_00d8:
				return (byte)num != 0;
			}
		}

		internal WeaponScript2 _0024self__0024688;

		public _0024SecondFireMode_0024686(WeaponScript2 self_)
		{
			_0024self__0024688 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024688);
		}
	}

	[Serializable]
	internal sealed class _0024fireBurst_0024689 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024shotCounter_0024690;

			internal WeaponScript2 _0024self__0024691;

			public _0024(WeaponScript2 self_)
			{
				_0024self__0024691 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				if (state == 2)
				{
					goto IL_00d5;
				}
				if (state != 1)
				{
					_0024shotCounter_0024690 = 0;
					if (!_0024self__0024691.reloading && !_0024self__0024691.bursting && _0024self__0024691.bulletsLeft > 0)
					{
						if (!(Time.time - _0024self__0024691.fireRate <= _0024self__0024691.nextFireTime))
						{
							_0024self__0024691.nextFireTime = Time.time - Time.deltaTime;
						}
						if (!(Time.time <= _0024self__0024691.nextFireTime))
						{
							goto IL_00d5;
						}
						goto IL_017e;
					}
					if (_0024self__0024691.bulletsLeft <= 0)
					{
						_0024self__0024691.StartCoroutine(_0024self__0024691.OutOfAmmo());
					}
				}
				goto IL_0177;
				IL_017e:
				_0024self__0024691.bursting = false;
				YieldDefault(1);
				goto IL_0177;
				IL_0197:
				int num;
				return (byte)num != 0;
				IL_00d5:
				if (_0024shotCounter_0024690 < _0024self__0024691.shotsPerBurst)
				{
					_0024self__0024691.bursting = true;
					_0024shotCounter_0024690++;
					if (_0024self__0024691.bulletsLeft > 0)
					{
						_0024self__0024691.StartCoroutine(_0024self__0024691.fireOneBullet());
					}
					num = (Yield(2, new WaitForSeconds(_0024self__0024691.burstTime)) ? 1 : 0);
					goto IL_0197;
				}
				_0024self__0024691.nextFireTime = Time.time + _0024self__0024691.fireRate;
				goto IL_017e;
				IL_0177:
				num = 0;
				goto IL_0197;
			}
		}

		internal WeaponScript2 _0024self__0024692;

		public _0024fireBurst_0024689(WeaponScript2 self_)
		{
			_0024self__0024692 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024692);
		}
	}

	[Serializable]
	internal sealed class _0024fireOneBullet_0024693 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Vector3 _0024direction_0024694;

			internal RaycastHit _0024hit_0024695;

			internal Vector3 _0024position_0024696;

			internal Vector3 _0024contact_0024697;

			internal Quaternion _0024rotation_0024698;

			internal GameObject _0024default1_0024699;

			internal GameObject _0024bulletHole_0024700;

			internal GameObject _0024woodHole_0024701;

			internal GameObject _0024metalHole_0024702;

			internal GameObject _0024dirtHole_0024703;

			internal GameObject _0024bloodHole_0024704;

			internal WeaponScript2 _0024self__0024705;

			public _0024(WeaponScript2 self_)
			{
				_0024self__0024705 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						if (!(_0024self__0024705.nextFireTime > Time.time) && !_0024self__0024705.draw)
						{
							_0024direction_0024694 = _0024self__0024705.gameObject.transform.TransformDirection(new Vector3(UnityEngine.Random.Range(-0.01f, 0.01f) * _0024self__0024705.triggerTime, UnityEngine.Random.Range(-0.01f, 0.01f) * _0024self__0024705.triggerTime, 1f));
							_0024hit_0024695 = default(RaycastHit);
							_0024position_0024696 = _0024self__0024705.transform.parent.position;
							if (Physics.Raycast(_0024position_0024696, _0024direction_0024694, out _0024hit_0024695, _0024self__0024705.range, _0024self__0024705.layerMask.value))
							{
								_0024contact_0024697 = _0024hit_0024695.point + _0024hit_0024695.normal * 0.015f;
								_0024rotation_0024698 = Quaternion.FromToRotation(Vector3.up, _0024hit_0024695.normal);
								if ((bool)_0024hit_0024695.rigidbody)
								{
									_0024hit_0024695.rigidbody.AddForceAtPosition(_0024self__0024705.force * _0024direction_0024694, _0024hit_0024695.point);
								}
								if (_0024hit_0024695.transform.tag == "Untagged")
								{
									_0024default1_0024699 = UnityEngine.Object.Instantiate(_0024self__0024705.untagged, _0024contact_0024697, _0024rotation_0024698);
									_0024hit_0024695.collider.SendMessageUpwards("ApplyDamage", _0024self__0024705.damage, SendMessageOptions.DontRequireReceiver);
									_0024default1_0024699.transform.parent = _0024hit_0024695.transform;
								}
								if (_0024hit_0024695.transform.tag == "Concrete")
								{
									_0024bulletHole_0024700 = UnityEngine.Object.Instantiate(_0024self__0024705.Concrete, _0024contact_0024697, _0024rotation_0024698);
									_0024hit_0024695.collider.SendMessageUpwards("ApplyDamage", _0024self__0024705.damage, SendMessageOptions.DontRequireReceiver);
									_0024bulletHole_0024700.transform.parent = _0024hit_0024695.transform;
								}
								if (_0024hit_0024695.transform.tag == "Wood")
								{
									_0024woodHole_0024701 = UnityEngine.Object.Instantiate(_0024self__0024705.Wood, _0024contact_0024697, _0024rotation_0024698);
									_0024hit_0024695.collider.SendMessageUpwards("ApplyDamage", _0024self__0024705.damage, SendMessageOptions.DontRequireReceiver);
									_0024woodHole_0024701.transform.parent = _0024hit_0024695.transform;
								}
								if (_0024hit_0024695.transform.tag == "Metal")
								{
									_0024metalHole_0024702 = UnityEngine.Object.Instantiate(_0024self__0024705.Metal, _0024contact_0024697, _0024rotation_0024698);
									_0024hit_0024695.collider.SendMessageUpwards("ApplyDamage", _0024self__0024705.damage, SendMessageOptions.DontRequireReceiver);
									_0024metalHole_0024702.transform.parent = _0024hit_0024695.transform;
								}
								if (_0024hit_0024695.transform.tag == "Dirt")
								{
									_0024dirtHole_0024703 = UnityEngine.Object.Instantiate(_0024self__0024705.Dirt, _0024contact_0024697, _0024rotation_0024698);
									_0024hit_0024695.collider.SendMessageUpwards("ApplyDamage", _0024self__0024705.damage, SendMessageOptions.DontRequireReceiver);
									_0024dirtHole_0024703.transform.parent = _0024hit_0024695.transform;
								}
								if (_0024hit_0024695.transform.tag == "canBeUsed")
								{
									_0024hit_0024695.collider.SendMessageUpwards("ApplyDamage", _0024self__0024705.damage, SendMessageOptions.DontRequireReceiver);
								}
								if (_0024hit_0024695.transform.tag == "Enemy")
								{
									_0024hit_0024695.collider.SendMessageUpwards("ApplyDamage", _0024self__0024705.damage, SendMessageOptions.DontRequireReceiver);
									num = (Yield(2, new WaitForSeconds(0.01f)) ? 1 : 0);
									goto IL_05dd;
								}
							}
							goto IL_0581;
						}
						if (_0024self__0024705.bulletsLeft <= 0)
						{
							_0024self__0024705.StartCoroutine(_0024self__0024705.OutOfAmmo());
						}
					}
					goto IL_057a;
				}
				_0024bloodHole_0024704 = UnityEngine.Object.Instantiate(_0024self__0024705.Blood, _0024contact_0024697, _0024rotation_0024698);
				if (Physics.Raycast(_0024position_0024696, _0024direction_0024694, out _0024hit_0024695, _0024self__0024705.range, _0024self__0024705.layerMask.value) && (bool)_0024hit_0024695.rigidbody)
				{
					_0024hit_0024695.rigidbody.AddForceAtPosition(_0024self__0024705.force * _0024direction_0024694, _0024hit_0024695.point);
				}
				goto IL_0581;
				IL_0581:
				_0024self__0024705.PlayAudioClip(_0024self__0024705.soundFire, _0024self__0024705.transform.position, 0.7f);
				_0024self__0024705.m_LastFrameShot = Time.frameCount;
				if (!_0024self__0024705.NoLimits)
				{
					_0024self__0024705.bulletsLeft--;
				}
				YieldDefault(1);
				goto IL_057a;
				IL_057a:
				num = 0;
				goto IL_05dd;
				IL_05dd:
				return (byte)num != 0;
			}
		}

		internal WeaponScript2 _0024self__0024706;

		public _0024fireOneBullet_0024693(WeaponScript2 self_)
		{
			_0024self__0024706 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024706);
		}
	}

	[Serializable]
	internal sealed class _0024OutOfAmmo_0024707 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScript2 _0024self__0024708;

			public _0024(WeaponScript2 self_)
			{
				_0024self__0024708 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1 && !_0024self__0024708.reloading && !_0024self__0024708.playing)
					{
						_0024self__0024708.playing = true;
						_0024self__0024708.PlayAudioClip(_0024self__0024708.soundEmpty, _0024self__0024708.transform.position, 0.7f);
						num = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
						goto IL_00ba;
					}
				}
				else
				{
					_0024self__0024708.playing = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00ba;
				IL_00ba:
				return (byte)num != 0;
			}
		}

		internal WeaponScript2 _0024self__0024709;

		public _0024OutOfAmmo_0024707(WeaponScript2 self_)
		{
			_0024self__0024709 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024709);
		}
	}

	[Serializable]
	internal sealed class _0024ReloadLauncher_0024710 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScript2 _0024self__0024711;

			public _0024(WeaponScript2 self_)
			{
				_0024self__0024711 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024711.projectiles > 0)
					{
						_0024self__0024711.launcjerReload = true;
						_0024self__0024711.canSwicthMode = false;
						_0024self__0024711.StartCoroutine(_0024self__0024711.DisableProjectileRenderer());
						num = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					if (_0024self__0024711.rocket != null && _0024self__0024711.projectiles == 0)
					{
						_0024self__0024711.rocket.GetComponent<Renderer>().enabled = false;
					}
					goto IL_012c;
				case 2:
					_0024self__0024711.GetComponent<AudioSource>().PlayOneShot(_0024self__0024711.soundReloadLauncher);
					num = (Yield(3, new WaitForSeconds(_0024self__0024711.launcherReloadTime)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024711.canSwicthMode = true;
					_0024self__0024711.launcjerReload = false;
					goto IL_012c;
				case 1:
					{
						num = 0;
						break;
					}
					IL_012c:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal WeaponScript2 _0024self__0024712;

		public _0024ReloadLauncher_0024710(WeaponScript2 self_)
		{
			_0024self__0024712 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024712);
		}
	}

	[Serializable]
	internal sealed class _0024DisableProjectileRenderer_0024713 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScript2 _0024self__0024714;

			public _0024(WeaponScript2 self_)
			{
				_0024self__0024714 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						if (_0024self__0024714.rocket != null)
						{
							_0024self__0024714.rocket.GetComponent<Renderer>().enabled = false;
						}
						num = (Yield(2, new WaitForSeconds(_0024self__0024714.launcherReloadTime / 1.5f)) ? 1 : 0);
						goto IL_00b5;
					}
				}
				else
				{
					if (_0024self__0024714.rocket != null)
					{
						_0024self__0024714.rocket.GetComponent<Renderer>().enabled = true;
					}
					YieldDefault(1);
				}
				num = 0;
				goto IL_00b5;
				IL_00b5:
				return (byte)num != 0;
			}
		}

		internal WeaponScript2 _0024self__0024715;

		public _0024DisableProjectileRenderer_0024713(WeaponScript2 self_)
		{
			_0024self__0024715 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024715);
		}
	}

	[Serializable]
	internal sealed class _0024Reload_0024716 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024bullet_0024717;

			internal WeaponScript2 _0024self__0024718;

			public _0024(WeaponScript2 self_)
			{
				_0024self__0024718 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024718.reloading)
					{
						goto case 1;
					}
					if (_0024self__0024718.ammoMode == Ammo.Magazines)
					{
						_0024self__0024718.reloading = true;
						_0024self__0024718.canSwicthMode = false;
						if (_0024self__0024718.magazines > 0 && _0024self__0024718.bulletsLeft != _0024self__0024718.bulletsPerMag)
						{
							_0024self__0024718.GetComponent<AudioSource>().PlayOneShot(_0024self__0024718.soundReload);
							num = (Yield(2, new WaitForSeconds(_0024self__0024718.reloadTime)) ? 1 : 0);
							break;
						}
						goto IL_01f6;
					}
					goto IL_021f;
				case 2:
					_0024self__0024718.magazines--;
					_0024self__0024718.bulletsLeft = _0024self__0024718.bulletsPerMag;
					goto IL_01f6;
				case 3:
					_0024self__0024718.magazines -= _0024self__0024718.bulletsPerMag - _0024self__0024718.bulletsLeft;
					_0024self__0024718.bulletsLeft = _0024self__0024718.bulletsPerMag;
					_0024self__0024718.canSwicthMode = true;
					_0024self__0024718.reloading = false;
					goto case 1;
				case 4:
					_0024bullet_0024717 = Mathf.Clamp(_0024self__0024718.bulletsPerMag, _0024self__0024718.magazines, _0024self__0024718.bulletsLeft + _0024self__0024718.magazines);
					_0024self__0024718.magazines -= _0024bullet_0024717 - _0024self__0024718.bulletsLeft;
					_0024self__0024718.bulletsLeft = _0024bullet_0024717;
					_0024self__0024718.canSwicthMode = true;
					_0024self__0024718.reloading = false;
					goto case 1;
				case 1:
					{
						num = 0;
						break;
					}
					IL_01f6:
					_0024self__0024718.reloading = false;
					_0024self__0024718.canSwicthMode = true;
					_0024self__0024718.isFiring = false;
					goto IL_021f;
					IL_021f:
					if (_0024self__0024718.ammoMode == Ammo.Bullets && _0024self__0024718.magazines > 0 && _0024self__0024718.bulletsLeft != _0024self__0024718.bulletsPerMag)
					{
						if (_0024self__0024718.magazines > _0024self__0024718.bulletsPerMag)
						{
							_0024self__0024718.canSwicthMode = false;
							_0024self__0024718.reloading = true;
							_0024self__0024718.GetComponent<AudioSource>().PlayOneShot(_0024self__0024718.soundReload);
							num = (Yield(3, new WaitForSeconds(_0024self__0024718.reloadTime)) ? 1 : 0);
						}
						else
						{
							_0024self__0024718.canSwicthMode = false;
							_0024self__0024718.reloading = true;
							_0024self__0024718.GetComponent<AudioSource>().PlayOneShot(_0024self__0024718.soundReload);
							num = (Yield(4, new WaitForSeconds(_0024self__0024718.reloadTime)) ? 1 : 0);
						}
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal WeaponScript2 _0024self__0024719;

		public _0024Reload_0024716(WeaponScript2 self_)
		{
			_0024self__0024719 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024719);
		}
	}

	[Serializable]
	internal sealed class _0024DrawWeapon_0024720 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScript2 _0024self__0024721;

			public _0024(WeaponScript2 self_)
			{
				_0024self__0024721 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024721.draw = true;
						_0024self__0024721.canSwicthMode = false;
						_0024self__0024721.GetComponent<AudioSource>().clip = _0024self__0024721.soundDraw;
						_0024self__0024721.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024721.drawTime)) ? 1 : 0);
						goto IL_00ca;
					}
				}
				else
				{
					_0024self__0024721.draw = false;
					_0024self__0024721.reloading = false;
					_0024self__0024721.canSwicthMode = true;
					_0024self__0024721.selected = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00ca;
				IL_00ca:
				return (byte)num != 0;
			}
		}

		internal WeaponScript2 _0024self__0024722;

		public _0024DrawWeapon_0024720(WeaponScript2 self_)
		{
			_0024self__0024722 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024722);
		}
	}

	public bool controlsEnabled;

	public fireMode currentMode;

	public fireMode firstMode;

	public fireMode secondMode;

	public Ammo ammoMode;

	public bool canReloadLauncher;

	public AudioClip soundDraw;

	public AudioClip soundFire;

	public AudioClip soundReload;

	public AudioClip soundEmpty;

	public AudioClip switchModeSound;

	public GameObject weaponAnim;

	public GameObject Concrete;

	public GameObject Wood;

	public GameObject Metal;

	public GameObject Dirt;

	public GameObject Blood;

	public GameObject untagged;

	public LayerMask layerMask;

	public Renderer muzzleFlash;

	public Light muzzleLight;

	public int damage;

	public int bulletsPerMag;

	public int magazines;

	private float fireRate;

	public float fireRateFirstMode;

	public float fireRateSecondMode;

	public float reloadTime;

	public float reloadAnimSpeed;

	public float drawTime;

	public float range;

	public float force;

	private float baseInaccuracy;

	public float baseInaccuracyAIM;

	public float baseInaccuracyHIP;

	public float inaccuracyIncreaseOverTime;

	public float inaccuracyDecreaseOverTime;

	private float maximumInaccuracy;

	public float maxInaccuracyHIP;

	public float maxInaccuracyAIM;

	private float triggerTime;

	public Vector3 hipPosition;

	public Vector3 aimPosition;

	private bool aiming;

	private Quaternion startLocalRotation;

	private Vector3 curVect;

	public float aimSpeed;

	public float zoomSpeed;

	public int FOV;

	public int bulletsLeft;

	private int m_LastFrameShot;

	private float nextFireTime;

	[HideInInspector]
	public bool reloading;

	private bool draw;

	private GameObject weaponCamera;

	private GameObject mainCamera;

	private bool playing;

	[HideInInspector]
	public bool selected;

	private GameObject player;

	private bool isFiring;

	private bool bursting;

	public int shotsPerBurst;

	public float burstTime;

	public GUISkin mySkin;

	public Rigidbody projectilePrefab;

	public float projectileSpeed;

	public int projectiles;

	public GameObject launchPosition;

	public GameObject fireLauncherAnimGO;

	public AudioClip soundReloadLauncher;

	private bool launcjerReload;

	public float launcherReloadTime;

	public string reloadlauncher;

	private GameObject rocket;

	public Transform kickGO;

	public float kickUpside;

	public float kickSideways;

	public Texture2D crosshairFirstModeHorizontal;

	public Texture2D crosshairFirstModeVertical;

	public Texture2D crosshairSecondMode;

	private float adjustMaxCroshairSize;

	private bool canSwicthMode;

	public SpriteText txt;

	public bool NoLimits { get { return PreviewLabs.PlayerPrefs.GetInt("w5") == 1; } }

	public WeaponScript2()
	{
		currentMode = fireMode.semi;
		firstMode = fireMode.semi;
		secondMode = fireMode.launcher;
		ammoMode = Ammo.Magazines;
		damage = 50;
		bulletsPerMag = 50;
		magazines = 5;
		fireRate = 0.1f;
		fireRateFirstMode = 0.1f;
		fireRateSecondMode = 0.1f;
		reloadTime = 3f;
		reloadAnimSpeed = 1.2f;
		drawTime = 1.5f;
		range = 250f;
		force = 200f;
		baseInaccuracyAIM = 0.005f;
		baseInaccuracyHIP = 1.5f;
		inaccuracyIncreaseOverTime = 0.2f;
		inaccuracyDecreaseOverTime = 0.5f;
		maxInaccuracyHIP = 5f;
		maxInaccuracyAIM = 1f;
		triggerTime = 0.05f;
		aimSpeed = 0.25f;
		zoomSpeed = 0.5f;
		FOV = 40;
		m_LastFrameShot = -10;
		shotsPerBurst = 3;
		burstTime = 0.07f;
		projectileSpeed = 30f;
		projectiles = 20;
		launcherReloadTime = 2f;
		reloadlauncher = "reloadlauncher";
		kickUpside = 0.5f;
		kickSideways = 0.5f;
		adjustMaxCroshairSize = 6f;
		canSwicthMode = true;
	}

	public virtual void Start()
{
    startLocalRotation = base.transform.localRotation;
    weaponCamera = GameObject.Find("WeaponCamera");
    mainCamera = GameObject.Find("MainCamera");
    player = GameObject.Find("Player");
    muzzleFlash.enabled = false;
    muzzleLight.enabled = false;
    bulletsLeft = bulletsPerMag;
    currentMode = firstMode;
    fireRate = fireRateFirstMode;
    aiming = false;
    if (firstMode == fireMode.launcher)
    {
        rocket = GameObject.Find("RPGrocket2");
    }
    if (ammoMode == Ammo.Bullets)
    {
        magazines *= bulletsPerMag;
    }
}

	public virtual void Update()
	{
		if (!controlsEnabled)
		{
			return;
		}
		if (txt != null)
		{
			if (firstMode == fireMode.launcher)
			{
				txt.Text = string.Empty + (NoLimits ? "inf" : projectiles.ToString());
			}
			else
			{
				txt.Text = "BULLETS:" + (NoLimits ? "inf" : bulletsLeft.ToString());
			}
		}
		EZButtoncs eZButtoncs = null;
		GameObject ezController = GameObject.Find("EZButtonController");
		if (ezController != null)
		{
			eZButtoncs = (EZButtoncs)ezController.GetComponent("EZButtoncs");
		}
		if (selected && eZButtoncs != null)
		{
			if (txt != null)
			{
				txt.Hide(false);
			}
			if (eZButtoncs.btpress)
			{
				if (currentMode == fireMode.semi)
				{
					fireSemi();
				}
				if (currentMode == fireMode.launcher)
				{
					fireLauncher();
				}
				if (currentMode == fireMode.burst)
				{
					StartCoroutine(fireBurst());
				}
				if (bulletsLeft > 0)
				{
					isFiring = true;
				}
			}
			if (eZButtoncs.btactive && currentMode == fireMode.auto)
			{
				fireSemi();
				if (bulletsLeft > 0)
				{
					isFiring = true;
				}
			}
			// TODO: Multiplayer reload
			// if (Input.GetButtonDown("Reload") || Input.GetKeyDown(KeyCode.R))
			// {
			// 	StartCoroutine(Reload());
			// }
		}
		if (Input.GetButton("Fire2") && !Input.GetButton("Run") && !reloading)
		{
			if (!aiming)
			{
				aiming = true;
				curVect = aimPosition - base.transform.localPosition;
			}
			if (base.transform.localPosition != aimPosition && aiming)
			{
				if (!(Mathf.Abs(Vector3.Distance(base.transform.localPosition, aimPosition)) >= curVect.magnitude / aimSpeed * Time.deltaTime))
				{
					base.transform.localPosition = aimPosition;
				}
				else
				{
					base.transform.localPosition += curVect / aimSpeed * Time.deltaTime;
				}
			}
		}
		else
		{
			if (aiming)
			{
				aiming = false;
				curVect = hipPosition - base.transform.localPosition;
			}
			if (!(Mathf.Abs(Vector3.Distance(base.transform.localPosition, hipPosition)) >= curVect.magnitude / aimSpeed * Time.deltaTime))
			{
				base.transform.localPosition = hipPosition;
			}
			else
			{
				base.transform.localPosition += curVect / aimSpeed * Time.deltaTime;
			}
		}
		if (aiming)
		{
			maximumInaccuracy = maxInaccuracyAIM;
			baseInaccuracy = baseInaccuracyAIM;
			mainCamera.GetComponent<Camera>().fieldOfView = mainCamera.GetComponent<Camera>().fieldOfView - (float)FOV * Time.deltaTime / zoomSpeed;
			if (!(mainCamera.GetComponent<Camera>().fieldOfView >= (float)FOV))
			{
				mainCamera.GetComponent<Camera>().fieldOfView = FOV;
			}
			weaponCamera.GetComponent<Camera>().fieldOfView = weaponCamera.GetComponent<Camera>().fieldOfView - 40f * Time.deltaTime / zoomSpeed;
			if (!(weaponCamera.GetComponent<Camera>().fieldOfView >= 40f))
			{
				weaponCamera.GetComponent<Camera>().fieldOfView = 40f;
			}
		}
		else
		{
			maximumInaccuracy = maxInaccuracyHIP;
			baseInaccuracy = baseInaccuracyHIP;
			mainCamera.GetComponent<Camera>().fieldOfView = mainCamera.GetComponent<Camera>().fieldOfView + 60f * Time.deltaTime / 0.5f;
			if (!(mainCamera.GetComponent<Camera>().fieldOfView <= 60f))
			{
				mainCamera.GetComponent<Camera>().fieldOfView = 60f;
			}
			weaponCamera.GetComponent<Camera>().fieldOfView = weaponCamera.GetComponent<Camera>().fieldOfView + 50f * Time.deltaTime / 0.5f;
			if (!(weaponCamera.GetComponent<Camera>().fieldOfView <= 50f))
			{
				weaponCamera.GetComponent<Camera>().fieldOfView = 50f;
			}
		}
		if (!(player.GetComponent<Rigidbody>().velocity.magnitude <= 3f))
		{
			triggerTime += inaccuracyDecreaseOverTime;
		}
		if (isFiring)
		{
			triggerTime += inaccuracyIncreaseOverTime;
		}
		else if (!(player.GetComponent<Rigidbody>().velocity.magnitude >= 3f))
		{
			triggerTime -= inaccuracyDecreaseOverTime;
		}
		if (!(triggerTime < maximumInaccuracy))
		{
			triggerTime = maximumInaccuracy;
		}
		if (!(triggerTime > baseInaccuracy))
		{
			triggerTime = baseInaccuracy;
		}
		if (!(nextFireTime <= Time.time))
		{
			isFiring = false;
		}
		if (Input.GetButtonDown("switchFireMode") && secondMode != fireMode.none && canSwicthMode)
		{
			if (currentMode != firstMode)
			{
				StartCoroutine(FirstFireMode());
			}
			else
			{
				StartCoroutine(SecondFireMode());
			}
		}
	}

	public virtual void LateUpdate()
	{
		if (m_LastFrameShot == Time.frameCount)
		{
			muzzleFlash.transform.localRotation = Quaternion.AngleAxis(UnityEngine.Random.value * 360f, Vector3.forward);
			muzzleFlash.enabled = true;
			muzzleLight.enabled = true;
		}
		else
		{
			muzzleFlash.enabled = false;
			muzzleLight.enabled = false;
		}
	}

	public virtual void OnGUI()
	{
		if (!selected)
		{
			return;
		}
		GUI.skin = mySkin;
		GUIStyle gUIStyle = mySkin.customStyles[0];
		if (ammoMode != Ammo.Magazines || (firstMode != fireMode.none && firstMode != fireMode.launcher) || secondMode == fireMode.none || secondMode != fireMode.launcher)
		{
		}
		if (ammoMode != Ammo.Bullets || (firstMode != fireMode.none && firstMode != fireMode.launcher) || secondMode == fireMode.none || secondMode != fireMode.launcher)
		{
		}
		if (firstMode != fireMode.none || secondMode != fireMode.none)
		{
		}
		if (secondMode == fireMode.launcher || firstMode == fireMode.launcher)
		{
		}
	}

	public virtual IEnumerator FirstFireMode()
	{
		return new _0024FirstFireMode_0024683(this).GetEnumerator();
	}

	public virtual IEnumerator SecondFireMode()
	{
		return new _0024SecondFireMode_0024686(this).GetEnumerator();
	}

	public virtual void fireSemi()
	{
		if (reloading || (bulletsLeft <= 0 && !NoLimits))
		{
			if (bulletsLeft == 0 && !NoLimits)
			{
				StartCoroutine(OutOfAmmo());
			}
			return;
		}
		if (!(Time.time - fireRate <= nextFireTime))
		{
			nextFireTime = Time.time - Time.deltaTime;
		}
		while (nextFireTime < Time.time)
		{
			StartCoroutine(fireOneBullet());
			nextFireTime = Time.time + fireRate;
		}
	}

	public virtual void fireLauncher()
	{
		if (reloading || (projectiles <= 0 && !NoLimits))
		{
			if (projectiles == 0 && !NoLimits)
			{
				StartCoroutine(OutOfAmmo());
			}
			return;
		}
		if (!(Time.time - fireRate <= nextFireTime))
		{
			nextFireTime = Time.time - Time.deltaTime;
		}
		while (nextFireTime < Time.time)
		{
			fireProjectile();
			nextFireTime = Time.time + fireRate;
		}
	}

	public virtual IEnumerator fireBurst()
	{
		return new _0024fireBurst_0024689(this).GetEnumerator();
	}

private Camera GetMainCamera()
{
    if (Camera.main != null && Camera.main.gameObject.activeInHierarchy)
        return Camera.main;
    foreach (Camera c in FindObjectsOfType<Camera>())
    {
        if (c == null || !c.gameObject.activeInHierarchy) continue;
        string n = c.name.ToLower();
        if (!n.Contains("weapon") && !n.Contains("ui") && !n.Contains("canvas"))
            return c;
    }
    return null;
}


	public virtual IEnumerator fireOneBullet()
{
    if (nextFireTime > Time.time || draw) {
        if (bulletsLeft <= 0 && !NoLimits) StartCoroutine(OutOfAmmo());
        yield break;
    }
    Camera cam = GetMainCamera();
    if (cam == null) yield break;
    Ray aimRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
    Vector3 targetPoint = Physics.Raycast(aimRay, out RaycastHit aimHit, range, layerMask.value) ? aimHit.point : aimRay.GetPoint(100f);
    Transform muzzle = transform.Find("muzzle_flash");
    if (muzzle == null) muzzle = transform.Find("muzzleFlash");
    if (muzzle == null) {
        foreach(Transform t in GetComponentsInChildren<Transform>(true)) {
            if (t.name == "muzzle_flash" || t.name == "muzzleFlash") { muzzle = t; break; }
        }
    }
    Vector3 barrelPos = muzzle != null ? muzzle.position : cam.transform.position + cam.transform.right * 0.16f - cam.transform.up * 0.14f + cam.transform.forward * 0.45f;
    Vector3 spread = new Vector3(
        UnityEngine.Random.Range(-0.01f, 0.01f) * triggerTime,
        UnityEngine.Random.Range(-0.01f, 0.01f) * triggerTime, 0f);
    Vector3 dirFromBarrel = (targetPoint - barrelPos).normalized;
    dirFromBarrel = (dirFromBarrel + cam.transform.right * spread.x + cam.transform.up * spread.y).normalized;
    Vector3 position = barrelPos;
    Vector3 contact = Vector3.zero;
    Quaternion rotation = Quaternion.identity;
    bool enemyHit = false;
    RaycastHit hit;
    if (Physics.Raycast(position, dirFromBarrel, out hit, range, layerMask.value))
    {
        contact = hit.point + hit.normal * 0.015f;
        rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
        if (hit.rigidbody != null)
            hit.rigidbody.AddForceAtPosition(force * dirFromBarrel, hit.point);
        string tag = hit.transform.tag;
        GameObject decal = null;
        if (tag == "Untagged") decal = untagged;
        else if (tag == "Concrete") decal = Concrete;
        else if (tag == "Wood") decal = Wood;
        else if (tag == "Metal") decal = Metal;
        else if (tag == "Dirt") decal = Dirt;
        if (decal != null) {
            GameObject hole = UnityEngine.Object.Instantiate(decal, contact, rotation);
            if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
            hole.transform.parent = hit.transform;
        }
        else if (tag == "canBeUsed") {
            if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
        }
        else if (tag == "Enemy") {
            if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
            enemyHit = true;
        }
    }
    if (enemyHit) {
        yield return new WaitForSeconds(0.01f);
        if (Blood != null) UnityEngine.Object.Instantiate(Blood, contact, rotation);
        RaycastHit hit2;
        if (Physics.Raycast(position, dirFromBarrel, out hit2, range, layerMask.value) && hit2.rigidbody != null)
            hit2.rigidbody.AddForceAtPosition(force * dirFromBarrel, hit2.point);
    }
    PlayAudioClip(soundFire, transform.position, 0.7f);
    m_LastFrameShot = Time.frameCount;
    if (!NoLimits) {
        bulletsLeft--;
    }
    KickBack();
}

	public virtual AudioSource PlayAudioClip(AudioClip clip, Vector3 position, float volume)
	{
		GameObject gameObject = new GameObject("One shot audio");
		gameObject.transform.position = position;
		AudioSource audioSource = (AudioSource)gameObject.AddComponent(typeof(AudioSource));
		audioSource.clip = clip;
		audioSource.volume = volume;
		audioSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
		audioSource.Play();
		UnityEngine.Object.Destroy(gameObject, clip.length);
		return audioSource;
	}

	public virtual void fireProjectile()
{
    if ((projectiles >= 1 || NoLimits) && !draw && !launcjerReload)
    {
        Camera cam = GetMainCamera();
        if (cam == null) return;
        Ray aimRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 targetPoint = Physics.Raycast(aimRay, out RaycastHit aimHit, range, layerMask.value) ? aimHit.point : aimRay.GetPoint(100f);
        Transform muzzle = launchPosition != null ? launchPosition.transform : transform.Find("muzzle_flash");
        if (muzzle == null) muzzle = transform.Find("muzzleFlash");
        Vector3 barrelPos = muzzle != null ? muzzle.position : cam.transform.position + cam.transform.right * 0.16f - cam.transform.up * 0.14f + cam.transform.forward * 0.45f;
        Vector3 dirFromBarrel = (targetPoint - barrelPos).normalized;
        Rigidbody rigidbody = UnityEngine.Object.Instantiate(projectilePrefab, barrelPos, Quaternion.LookRotation(dirFromBarrel));
        rigidbody.velocity = dirFromBarrel * projectileSpeed;
        if (player != null)
        {
            Physics.IgnoreCollision(rigidbody.GetComponent<Collider>(), player.transform.root.GetComponent<Collider>());
        }
        if (!NoLimits)
        {
            projectiles--;
        }
        if (canReloadLauncher)
        {
            StartCoroutine(ReloadLauncher());
        }
    }
}

	public virtual IEnumerator OutOfAmmo()
	{
		if (NoLimits)
		{
			yield break;
		}
		IEnumerator outRoutine = new _0024OutOfAmmo_0024707(this).GetEnumerator();
		while (outRoutine.MoveNext())
		{
			yield return outRoutine.Current;
		}
	}

	public virtual IEnumerator ReloadLauncher()
	{
		if (NoLimits)
		{
			yield break;
		}
		IEnumerator launcherRoutine = new _0024ReloadLauncher_0024710(this).GetEnumerator();
		while (launcherRoutine.MoveNext())
		{
			yield return launcherRoutine.Current;
		}
	}

	public virtual IEnumerator DisableProjectileRenderer()
	{
		return new _0024DisableProjectileRenderer_0024713(this).GetEnumerator();
	}

	public virtual void EnableProjectileRenderer()
	{
		if (rocket != null)
		{
			rocket.GetComponent<Renderer>().enabled = NoLimits || projectiles > 0;
		}
	}

	public virtual IEnumerator Reload()
	{
		if (NoLimits)
		{
			yield break;
		}
		IEnumerator reloadRoutine = new _0024Reload_0024716(this).GetEnumerator();
		while (reloadRoutine.MoveNext())
		{
			yield return reloadRoutine.Current;
		}
	}

	public virtual void KickBack()
{
    kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
    if (mainCamera != null) {
        Camera cam = mainCamera.GetComponent<Camera>();
        if (cam != null) {
            Vector3 currentRot = cam.transform.localEulerAngles;
            float pitchChange = -kickUpside * 0.3f;
            float yawChange = UnityEngine.Random.Range(-kickSideways, kickSideways) * 0.3f;
            cam.transform.localEulerAngles = new Vector3(currentRot.x + pitchChange, currentRot.y + yawChange, currentRot.z);
        }
    }
}

	public virtual IEnumerator DrawWeapon()
	{
		return new _0024DrawWeapon_0024720(this).GetEnumerator();
	}

	public virtual void OnDisable()
	{
		StopAllCoroutines();
		ResetWeaponState();
	}

	private void ResetWeaponState()
	{
		selected = false;
		reloading = false;
		draw = false;
		playing = false;
		bursting = false;
		isFiring = false;
		aiming = false;
		launcjerReload = false;
		canSwicthMode = true;
		nextFireTime = 0f;
		base.transform.localPosition = hipPosition;
		base.transform.localRotation = startLocalRotation;
	}

	public virtual void Deselect()
	{
		selected = false;
		StopAllCoroutines();
		ResetWeaponState();
		if (mainCamera != null)
		{
			mainCamera.GetComponent<Camera>().fieldOfView = 60f;
		}
		if (weaponCamera != null)
		{
			weaponCamera.GetComponent<Camera>().fieldOfView = 50f;
		}
		base.transform.localPosition = hipPosition;
		if (firstMode == fireMode.launcher && rocket != null)
		{
			if (projectiles > 0 || NoLimits)
			{
				rocket.GetComponent<Renderer>().enabled = true;
				launcjerReload = false;
			}
			else
			{
				rocket.GetComponent<Renderer>().enabled = false;
			}
		}
	}

	public virtual void Main()
	{
	}
}
