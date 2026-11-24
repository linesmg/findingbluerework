using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class WeaponScriptNEW2 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024FirstFireMode_0024803 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW2 _0024self__0024804;

			public _0024(WeaponScriptNEW2 self_)
			{
				_0024self__0024804 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024804.canSwicthMode = false;
						_0024self__0024804.selected = false;
						_0024self__0024804.weaponAnim.GetComponent<Animation>().Rewind("SwitchAnim");
						_0024self__0024804.weaponAnim.GetComponent<Animation>().Play("SwitchAnim");
						_0024self__0024804.GetComponent<AudioSource>().clip = _0024self__0024804.switchModeSound;
						_0024self__0024804.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_010d;
					}
				}
				else
				{
					_0024self__0024804.currentMode = _0024self__0024804.firstMode;
					_0024self__0024804.fireRate = _0024self__0024804.fireRateFirstMode;
					_0024self__0024804.selected = true;
					_0024self__0024804.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_010d;
				IL_010d:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW2 _0024self__0024805;

		public _0024FirstFireMode_0024803(WeaponScriptNEW2 self_)
		{
			_0024self__0024805 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024805);
		}
	}

	[Serializable]
	internal sealed class _0024SecondFireMode_0024806 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW2 _0024self__0024807;

			public _0024(WeaponScriptNEW2 self_)
			{
				_0024self__0024807 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024807.canSwicthMode = false;
						_0024self__0024807.selected = false;
						_0024self__0024807.GetComponent<AudioSource>().clip = _0024self__0024807.switchModeSound;
						_0024self__0024807.GetComponent<AudioSource>().Play();
						_0024self__0024807.weaponAnim.GetComponent<Animation>().Play("SwitchAnim");
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_00f3;
					}
				}
				else
				{
					_0024self__0024807.currentMode = _0024self__0024807.secondMode;
					_0024self__0024807.fireRate = _0024self__0024807.fireRateSecondMode;
					_0024self__0024807.selected = true;
					_0024self__0024807.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00f3;
				IL_00f3:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW2 _0024self__0024808;

		public _0024SecondFireMode_0024806(WeaponScriptNEW2 self_)
		{
			_0024self__0024808 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024808);
		}
	}

	[Serializable]
	internal sealed class _0024fireBurst_0024809 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal itemStatus _0024item_0024810;

			internal int _0024shotCounter_0024811;

			internal WeaponScriptNEW2 _0024self__0024812;

			public _0024(WeaponScriptNEW2 self_)
			{
				_0024self__0024812 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				if (state == 2)
				{
					goto IL_00fb;
				}
				if (state != 1)
				{
					_0024item_0024810 = null;
					_0024item_0024810 = (itemStatus)GameObject.Find("02ItemStatus").GetComponent("itemStatus");
					_0024shotCounter_0024811 = 0;
					if (!_0024self__0024812.reloading && !_0024self__0024812.bursting && _0024item_0024810.a2 > 0)
					{
						if (!(Time.time - _0024self__0024812.fireRate <= _0024self__0024812.nextFireTime))
						{
							_0024self__0024812.nextFireTime = Time.time - Time.deltaTime;
						}
						if (!(Time.time <= _0024self__0024812.nextFireTime))
						{
							goto IL_00fb;
						}
						goto IL_01a4;
					}
					if (_0024item_0024810.a2 <= 0)
					{
						_0024self__0024812.StartCoroutine(_0024self__0024812.OutOfAmmo());
					}
				}
				goto IL_019d;
				IL_01a4:
				_0024self__0024812.bursting = false;
				YieldDefault(1);
				goto IL_019d;
				IL_01bd:
				int num;
				return (byte)num != 0;
				IL_00fb:
				if (_0024shotCounter_0024811 < _0024self__0024812.shotsPerBurst)
				{
					_0024self__0024812.bursting = true;
					_0024shotCounter_0024811++;
					if (_0024item_0024810.a2 > 0)
					{
						_0024self__0024812.StartCoroutine(_0024self__0024812.fireOneBullet());
					}
					num = (Yield(2, new WaitForSeconds(_0024self__0024812.burstTime)) ? 1 : 0);
					goto IL_01bd;
				}
				_0024self__0024812.nextFireTime = Time.time + _0024self__0024812.fireRate;
				goto IL_01a4;
				IL_019d:
				num = 0;
				goto IL_01bd;
			}
		}

		internal WeaponScriptNEW2 _0024self__0024813;

		public _0024fireBurst_0024809(WeaponScriptNEW2 self_)
		{
			_0024self__0024813 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024813);
		}
	}

	[Serializable]
	internal sealed class _0024fireOneBullet_0024814 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal itemStatus _0024item_0024815;

			internal Vector3 _0024direction_0024816;

			internal RaycastHit _0024hit_0024817;

			internal Vector3 _0024position_0024818;

			internal Vector3 _0024contact_0024819;

			internal Quaternion _0024rotation_0024820;

			internal GameObject _0024default1_0024821;

			internal GameObject _0024bulletHole_0024822;

			internal GameObject _0024woodHole_0024823;

			internal GameObject _0024metalHole_0024824;

			internal GameObject _0024dirtHole_0024825;

			internal GameObject _0024bloodHole_0024826;

			internal WeaponScriptNEW2 _0024self__0024827;

			public _0024(WeaponScriptNEW2 self_)
			{
				_0024self__0024827 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024item_0024815 = null;
						_0024item_0024815 = (itemStatus)GameObject.Find("02ItemStatus").GetComponent("itemStatus");
						if (!(_0024self__0024827.nextFireTime > Time.time) && !_0024self__0024827.draw)
						{
							_0024direction_0024816 = _0024self__0024827.gameObject.transform.TransformDirection(new Vector3(UnityEngine.Random.Range(-0.01f, 0.01f) * _0024self__0024827.triggerTime, UnityEngine.Random.Range(-0.01f, 0.01f) * _0024self__0024827.triggerTime, 1f));
							_0024hit_0024817 = default(RaycastHit);
							_0024position_0024818 = _0024self__0024827.transform.parent.position;
							if (Physics.Raycast(_0024position_0024818, _0024direction_0024816, out _0024hit_0024817, _0024self__0024827.range, _0024self__0024827.layerMask.value))
							{
								_0024contact_0024819 = _0024hit_0024817.point;
								_0024rotation_0024820 = Quaternion.FromToRotation(Vector3.up, _0024hit_0024817.normal);
								if ((bool)_0024hit_0024817.rigidbody && _0024hit_0024817.transform.tag != "Player")
								{
									_0024hit_0024817.rigidbody.AddForceAtPosition(_0024self__0024827.force * _0024direction_0024816, _0024hit_0024817.point);
								}
								if (_0024hit_0024817.transform.tag == "Untagged")
								{
									_0024default1_0024821 = UnityEngine.Object.Instantiate(_0024self__0024827.untagged, _0024contact_0024819, _0024rotation_0024820);
									_0024hit_0024817.collider.SendMessageUpwards("ApplyDamage", _0024self__0024827.damage, SendMessageOptions.DontRequireReceiver);
									_0024default1_0024821.transform.parent = _0024hit_0024817.transform;
								}
								if (_0024hit_0024817.transform.tag == "Concrete")
								{
									_0024bulletHole_0024822 = UnityEngine.Object.Instantiate(_0024self__0024827.Concrete, _0024contact_0024819, _0024rotation_0024820);
									_0024hit_0024817.collider.SendMessageUpwards("ApplyDamage", _0024self__0024827.damage, SendMessageOptions.DontRequireReceiver);
									_0024bulletHole_0024822.transform.parent = _0024hit_0024817.transform;
								}
								if (_0024hit_0024817.transform.tag == "Wood")
								{
									_0024woodHole_0024823 = UnityEngine.Object.Instantiate(_0024self__0024827.Wood, _0024contact_0024819, _0024rotation_0024820);
									_0024hit_0024817.collider.SendMessageUpwards("ApplyDamage", _0024self__0024827.damage, SendMessageOptions.DontRequireReceiver);
									_0024woodHole_0024823.transform.parent = _0024hit_0024817.transform;
								}
								if (_0024hit_0024817.transform.tag == "Metal")
								{
									_0024metalHole_0024824 = UnityEngine.Object.Instantiate(_0024self__0024827.Metal, _0024contact_0024819, _0024rotation_0024820);
									_0024hit_0024817.collider.SendMessageUpwards("ApplyDamage", _0024self__0024827.damage, SendMessageOptions.DontRequireReceiver);
									_0024metalHole_0024824.transform.parent = _0024hit_0024817.transform;
								}
								if (_0024hit_0024817.transform.tag == "Dirt")
								{
									_0024dirtHole_0024825 = UnityEngine.Object.Instantiate(_0024self__0024827.Dirt, _0024contact_0024819, _0024rotation_0024820);
									_0024hit_0024817.collider.SendMessageUpwards("ApplyDamage", _0024self__0024827.damage, SendMessageOptions.DontRequireReceiver);
									_0024dirtHole_0024825.transform.parent = _0024hit_0024817.transform;
								}
								if (_0024hit_0024817.transform.tag == "canBeUsed")
								{
									_0024hit_0024817.collider.SendMessageUpwards("ApplyDamage", _0024self__0024827.damage, SendMessageOptions.DontRequireReceiver);
								}
								if (_0024hit_0024817.transform.tag == "Enemy")
								{
									_0024hit_0024817.collider.SendMessageUpwards("ApplyDamage", _0024self__0024827.damage, SendMessageOptions.DontRequireReceiver);
									num = (Yield(2, new WaitForSeconds(0.01f)) ? 1 : 0);
									goto IL_0662;
								}
							}
							goto IL_05c6;
						}
						if (_0024item_0024815.a2 <= 0)
						{
							_0024self__0024827.StartCoroutine(_0024self__0024827.OutOfAmmo());
						}
					}
					goto IL_05bf;
				}
				_0024bloodHole_0024826 = UnityEngine.Object.Instantiate(_0024self__0024827.Blood, _0024contact_0024819, _0024rotation_0024820);
				if (Physics.Raycast(_0024position_0024818, _0024direction_0024816, out _0024hit_0024817, _0024self__0024827.range, _0024self__0024827.layerMask.value) && (bool)_0024hit_0024817.rigidbody)
				{
					_0024hit_0024817.rigidbody.AddForceAtPosition(_0024self__0024827.force * _0024direction_0024816, _0024hit_0024817.point);
				}
				goto IL_05c6;
				IL_05c6:
				_0024self__0024827.PlayAudioClip(_0024self__0024827.soundFire, _0024self__0024827.transform.position, 0.7f);
				_0024self__0024827.m_LastFrameShot = Time.frameCount;
				_0024self__0024827.weaponAnim.GetComponent<Animation>().Rewind("Fire");
				_0024self__0024827.weaponAnim.GetComponent<Animation>().Play("Fire");
				_0024self__0024827.KickBack();
				_0024item_0024815.a2--;
				YieldDefault(1);
				goto IL_05bf;
				IL_05bf:
				num = 0;
				goto IL_0662;
				IL_0662:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW2 _0024self__0024828;

		public _0024fireOneBullet_0024814(WeaponScriptNEW2 self_)
		{
			_0024self__0024828 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024828);
		}
	}

	[Serializable]
	internal sealed class _0024OutOfAmmo_0024829 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW2 _0024self__0024830;

			public _0024(WeaponScriptNEW2 self_)
			{
				_0024self__0024830 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1 && !_0024self__0024830.reloading && !_0024self__0024830.playing)
					{
						_0024self__0024830.playing = true;
						_0024self__0024830.PlayAudioClip(_0024self__0024830.soundEmpty, _0024self__0024830.transform.position, 0.7f);
						_0024self__0024830.weaponAnim.GetComponent<Animation>()["Fire"].speed = 2f;
						_0024self__0024830.weaponAnim.GetComponent<Animation>().Rewind("Fire");
						_0024self__0024830.weaponAnim.GetComponent<Animation>().Play("Fire");
						num = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
						goto IL_0113;
					}
				}
				else
				{
					_0024self__0024830.playing = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_0113;
				IL_0113:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW2 _0024self__0024831;

		public _0024OutOfAmmo_0024829(WeaponScriptNEW2 self_)
		{
			_0024self__0024831 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024831);
		}
	}

	[Serializable]
	internal sealed class _0024ReloadLauncher_0024832 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW2 _0024self__0024833;

			public _0024(WeaponScriptNEW2 self_)
			{
				_0024self__0024833 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024833.projectiles > 0)
					{
						_0024self__0024833.launcjerReload = true;
						_0024self__0024833.canSwicthMode = false;
						_0024self__0024833.StartCoroutine(_0024self__0024833.DisableProjectileRenderer());
						num = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					if (_0024self__0024833.rocket != null && _0024self__0024833.projectiles == 0)
					{
						_0024self__0024833.rocket.GetComponent<Renderer>().enabled = false;
					}
					goto IL_0162;
				case 2:
					_0024self__0024833.GetComponent<AudioSource>().PlayOneShot(_0024self__0024833.soundReloadLauncher);
					_0024self__0024833.weaponAnim.GetComponent<Animation>().Play("Draw", PlayMode.StopAll);
					_0024self__0024833.weaponAnim.GetComponent<Animation>().CrossFade("Draw");
					num = (Yield(3, new WaitForSeconds(_0024self__0024833.launcherReloadTime)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024833.canSwicthMode = true;
					_0024self__0024833.launcjerReload = false;
					goto IL_0162;
				case 1:
					{
						num = 0;
						break;
					}
					IL_0162:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW2 _0024self__0024834;

		public _0024ReloadLauncher_0024832(WeaponScriptNEW2 self_)
		{
			_0024self__0024834 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024834);
		}
	}

	[Serializable]
	internal sealed class _0024DisableProjectileRenderer_0024835 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW2 _0024self__0024836;

			public _0024(WeaponScriptNEW2 self_)
			{
				_0024self__0024836 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						if (_0024self__0024836.rocket != null)
						{
							_0024self__0024836.rocket.GetComponent<Renderer>().enabled = false;
						}
						num = (Yield(2, new WaitForSeconds(_0024self__0024836.launcherReloadTime / 1.5f)) ? 1 : 0);
						goto IL_00b5;
					}
				}
				else
				{
					if (_0024self__0024836.rocket != null)
					{
						_0024self__0024836.rocket.GetComponent<Renderer>().enabled = true;
					}
					YieldDefault(1);
				}
				num = 0;
				goto IL_00b5;
				IL_00b5:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW2 _0024self__0024837;

		public _0024DisableProjectileRenderer_0024835(WeaponScriptNEW2 self_)
		{
			_0024self__0024837 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024837);
		}
	}

	[Serializable]
	internal sealed class _0024Reload_0024838 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal itemStatus _0024item_0024839;

			internal int _0024bullet_0024840;

			internal WeaponScriptNEW2 _0024self__0024841;

			public _0024(WeaponScriptNEW2 self_)
			{
				_0024self__0024841 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					_0024item_0024839 = null;
					_0024item_0024839 = (itemStatus)GameObject.Find("02ItemStatus").GetComponent("itemStatus");
					if (_0024self__0024841.reloading)
					{
						goto case 1;
					}
					if (_0024self__0024841.ammoMode == Ammo.Magazines)
					{
						_0024self__0024841.reloading = true;
						_0024self__0024841.canSwicthMode = false;
						if (_0024self__0024841.magazines > 0 && _0024item_0024839.a2 != _0024self__0024841.bulletsPerMag)
						{
							_0024self__0024841.weaponAnim.GetComponent<Animation>()["Reload"].speed = _0024self__0024841.reloadAnimSpeed;
							_0024self__0024841.weaponAnim.GetComponent<Animation>().Play("Reload", PlayMode.StopAll);
							_0024self__0024841.weaponAnim.GetComponent<Animation>().CrossFade("Reload");
							_0024self__0024841.GetComponent<AudioSource>().PlayOneShot(_0024self__0024841.soundReload);
							num = (Yield(2, new WaitForSeconds(_0024self__0024841.reloadTime)) ? 1 : 0);
							break;
						}
						goto IL_027c;
					}
					goto IL_02a5;
				case 2:
					_0024self__0024841.magazines--;
					_0024item_0024839.a2 = _0024self__0024841.bulletsPerMag;
					goto IL_027c;
				case 3:
					_0024self__0024841.magazines -= _0024self__0024841.bulletsPerMag - _0024item_0024839.a2;
					_0024item_0024839.a2 = _0024self__0024841.bulletsPerMag;
					_0024self__0024841.canSwicthMode = true;
					_0024self__0024841.reloading = false;
					goto case 1;
				case 4:
					_0024bullet_0024840 = Mathf.Clamp(_0024self__0024841.bulletsPerMag, _0024self__0024841.magazines, _0024item_0024839.a2 + _0024self__0024841.magazines);
					_0024self__0024841.magazines -= _0024bullet_0024840 - _0024item_0024839.a2;
					_0024item_0024839.a2 = _0024bullet_0024840;
					_0024self__0024841.canSwicthMode = true;
					_0024self__0024841.reloading = false;
					goto case 1;
				case 1:
					{
						num = 0;
						break;
					}
					IL_027c:
					_0024self__0024841.reloading = false;
					_0024self__0024841.canSwicthMode = true;
					_0024self__0024841.isFiring = false;
					goto IL_02a5;
					IL_02a5:
					if (_0024self__0024841.ammoMode == Ammo.Bullets && _0024self__0024841.magazines > 0 && _0024item_0024839.a2 != _0024self__0024841.bulletsPerMag)
					{
						if (_0024self__0024841.magazines > _0024self__0024841.bulletsPerMag)
						{
							_0024self__0024841.canSwicthMode = false;
							_0024self__0024841.reloading = true;
							_0024self__0024841.weaponAnim.GetComponent<Animation>()["Reload"].speed = _0024self__0024841.reloadAnimSpeed;
							_0024self__0024841.weaponAnim.GetComponent<Animation>().Play("Reload", PlayMode.StopAll);
							_0024self__0024841.weaponAnim.GetComponent<Animation>().CrossFade("Reload");
							_0024self__0024841.GetComponent<AudioSource>().PlayOneShot(_0024self__0024841.soundReload);
							num = (Yield(3, new WaitForSeconds(_0024self__0024841.reloadTime)) ? 1 : 0);
						}
						else
						{
							_0024self__0024841.canSwicthMode = false;
							_0024self__0024841.reloading = true;
							_0024self__0024841.weaponAnim.GetComponent<Animation>()["Reload"].speed = _0024self__0024841.reloadAnimSpeed;
							_0024self__0024841.weaponAnim.GetComponent<Animation>().Play("Reload", PlayMode.StopAll);
							_0024self__0024841.weaponAnim.GetComponent<Animation>().CrossFade("Reload");
							_0024self__0024841.GetComponent<AudioSource>().PlayOneShot(_0024self__0024841.soundReload);
							num = (Yield(4, new WaitForSeconds(_0024self__0024841.reloadTime)) ? 1 : 0);
						}
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW2 _0024self__0024842;

		public _0024Reload_0024838(WeaponScriptNEW2 self_)
		{
			_0024self__0024842 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024842);
		}
	}

	[Serializable]
	internal sealed class _0024DrawWeapon_0024843 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal WeaponScriptNEW2 _0024self__0024844;

			public _0024(WeaponScriptNEW2 self_)
			{
				_0024self__0024844 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024844.draw = true;
						_0024self__0024844.canSwicthMode = false;
						_0024self__0024844.GetComponent<AudioSource>().clip = _0024self__0024844.soundDraw;
						_0024self__0024844.GetComponent<AudioSource>().Play();
						_0024self__0024844.weaponAnim.GetComponent<Animation>().Play("Draw", PlayMode.StopAll);
						_0024self__0024844.weaponAnim.GetComponent<Animation>().CrossFade("Draw");
						num = (Yield(2, new WaitForSeconds(_0024self__0024844.drawTime)) ? 1 : 0);
						goto IL_0100;
					}
				}
				else
				{
					_0024self__0024844.draw = false;
					_0024self__0024844.reloading = false;
					_0024self__0024844.canSwicthMode = true;
					_0024self__0024844.selected = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_0100;
				IL_0100:
				return (byte)num != 0;
			}
		}

		internal WeaponScriptNEW2 _0024self__0024845;

		public _0024DrawWeapon_0024843(WeaponScriptNEW2 self_)
		{
			_0024self__0024845 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024845);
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

	public WeaponScriptNEW2()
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
		itemStatus itemStatus2 = null;
		itemStatus2 = (itemStatus)GameObject.Find("02ItemStatus").GetComponent("itemStatus");
		if (firstMode == fireMode.launcher)
		{
			txt.Text = string.Empty + projectiles;
		}
		else
		{
			txt.Text = "BULLETS:" + itemStatus2.a2;
		}
		EZButtoncs eZButtoncs = null;
		eZButtoncs = (EZButtoncs)GameObject.Find("EZButtonController").GetComponent("EZButtoncs");
		if (selected)
		{
			txt.Hide(false);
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
				if (itemStatus2.a2 > 0)
				{
					isFiring = true;
				}
			}
			if (eZButtoncs.btactive && currentMode == fireMode.auto)
			{
				fireSemi();
				if (itemStatus2.a2 > 0)
				{
					isFiring = true;
				}
			}
			if (Input.GetButtonDown("Reload"))
			{
				StartCoroutine(Reload());
			}
		}
		if (eZButtoncs.turnedoff1 && !Input.GetButton("Run") && !reloading)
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
		return new _0024FirstFireMode_0024803(this).GetEnumerator();
	}

	public virtual IEnumerator SecondFireMode()
	{
		return new _0024SecondFireMode_0024806(this).GetEnumerator();
	}

	public virtual void fireSemi()
	{
		itemStatus itemStatus2 = null;
		itemStatus2 = (itemStatus)GameObject.Find("02ItemStatus").GetComponent("itemStatus");
		if (reloading || itemStatus2.a2 <= 0)
		{
			if (itemStatus2.a2 == 0)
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
		return new _0024fireBurst_0024809(this).GetEnumerator();
	}

	public virtual IEnumerator fireOneBullet()
	{
		return new _0024fireOneBullet_0024814(this).GetEnumerator();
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
		return new _0024OutOfAmmo_0024829(this).GetEnumerator();
	}

	public virtual IEnumerator ReloadLauncher()
	{
		return new _0024ReloadLauncher_0024832(this).GetEnumerator();
	}

	public virtual IEnumerator DisableProjectileRenderer()
	{
		return new _0024DisableProjectileRenderer_0024835(this).GetEnumerator();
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
		return new _0024Reload_0024838(this).GetEnumerator();
	}

	public virtual void KickBack()
	{
		kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
	}

	public virtual IEnumerator DrawWeapon()
	{
		return new _0024DrawWeapon_0024843(this).GetEnumerator();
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
