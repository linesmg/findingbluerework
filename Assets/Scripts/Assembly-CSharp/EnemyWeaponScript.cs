using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class EnemyWeaponScript : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024FirstFireMode_0024513 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal EnemyWeaponScript _0024self__0024514;

			public _0024(EnemyWeaponScript self_)
			{
				_0024self__0024514 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024514.canSwicthMode = false;
						_0024self__0024514.selected = false;
						_0024self__0024514.GetComponent<AudioSource>().clip = _0024self__0024514.switchModeSound;
						_0024self__0024514.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_00d8;
					}
				}
				else
				{
					_0024self__0024514.currentMode = _0024self__0024514.firstMode;
					_0024self__0024514.fireRate = _0024self__0024514.fireRateFirstMode;
					_0024self__0024514.selected = true;
					_0024self__0024514.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00d8;
				IL_00d8:
				return (byte)num != 0;
			}
		}

		internal EnemyWeaponScript _0024self__0024515;

		public _0024FirstFireMode_0024513(EnemyWeaponScript self_)
		{
			_0024self__0024515 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024515);
		}
	}

	[Serializable]
	internal sealed class _0024SecondFireMode_0024516 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal EnemyWeaponScript _0024self__0024517;

			public _0024(EnemyWeaponScript self_)
			{
				_0024self__0024517 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024517.canSwicthMode = false;
						_0024self__0024517.selected = false;
						_0024self__0024517.GetComponent<AudioSource>().clip = _0024self__0024517.switchModeSound;
						_0024self__0024517.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_00d8;
					}
				}
				else
				{
					_0024self__0024517.currentMode = _0024self__0024517.secondMode;
					_0024self__0024517.fireRate = _0024self__0024517.fireRateSecondMode;
					_0024self__0024517.selected = true;
					_0024self__0024517.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00d8;
				IL_00d8:
				return (byte)num != 0;
			}
		}

		internal EnemyWeaponScript _0024self__0024518;

		public _0024SecondFireMode_0024516(EnemyWeaponScript self_)
		{
			_0024self__0024518 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024518);
		}
	}

	[Serializable]
	internal sealed class _0024fireBurst_0024519 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024shotCounter_0024520;

			internal EnemyWeaponScript _0024self__0024521;

			public _0024(EnemyWeaponScript self_)
			{
				_0024self__0024521 = self_;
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
					_0024shotCounter_0024520 = 0;
					if (!_0024self__0024521.reloading && !_0024self__0024521.bursting && _0024self__0024521.bulletsLeft > 0)
					{
						if (!(Time.time - _0024self__0024521.fireRate <= _0024self__0024521.nextFireTime))
						{
							_0024self__0024521.nextFireTime = Time.time - Time.deltaTime;
						}
						if (!(Time.time <= _0024self__0024521.nextFireTime))
						{
							goto IL_00d5;
						}
						goto IL_0172;
					}
					if (_0024self__0024521.bulletsLeft <= 0)
					{
						_0024self__0024521.StartCoroutine(_0024self__0024521.OutOfAmmo());
					}
				}
				goto IL_016b;
				IL_0172:
				_0024self__0024521.bursting = false;
				YieldDefault(1);
				goto IL_016b;
				IL_018b:
				int num;
				return (byte)num != 0;
				IL_00d5:
				if (_0024shotCounter_0024520 < _0024self__0024521.shotsPerBurst)
				{
					_0024self__0024521.bursting = true;
					_0024shotCounter_0024520++;
					if (_0024self__0024521.bulletsLeft > 0)
					{
						_0024self__0024521.fireOneBullet();
					}
					num = (Yield(2, new WaitForSeconds(_0024self__0024521.burstTime)) ? 1 : 0);
					goto IL_018b;
				}
				_0024self__0024521.nextFireTime = Time.time + _0024self__0024521.fireRate;
				goto IL_0172;
				IL_016b:
				num = 0;
				goto IL_018b;
			}
		}

		internal EnemyWeaponScript _0024self__0024522;

		public _0024fireBurst_0024519(EnemyWeaponScript self_)
		{
			_0024self__0024522 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024522);
		}
	}

	[Serializable]
	internal sealed class _0024OutOfAmmo_0024523 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal EnemyWeaponScript _0024self__0024524;

			public _0024(EnemyWeaponScript self_)
			{
				_0024self__0024524 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1 && !_0024self__0024524.reloading && !_0024self__0024524.playing)
					{
						_0024self__0024524.playing = true;
						_0024self__0024524.PlayAudioClip(_0024self__0024524.soundEmpty, _0024self__0024524.transform.position, 0.7f);
						num = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
						goto IL_00ba;
					}
				}
				else
				{
					_0024self__0024524.playing = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00ba;
				IL_00ba:
				return (byte)num != 0;
			}
		}

		internal EnemyWeaponScript _0024self__0024525;

		public _0024OutOfAmmo_0024523(EnemyWeaponScript self_)
		{
			_0024self__0024525 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024525);
		}
	}

	[Serializable]
	internal sealed class _0024ReloadLauncher_0024526 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal EnemyWeaponScript _0024self__0024527;

			public _0024(EnemyWeaponScript self_)
			{
				_0024self__0024527 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024527.projectiles > 0)
					{
						_0024self__0024527.launcjerReload = true;
						_0024self__0024527.canSwicthMode = false;
						_0024self__0024527.StartCoroutine(_0024self__0024527.DisableProjectileRenderer());
						num = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					if (_0024self__0024527.rocket != null && _0024self__0024527.projectiles == 0)
					{
						_0024self__0024527.rocket.GetComponent<Renderer>().enabled = false;
					}
					goto IL_012c;
				case 2:
					_0024self__0024527.GetComponent<AudioSource>().PlayOneShot(_0024self__0024527.soundReloadLauncher);
					num = (Yield(3, new WaitForSeconds(_0024self__0024527.launcherReloadTime)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024527.canSwicthMode = true;
					_0024self__0024527.launcjerReload = false;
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

		internal EnemyWeaponScript _0024self__0024528;

		public _0024ReloadLauncher_0024526(EnemyWeaponScript self_)
		{
			_0024self__0024528 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024528);
		}
	}

	[Serializable]
	internal sealed class _0024DisableProjectileRenderer_0024529 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal EnemyWeaponScript _0024self__0024530;

			public _0024(EnemyWeaponScript self_)
			{
				_0024self__0024530 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						if (_0024self__0024530.rocket != null)
						{
							_0024self__0024530.rocket.GetComponent<Renderer>().enabled = false;
						}
						num = (Yield(2, new WaitForSeconds(_0024self__0024530.launcherReloadTime / 1.5f)) ? 1 : 0);
						goto IL_00b5;
					}
				}
				else
				{
					if (_0024self__0024530.rocket != null)
					{
						_0024self__0024530.rocket.GetComponent<Renderer>().enabled = true;
					}
					YieldDefault(1);
				}
				num = 0;
				goto IL_00b5;
				IL_00b5:
				return (byte)num != 0;
			}
		}

		internal EnemyWeaponScript _0024self__0024531;

		public _0024DisableProjectileRenderer_0024529(EnemyWeaponScript self_)
		{
			_0024self__0024531 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024531);
		}
	}

	[Serializable]
	internal sealed class _0024Reload_0024532 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024bullet_0024533;

			internal EnemyWeaponScript _0024self__0024534;

			public _0024(EnemyWeaponScript self_)
			{
				_0024self__0024534 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024534.reloading)
					{
						goto case 1;
					}
					if (_0024self__0024534.ammoMode == Ammo.Magazines)
					{
						_0024self__0024534.reloading = true;
						_0024self__0024534.canSwicthMode = false;
						if (_0024self__0024534.magazines > 0 && _0024self__0024534.bulletsLeft != _0024self__0024534.bulletsPerMag)
						{
							_0024self__0024534.GetComponent<AudioSource>().PlayOneShot(_0024self__0024534.soundReload);
							num = (Yield(2, new WaitForSeconds(_0024self__0024534.reloadTime)) ? 1 : 0);
							break;
						}
						goto IL_01f6;
					}
					goto IL_021f;
				case 2:
					_0024self__0024534.magazines--;
					_0024self__0024534.bulletsLeft = _0024self__0024534.bulletsPerMag;
					goto IL_01f6;
				case 3:
					_0024self__0024534.magazines -= _0024self__0024534.bulletsPerMag - _0024self__0024534.bulletsLeft;
					_0024self__0024534.bulletsLeft = _0024self__0024534.bulletsPerMag;
					_0024self__0024534.canSwicthMode = true;
					_0024self__0024534.reloading = false;
					goto case 1;
				case 4:
					_0024bullet_0024533 = Mathf.Clamp(_0024self__0024534.bulletsPerMag, _0024self__0024534.magazines, _0024self__0024534.bulletsLeft + _0024self__0024534.magazines);
					_0024self__0024534.magazines -= _0024bullet_0024533 - _0024self__0024534.bulletsLeft;
					_0024self__0024534.bulletsLeft = _0024bullet_0024533;
					_0024self__0024534.canSwicthMode = true;
					_0024self__0024534.reloading = false;
					goto case 1;
				case 1:
					{
						num = 0;
						break;
					}
					IL_01f6:
					_0024self__0024534.reloading = false;
					_0024self__0024534.canSwicthMode = true;
					_0024self__0024534.isFiring = false;
					goto IL_021f;
					IL_021f:
					if (_0024self__0024534.ammoMode == Ammo.Bullets && _0024self__0024534.magazines > 0 && _0024self__0024534.bulletsLeft != _0024self__0024534.bulletsPerMag)
					{
						if (_0024self__0024534.magazines > _0024self__0024534.bulletsPerMag)
						{
							_0024self__0024534.canSwicthMode = false;
							_0024self__0024534.reloading = true;
							_0024self__0024534.GetComponent<AudioSource>().PlayOneShot(_0024self__0024534.soundReload);
							num = (Yield(3, new WaitForSeconds(_0024self__0024534.reloadTime)) ? 1 : 0);
						}
						else
						{
							_0024self__0024534.canSwicthMode = false;
							_0024self__0024534.reloading = true;
							_0024self__0024534.GetComponent<AudioSource>().PlayOneShot(_0024self__0024534.soundReload);
							num = (Yield(4, new WaitForSeconds(_0024self__0024534.reloadTime)) ? 1 : 0);
						}
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal EnemyWeaponScript _0024self__0024535;

		public _0024Reload_0024532(EnemyWeaponScript self_)
		{
			_0024self__0024535 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024535);
		}
	}

	[Serializable]
	internal sealed class _0024DrawWeapon_0024536 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal EnemyWeaponScript _0024self__0024537;

			public _0024(EnemyWeaponScript self_)
			{
				_0024self__0024537 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024537.draw = true;
						_0024self__0024537.canSwicthMode = false;
						_0024self__0024537.GetComponent<AudioSource>().clip = _0024self__0024537.soundDraw;
						_0024self__0024537.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024537.drawTime)) ? 1 : 0);
						goto IL_00ca;
					}
				}
				else
				{
					_0024self__0024537.draw = false;
					_0024self__0024537.reloading = false;
					_0024self__0024537.canSwicthMode = true;
					_0024self__0024537.selected = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00ca;
				IL_00ca:
				return (byte)num != 0;
			}
		}

		internal EnemyWeaponScript _0024self__0024538;

		public _0024DrawWeapon_0024536(EnemyWeaponScript self_)
		{
			_0024self__0024538 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024538);
		}
	}

	public float myAccuracy;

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

	public GameObject fireLauncherAnimGO;

	public AudioClip soundReloadLauncher;

	private bool launcjerReload;

	public float launcherReloadTime;

	public string reloadlauncher;

	public Transform kickGO;

	public float kickUpside;

	public float kickSideways;

	public Texture2D crosshairFirstModeHorizontal;

	public Texture2D crosshairFirstModeVertical;

	public Texture2D crosshairSecondMode;

	private float adjustMaxCroshairSize;

	private bool canSwicthMode;

	public SpriteText txt;

	public GameObject rocket;

	private SaveTool stScript;

	public EnemyWeaponScript()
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
	}

	public virtual void Start()
	{
		damage = (int)((float)damage * stScript.enemyF);
		weaponCamera = GameObject.FindWithTag("WeaponCamera");
		mainCamera = GameObject.FindWithTag("MainCamera");
		player = GameObject.FindWithTag("Player");
		muzzleFlash.enabled = false;
		muzzleLight.enabled = false;
		bulletsLeft = bulletsPerMag;
		currentMode = firstMode;
		fireRate = fireRateFirstMode;
		aiming = false;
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
		else
		{
			txt.Text = "BULLETS:" + bulletsLeft;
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
			if (eZButtoncs.btactive && currentMode == fireMode.auto && bulletsLeft > 0)
			{
				isFiring = true;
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
		return new _0024FirstFireMode_0024513(this).GetEnumerator();
	}

	public virtual IEnumerator SecondFireMode()
	{
		return new _0024SecondFireMode_0024516(this).GetEnumerator();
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
		return new _0024fireBurst_0024519(this).GetEnumerator();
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
		Vector3 direction = base.gameObject.transform.TransformDirection(new Vector3(UnityEngine.Random.Range(-0.01f, 0.01f) * myAccuracy, UnityEngine.Random.Range(-0.01f, 0.01f) * myAccuracy, 1f));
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
		if (stScript.soundOn == 0)
		{
			PlayAudioClip(soundFire, base.transform.position, 0.7f);
		}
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
			projectiles--;
			if (canReloadLauncher)
			{
				StartCoroutine(ReloadLauncher());
			}
		}
	}

	public virtual IEnumerator OutOfAmmo()
	{
		return new _0024OutOfAmmo_0024523(this).GetEnumerator();
	}

	public virtual IEnumerator ReloadLauncher()
	{
		return new _0024ReloadLauncher_0024526(this).GetEnumerator();
	}

	public virtual IEnumerator DisableProjectileRenderer()
	{
		return new _0024DisableProjectileRenderer_0024529(this).GetEnumerator();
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
		return new _0024Reload_0024532(this).GetEnumerator();
	}

	public virtual void KickBack()
	{
		kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
	}

	public virtual IEnumerator DrawWeapon()
	{
		return new _0024DrawWeapon_0024536(this).GetEnumerator();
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
