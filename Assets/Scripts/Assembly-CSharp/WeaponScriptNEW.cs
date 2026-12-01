using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
[ExecuteInEditMode]
public class WeaponScriptNEW : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024FirstFireMode_0024723 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW _0024self__0024724;

			public _0024(WeaponScriptNEW self_)
			{
				_0024self__0024724 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024724.canSwicthMode = false;
						_0024self__0024724.selected = false;
						_0024self__0024724.PlayWeaponAnimation("SwitchAnim", true);
						_0024self__0024724.GetComponent<AudioSource>().clip = _0024self__0024724.switchModeSound;
						_0024self__0024724.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_010d;
					}
				}
				else
				{
					_0024self__0024724.currentMode = _0024self__0024724.firstMode;
					_0024self__0024724.fireRate = _0024self__0024724.fireRateFirstMode;
					_0024self__0024724.selected = true;
					_0024self__0024724.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_010d;
				IL_010d:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW _0024self__0024725;

		public _0024FirstFireMode_0024723(WeaponScriptNEW self_)
		{
			_0024self__0024725 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024725);
		}
	}

	[Serializable]
	internal sealed class _0024SecondFireMode_0024726 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW _0024self__0024727;

			public _0024(WeaponScriptNEW self_)
			{
				_0024self__0024727 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024727.canSwicthMode = false;
						_0024self__0024727.selected = false;
						_0024self__0024727.GetComponent<AudioSource>().clip = _0024self__0024727.switchModeSound;
						_0024self__0024727.GetComponent<AudioSource>().Play();
						_0024self__0024727.PlayWeaponAnimation("SwitchAnim", false);
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_00f3;
					}
				}
				else
				{
					_0024self__0024727.currentMode = _0024self__0024727.secondMode;
					_0024self__0024727.fireRate = _0024self__0024727.fireRateSecondMode;
					_0024self__0024727.selected = true;
					_0024self__0024727.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00f3;
				IL_00f3:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW _0024self__0024728;

		public _0024SecondFireMode_0024726(WeaponScriptNEW self_)
		{
			_0024self__0024728 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024728);
		}
	}

	[Serializable]
	internal sealed class _0024fireBurst_0024729 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024shotCounter_0024730;

			internal WeaponScriptNEW _0024self__0024731;

			public _0024(WeaponScriptNEW self_)
			{
				_0024self__0024731 = self_;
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
					_0024shotCounter_0024730 = 0;
					if (!_0024self__0024731.reloading && !_0024self__0024731.bursting && _0024self__0024731.item.a1 > 0)
					{
						if (!(Time.time - _0024self__0024731.fireRate <= _0024self__0024731.nextFireTime))
						{
							_0024self__0024731.nextFireTime = Time.time - Time.deltaTime;
						}
						if (!(Time.time <= _0024self__0024731.nextFireTime))
						{
							goto IL_00df;
						}
						goto IL_018d;
					}
					if (_0024self__0024731.item.a1 <= 0)
					{
						_0024self__0024731.StartCoroutine(_0024self__0024731.OutOfAmmo());
					}
				}
				goto IL_0186;
				IL_018d:
				_0024self__0024731.bursting = false;
				YieldDefault(1);
				goto IL_0186;
				IL_01a6:
				int num;
				return (byte)num != 0;
				IL_00df:
				if (_0024shotCounter_0024730 < _0024self__0024731.shotsPerBurst)
				{
					_0024self__0024731.bursting = true;
					_0024shotCounter_0024730++;
					if (_0024self__0024731.item.a1 > 0)
					{
						_0024self__0024731.StartCoroutine(_0024self__0024731.fireOneBullet());
					}
					num = (Yield(2, new WaitForSeconds(_0024self__0024731.burstTime)) ? 1 : 0);
					goto IL_01a6;
				}
				_0024self__0024731.nextFireTime = Time.time + _0024self__0024731.fireRate;
				goto IL_018d;
				IL_0186:
				num = 0;
				goto IL_01a6;
			}
		}

		internal WeaponScriptNEW _0024self__0024732;

		public _0024fireBurst_0024729(WeaponScriptNEW self_)
		{
			_0024self__0024732 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024732);
		}
	}

	[Serializable]
	internal sealed class _0024fireOneBullet_0024733 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Vector3 _0024direction_0024734;

			internal RaycastHit _0024hit_0024735;

			internal Vector3 _0024position_0024736;

			internal Vector3 _0024contact_0024737;

			internal Quaternion _0024rotation_0024738;

			internal GameObject _0024default1_0024739;

			internal GameObject _0024bulletHole_0024740;

			internal GameObject _0024woodHole_0024741;

			internal GameObject _0024metalHole_0024742;

			internal GameObject _0024dirtHole_0024743;

			internal GameObject _0024bloodHole_0024744;

			internal WeaponScriptNEW _0024self__0024745;

			public _0024(WeaponScriptNEW self_)
			{
				_0024self__0024745 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						if (!(_0024self__0024745.nextFireTime > Time.time) && !_0024self__0024745.draw)
						{
							_0024direction_0024734 = _0024self__0024745.gameObject.transform.TransformDirection(new Vector3(UnityEngine.Random.Range(-0.01f, 0.01f) * _0024self__0024745.triggerTime, UnityEngine.Random.Range(-0.01f, 0.01f) * _0024self__0024745.triggerTime, 1f));
							_0024hit_0024735 = default(RaycastHit);
							_0024position_0024736 = _0024self__0024745.transform.parent.position;
							if (Physics.Raycast(_0024position_0024736, _0024direction_0024734, out _0024hit_0024735, _0024self__0024745.range, _0024self__0024745.layerMask.value))
							{
								_0024contact_0024737 = _0024hit_0024735.point + _0024hit_0024735.normal * 0.015f;
								_0024rotation_0024738 = Quaternion.FromToRotation(Vector3.up, _0024hit_0024735.normal);
								if ((bool)_0024hit_0024735.rigidbody && _0024hit_0024735.transform.tag != "Player")
								{
									_0024hit_0024735.rigidbody.AddForceAtPosition(_0024self__0024745.force * _0024direction_0024734, _0024hit_0024735.point);
								}
								if (_0024hit_0024735.transform.tag == "Untagged")
								{
									_0024default1_0024739 = UnityEngine.Object.Instantiate(_0024self__0024745.untagged, _0024contact_0024737, _0024rotation_0024738);
									_0024hit_0024735.collider.SendMessageUpwards("ApplyDamage", _0024self__0024745.damage, SendMessageOptions.DontRequireReceiver);
									_0024default1_0024739.transform.parent = _0024hit_0024735.transform;
								}
								if (_0024hit_0024735.transform.tag == "Concrete")
								{
									_0024bulletHole_0024740 = UnityEngine.Object.Instantiate(_0024self__0024745.Concrete, _0024contact_0024737, _0024rotation_0024738);
									_0024hit_0024735.collider.SendMessageUpwards("ApplyDamage", _0024self__0024745.damage, SendMessageOptions.DontRequireReceiver);
									_0024bulletHole_0024740.transform.parent = _0024hit_0024735.transform;
								}
								if (_0024hit_0024735.transform.tag == "Wood")
								{
									_0024woodHole_0024741 = UnityEngine.Object.Instantiate(_0024self__0024745.Wood, _0024contact_0024737, _0024rotation_0024738);
									_0024hit_0024735.collider.SendMessageUpwards("ApplyDamage", _0024self__0024745.damage, SendMessageOptions.DontRequireReceiver);
									_0024woodHole_0024741.transform.parent = _0024hit_0024735.transform;
								}
								if (_0024hit_0024735.transform.tag == "Metal" || _0024hit_0024735.transform.tag == "Vehicle")
								{
									_0024metalHole_0024742 = UnityEngine.Object.Instantiate(_0024self__0024745.Metal, _0024contact_0024737, _0024rotation_0024738);
									_0024hit_0024735.collider.SendMessageUpwards("ApplyDamage", _0024self__0024745.damage, SendMessageOptions.DontRequireReceiver);
									_0024metalHole_0024742.transform.parent = _0024hit_0024735.transform;
								}
								if (_0024hit_0024735.transform.tag == "Dirt")
								{
									_0024dirtHole_0024743 = UnityEngine.Object.Instantiate(_0024self__0024745.Dirt, _0024contact_0024737, _0024rotation_0024738);
									_0024hit_0024735.collider.SendMessageUpwards("ApplyDamage", _0024self__0024745.damage, SendMessageOptions.DontRequireReceiver);
									_0024dirtHole_0024743.transform.parent = _0024hit_0024735.transform;
								}
								if (_0024hit_0024735.transform.tag == "canBeUsed")
								{
									_0024hit_0024735.collider.SendMessageUpwards("ApplyDamage", _0024self__0024745.damage, SendMessageOptions.DontRequireReceiver);
								}
								if (_0024hit_0024735.transform.tag == "Enemy")
								{
									_0024hit_0024735.collider.SendMessageUpwards("ApplyDamage", _0024self__0024745.damage, SendMessageOptions.DontRequireReceiver);
									num = (Yield(2, new WaitForSeconds(0.01f)) ? 1 : 0);
									goto IL_0684;
								}
							}
							goto IL_05c4;
						}
						if (_0024self__0024745.item.a1 <= 0)
						{
							_0024self__0024745.StartCoroutine(_0024self__0024745.OutOfAmmo());
						}
					}
					goto IL_05bd;
				}
				_0024bloodHole_0024744 = UnityEngine.Object.Instantiate(_0024self__0024745.Blood, _0024contact_0024737, _0024rotation_0024738);
				if (Physics.Raycast(_0024position_0024736, _0024direction_0024734, out _0024hit_0024735, _0024self__0024745.range, _0024self__0024745.layerMask.value) && (bool)_0024hit_0024735.rigidbody)
				{
					_0024hit_0024735.rigidbody.AddForceAtPosition(_0024self__0024745.force * _0024direction_0024734, _0024hit_0024735.point);
				}
				goto IL_05c4;
				IL_0684:
				return (byte)num != 0;
				IL_05c4:
				if (_0024self__0024745.stScript.soundOn == 0)
				{
					_0024self__0024745.PlayAudioClip(_0024self__0024745.soundFire, _0024self__0024745.transform.position, 0.7f);
				}
				_0024self__0024745.m_LastFrameShot = Time.frameCount;
				_0024self__0024745.PlayWeaponAnimation("Fire", true);
				_0024self__0024745.KickBack();
				_0024self__0024745.item.a1 = _0024self__0024745.item.a1 - 1;
				YieldDefault(1);
				goto IL_05bd;
				IL_05bd:
				num = 0;
				goto IL_0684;
			}
		}

		internal WeaponScriptNEW _0024self__0024746;

		public _0024fireOneBullet_0024733(WeaponScriptNEW self_)
		{
			_0024self__0024746 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024746);
		}
	}

	[Serializable]
	internal sealed class _0024OutOfAmmo_0024747 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW _0024self__0024748;

			public _0024(WeaponScriptNEW self_)
			{
				_0024self__0024748 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1 && !_0024self__0024748.reloading && !_0024self__0024748.playing)
					{
						_0024self__0024748.playing = true;
						if (_0024self__0024748.stScript.soundOn == 0)
						{
							_0024self__0024748.PlayAudioClip(_0024self__0024748.soundEmpty, _0024self__0024748.transform.position, 0.7f);
						}
						_0024self__0024748.PlayWeaponAnimation("Fire", true, 2f);
						num = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
						goto IL_0128;
					}
				}
				else
				{
					_0024self__0024748.playing = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_0128;
				IL_0128:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW _0024self__0024749;

		public _0024OutOfAmmo_0024747(WeaponScriptNEW self_)
		{
			_0024self__0024749 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024749);
		}
	}

	[Serializable]
	internal sealed class _0024ReloadLauncher_0024750 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW _0024self__0024751;

			public _0024(WeaponScriptNEW self_)
			{
				_0024self__0024751 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_0107;
					}
					if (_0024self__0024751.item.a5 > 0)
					{
						_0024self__0024751.launcjerReload = true;
						_0024self__0024751.canSwicthMode = false;
						_0024self__0024751.StartCoroutine(_0024self__0024751.DisableProjectileRenderer());
						_0024self__0024751.PlayWeaponAnimation("Draw", true);
						num = (Yield(2, new WaitForSeconds(_0024self__0024751.launcherReloadTime)) ? 1 : 0);
						goto IL_011b;
					}
					if (_0024self__0024751.rocket != null && _0024self__0024751.item.a5 == 0)
					{
						_0024self__0024751.rocket.GetComponent<Renderer>().enabled = false;
					}
				}
				else
				{
					_0024self__0024751.canSwicthMode = true;
					_0024self__0024751.launcjerReload = false;
				}
				YieldDefault(1);
				goto IL_0107;
				IL_011b:
				return (byte)num != 0;
				IL_0107:
				num = 0;
				goto IL_011b;
			}
		}

		internal WeaponScriptNEW _0024self__0024752;

		public _0024ReloadLauncher_0024750(WeaponScriptNEW self_)
		{
			_0024self__0024752 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024752);
		}
	}

	[Serializable]
	internal sealed class _0024DisableProjectileRenderer_0024753 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW _0024self__0024754;

			public _0024(WeaponScriptNEW self_)
			{
				_0024self__0024754 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						if (_0024self__0024754.rocket != null)
						{
							_0024self__0024754.rocket.GetComponent<Renderer>().enabled = false;
						}
						num = (Yield(2, new WaitForSeconds(_0024self__0024754.launcherReloadTime)) ? 1 : 0);
						goto IL_00af;
					}
				}
				else
				{
					if (_0024self__0024754.rocket != null)
					{
						_0024self__0024754.rocket.GetComponent<Renderer>().enabled = true;
					}
					YieldDefault(1);
				}
				num = 0;
				goto IL_00af;
				IL_00af:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW _0024self__0024755;

		public _0024DisableProjectileRenderer_0024753(WeaponScriptNEW self_)
		{
			_0024self__0024755 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024755);
		}
	}

	[Serializable]
	internal sealed class _0024Reload_0024756 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024bullet_0024757;

			internal WeaponScriptNEW _0024self__0024758;

			public _0024(WeaponScriptNEW self_)
			{
				_0024self__0024758 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024758.reloading)
					{
						goto case 1;
					}
					if (_0024self__0024758.ammoMode == Ammo.Magazines)
					{
						_0024self__0024758.reloading = true;
						_0024self__0024758.canSwicthMode = false;
						if (_0024self__0024758.magazines > 0 && _0024self__0024758.item.a1 != _0024self__0024758.bulletsPerMag)
						{
							_0024self__0024758.PlayWeaponAnimation("Reload", true, _0024self__0024758.reloadAnimSpeed, true);
							_0024self__0024758.GetComponent<AudioSource>().PlayOneShot(_0024self__0024758.soundReload);
							num = (Yield(2, new WaitForSeconds(_0024self__0024758.reloadTime)) ? 1 : 0);
							break;
						}
						goto IL_0279;
					}
					goto IL_02a2;
				case 2:
					_0024self__0024758.magazines--;
					_0024self__0024758.item.a1 = _0024self__0024758.bulletsPerMag;
					goto IL_0279;
				case 3:
					_0024self__0024758.magazines -= _0024self__0024758.bulletsPerMag - _0024self__0024758.item.a1;
					_0024self__0024758.item.a1 = _0024self__0024758.bulletsPerMag;
					_0024self__0024758.canSwicthMode = true;
					_0024self__0024758.reloading = false;
					goto case 1;
				case 4:
					_0024bullet_0024757 = Mathf.Clamp(_0024self__0024758.bulletsPerMag, _0024self__0024758.magazines, _0024self__0024758.item.a1 + _0024self__0024758.magazines);
					_0024self__0024758.magazines -= _0024bullet_0024757 - _0024self__0024758.item.a1;
					_0024self__0024758.item.a1 = _0024bullet_0024757;
					_0024self__0024758.canSwicthMode = true;
					_0024self__0024758.reloading = false;
					goto case 1;
				case 1:
					{
						num = 0;
						break;
					}
					IL_0279:
					_0024self__0024758.reloading = false;
					_0024self__0024758.canSwicthMode = true;
					_0024self__0024758.isFiring = false;
					goto IL_02a2;
					IL_02a2:
					if (_0024self__0024758.ammoMode == Ammo.Bullets && _0024self__0024758.magazines > 0 && _0024self__0024758.item.a1 != _0024self__0024758.bulletsPerMag)
					{
						if (_0024self__0024758.magazines > _0024self__0024758.bulletsPerMag)
						{
							_0024self__0024758.canSwicthMode = false;
							_0024self__0024758.reloading = true;
							_0024self__0024758.PlayWeaponAnimation("Reload", true, _0024self__0024758.reloadAnimSpeed, true);
							_0024self__0024758.GetComponent<AudioSource>().PlayOneShot(_0024self__0024758.soundReload);
							num = (Yield(3, new WaitForSeconds(_0024self__0024758.reloadTime)) ? 1 : 0);
						}
						else
						{
							_0024self__0024758.canSwicthMode = false;
							_0024self__0024758.reloading = true;
							_0024self__0024758.PlayWeaponAnimation("Reload", true, _0024self__0024758.reloadAnimSpeed, true);
							_0024self__0024758.GetComponent<AudioSource>().PlayOneShot(_0024self__0024758.soundReload);
							num = (Yield(4, new WaitForSeconds(_0024self__0024758.reloadTime)) ? 1 : 0);
						}
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW _0024self__0024759;

		public _0024Reload_0024756(WeaponScriptNEW self_)
		{
			_0024self__0024759 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024759);
		}
	}

	[Serializable]
	internal sealed class _0024DrawWeapon_0024760 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW _0024self__0024761;

			public _0024(WeaponScriptNEW self_)
			{
				_0024self__0024761 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024761.draw = true;
						_0024self__0024761.canSwicthMode = false;
						if (_0024self__0024761.stScript.soundOn == 0)
						{
							_0024self__0024761.GetComponent<AudioSource>().clip = _0024self__0024761.soundDraw;
							_0024self__0024761.GetComponent<AudioSource>().Play();
						}
						_0024self__0024761.PlayWeaponAnimation("Draw", true);
						num = (Yield(2, new WaitForSeconds(_0024self__0024761.drawTime)) ? 1 : 0);
						goto IL_00fb;
					}
				}
				else
				{
					_0024self__0024761.draw = false;
					_0024self__0024761.reloading = false;
					_0024self__0024761.canSwicthMode = true;
					_0024self__0024761.selected = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00fb;
				IL_00fb:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW _0024self__0024762;

		public _0024DrawWeapon_0024760(WeaponScriptNEW self_)
		{
			_0024self__0024762 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024762);
		}
	}

	[HideInInspector] public int weaponNo;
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
    [HideInInspector] public bool reloading;
    private bool draw;
    private GameObject weaponCamera;
    private GameObject mainCamera;
    private bool playing;
    [HideInInspector] public bool selected;
    private GameObject player;
    private bool isFiring;
    private bool bursting;
    public int shotsPerBurst;
    public float burstTime;
    public GUISkin mySkin;
    public Rigidbody projectilePrefab;
    public float projectSpeed;
    public GameObject launchPosition;
    public GameObject fireLauncherAnimGO;
    public AudioClip soundReloadLauncher;
    private bool launcjerReload;
    public float launcherReloadTime;
    public string reloadlauncher;
    public GameObject rocket;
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
    public Transform target;
    private Quaternion startLocalRotation;
    private Quaternion kickStartLocalRotation;

    public WeaponScriptNEW()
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
        projectSpeed = 30f;
        launcherReloadTime = 2f;
        reloadlauncher = "reloadlauncher";
        kickUpside = 0.5f;
        kickSideways = 0.5f;
        adjustMaxCroshairSize = 6f;
        canSwicthMode = true;
    }

    public virtual void Awake()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null) target = playerObj.transform;

        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();

        GameObject itemObj = GameObject.Find("02ItemStatus");
        if (itemObj != null) item = itemObj.GetComponent<itemStatus>();

        GameObject mbtObj = GameObject.Find("EZButtonController");
        if (mbtObj != null) mbt = mbtObj.GetComponent<EZButtoncs>();

        startLocalRotation = base.transform.localRotation;
        kickStartLocalRotation = (kickGO != null) ? kickGO.localRotation : Quaternion.identity;
    }

    public virtual void OnEnable()
    {
        StopAllCoroutines();
        ResetWeaponState();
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
        if (!Application.isPlaying) return;
        
        base.transform.localPosition = hipPosition;
        base.transform.localRotation = startLocalRotation;
        if (kickGO != null) kickGO.localRotation = kickStartLocalRotation;
        
        if (weaponAnim != null)
        {
            Animation anim = weaponAnim.GetComponent<Animation>();
            if (anim != null) anim.Stop();
        }
        if (mainCamera != null) mainCamera.GetComponent<Camera>().fieldOfView = 60f;
        if (weaponCamera != null) weaponCamera.GetComponent<Camera>().fieldOfView = 50f;
    }

    public virtual void Start()
    {
        weaponCamera = GameObject.FindWithTag("WeaponCamera");
        mainCamera = GameObject.FindWithTag("MainCamera");
        player = GameObject.FindWithTag("Player");
        
        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;
        
        bulletsLeft = bulletsPerMag;
        currentMode = firstMode;
        fireRate = fireRateFirstMode;
        aiming = false;
        if (ammoMode == Ammo.Bullets) magazines *= bulletsPerMag;
    }

    public virtual void Update()
    {
        // БЕЗОПАСНОЕ ОБНОВЛЕНИЕ ПАТРОНОВ
        if (txt != null && item != null)
        {
            if (firstMode == fireMode.launcher) txt.Text = string.Empty + item.a5;
            else txt.Text = string.Empty + item.a1;
        }

        if (selected)
        {
            if (mbt != null && mbt.btpress)
            {
                if (currentMode == fireMode.semi) fireSemi();
                if (currentMode == fireMode.launcher) fireLauncher();
                if (currentMode == fireMode.burst) StartCoroutine(fireBurst());
                
                if (item != null && item.a1 > 0) isFiring = true;
            }
            if (mbt != null && mbt.btactive && currentMode == fireMode.auto)
            {
                fireSemi();
                if (item != null && item.a1 > 0) isFiring = true;
            }
            if (Input.GetButtonDown("Reload") || Input.GetKeyDown(KeyCode.R))
            {
                StartCoroutine(Reload());
            }
        }

        bool turnedOff = mbt != null && mbt.turnedoff1;
        if (turnedOff && !Input.GetButton("Run") && !reloading)
        {
            if (!aiming)
            {
                aiming = true;
                curVect = aimPosition - base.transform.localPosition;
            }
            if (base.transform.localPosition != aimPosition && aiming)
            {
                if (!(Mathf.Abs(Vector3.Distance(base.transform.localPosition, aimPosition)) >= curVect.magnitude / aimSpeed * Time.deltaTime))
                    base.transform.localPosition = aimPosition;
                else
                    base.transform.localPosition += curVect / aimSpeed * Time.deltaTime;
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
                base.transform.localPosition = hipPosition;
            else
                base.transform.localPosition += curVect / aimSpeed * Time.deltaTime;
        }

        if (aiming)
        {
            maximumInaccuracy = maxInaccuracyAIM;
            baseInaccuracy = baseInaccuracyAIM;
            if (mainCamera != null)
            {
                Camera cam = mainCamera.GetComponent<Camera>();
                cam.fieldOfView -= (float)FOV * Time.deltaTime / zoomSpeed;
                if (cam.fieldOfView < FOV) cam.fieldOfView = FOV;
            }
            if (weaponCamera != null)
            {
                Camera wCam = weaponCamera.GetComponent<Camera>();
                wCam.fieldOfView -= 40f * Time.deltaTime / zoomSpeed;
                if (wCam.fieldOfView < 40f) wCam.fieldOfView = 40f;
            }
        }
        else
        {
            maximumInaccuracy = maxInaccuracyHIP;
            baseInaccuracy = baseInaccuracyHIP;
            if (mainCamera != null)
            {
                Camera cam = mainCamera.GetComponent<Camera>();
                cam.fieldOfView += 60f * Time.deltaTime / 0.5f;
                if (cam.fieldOfView > 60f) cam.fieldOfView = 60f;
            }
            if (weaponCamera != null)
            {
                Camera wCam = weaponCamera.GetComponent<Camera>();
                wCam.fieldOfView += 50f * Time.deltaTime / 0.5f;
                if (wCam.fieldOfView > 50f) wCam.fieldOfView = 50f;
            }
        }

        if (player != null)
        {
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                if (rb.velocity.magnitude > 3f) triggerTime += inaccuracyDecreaseOverTime;
                if (!isFiring && rb.velocity.magnitude < 3f) triggerTime -= inaccuracyDecreaseOverTime;
            }
        }

        if (isFiring) triggerTime += inaccuracyIncreaseOverTime;
        if (triggerTime > maximumInaccuracy) triggerTime = maximumInaccuracy;
        if (triggerTime < baseInaccuracy) triggerTime = baseInaccuracy;
        if (nextFireTime > Time.time) isFiring = false;

        if (Input.GetButtonDown("switchFireMode") && secondMode != fireMode.none && canSwicthMode)
        {
            if (currentMode != firstMode) StartCoroutine(FirstFireMode());
            else StartCoroutine(SecondFireMode());
        }
    }

    public virtual void LateUpdate()
    {
        if (muzzleFlash == null || muzzleLight == null) return;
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
        if (!selected || mySkin == null) return;
        GUI.skin = mySkin;
    }

    public virtual IEnumerator FirstFireMode() { return new _0024FirstFireMode_0024723(this).GetEnumerator(); }
    public virtual IEnumerator SecondFireMode() { return new _0024SecondFireMode_0024726(this).GetEnumerator(); }

    public virtual void fireSemi()
    {
        if (item == null) return;
        if (item.weapon0 != 1 && (reloading || item.a1 <= 0))
        {
            if (item.a1 == 0) StartCoroutine(OutOfAmmo());
            return;
        }
        if (!(Time.time - fireRate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime;
        while (nextFireTime < Time.time)
        {
            StartCoroutine(fireOneBullet());
            nextFireTime = Time.time + fireRate;
        }
    }

    public virtual void fireLauncher()
    {
        if (item == null) return;
        if (item.weapon4 != 1 && (reloading || item.a5 <= 0))
        {
            if (item.a5 == 0) StartCoroutine(OutOfAmmo());
            return;
        }
        if (!(Time.time - fireRate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime;
        while (nextFireTime < Time.time)
        {
            fireProjectile();
            nextFireTime = Time.time + fireRate;
        }
    }

    public virtual IEnumerator fireBurst() { return new _0024fireBurst_0024729(this).GetEnumerator(); }
    public virtual IEnumerator fireOneBullet() { return new _0024fireOneBullet_0024733(this).GetEnumerator(); }

    public virtual AudioSource PlayAudioClip(AudioClip clip, Vector3 position, float volume)
    {
        GameObject gameObject = new GameObject("One shot audio");
        gameObject.transform.position = position;
        AudioSource audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
        audioSource.Play();
        UnityEngine.Object.Destroy(gameObject, clip.length);
        return audioSource;
    }

    public virtual void fireProjectile()
    {
        if (item != null && item.a5 >= 1 && !draw && !launcjerReload && projectilePrefab != null && launchPosition != null)
        {
            Rigidbody rb = UnityEngine.Object.Instantiate(projectilePrefab, launchPosition.transform.position, launchPosition.transform.rotation);
            PlayAnimationSafe(fireLauncherAnimGO, "FireGL", false);
            rb.velocity = base.transform.TransformDirection(new Vector3(0f, 0f, projectSpeed));
            
            if (target != null)
            {
                Collider col1 = rb.GetComponent<Collider>();
                Collider col2 = target.GetComponent<Collider>();
                if (col1 != null && col2 != null) Physics.IgnoreCollision(col1, col2);
            }
            if (item.weapon4 != 1) item.a5--;
            if (canReloadLauncher) StartCoroutine(ReloadLauncher());
        }
    }

    public virtual IEnumerator OutOfAmmo() { return new _0024OutOfAmmo_0024747(this).GetEnumerator(); }
    public virtual IEnumerator ReloadLauncher() { return new _0024ReloadLauncher_0024750(this).GetEnumerator(); }
    public virtual IEnumerator DisableProjectileRenderer() { return new _0024DisableProjectileRenderer_0024753(this).GetEnumerator(); }

    public virtual void EnableProjectileRenderer()
    {
        if (rocket != null) rocket.GetComponent<Renderer>().enabled = true;
    }

    public virtual IEnumerator Reload() { return new _0024Reload_0024756(this).GetEnumerator(); }

    public virtual void KickBack()
    {
        if (kickGO != null)
            kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
    }

    public virtual IEnumerator DrawWeapon() { return new _0024DrawWeapon_0024760(this).GetEnumerator(); }

    public virtual void Deselect()
    {
        StopAllCoroutines();
        ResetWeaponState();
        if (mainCamera != null) mainCamera.GetComponent<Camera>().fieldOfView = 60f;
        if (weaponCamera != null) weaponCamera.GetComponent<Camera>().fieldOfView = 50f;
        base.transform.localPosition = hipPosition;
        
        if (firstMode == fireMode.launcher && item != null)
        {
            if (item.a5 > 0 && rocket != null)
            {
                rocket.GetComponent<Renderer>().enabled = true;
                launcjerReload = false;
            }
            else if (rocket != null && item.a5 == 0)
            {
                rocket.GetComponent<Renderer>().enabled = false;
            }
        }
    }

    public virtual void Main() { }

    private void PlayWeaponAnimation(string clipName, bool rewind, float speed = 1f, bool crossFade = false)
    {
        PlayAnimationSafe(weaponAnim, clipName, rewind, speed, crossFade);
    }

    private void PlayAnimationSafe(GameObject targetObj, string clipName, bool rewind, float speed = 1f, bool crossFade = false)
    {
        if (targetObj == null) return;
        Animation animation = targetObj.GetComponent<Animation>();
        if (animation == null) return;

        AnimationState state = null;
        if (animation[clipName] != null) state = animation[clipName];
        else
        {
            foreach (AnimationState animState in animation)
            {
                if (animState.name.StartsWith(clipName, StringComparison.OrdinalIgnoreCase))
                {
                    state = animState;
                    break;
                }
            }
        }

        if (state == null)
        {
            if (string.Equals(clipName, "Fire", StringComparison.OrdinalIgnoreCase) && animation.clip != null)
                state = animation[animation.clip.name];
            else return;
        }

        state.speed = speed;
        if (rewind && !crossFade) animation.Rewind(state.name);
        if (crossFade) animation.CrossFade(state.name);
        else animation.Play(state.name);
    }
}