using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class WeaponScriptNEW1 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024FirstFireMode_0024763 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW1 _0024self__0024764;

			public _0024(WeaponScriptNEW1 self_)
			{
				_0024self__0024764 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024764.canSwicthMode = false;
						_0024self__0024764.selected = false;
						_0024self__0024764.weaponAnim.GetComponent<Animation>().Rewind("SwitchAnim");
						_0024self__0024764.weaponAnim.GetComponent<Animation>().Play("SwitchAnim");
						_0024self__0024764.GetComponent<AudioSource>().clip = _0024self__0024764.switchModeSound;
						_0024self__0024764.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_010d;
					}
				}
				else
				{
					_0024self__0024764.currentMode = _0024self__0024764.firstMode;
					_0024self__0024764.fireRate = _0024self__0024764.fireRateFirstMode;
					_0024self__0024764.selected = true;
					_0024self__0024764.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_010d;
				IL_010d:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW1 _0024self__0024765;

		public _0024FirstFireMode_0024763(WeaponScriptNEW1 self_)
		{
			_0024self__0024765 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024765);
		}
	}

	[Serializable]
	internal sealed class _0024SecondFireMode_0024766 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW1 _0024self__0024767;

			public _0024(WeaponScriptNEW1 self_)
			{
				_0024self__0024767 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024767.canSwicthMode = false;
						_0024self__0024767.selected = false;
						_0024self__0024767.GetComponent<AudioSource>().clip = _0024self__0024767.switchModeSound;
						_0024self__0024767.GetComponent<AudioSource>().Play();
						_0024self__0024767.weaponAnim.GetComponent<Animation>().Play("SwitchAnim");
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_00f3;
					}
				}
				else
				{
					_0024self__0024767.currentMode = _0024self__0024767.secondMode;
					_0024self__0024767.fireRate = _0024self__0024767.fireRateSecondMode;
					_0024self__0024767.selected = true;
					_0024self__0024767.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00f3;
				IL_00f3:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW1 _0024self__0024768;

		public _0024SecondFireMode_0024766(WeaponScriptNEW1 self_)
		{
			_0024self__0024768 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024768);
		}
	}

	[Serializable]
	internal sealed class _0024fireBurst_0024769 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024shotCounter_0024770;

			internal WeaponScriptNEW1 _0024self__0024771;

			public _0024(WeaponScriptNEW1 self_)
			{
				_0024self__0024771 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				if (state == 2)
				{
					goto IL_00df;
				}
				if (state != 1)
				{
					_0024shotCounter_0024770 = 0;
					if (!_0024self__0024771.reloading && !_0024self__0024771.bursting && _0024self__0024771.item.a2 > 0)
					{
						if (!(Time.time - _0024self__0024771.fireRate <= _0024self__0024771.nextFireTime))
						{
							_0024self__0024771.nextFireTime = Time.time - Time.deltaTime;
						}
						if (!(Time.time <= _0024self__0024771.nextFireTime))
						{
							goto IL_00df;
						}
						goto IL_018d;
					}
					if (_0024self__0024771.item.a2 <= 0)
					{
						_0024self__0024771.StartCoroutine(_0024self__0024771.OutOfAmmo());
					}
				}
				goto IL_0186;
				IL_018d:
				_0024self__0024771.bursting = false;
				YieldDefault(1);
				goto IL_0186;
				IL_01a6:
				int num;
				return (byte)num != 0;
				IL_00df:
				if (_0024shotCounter_0024770 < _0024self__0024771.shotsPerBurst)
				{
					_0024self__0024771.bursting = true;
					_0024shotCounter_0024770++;
					if (_0024self__0024771.item.a2 > 0)
					{
						_0024self__0024771.StartCoroutine(_0024self__0024771.fireOneBullet());
					}
					num = (Yield(2, new WaitForSeconds(_0024self__0024771.burstTime)) ? 1 : 0);
					goto IL_01a6;
				}
				_0024self__0024771.nextFireTime = Time.time + _0024self__0024771.fireRate;
				goto IL_018d;
				IL_0186:
				num = 0;
				goto IL_01a6;
			}
		}

		internal WeaponScriptNEW1 _0024self__0024772;

		public _0024fireBurst_0024769(WeaponScriptNEW1 self_)
		{
			_0024self__0024772 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024772);
		}
	}

	[Serializable]
	internal sealed class _0024fireOneBullet_0024773 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Vector3 _0024direction_0024774;

			internal RaycastHit _0024hit_0024775;

			internal Vector3 _0024position_0024776;

			internal Vector3 _0024contact_0024777;

			internal Quaternion _0024rotation_0024778;

			internal GameObject _0024default1_0024779;

			internal GameObject _0024bulletHole_0024780;

			internal GameObject _0024woodHole_0024781;

			internal GameObject _0024metalHole_0024782;

			internal GameObject _0024dirtHole_0024783;

			internal GameObject _0024bloodHole_0024784;

			internal WeaponScriptNEW1 _0024self__0024785;

			public _0024(WeaponScriptNEW1 self_)
			{
				_0024self__0024785 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						if (!(_0024self__0024785.nextFireTime > Time.time) && !_0024self__0024785.draw)
						{
							_0024direction_0024774 = _0024self__0024785.gameObject.transform.TransformDirection(new Vector3(UnityEngine.Random.Range(-0.01f, 0.01f) * _0024self__0024785.triggerTime, UnityEngine.Random.Range(-0.01f, 0.01f) * _0024self__0024785.triggerTime, 1f));
							_0024hit_0024775 = default(RaycastHit);
							_0024position_0024776 = _0024self__0024785.transform.parent.position;
							if (Physics.Raycast(_0024position_0024776, _0024direction_0024774, out _0024hit_0024775, _0024self__0024785.range, _0024self__0024785.layerMask.value))
							{
								_0024contact_0024777 = _0024hit_0024775.point;
								_0024rotation_0024778 = Quaternion.FromToRotation(Vector3.up, _0024hit_0024775.normal);
								if ((bool)_0024hit_0024775.rigidbody && _0024hit_0024775.transform.tag != "Player")
								{
									_0024hit_0024775.rigidbody.AddForceAtPosition(_0024self__0024785.force * _0024direction_0024774, _0024hit_0024775.point);
								}
								if (_0024hit_0024775.transform.tag == "Untagged")
								{
									_0024default1_0024779 = UnityEngine.Object.Instantiate(_0024self__0024785.untagged, _0024contact_0024777, _0024rotation_0024778);
									_0024hit_0024775.collider.SendMessageUpwards("ApplyDamage", _0024self__0024785.damage, SendMessageOptions.DontRequireReceiver);
									_0024default1_0024779.transform.parent = _0024hit_0024775.transform;
								}
								if (_0024hit_0024775.transform.tag == "Concrete")
								{
									_0024bulletHole_0024780 = UnityEngine.Object.Instantiate(_0024self__0024785.Concrete, _0024contact_0024777, _0024rotation_0024778);
									_0024hit_0024775.collider.SendMessageUpwards("ApplyDamage", _0024self__0024785.damage, SendMessageOptions.DontRequireReceiver);
									_0024bulletHole_0024780.transform.parent = _0024hit_0024775.transform;
								}
								if (_0024hit_0024775.transform.tag == "Wood")
								{
									_0024woodHole_0024781 = UnityEngine.Object.Instantiate(_0024self__0024785.Wood, _0024contact_0024777, _0024rotation_0024778);
									_0024hit_0024775.collider.SendMessageUpwards("ApplyDamage", _0024self__0024785.damage, SendMessageOptions.DontRequireReceiver);
									_0024woodHole_0024781.transform.parent = _0024hit_0024775.transform;
								}
								if (_0024hit_0024775.transform.tag == "Metal" || _0024hit_0024775.transform.tag == "Vehicle")
								{
									_0024metalHole_0024782 = UnityEngine.Object.Instantiate(_0024self__0024785.Metal, _0024contact_0024777, _0024rotation_0024778);
									_0024hit_0024775.collider.SendMessageUpwards("ApplyDamage", _0024self__0024785.damage, SendMessageOptions.DontRequireReceiver);
									_0024metalHole_0024782.transform.parent = _0024hit_0024775.transform;
								}
								if (_0024hit_0024775.transform.tag == "Dirt")
								{
									_0024dirtHole_0024783 = UnityEngine.Object.Instantiate(_0024self__0024785.Dirt, _0024contact_0024777, _0024rotation_0024778);
									_0024hit_0024775.collider.SendMessageUpwards("ApplyDamage", _0024self__0024785.damage, SendMessageOptions.DontRequireReceiver);
									_0024dirtHole_0024783.transform.parent = _0024hit_0024775.transform;
								}
								if (_0024hit_0024775.transform.tag == "canBeUsed")
								{
									_0024hit_0024775.collider.SendMessageUpwards("ApplyDamage", _0024self__0024785.damage, SendMessageOptions.DontRequireReceiver);
								}
								if (_0024hit_0024775.transform.tag == "Enemy")
								{
									_0024hit_0024775.collider.SendMessageUpwards("ApplyDamage", _0024self__0024785.damage, SendMessageOptions.DontRequireReceiver);
									num = (Yield(2, new WaitForSeconds(0.01f)) ? 1 : 0);
									goto IL_0684;
								}
							}
							goto IL_05c4;
						}
						if (_0024self__0024785.item.a2 <= 0)
						{
							_0024self__0024785.StartCoroutine(_0024self__0024785.OutOfAmmo());
						}
					}
					goto IL_05bd;
				}
				_0024bloodHole_0024784 = UnityEngine.Object.Instantiate(_0024self__0024785.Blood, _0024contact_0024777, _0024rotation_0024778);
				if (Physics.Raycast(_0024position_0024776, _0024direction_0024774, out _0024hit_0024775, _0024self__0024785.range, _0024self__0024785.layerMask.value) && (bool)_0024hit_0024775.rigidbody)
				{
					_0024hit_0024775.rigidbody.AddForceAtPosition(_0024self__0024785.force * _0024direction_0024774, _0024hit_0024775.point);
				}
				goto IL_05c4;
				IL_0684:
				return (byte)num != 0;
				IL_05c4:
				if (_0024self__0024785.stScript.soundOn == 0)
				{
					_0024self__0024785.PlayAudioClip(_0024self__0024785.soundFire, _0024self__0024785.transform.position, 0.7f);
				}
				_0024self__0024785.m_LastFrameShot = Time.frameCount;
				_0024self__0024785.weaponAnim.GetComponent<Animation>().Rewind("Fire");
				_0024self__0024785.weaponAnim.GetComponent<Animation>().Play("Fire");
				_0024self__0024785.KickBack();
				_0024self__0024785.item.a2 = _0024self__0024785.item.a2 - 1;
				YieldDefault(1);
				goto IL_05bd;
				IL_05bd:
				num = 0;
				goto IL_0684;
			}
		}

		internal WeaponScriptNEW1 _0024self__0024786;

		public _0024fireOneBullet_0024773(WeaponScriptNEW1 self_)
		{
			_0024self__0024786 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024786);
		}
	}

	[Serializable]
	internal sealed class _0024OutOfAmmo_0024787 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW1 _0024self__0024788;

			public _0024(WeaponScriptNEW1 self_)
			{
				_0024self__0024788 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1 && !_0024self__0024788.reloading && !_0024self__0024788.playing)
					{
						_0024self__0024788.playing = true;
						if (_0024self__0024788.stScript.soundOn == 0)
						{
							_0024self__0024788.PlayAudioClip(_0024self__0024788.soundEmpty, _0024self__0024788.transform.position, 0.7f);
						}
						_0024self__0024788.weaponAnim.GetComponent<Animation>()["Fire"].speed = 2f;
						_0024self__0024788.weaponAnim.GetComponent<Animation>().Rewind("Fire");
						_0024self__0024788.weaponAnim.GetComponent<Animation>().Play("Fire");
						num = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
						goto IL_0128;
					}
				}
				else
				{
					_0024self__0024788.playing = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_0128;
				IL_0128:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW1 _0024self__0024789;

		public _0024OutOfAmmo_0024787(WeaponScriptNEW1 self_)
		{
			_0024self__0024789 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024789);
		}
	}

	[Serializable]
	internal sealed class _0024ReloadLauncher_0024790 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW1 _0024self__0024791;

			public _0024(WeaponScriptNEW1 self_)
			{
				_0024self__0024791 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024791.projectiles > 0)
					{
						_0024self__0024791.launcjerReload = true;
						_0024self__0024791.canSwicthMode = false;
						_0024self__0024791.StartCoroutine(_0024self__0024791.DisableProjectileRenderer());
						num = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					if (_0024self__0024791.rocket != null && _0024self__0024791.projectiles == 0)
					{
						_0024self__0024791.rocket.GetComponent<Renderer>().enabled = false;
					}
					goto IL_0148;
				case 2:
					_0024self__0024791.GetComponent<AudioSource>().PlayOneShot(_0024self__0024791.soundReloadLauncher);
					_0024self__0024791.weaponAnim.GetComponent<Animation>().Play("Draw", PlayMode.StopAll);
					num = (Yield(3, new WaitForSeconds(_0024self__0024791.launcherReloadTime)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024791.canSwicthMode = true;
					_0024self__0024791.launcjerReload = false;
					goto IL_0148;
				case 1:
					{
						num = 0;
						break;
					}
					IL_0148:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW1 _0024self__0024792;

		public _0024ReloadLauncher_0024790(WeaponScriptNEW1 self_)
		{
			_0024self__0024792 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024792);
		}
	}

	[Serializable]
	internal sealed class _0024DisableProjectileRenderer_0024793 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW1 _0024self__0024794;

			public _0024(WeaponScriptNEW1 self_)
			{
				_0024self__0024794 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						if (_0024self__0024794.rocket != null)
						{
							_0024self__0024794.rocket.GetComponent<Renderer>().enabled = false;
						}
						num = (Yield(2, new WaitForSeconds(_0024self__0024794.launcherReloadTime / 1.5f)) ? 1 : 0);
						goto IL_00b5;
					}
				}
				else
				{
					if (_0024self__0024794.rocket != null)
					{
						_0024self__0024794.rocket.GetComponent<Renderer>().enabled = true;
					}
					YieldDefault(1);
				}
				num = 0;
				goto IL_00b5;
				IL_00b5:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW1 _0024self__0024795;

		public _0024DisableProjectileRenderer_0024793(WeaponScriptNEW1 self_)
		{
			_0024self__0024795 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024795);
		}
	}

	[Serializable]
	internal sealed class _0024Reload_0024796 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024bullet_0024797;

			internal WeaponScriptNEW1 _0024self__0024798;

			public _0024(WeaponScriptNEW1 self_)
			{
				_0024self__0024798 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024798.reloading)
					{
						goto case 1;
					}
					if (_0024self__0024798.ammoMode == Ammo.Magazines)
					{
						_0024self__0024798.reloading = true;
						_0024self__0024798.canSwicthMode = false;
						if (_0024self__0024798.magazines > 0 && _0024self__0024798.item.a2 != _0024self__0024798.bulletsPerMag)
						{
							_0024self__0024798.weaponAnim.GetComponent<Animation>()["Reload"].speed = _0024self__0024798.reloadAnimSpeed;
							_0024self__0024798.weaponAnim.GetComponent<Animation>().Play("Reload", PlayMode.StopAll);
							_0024self__0024798.weaponAnim.GetComponent<Animation>().CrossFade("Reload");
							_0024self__0024798.GetComponent<AudioSource>().PlayOneShot(_0024self__0024798.soundReload);
							num = (Yield(2, new WaitForSeconds(_0024self__0024798.reloadTime)) ? 1 : 0);
							break;
						}
						goto IL_0279;
					}
					goto IL_02a2;
				case 2:
					_0024self__0024798.magazines--;
					_0024self__0024798.item.a2 = _0024self__0024798.bulletsPerMag;
					goto IL_0279;
				case 3:
					_0024self__0024798.magazines -= _0024self__0024798.bulletsPerMag - _0024self__0024798.item.a2;
					_0024self__0024798.item.a2 = _0024self__0024798.bulletsPerMag;
					_0024self__0024798.canSwicthMode = true;
					_0024self__0024798.reloading = false;
					goto case 1;
				case 4:
					_0024bullet_0024797 = Mathf.Clamp(_0024self__0024798.bulletsPerMag, _0024self__0024798.magazines, _0024self__0024798.item.a2 + _0024self__0024798.magazines);
					_0024self__0024798.magazines -= _0024bullet_0024797 - _0024self__0024798.item.a2;
					_0024self__0024798.item.a2 = _0024bullet_0024797;
					_0024self__0024798.canSwicthMode = true;
					_0024self__0024798.reloading = false;
					goto case 1;
				case 1:
					{
						num = 0;
						break;
					}
					IL_0279:
					_0024self__0024798.reloading = false;
					_0024self__0024798.canSwicthMode = true;
					_0024self__0024798.isFiring = false;
					goto IL_02a2;
					IL_02a2:
					if (_0024self__0024798.ammoMode == Ammo.Bullets && _0024self__0024798.magazines > 0 && _0024self__0024798.item.a2 != _0024self__0024798.bulletsPerMag)
					{
						if (_0024self__0024798.magazines > _0024self__0024798.bulletsPerMag)
						{
							_0024self__0024798.canSwicthMode = false;
							_0024self__0024798.reloading = true;
							_0024self__0024798.weaponAnim.GetComponent<Animation>()["Reload"].speed = _0024self__0024798.reloadAnimSpeed;
							_0024self__0024798.weaponAnim.GetComponent<Animation>().Play("Reload", PlayMode.StopAll);
							_0024self__0024798.weaponAnim.GetComponent<Animation>().CrossFade("Reload");
							_0024self__0024798.GetComponent<AudioSource>().PlayOneShot(_0024self__0024798.soundReload);
							num = (Yield(3, new WaitForSeconds(_0024self__0024798.reloadTime)) ? 1 : 0);
						}
						else
						{
							_0024self__0024798.canSwicthMode = false;
							_0024self__0024798.reloading = true;
							_0024self__0024798.weaponAnim.GetComponent<Animation>()["Reload"].speed = _0024self__0024798.reloadAnimSpeed;
							_0024self__0024798.weaponAnim.GetComponent<Animation>().Play("Reload", PlayMode.StopAll);
							_0024self__0024798.weaponAnim.GetComponent<Animation>().CrossFade("Reload");
							_0024self__0024798.GetComponent<AudioSource>().PlayOneShot(_0024self__0024798.soundReload);
							num = (Yield(4, new WaitForSeconds(_0024self__0024798.reloadTime)) ? 1 : 0);
						}
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW1 _0024self__0024799;

		public _0024Reload_0024796(WeaponScriptNEW1 self_)
		{
			_0024self__0024799 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024799);
		}
	}

	[Serializable]
	internal sealed class _0024DrawWeapon_0024800 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW1 _0024self__0024801;

			public _0024(WeaponScriptNEW1 self_)
			{
				_0024self__0024801 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024801.draw = true;
						_0024self__0024801.canSwicthMode = false;
						if (_0024self__0024801.stScript.soundOn == 0)
						{
							_0024self__0024801.GetComponent<AudioSource>().clip = _0024self__0024801.soundDraw;
							_0024self__0024801.GetComponent<AudioSource>().Play();
						}
						_0024self__0024801.weaponAnim.GetComponent<Animation>().Play("Draw", PlayMode.StopAll);
						num = (Yield(2, new WaitForSeconds(_0024self__0024801.drawTime)) ? 1 : 0);
						goto IL_00fb;
					}
				}
				else
				{
					_0024self__0024801.draw = false;
					_0024self__0024801.reloading = false;
					_0024self__0024801.canSwicthMode = true;
					_0024self__0024801.selected = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00fb;
				IL_00fb:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW1 _0024self__0024802;

		public _0024DrawWeapon_0024800(WeaponScriptNEW1 self_)
		{
			_0024self__0024802 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024802);
		}
	}

	public int weaponNo;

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

	private SaveTool stScript;

	public itemStatus item;

	public EZButtoncs mbt;

	public WeaponScriptNEW1()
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

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
		item = (itemStatus)GameObject.Find("02ItemStatus").GetComponent("itemStatus");
		mbt = (EZButtoncs)GameObject.Find("EZButtonController").GetComponent("EZButtoncs");
	}

	public virtual void Start()
	{
		weaponCamera = GameObject.FindWithTag("WeaponCamera");
		mainCamera = GameObject.FindWithTag("MainCamera");
		player = GameObject.FindWithTag("Player");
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
		if (firstMode == fireMode.launcher)
		{
			txt.Text = string.Empty + projectiles;
		}
		else
		{
			txt.Text = string.Empty + item.a2;
		}
		if (selected)
		{
			if (mbt.btpress)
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
				if (item.a2 > 0)
				{
					isFiring = true;
				}
			}
			if (mbt.btactive && currentMode == fireMode.auto)
			{
				fireSemi();
				if (item.a2 > 0)
				{
					isFiring = true;
				}
			}
			if (Input.GetButtonDown("Reload"))
			{
				StartCoroutine(Reload());
			}
		}
		if (mbt.turnedoff1 && !Input.GetButton("Run") && !reloading)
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
		if (crosshairFirstModeHorizontal != null && currentMode != fireMode.launcher)
		{
			int width = crosshairFirstModeHorizontal.width;
			int height = crosshairFirstModeHorizontal.height;
			Rect position = new Rect((float)((Screen.width + width) / 2) + triggerTime * adjustMaxCroshairSize, (Screen.height - height) / 2, width, height);
			Rect position2 = new Rect((Screen.width - width) / 2, (float)((Screen.height + height) / 2) + triggerTime * adjustMaxCroshairSize, width, height);
			Rect position3 = new Rect((float)((Screen.width - width) / 2) - triggerTime * adjustMaxCroshairSize - (float)width, (Screen.height - height) / 2, width, height);
			Rect position4 = new Rect((Screen.width - width) / 2, (float)((Screen.height - height) / 2) - triggerTime * adjustMaxCroshairSize - (float)height, width, height);
			if (!aiming)
			{
				GUI.DrawTexture(position, crosshairFirstModeHorizontal);
				GUI.DrawTexture(position2, crosshairFirstModeVertical);
				GUI.DrawTexture(position3, crosshairFirstModeHorizontal);
				GUI.DrawTexture(position4, crosshairFirstModeVertical);
			}
		}
		if (crosshairSecondMode != null && currentMode == fireMode.launcher)
		{
			int num = crosshairSecondMode.width / 2;
			int num2 = crosshairSecondMode.height / 2;
			Rect position5 = new Rect((Screen.width - num) / 2, (Screen.height - num2) / 2, num, num2);
			if (!aiming)
			{
				GUI.DrawTexture(position5, crosshairSecondMode);
			}
		}
	}

	public virtual IEnumerator FirstFireMode()
	{
		return new _0024FirstFireMode_0024763(this).GetEnumerator();
	}

	public virtual IEnumerator SecondFireMode()
	{
		return new _0024SecondFireMode_0024766(this).GetEnumerator();
	}

	public virtual void fireSemi()
	{
		if (item.weapon1 != 1 && (reloading || item.a2 <= 0))
		{
			if (item.a2 == 0)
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
		if (reloading || projectiles <= 0)
		{
			if (projectiles == 0)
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
		return new _0024fireBurst_0024769(this).GetEnumerator();
	}

	public virtual IEnumerator fireOneBullet()
	{
		return new _0024fireOneBullet_0024773(this).GetEnumerator();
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
		if (projectiles >= 1 && !draw && !launcjerReload)
		{
			Rigidbody rigidbody = UnityEngine.Object.Instantiate(projectilePrefab, launchPosition.transform.position, launchPosition.transform.rotation);
			fireLauncherAnimGO.GetComponent<Animation>().Play("FireGL");
			rigidbody.velocity = base.transform.TransformDirection(new Vector3(0f, 0f, projectileSpeed));
			Physics.IgnoreCollision(rigidbody.GetComponent<Collider>(), GameObject.FindWithTag("Player").transform.root.GetComponent<Collider>());
			projectiles--;
			if (canReloadLauncher)
			{
				StartCoroutine(ReloadLauncher());
			}
		}
	}

	public virtual IEnumerator OutOfAmmo()
	{
		return new _0024OutOfAmmo_0024787(this).GetEnumerator();
	}

	public virtual IEnumerator ReloadLauncher()
	{
		return new _0024ReloadLauncher_0024790(this).GetEnumerator();
	}

	public virtual IEnumerator DisableProjectileRenderer()
	{
		return new _0024DisableProjectileRenderer_0024793(this).GetEnumerator();
	}

	public virtual void EnableProjectileRenderer()
	{
		if (rocket != null)
		{
			rocket.GetComponent<Renderer>().enabled = true;
		}
	}

	public virtual IEnumerator Reload()
	{
		return new _0024Reload_0024796(this).GetEnumerator();
	}

	public virtual void KickBack()
	{
		kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
	}

	public virtual IEnumerator DrawWeapon()
	{
		return new _0024DrawWeapon_0024800(this).GetEnumerator();
	}

	public virtual void Deselect()
	{
		selected = false;
		mainCamera.GetComponent<Camera>().fieldOfView = 60f;
		weaponCamera.GetComponent<Camera>().fieldOfView = 50f;
		base.transform.localPosition = hipPosition;
		if (firstMode == fireMode.launcher)
		{
			if (projectiles > 0)
			{
				rocket.GetComponent<Renderer>().enabled = true;
				launcjerReload = false;
			}
			else if (rocket != null && projectiles == 0)
			{
				rocket.GetComponent<Renderer>().enabled = false;
			}
		}
	}

	public virtual void Main()
	{
	}
}
