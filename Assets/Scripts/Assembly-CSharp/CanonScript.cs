using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class CanonScript : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024FirstFireMode_0024458 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal CanonScript _0024self__0024459;

			public _0024(CanonScript self_)
			{
				_0024self__0024459 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024459.canSwicthMode = false;
						_0024self__0024459.selected = false;
						_0024self__0024459.GetComponent<AudioSource>().clip = _0024self__0024459.switchModeSound;
						_0024self__0024459.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_00d8;
					}
				}
				else
				{
					_0024self__0024459.currentMode = _0024self__0024459.firstMode;
					_0024self__0024459.fireRate = _0024self__0024459.fireRateFirstMode;
					_0024self__0024459.selected = true;
					_0024self__0024459.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00d8;
				IL_00d8:
				return (byte)num != 0;
			}
		}

		internal CanonScript _0024self__0024460;

		public _0024FirstFireMode_0024458(CanonScript self_)
		{
			_0024self__0024460 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024460);
		}
	}

	[Serializable]
	internal sealed class _0024SecondFireMode_0024461 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal CanonScript _0024self__0024462;

			public _0024(CanonScript self_)
			{
				_0024self__0024462 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024462.canSwicthMode = false;
						_0024self__0024462.selected = false;
						_0024self__0024462.GetComponent<AudioSource>().clip = _0024self__0024462.switchModeSound;
						_0024self__0024462.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_00d8;
					}
				}
				else
				{
					_0024self__0024462.currentMode = _0024self__0024462.secondMode;
					_0024self__0024462.fireRate = _0024self__0024462.fireRateSecondMode;
					_0024self__0024462.selected = true;
					_0024self__0024462.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00d8;
				IL_00d8:
				return (byte)num != 0;
			}
		}

		internal CanonScript _0024self__0024463;

		public _0024SecondFireMode_0024461(CanonScript self_)
		{
			_0024self__0024463 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024463);
		}
	}

	[Serializable]
	internal sealed class _0024fireBurst_0024464 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024shotCounter_0024465;

			internal CanonScript _0024self__0024466;

			public _0024(CanonScript self_)
			{
				_0024self__0024466 = self_;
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
					_0024shotCounter_0024465 = 0;
					if (!_0024self__0024466.reloading && !_0024self__0024466.bursting && _0024self__0024466.bulletsLeft > 0)
					{
						if (!(Time.time - _0024self__0024466.fireRate <= _0024self__0024466.nextFireTime))
						{
							_0024self__0024466.nextFireTime = Time.time - Time.deltaTime;
						}
						if (!(Time.time <= _0024self__0024466.nextFireTime))
						{
							goto IL_00d5;
						}
						goto IL_0172;
					}
					if (_0024self__0024466.bulletsLeft <= 0)
					{
						_0024self__0024466.StartCoroutine(_0024self__0024466.OutOfAmmo());
					}
				}
				goto IL_016b;
				IL_0172:
				_0024self__0024466.bursting = false;
				YieldDefault(1);
				goto IL_016b;
				IL_018b:
				int num;
				return (byte)num != 0;
				IL_00d5:
				if (_0024shotCounter_0024465 < _0024self__0024466.shotsPerBurst)
				{
					_0024self__0024466.bursting = true;
					_0024shotCounter_0024465++;
					if (_0024self__0024466.bulletsLeft > 0)
					{
						_0024self__0024466.fireOneBullet();
					}
					num = (Yield(2, new WaitForSeconds(_0024self__0024466.burstTime)) ? 1 : 0);
					goto IL_018b;
				}
				_0024self__0024466.nextFireTime = Time.time + _0024self__0024466.fireRate;
				goto IL_0172;
				IL_016b:
				num = 0;
				goto IL_018b;
			}
		}

		internal CanonScript _0024self__0024467;

		public _0024fireBurst_0024464(CanonScript self_)
		{
			_0024self__0024467 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024467);
		}
	}

	[Serializable]
	internal sealed class _0024OutOfAmmo_0024468 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal CanonScript _0024self__0024469;

			public _0024(CanonScript self_)
			{
				_0024self__0024469 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1 && !_0024self__0024469.reloading && !_0024self__0024469.playing)
					{
						_0024self__0024469.playing = true;
						_0024self__0024469.PlayAudioClip(_0024self__0024469.soundEmpty, _0024self__0024469.transform.position, 0.7f);
						num = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
						goto IL_00ba;
					}
				}
				else
				{
					_0024self__0024469.playing = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00ba;
				IL_00ba:
				return (byte)num != 0;
			}
		}

		internal CanonScript _0024self__0024470;

		public _0024OutOfAmmo_0024468(CanonScript self_)
		{
			_0024self__0024470 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024470);
		}
	}

	[Serializable]
	internal sealed class _0024ReloadLauncher_0024471 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal CanonScript _0024self__0024472;

			public _0024(CanonScript self_)
			{
				_0024self__0024472 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024472.projectiles > 0)
					{
						_0024self__0024472.launcjerReload = true;
						_0024self__0024472.canSwicthMode = false;
						_0024self__0024472.StartCoroutine(_0024self__0024472.DisableProjectileRenderer());
						num = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					if (_0024self__0024472.rocket != null && _0024self__0024472.projectiles == 0)
					{
						_0024self__0024472.rocket.GetComponent<Renderer>().enabled = false;
					}
					goto IL_012c;
				case 2:
					_0024self__0024472.GetComponent<AudioSource>().PlayOneShot(_0024self__0024472.soundReloadLauncher);
					num = (Yield(3, new WaitForSeconds(_0024self__0024472.launcherReloadTime)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024472.canSwicthMode = true;
					_0024self__0024472.launcjerReload = false;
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

		internal CanonScript _0024self__0024473;

		public _0024ReloadLauncher_0024471(CanonScript self_)
		{
			_0024self__0024473 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024473);
		}
	}

	[Serializable]
	internal sealed class _0024DisableProjectileRenderer_0024474 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal CanonScript _0024self__0024475;

			public _0024(CanonScript self_)
			{
				_0024self__0024475 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						if (_0024self__0024475.rocket != null)
						{
							_0024self__0024475.rocket.GetComponent<Renderer>().enabled = false;
						}
						num = (Yield(2, new WaitForSeconds(_0024self__0024475.launcherReloadTime / 1.5f)) ? 1 : 0);
						goto IL_00b5;
					}
				}
				else
				{
					if (_0024self__0024475.rocket != null)
					{
						_0024self__0024475.rocket.GetComponent<Renderer>().enabled = true;
					}
					YieldDefault(1);
				}
				num = 0;
				goto IL_00b5;
				IL_00b5:
				return (byte)num != 0;
			}
		}

		internal CanonScript _0024self__0024476;

		public _0024DisableProjectileRenderer_0024474(CanonScript self_)
		{
			_0024self__0024476 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024476);
		}
	}

	[Serializable]
	internal sealed class _0024Reload_0024477 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024bullet_0024478;

			internal CanonScript _0024self__0024479;

			public _0024(CanonScript self_)
			{
				_0024self__0024479 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024479.reloading)
					{
						goto case 1;
					}
					if (_0024self__0024479.ammoMode == Ammo.Magazines)
					{
						_0024self__0024479.reloading = true;
						_0024self__0024479.canSwicthMode = false;
						if (_0024self__0024479.magazines > 0 && _0024self__0024479.bulletsLeft != _0024self__0024479.bulletsPerMag)
						{
							_0024self__0024479.GetComponent<AudioSource>().PlayOneShot(_0024self__0024479.soundReload);
							num = (Yield(2, new WaitForSeconds(_0024self__0024479.reloadTime)) ? 1 : 0);
							break;
						}
						goto IL_01f6;
					}
					goto IL_021f;
				case 2:
					_0024self__0024479.magazines--;
					_0024self__0024479.bulletsLeft = _0024self__0024479.bulletsPerMag;
					goto IL_01f6;
				case 3:
					_0024self__0024479.magazines -= _0024self__0024479.bulletsPerMag - _0024self__0024479.bulletsLeft;
					_0024self__0024479.bulletsLeft = _0024self__0024479.bulletsPerMag;
					_0024self__0024479.canSwicthMode = true;
					_0024self__0024479.reloading = false;
					goto case 1;
				case 4:
					_0024bullet_0024478 = Mathf.Clamp(_0024self__0024479.bulletsPerMag, _0024self__0024479.magazines, _0024self__0024479.bulletsLeft + _0024self__0024479.magazines);
					_0024self__0024479.magazines -= _0024bullet_0024478 - _0024self__0024479.bulletsLeft;
					_0024self__0024479.bulletsLeft = _0024bullet_0024478;
					_0024self__0024479.canSwicthMode = true;
					_0024self__0024479.reloading = false;
					goto case 1;
				case 1:
					{
						num = 0;
						break;
					}
					IL_01f6:
					_0024self__0024479.reloading = false;
					_0024self__0024479.canSwicthMode = true;
					_0024self__0024479.isFiring = false;
					goto IL_021f;
					IL_021f:
					if (_0024self__0024479.ammoMode == Ammo.Bullets && _0024self__0024479.magazines > 0 && _0024self__0024479.bulletsLeft != _0024self__0024479.bulletsPerMag)
					{
						if (_0024self__0024479.magazines > _0024self__0024479.bulletsPerMag)
						{
							_0024self__0024479.canSwicthMode = false;
							_0024self__0024479.reloading = true;
							_0024self__0024479.GetComponent<AudioSource>().PlayOneShot(_0024self__0024479.soundReload);
							num = (Yield(3, new WaitForSeconds(_0024self__0024479.reloadTime)) ? 1 : 0);
						}
						else
						{
							_0024self__0024479.canSwicthMode = false;
							_0024self__0024479.reloading = true;
							_0024self__0024479.GetComponent<AudioSource>().PlayOneShot(_0024self__0024479.soundReload);
							num = (Yield(4, new WaitForSeconds(_0024self__0024479.reloadTime)) ? 1 : 0);
						}
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal CanonScript _0024self__0024480;

		public _0024Reload_0024477(CanonScript self_)
		{
			_0024self__0024480 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024480);
		}
	}

	[Serializable]
	internal sealed class _0024DrawWeapon_0024481 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal CanonScript _0024self__0024482;

			public _0024(CanonScript self_)
			{
				_0024self__0024482 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024482.draw = true;
						_0024self__0024482.canSwicthMode = false;
						_0024self__0024482.GetComponent<AudioSource>().clip = _0024self__0024482.soundDraw;
						_0024self__0024482.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024482.drawTime)) ? 1 : 0);
						goto IL_00ca;
					}
				}
				else
				{
					_0024self__0024482.draw = false;
					_0024self__0024482.reloading = false;
					_0024self__0024482.canSwicthMode = true;
					_0024self__0024482.selected = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00ca;
				IL_00ca:
				return (byte)num != 0;
			}
		}

		internal CanonScript _0024self__0024483;

		public _0024DrawWeapon_0024481(CanonScript self_)
		{
			_0024self__0024483 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024483);
		}
	}

	private float attackTime;

	public float attackRepeatTime;

	public Transform Target;

	public int Range;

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

	public CanonScript()
	{
		attackRepeatTime = 3f;
		Range = 50;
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
		if (Target == null)
		{
			Target = GameObject.FindWithTag("Player").transform;
		}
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
		if (!CanSeeTarget())
		{
		}
		if (CanSeeTarget())
		{
			float magnitude = (Target.position - base.transform.position).magnitude;
			if (!(Time.time <= attackTime))
			{
				fireProjectile();
				attackTime = Time.time + attackRepeatTime;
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
		return new _0024FirstFireMode_0024458(this).GetEnumerator();
	}

	public virtual IEnumerator SecondFireMode()
	{
		return new _0024SecondFireMode_0024461(this).GetEnumerator();
	}

	public virtual void fireSemi2()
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
			fireOneBullet();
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
		return new _0024fireBurst_0024464(this).GetEnumerator();
	}

	public virtual void fireOneBullet()
	{
		if (nextFireTime > Time.time || draw)
		{
			if (bulletsLeft <= 0)
			{
				StartCoroutine(OutOfAmmo());
			}
			return;
		}
		Vector3 direction = base.gameObject.transform.TransformDirection(new Vector3(UnityEngine.Random.Range(-0.01f, 0.01f) * triggerTime, UnityEngine.Random.Range(-0.01f, 0.01f) * triggerTime, 1f));
		RaycastHit hitInfo = default(RaycastHit);
		Vector3 position = base.transform.parent.position;
		if (Physics.Raycast(position, direction, out hitInfo, range, layerMask.value))
		{
			Vector3 point = hitInfo.point;
			Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, hitInfo.normal);
			if (hitInfo.transform.tag == "Untagged")
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(untagged, point, quaternion);
				hitInfo.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
				gameObject.transform.parent = hitInfo.transform;
			}
			if (hitInfo.transform.tag == "Concrete")
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(Concrete, point, quaternion);
				hitInfo.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
				gameObject2.transform.parent = hitInfo.transform;
			}
			if (hitInfo.transform.tag == "Wood")
			{
				GameObject gameObject3 = UnityEngine.Object.Instantiate(Wood, point, quaternion);
				hitInfo.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
				gameObject3.transform.parent = hitInfo.transform;
			}
			if (hitInfo.transform.tag == "Metal")
			{
				GameObject gameObject4 = UnityEngine.Object.Instantiate(Metal, point, quaternion);
				hitInfo.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
				gameObject4.transform.parent = hitInfo.transform;
			}
			if (hitInfo.transform.tag == "Dirt")
			{
				GameObject gameObject5 = UnityEngine.Object.Instantiate(Dirt, point, quaternion);
				hitInfo.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
				gameObject5.transform.parent = hitInfo.transform;
			}
			if (hitInfo.transform.tag == "canBeUsed")
			{
				hitInfo.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
			}
			if (hitInfo.transform.tag == "Player")
			{
				hitInfo.collider.SendMessage("PlayerDamage", damage, SendMessageOptions.DontRequireReceiver);
			}
		}
		PlayAudioClip(soundFire, base.transform.position, 0.7f);
		m_LastFrameShot = Time.frameCount;
		bulletsLeft--;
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
			if (canReloadLauncher)
			{
				StartCoroutine(ReloadLauncher());
			}
		}
	}

	public virtual IEnumerator OutOfAmmo()
	{
		return new _0024OutOfAmmo_0024468(this).GetEnumerator();
	}

	public virtual IEnumerator ReloadLauncher()
	{
		return new _0024ReloadLauncher_0024471(this).GetEnumerator();
	}

	public virtual IEnumerator DisableProjectileRenderer()
	{
		return new _0024DisableProjectileRenderer_0024474(this).GetEnumerator();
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
		return new _0024Reload_0024477(this).GetEnumerator();
	}

	public virtual void KickBack()
	{
		kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
	}

	public virtual IEnumerator DrawWeapon()
	{
		return new _0024DrawWeapon_0024481(this).GetEnumerator();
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

	public virtual bool CanSeeTarget()
	{
		if (!(Target != null))
		{
			goto IL_00a2;
		}
		int num;
		if (!(Vector3.Distance(Target.position, base.transform.position) <= (float)Range))
		{
			num = 0;
		}
		else
		{
			RaycastHit hitInfo = default(RaycastHit);
			if (!Physics.Linecast(base.transform.position, Target.position, out hitInfo))
			{
				goto IL_00a2;
			}
			num = ((!(hitInfo.collider.gameObject.tag != "Player")) ? 1 : 0);
		}
		goto IL_00a9;
		IL_00a9:
		return (byte)num != 0;
		IL_00a2:
		num = 0;
		goto IL_00a9;
	}

	public virtual void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position, Range);
	}

	public virtual void Main()
	{
	}
}
