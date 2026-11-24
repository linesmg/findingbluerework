using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class CanonScript1 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024delay_0024484 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal CanonScript1 _0024self__0024485;

			public _0024(CanonScript1 self_)
			{
				_0024self__0024485 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024485.sprayOn = false;
						_0024self__0024485.sprayScript.ToggleActive(false);
						_0024self__0024485.GetComponent<AudioSource>().Stop();
						_0024self__0024485.GetComponent<AudioSource>().loop = false;
						num = (Yield(2, new WaitForSeconds(1f)) ? 1 : 0);
						goto IL_008f;
					}
				}
				else
				{
					YieldDefault(1);
				}
				num = 0;
				goto IL_008f;
				IL_008f:
				return (byte)num != 0;
			}
		}

		internal CanonScript1 _0024self__0024486;

		public _0024delay_0024484(CanonScript1 self_)
		{
			_0024self__0024486 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024486);
		}
	}

	[Serializable]
	internal sealed class _0024FirstFireMode_0024487 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal CanonScript1 _0024self__0024488;

			public _0024(CanonScript1 self_)
			{
				_0024self__0024488 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024488.canSwicthMode = false;
						_0024self__0024488.selected = false;
						_0024self__0024488.GetComponent<AudioSource>().clip = _0024self__0024488.switchModeSound;
						_0024self__0024488.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_00d8;
					}
				}
				else
				{
					_0024self__0024488.currentMode = _0024self__0024488.firstMode;
					_0024self__0024488.fireRate = _0024self__0024488.fireRateFirstMode;
					_0024self__0024488.selected = true;
					_0024self__0024488.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00d8;
				IL_00d8:
				return (byte)num != 0;
			}
		}

		internal CanonScript1 _0024self__0024489;

		public _0024FirstFireMode_0024487(CanonScript1 self_)
		{
			_0024self__0024489 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024489);
		}
	}

	[Serializable]
	internal sealed class _0024SecondFireMode_0024490 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal CanonScript1 _0024self__0024491;

			public _0024(CanonScript1 self_)
			{
				_0024self__0024491 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024491.canSwicthMode = false;
						_0024self__0024491.selected = false;
						_0024self__0024491.GetComponent<AudioSource>().clip = _0024self__0024491.switchModeSound;
						_0024self__0024491.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
						goto IL_00d8;
					}
				}
				else
				{
					_0024self__0024491.currentMode = _0024self__0024491.secondMode;
					_0024self__0024491.fireRate = _0024self__0024491.fireRateSecondMode;
					_0024self__0024491.selected = true;
					_0024self__0024491.canSwicthMode = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00d8;
				IL_00d8:
				return (byte)num != 0;
			}
		}

		internal CanonScript1 _0024self__0024492;

		public _0024SecondFireMode_0024490(CanonScript1 self_)
		{
			_0024self__0024492 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024492);
		}
	}

	[Serializable]
	internal sealed class _0024fireBurst_0024493 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024shotCounter_0024494;

			internal CanonScript1 _0024self__0024495;

			public _0024(CanonScript1 self_)
			{
				_0024self__0024495 = self_;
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
					_0024shotCounter_0024494 = 0;
					if (!_0024self__0024495.reloading && !_0024self__0024495.bursting && _0024self__0024495.bulletsLeft > 0)
					{
						if (!(Time.time - _0024self__0024495.fireRate <= _0024self__0024495.nextFireTime))
						{
							_0024self__0024495.nextFireTime = Time.time - Time.deltaTime;
						}
						if (!(Time.time <= _0024self__0024495.nextFireTime))
						{
							goto IL_00d5;
						}
						goto IL_0172;
					}
					if (_0024self__0024495.bulletsLeft <= 0)
					{
						_0024self__0024495.StartCoroutine(_0024self__0024495.OutOfAmmo());
					}
				}
				goto IL_016b;
				IL_0172:
				_0024self__0024495.bursting = false;
				YieldDefault(1);
				goto IL_016b;
				IL_018b:
				int num;
				return (byte)num != 0;
				IL_00d5:
				if (_0024shotCounter_0024494 < _0024self__0024495.shotsPerBurst)
				{
					_0024self__0024495.bursting = true;
					_0024shotCounter_0024494++;
					if (_0024self__0024495.bulletsLeft > 0)
					{
						_0024self__0024495.fireOneBullet();
					}
					num = (Yield(2, new WaitForSeconds(_0024self__0024495.burstTime)) ? 1 : 0);
					goto IL_018b;
				}
				_0024self__0024495.nextFireTime = Time.time + _0024self__0024495.fireRate;
				goto IL_0172;
				IL_016b:
				num = 0;
				goto IL_018b;
			}
		}

		internal CanonScript1 _0024self__0024496;

		public _0024fireBurst_0024493(CanonScript1 self_)
		{
			_0024self__0024496 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024496);
		}
	}

	[Serializable]
	internal sealed class _0024OutOfAmmo_0024497 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal CanonScript1 _0024self__0024498;

			public _0024(CanonScript1 self_)
			{
				_0024self__0024498 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1 && !_0024self__0024498.reloading && !_0024self__0024498.playing)
					{
						_0024self__0024498.playing = true;
						_0024self__0024498.PlayAudioClip(_0024self__0024498.soundEmpty, _0024self__0024498.transform.position, 0.7f);
						num = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
						goto IL_00ba;
					}
				}
				else
				{
					_0024self__0024498.playing = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00ba;
				IL_00ba:
				return (byte)num != 0;
			}
		}

		internal CanonScript1 _0024self__0024499;

		public _0024OutOfAmmo_0024497(CanonScript1 self_)
		{
			_0024self__0024499 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024499);
		}
	}

	[Serializable]
	internal sealed class _0024ReloadLauncher_0024500 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal CanonScript1 _0024self__0024501;

			public _0024(CanonScript1 self_)
			{
				_0024self__0024501 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024501.projectiles > 0)
					{
						_0024self__0024501.launcjerReload = true;
						_0024self__0024501.canSwicthMode = false;
						_0024self__0024501.StartCoroutine(_0024self__0024501.DisableProjectileRenderer());
						num = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					if (_0024self__0024501.rocket != null && _0024self__0024501.projectiles == 0)
					{
						_0024self__0024501.rocket.GetComponent<Renderer>().enabled = false;
					}
					goto IL_012c;
				case 2:
					_0024self__0024501.GetComponent<AudioSource>().PlayOneShot(_0024self__0024501.soundReloadLauncher);
					num = (Yield(3, new WaitForSeconds(_0024self__0024501.launcherReloadTime)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024501.canSwicthMode = true;
					_0024self__0024501.launcjerReload = false;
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

		internal CanonScript1 _0024self__0024502;

		public _0024ReloadLauncher_0024500(CanonScript1 self_)
		{
			_0024self__0024502 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024502);
		}
	}

	[Serializable]
	internal sealed class _0024DisableProjectileRenderer_0024503 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal CanonScript1 _0024self__0024504;

			public _0024(CanonScript1 self_)
			{
				_0024self__0024504 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						if (_0024self__0024504.rocket != null)
						{
							_0024self__0024504.rocket.GetComponent<Renderer>().enabled = false;
						}
						num = (Yield(2, new WaitForSeconds(_0024self__0024504.launcherReloadTime / 1.5f)) ? 1 : 0);
						goto IL_00b5;
					}
				}
				else
				{
					if (_0024self__0024504.rocket != null)
					{
						_0024self__0024504.rocket.GetComponent<Renderer>().enabled = true;
					}
					YieldDefault(1);
				}
				num = 0;
				goto IL_00b5;
				IL_00b5:
				return (byte)num != 0;
			}
		}

		internal CanonScript1 _0024self__0024505;

		public _0024DisableProjectileRenderer_0024503(CanonScript1 self_)
		{
			_0024self__0024505 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024505);
		}
	}

	[Serializable]
	internal sealed class _0024Reload_0024506 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024bullet_0024507;

			internal CanonScript1 _0024self__0024508;

			public _0024(CanonScript1 self_)
			{
				_0024self__0024508 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024508.reloading)
					{
						goto case 1;
					}
					if (_0024self__0024508.ammoMode == Ammo.Magazines)
					{
						_0024self__0024508.reloading = true;
						_0024self__0024508.canSwicthMode = false;
						if (_0024self__0024508.magazines > 0 && _0024self__0024508.bulletsLeft != _0024self__0024508.bulletsPerMag)
						{
							_0024self__0024508.GetComponent<AudioSource>().PlayOneShot(_0024self__0024508.soundReload);
							num = (Yield(2, new WaitForSeconds(_0024self__0024508.reloadTime)) ? 1 : 0);
							break;
						}
						goto IL_01f6;
					}
					goto IL_021f;
				case 2:
					_0024self__0024508.magazines--;
					_0024self__0024508.bulletsLeft = _0024self__0024508.bulletsPerMag;
					goto IL_01f6;
				case 3:
					_0024self__0024508.magazines -= _0024self__0024508.bulletsPerMag - _0024self__0024508.bulletsLeft;
					_0024self__0024508.bulletsLeft = _0024self__0024508.bulletsPerMag;
					_0024self__0024508.canSwicthMode = true;
					_0024self__0024508.reloading = false;
					goto case 1;
				case 4:
					_0024bullet_0024507 = Mathf.Clamp(_0024self__0024508.bulletsPerMag, _0024self__0024508.magazines, _0024self__0024508.bulletsLeft + _0024self__0024508.magazines);
					_0024self__0024508.magazines -= _0024bullet_0024507 - _0024self__0024508.bulletsLeft;
					_0024self__0024508.bulletsLeft = _0024bullet_0024507;
					_0024self__0024508.canSwicthMode = true;
					_0024self__0024508.reloading = false;
					goto case 1;
				case 1:
					{
						num = 0;
						break;
					}
					IL_01f6:
					_0024self__0024508.reloading = false;
					_0024self__0024508.canSwicthMode = true;
					_0024self__0024508.isFiring = false;
					goto IL_021f;
					IL_021f:
					if (_0024self__0024508.ammoMode == Ammo.Bullets && _0024self__0024508.magazines > 0 && _0024self__0024508.bulletsLeft != _0024self__0024508.bulletsPerMag)
					{
						if (_0024self__0024508.magazines > _0024self__0024508.bulletsPerMag)
						{
							_0024self__0024508.canSwicthMode = false;
							_0024self__0024508.reloading = true;
							_0024self__0024508.GetComponent<AudioSource>().PlayOneShot(_0024self__0024508.soundReload);
							num = (Yield(3, new WaitForSeconds(_0024self__0024508.reloadTime)) ? 1 : 0);
						}
						else
						{
							_0024self__0024508.canSwicthMode = false;
							_0024self__0024508.reloading = true;
							_0024self__0024508.GetComponent<AudioSource>().PlayOneShot(_0024self__0024508.soundReload);
							num = (Yield(4, new WaitForSeconds(_0024self__0024508.reloadTime)) ? 1 : 0);
						}
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal CanonScript1 _0024self__0024509;

		public _0024Reload_0024506(CanonScript1 self_)
		{
			_0024self__0024509 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024509);
		}
	}

	[Serializable]
	internal sealed class _0024DrawWeapon_0024510 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal CanonScript1 _0024self__0024511;

			public _0024(CanonScript1 self_)
			{
				_0024self__0024511 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024511.draw = true;
						_0024self__0024511.canSwicthMode = false;
						_0024self__0024511.GetComponent<AudioSource>().clip = _0024self__0024511.soundDraw;
						_0024self__0024511.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024511.drawTime)) ? 1 : 0);
						goto IL_00ca;
					}
				}
				else
				{
					_0024self__0024511.draw = false;
					_0024self__0024511.reloading = false;
					_0024self__0024511.canSwicthMode = true;
					_0024self__0024511.selected = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00ca;
				IL_00ca:
				return (byte)num != 0;
			}
		}

		internal CanonScript1 _0024self__0024512;

		public _0024DrawWeapon_0024510(CanonScript1 self_)
		{
			_0024self__0024512 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024512);
		}
	}

	public bool offtime;

	public int repeat;

	public AudioClip fireSound;

	public bool sprayOn;

	public GameObject sprayObj;

	public SprayScript sprayScript;

	private float attackTime;

	private float delaytime;

	public float attackRepeatTime;

	public float stopRepeatTime;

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

	private SaveTool stScript;

	public CanonScript1()
	{
		attackRepeatTime = 3f;
		stopRepeatTime = 2f;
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

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
		sprayScript = (SprayScript)sprayObj.GetComponent(typeof(SprayScript));
		sprayScript.isActive = false;
	}

	public virtual void Start()
	{
		weaponCamera = GameObject.FindWithTag("WeaponCamera");
		mainCamera = GameObject.FindWithTag("MainCamera");
		player = GameObject.FindWithTag("Player");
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
			attackTime = 0f;
			delaytime = 0f;
			sprayOn = false;
			sprayScript.ToggleActive(false);
			GetComponent<AudioSource>().Stop();
			GetComponent<AudioSource>().loop = false;
		}
		if (!CanSeeTarget())
		{
			return;
		}
		if (!(Time.time <= attackTime))
		{
			offtime = false;
			attackTime = Time.time + attackRepeatTime;
			delaytime = Time.time + stopRepeatTime;
		}
		if (!(Time.time <= delaytime))
		{
			offtime = true;
		}
		if (repeat == 0)
		{
			sprayScript.ToggleActive(true);
			if (!sprayOn)
			{
				sprayOn = true;
				GetComponent<AudioSource>().clip = fireSound;
				if (stScript.soundOn == 0)
				{
					GetComponent<AudioSource>().Play();
					GetComponent<AudioSource>().loop = true;
				}
			}
		}
		if (repeat == 1)
		{
			if (!offtime)
			{
				sprayScript.ToggleActive(true);
				if (!sprayOn)
				{
					sprayOn = true;
					GetComponent<AudioSource>().clip = fireSound;
					if (stScript.soundOn == 0)
					{
						GetComponent<AudioSource>().Play();
						GetComponent<AudioSource>().loop = true;
					}
				}
			}
			else
			{
				sprayOn = false;
				sprayScript.ToggleActive(false);
				GetComponent<AudioSource>().Stop();
				GetComponent<AudioSource>().loop = false;
			}
		}
		float magnitude = (Target.position - base.transform.position).magnitude;
	}

	public virtual IEnumerator delay()
	{
		return new _0024delay_0024484(this).GetEnumerator();
	}

	public virtual void Fire()
	{
		if (!sprayOn)
		{
			sprayOn = true;
			sprayScript.ToggleActive(true);
			GetComponent<AudioSource>().clip = fireSound;
			if (stScript.soundOn == 0)
			{
				GetComponent<AudioSource>().Play();
				GetComponent<AudioSource>().loop = true;
			}
		}
	}

	public virtual void Fire2()
	{
		if (!sprayOn)
		{
			sprayOn = true;
			sprayScript.ToggleActive(true);
			GetComponent<AudioSource>().clip = fireSound;
			if (stScript.soundOn == 0)
			{
				GetComponent<AudioSource>().Play();
				GetComponent<AudioSource>().loop = true;
			}
		}
	}

	public virtual void LateUpdate()
	{
		if (m_LastFrameShot == Time.frameCount)
		{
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
		return new _0024FirstFireMode_0024487(this).GetEnumerator();
	}

	public virtual IEnumerator SecondFireMode()
	{
		return new _0024SecondFireMode_0024490(this).GetEnumerator();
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
		return new _0024fireBurst_0024493(this).GetEnumerator();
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
			projectiles--;
			if (canReloadLauncher)
			{
				StartCoroutine(ReloadLauncher());
			}
		}
	}

	public virtual IEnumerator OutOfAmmo()
	{
		return new _0024OutOfAmmo_0024497(this).GetEnumerator();
	}

	public virtual IEnumerator ReloadLauncher()
	{
		return new _0024ReloadLauncher_0024500(this).GetEnumerator();
	}

	public virtual IEnumerator DisableProjectileRenderer()
	{
		return new _0024DisableProjectileRenderer_0024503(this).GetEnumerator();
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
		return new _0024Reload_0024506(this).GetEnumerator();
	}

	public virtual void KickBack()
	{
		kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
	}

	public virtual IEnumerator DrawWeapon()
	{
		return new _0024DrawWeapon_0024510(this).GetEnumerator();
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
			goto IL_00d7;
		}
		int num;
		if (!(Vector3.Distance(Target.position, base.transform.position) <= (float)Range))
		{
			num = 0;
		}
		else
		{
			RaycastHit hitInfo = default(RaycastHit);
			if (!Physics.Linecast(base.transform.position, new Vector3(Target.position.x, base.transform.position.y, Target.position.z), out hitInfo))
			{
				goto IL_00d7;
			}
			num = ((!(hitInfo.collider.gameObject.tag != "Player")) ? 1 : 0);
		}
		goto IL_00de;
		IL_00de:
		return (byte)num != 0;
		IL_00d7:
		num = 0;
		goto IL_00de;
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
