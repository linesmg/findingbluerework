using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class HeliWeapon : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024FirstFireMode_0024573 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal HeliWeapon _0024self__0024574;

			public _0024(HeliWeapon self_)
			{
				_0024self__0024574 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024574.canSwicthMode = false;
						_0024self__0024574.selected = false;
						_0024self__0024574.GetComponent<AudioSource>().clip = _0024self__0024574.switchModeSound;
						_0024self__0024574.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_00d8;
					}
				}
				else
				{
					_0024self__0024574.currentMode = _0024self__0024574.firstMode;
					_0024self__0024574.fireRate = _0024self__0024574.fireRateFirstMode;
					_0024self__0024574.selected = true;
					_0024self__0024574.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00d8;
				IL_00d8:
				return (byte)num != 0;
			}
		}

		internal HeliWeapon _0024self__0024575;

		public _0024FirstFireMode_0024573(HeliWeapon self_)
		{
			_0024self__0024575 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024575);
		}
	}

	[Serializable]
	internal sealed class _0024SecondFireMode_0024576 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal HeliWeapon _0024self__0024577;

			public _0024(HeliWeapon self_)
			{
				_0024self__0024577 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024577.canSwicthMode = false;
						_0024self__0024577.selected = false;
						_0024self__0024577.GetComponent<AudioSource>().clip = _0024self__0024577.switchModeSound;
						_0024self__0024577.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_00d8;
					}
				}
				else
				{
					_0024self__0024577.currentMode = _0024self__0024577.secondMode;
					_0024self__0024577.fireRate = _0024self__0024577.fireRateSecondMode;
					_0024self__0024577.selected = true;
					_0024self__0024577.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00d8;
				IL_00d8:
				return (byte)num != 0;
			}
		}

		internal HeliWeapon _0024self__0024578;

		public _0024SecondFireMode_0024576(HeliWeapon self_)
		{
			_0024self__0024578 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024578);
		}
	}

	[Serializable]
	internal sealed class _0024fireBurst_0024579 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024shotCounter_0024580;

			internal HeliWeapon _0024self__0024581;

			public _0024(HeliWeapon self_)
			{
				_0024self__0024581 = self_;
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
					_0024shotCounter_0024580 = 0;
					if (!_0024self__0024581.reloading && !_0024self__0024581.bursting && _0024self__0024581.bulletsLeft > 0)
					{
						if (!(Time.time - _0024self__0024581.fireRate <= _0024self__0024581.nextFireTime))
						{
							_0024self__0024581.nextFireTime = Time.time - Time.deltaTime;
						}
						if (!(Time.time <= _0024self__0024581.nextFireTime))
						{
							goto IL_00d5;
						}
						goto IL_017e;
					}
					if (_0024self__0024581.bulletsLeft <= 0)
					{
						_0024self__0024581.StartCoroutine(_0024self__0024581.OutOfAmmo());
					}
				}
				goto IL_0177;
				IL_017e:
				_0024self__0024581.bursting = false;
				YieldDefault(1);
				goto IL_0177;
				IL_0197:
				int num;
				return (byte)num != 0;
				IL_00d5:
				if (_0024shotCounter_0024580 < _0024self__0024581.shotsPerBurst)
				{
					_0024self__0024581.bursting = true;
					_0024shotCounter_0024580++;
					if (_0024self__0024581.bulletsLeft > 0)
					{
						_0024self__0024581.StartCoroutine(_0024self__0024581.fireOneBullet());
					}
					num = (Yield(2, new WaitForSeconds(_0024self__0024581.burstTime)) ? 1 : 0);
					goto IL_0197;
				}
				_0024self__0024581.nextFireTime = Time.time + _0024self__0024581.fireRate;
				goto IL_017e;
				IL_0177:
				num = 0;
				goto IL_0197;
			}
		}

		internal HeliWeapon _0024self__0024582;

		public _0024fireBurst_0024579(HeliWeapon self_)
		{
			_0024self__0024582 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024582);
		}
	}

	[Serializable]
	internal sealed class _0024fireOneBullet_0024583 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Vector3 _0024direction_0024584;

			internal RaycastHit _0024hit_0024585;

			internal Vector3 _0024position_0024586;

			internal Vector3 _0024contact_0024587;

			internal Quaternion _0024rotation_0024588;

			internal GameObject _0024default1_0024589;

			internal GameObject _0024bulletHole_0024590;

			internal GameObject _0024woodHole_0024591;

			internal GameObject _0024metalHole_0024592;

			internal GameObject _0024dirtHole_0024593;

			internal GameObject _0024bloodHole_0024594;

			internal HeliWeapon _0024self__0024595;

			public _0024(HeliWeapon self_)
			{
				_0024self__0024595 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						if (!(_0024self__0024595.nextFireTime > Time.time) && !_0024self__0024595.draw)
						{
							_0024direction_0024584 = _0024self__0024595.gameObject.transform.TransformDirection(new Vector3(UnityEngine.Random.Range(-0.01f, 0.01f) * _0024self__0024595.triggerTime, UnityEngine.Random.Range(-0.01f, 0.01f) * _0024self__0024595.triggerTime, 1f));
							_0024hit_0024585 = default(RaycastHit);
							_0024position_0024586 = _0024self__0024595.transform.parent.position;
							if (Physics.Raycast(_0024position_0024586, _0024direction_0024584, out _0024hit_0024585, _0024self__0024595.range, _0024self__0024595.layerMask.value))
							{
								_0024contact_0024587 = _0024hit_0024585.point + _0024hit_0024585.normal * 0.015f;
								_0024rotation_0024588 = Quaternion.FromToRotation(Vector3.up, _0024hit_0024585.normal);
								if ((bool)_0024hit_0024585.rigidbody)
								{
									_0024hit_0024585.rigidbody.AddForceAtPosition(_0024self__0024595.force * _0024direction_0024584, _0024hit_0024585.point);
								}
								if (_0024hit_0024585.transform.tag == "Untagged")
								{
									_0024default1_0024589 = UnityEngine.Object.Instantiate(_0024self__0024595.untagged, _0024contact_0024587, _0024rotation_0024588);
									_0024hit_0024585.collider.SendMessageUpwards("ApplyDamage", _0024self__0024595.damage, SendMessageOptions.DontRequireReceiver);
									_0024default1_0024589.transform.parent = _0024hit_0024585.transform;
								}
								if (_0024hit_0024585.transform.tag == "Concrete")
								{
									_0024bulletHole_0024590 = UnityEngine.Object.Instantiate(_0024self__0024595.Concrete, _0024contact_0024587, _0024rotation_0024588);
									_0024hit_0024585.collider.SendMessageUpwards("ApplyDamage", _0024self__0024595.damage, SendMessageOptions.DontRequireReceiver);
									_0024bulletHole_0024590.transform.parent = _0024hit_0024585.transform;
								}
								if (_0024hit_0024585.transform.tag == "Wood")
								{
									_0024woodHole_0024591 = UnityEngine.Object.Instantiate(_0024self__0024595.Wood, _0024contact_0024587, _0024rotation_0024588);
									_0024hit_0024585.collider.SendMessageUpwards("ApplyDamage", _0024self__0024595.damage, SendMessageOptions.DontRequireReceiver);
									_0024woodHole_0024591.transform.parent = _0024hit_0024585.transform;
								}
								if (_0024hit_0024585.transform.tag == "Metal")
								{
									_0024metalHole_0024592 = UnityEngine.Object.Instantiate(_0024self__0024595.Metal, _0024contact_0024587, _0024rotation_0024588);
									_0024hit_0024585.collider.SendMessageUpwards("ApplyDamage", _0024self__0024595.damage, SendMessageOptions.DontRequireReceiver);
									_0024metalHole_0024592.transform.parent = _0024hit_0024585.transform;
								}
								if (_0024hit_0024585.transform.tag == "Dirt")
								{
									_0024dirtHole_0024593 = UnityEngine.Object.Instantiate(_0024self__0024595.Dirt, _0024contact_0024587, _0024rotation_0024588);
									_0024hit_0024585.collider.SendMessageUpwards("ApplyDamage", _0024self__0024595.damage, SendMessageOptions.DontRequireReceiver);
									_0024dirtHole_0024593.transform.parent = _0024hit_0024585.transform;
								}
								if (_0024hit_0024585.transform.tag == "canBeUsed")
								{
									_0024hit_0024585.collider.SendMessageUpwards("ApplyDamage", _0024self__0024595.damage, SendMessageOptions.DontRequireReceiver);
								}
								if (_0024hit_0024585.transform.tag == "Enemy")
								{
									_0024hit_0024585.collider.SendMessageUpwards("ApplyDamage", _0024self__0024595.damage, SendMessageOptions.DontRequireReceiver);
									num = (Yield(2, new WaitForSeconds(0.01f)) ? 1 : 0);
									goto IL_05dd;
								}
							}
							goto IL_0581;
						}
						if (_0024self__0024595.bulletsLeft <= 0)
						{
							_0024self__0024595.StartCoroutine(_0024self__0024595.OutOfAmmo());
						}
					}
					goto IL_057a;
				}
				_0024bloodHole_0024594 = UnityEngine.Object.Instantiate(_0024self__0024595.Blood, _0024contact_0024587, _0024rotation_0024588);
				if (Physics.Raycast(_0024position_0024586, _0024direction_0024584, out _0024hit_0024585, _0024self__0024595.range, _0024self__0024595.layerMask.value) && (bool)_0024hit_0024585.rigidbody)
				{
					_0024hit_0024585.rigidbody.AddForceAtPosition(_0024self__0024595.force * _0024direction_0024584, _0024hit_0024585.point);
				}
				goto IL_0581;
				IL_0581:
				_0024self__0024595.PlayAudioClip(_0024self__0024595.soundFire, _0024self__0024595.transform.position, 0.7f);
				_0024self__0024595.m_LastFrameShot = Time.frameCount;
				_0024self__0024595.bulletsLeft--;
				YieldDefault(1);
				goto IL_057a;
				IL_057a:
				num = 0;
				goto IL_05dd;
				IL_05dd:
				return (byte)num != 0;
			}
		}

		internal HeliWeapon _0024self__0024596;

		public _0024fireOneBullet_0024583(HeliWeapon self_)
		{
			_0024self__0024596 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024596);
		}
	}

	[Serializable]
	internal sealed class _0024OutOfAmmo_0024597 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal HeliWeapon _0024self__0024598;

			public _0024(HeliWeapon self_)
			{
				_0024self__0024598 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1 && !_0024self__0024598.reloading && !_0024self__0024598.playing)
					{
						_0024self__0024598.playing = true;
						_0024self__0024598.PlayAudioClip(_0024self__0024598.soundEmpty, _0024self__0024598.transform.position, 0.7f);
						num = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
						goto IL_00ba;
					}
				}
				else
				{
					_0024self__0024598.playing = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00ba;
				IL_00ba:
				return (byte)num != 0;
			}
		}

		internal HeliWeapon _0024self__0024599;

		public _0024OutOfAmmo_0024597(HeliWeapon self_)
		{
			_0024self__0024599 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024599);
		}
	}

	[Serializable]
	internal sealed class _0024ReloadLauncher_0024600 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal HeliWeapon _0024self__0024601;

			public _0024(HeliWeapon self_)
			{
				_0024self__0024601 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024601.projectiles > 0)
					{
						_0024self__0024601.launcjerReload = true;
						_0024self__0024601.canSwicthMode = false;
						_0024self__0024601.StartCoroutine(_0024self__0024601.DisableProjectileRenderer());
						num = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					if (_0024self__0024601.rocket != null && _0024self__0024601.projectiles == 0)
					{
						_0024self__0024601.rocket.GetComponent<Renderer>().enabled = false;
					}
					goto IL_012c;
				case 2:
					_0024self__0024601.GetComponent<AudioSource>().PlayOneShot(_0024self__0024601.soundReloadLauncher);
					num = (Yield(3, new WaitForSeconds(_0024self__0024601.launcherReloadTime)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024601.canSwicthMode = true;
					_0024self__0024601.launcjerReload = false;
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

		internal HeliWeapon _0024self__0024602;

		public _0024ReloadLauncher_0024600(HeliWeapon self_)
		{
			_0024self__0024602 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024602);
		}
	}

	[Serializable]
	internal sealed class _0024DisableProjectileRenderer_0024603 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal HeliWeapon _0024self__0024604;

			public _0024(HeliWeapon self_)
			{
				_0024self__0024604 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						if (_0024self__0024604.rocket != null)
						{
							_0024self__0024604.rocket.GetComponent<Renderer>().enabled = false;
						}
						num = (Yield(2, new WaitForSeconds(_0024self__0024604.launcherReloadTime / 1.5f)) ? 1 : 0);
						goto IL_00b5;
					}
				}
				else
				{
					if (_0024self__0024604.rocket != null)
					{
						_0024self__0024604.rocket.GetComponent<Renderer>().enabled = true;
					}
					YieldDefault(1);
				}
				num = 0;
				goto IL_00b5;
				IL_00b5:
				return (byte)num != 0;
			}
		}

		internal HeliWeapon _0024self__0024605;

		public _0024DisableProjectileRenderer_0024603(HeliWeapon self_)
		{
			_0024self__0024605 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024605);
		}
	}

	[Serializable]
	internal sealed class _0024Reload_0024606 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024bullet_0024607;

			internal HeliWeapon _0024self__0024608;

			public _0024(HeliWeapon self_)
			{
				_0024self__0024608 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024608.reloading)
					{
						goto case 1;
					}
					if (_0024self__0024608.ammoMode == Ammo.Magazines)
					{
						_0024self__0024608.reloading = true;
						_0024self__0024608.canSwicthMode = false;
						if (_0024self__0024608.magazines > 0 && _0024self__0024608.bulletsLeft != _0024self__0024608.bulletsPerMag)
						{
							_0024self__0024608.GetComponent<AudioSource>().PlayOneShot(_0024self__0024608.soundReload);
							num = (Yield(2, new WaitForSeconds(_0024self__0024608.reloadTime)) ? 1 : 0);
							break;
						}
						goto IL_01f6;
					}
					goto IL_021f;
				case 2:
					_0024self__0024608.magazines--;
					_0024self__0024608.bulletsLeft = _0024self__0024608.bulletsPerMag;
					goto IL_01f6;
				case 3:
					_0024self__0024608.magazines -= _0024self__0024608.bulletsPerMag - _0024self__0024608.bulletsLeft;
					_0024self__0024608.bulletsLeft = _0024self__0024608.bulletsPerMag;
					_0024self__0024608.canSwicthMode = true;
					_0024self__0024608.reloading = false;
					goto case 1;
				case 4:
					_0024bullet_0024607 = Mathf.Clamp(_0024self__0024608.bulletsPerMag, _0024self__0024608.magazines, _0024self__0024608.bulletsLeft + _0024self__0024608.magazines);
					_0024self__0024608.magazines -= _0024bullet_0024607 - _0024self__0024608.bulletsLeft;
					_0024self__0024608.bulletsLeft = _0024bullet_0024607;
					_0024self__0024608.canSwicthMode = true;
					_0024self__0024608.reloading = false;
					goto case 1;
				case 1:
					{
						num = 0;
						break;
					}
					IL_01f6:
					_0024self__0024608.reloading = false;
					_0024self__0024608.canSwicthMode = true;
					_0024self__0024608.isFiring = false;
					goto IL_021f;
					IL_021f:
					if (_0024self__0024608.ammoMode == Ammo.Bullets && _0024self__0024608.magazines > 0 && _0024self__0024608.bulletsLeft != _0024self__0024608.bulletsPerMag)
					{
						if (_0024self__0024608.magazines > _0024self__0024608.bulletsPerMag)
						{
							_0024self__0024608.canSwicthMode = false;
							_0024self__0024608.reloading = true;
							_0024self__0024608.GetComponent<AudioSource>().PlayOneShot(_0024self__0024608.soundReload);
							num = (Yield(3, new WaitForSeconds(_0024self__0024608.reloadTime)) ? 1 : 0);
						}
						else
						{
							_0024self__0024608.canSwicthMode = false;
							_0024self__0024608.reloading = true;
							_0024self__0024608.GetComponent<AudioSource>().PlayOneShot(_0024self__0024608.soundReload);
							num = (Yield(4, new WaitForSeconds(_0024self__0024608.reloadTime)) ? 1 : 0);
						}
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal HeliWeapon _0024self__0024609;

		public _0024Reload_0024606(HeliWeapon self_)
		{
			_0024self__0024609 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024609);
		}
	}

	[Serializable]
	internal sealed class _0024DrawWeapon_0024610 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal HeliWeapon _0024self__0024611;

			public _0024(HeliWeapon self_)
			{
				_0024self__0024611 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024611.draw = true;
						_0024self__0024611.canSwicthMode = false;
						_0024self__0024611.GetComponent<AudioSource>().clip = _0024self__0024611.soundDraw;
						_0024self__0024611.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024611.drawTime)) ? 1 : 0);
						goto IL_00ca;
					}
				}
				else
				{
					_0024self__0024611.draw = false;
					_0024self__0024611.reloading = false;
					_0024self__0024611.canSwicthMode = true;
					_0024self__0024611.selected = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00ca;
				IL_00ca:
				return (byte)num != 0;
			}
		}

		internal HeliWeapon _0024self__0024612;

		public _0024DrawWeapon_0024610(HeliWeapon self_)
		{
			_0024self__0024612 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024612);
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

	public HeliWeapon()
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
		if (!controlsEnabled)
		{
			return;
		}
		if (firstMode == fireMode.launcher)
		{
			txt.Text = string.Empty + projectiles;
		}
		EZButtoncs eZButtoncs = null;
		eZButtoncs = (EZButtoncs)GameObject.Find("EZButtonController").GetComponent("EZButtoncs");
		if (selected)
		{
			if (eZButtoncs.btpress6)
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
			if (eZButtoncs.btactive6 && currentMode == fireMode.auto)
			{
				fireSemi();
				if (bulletsLeft > 0)
				{
					isFiring = true;
				}
			}
			if (Input.GetButtonDown("Reload"))
			{
				StartCoroutine(Reload());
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
		return new _0024FirstFireMode_0024573(this).GetEnumerator();
	}

	public virtual IEnumerator SecondFireMode()
	{
		return new _0024SecondFireMode_0024576(this).GetEnumerator();
	}

	public virtual void fireSemi()
	{
		if (reloading || bulletsLeft <= 0)
		{
			if (bulletsLeft == 0)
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
		return new _0024fireBurst_0024579(this).GetEnumerator();
	}

	public virtual IEnumerator fireOneBullet()
	{
		return new _0024fireOneBullet_0024583(this).GetEnumerator();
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
		return new _0024OutOfAmmo_0024597(this).GetEnumerator();
	}

	public virtual IEnumerator ReloadLauncher()
	{
		return new _0024ReloadLauncher_0024600(this).GetEnumerator();
	}

	public virtual IEnumerator DisableProjectileRenderer()
	{
		return new _0024DisableProjectileRenderer_0024603(this).GetEnumerator();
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
		return new _0024Reload_0024606(this).GetEnumerator();
	}

	public virtual void KickBack()
	{
		kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
	}

	public virtual IEnumerator DrawWeapon()
	{
		return new _0024DrawWeapon_0024610(this).GetEnumerator();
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
