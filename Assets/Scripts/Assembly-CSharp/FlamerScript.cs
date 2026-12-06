using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class FlamerScript : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024FireOneShot_0024539 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Vector3 _0024direction_0024540;

			internal RaycastHit _0024hit_0024541;

			internal Vector3 _0024position_0024542;

			internal Vector3 _0024contact_0024543;

			internal Quaternion _0024rotation_0024544;

			internal GameObject _0024default1_0024545;

			internal GameObject _0024bulletHole_0024546;

			internal GameObject _0024woodHole_0024547;

			internal GameObject _0024metalHole_0024548;

			internal GameObject _0024dirtHole_0024549;

			internal GameObject _0024bloodHole_0024550;

			internal FlamerScript _0024self__0024551;

			public _0024(FlamerScript self_)
			{
				_0024self__0024551 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_0547;
					}
					_0024direction_0024540 = _0024self__0024551.gameObject.transform.TransformDirection(new Vector3(UnityEngine.Random.Range(-0.01f, 0.01f) * _0024self__0024551.inacuracy, UnityEngine.Random.Range(-0.01f, 0.01f) * _0024self__0024551.inacuracy, 1f));
					_0024hit_0024541 = default(RaycastHit);
					_0024position_0024542 = _0024self__0024551.transform.parent.position;
					if (Physics.Raycast(_0024position_0024542, _0024direction_0024540, out _0024hit_0024541, _0024self__0024551.range, _0024self__0024551.layerMask.value))
					{
						_0024contact_0024543 = _0024hit_0024541.point + _0024hit_0024541.normal * 0.015f;
						_0024rotation_0024544 = Quaternion.FromToRotation(Vector3.up, _0024hit_0024541.normal);
						if ((bool)_0024hit_0024541.rigidbody && _0024hit_0024541.transform.tag != "Player")
						{
							_0024hit_0024541.rigidbody.AddForceAtPosition(_0024self__0024551.force * _0024direction_0024540, _0024hit_0024541.point);
						}
						if (_0024hit_0024541.transform.tag == "Untagged")
						{
							_0024default1_0024545 = UnityEngine.Object.Instantiate(_0024self__0024551.untagged, _0024contact_0024543, _0024rotation_0024544);
							_0024hit_0024541.collider.SendMessageUpwards("ApplyDamage", _0024self__0024551.damage, SendMessageOptions.DontRequireReceiver);
							_0024default1_0024545.transform.parent = _0024hit_0024541.transform;
						}
						if (_0024hit_0024541.transform.tag == "Concrete")
						{
							_0024bulletHole_0024546 = UnityEngine.Object.Instantiate(_0024self__0024551.Concrete, _0024contact_0024543, _0024rotation_0024544);
							_0024hit_0024541.collider.SendMessageUpwards("ApplyDamage", _0024self__0024551.damage, SendMessageOptions.DontRequireReceiver);
							_0024bulletHole_0024546.transform.parent = _0024hit_0024541.transform;
						}
						if (_0024hit_0024541.transform.tag == "Wood")
						{
							_0024woodHole_0024547 = UnityEngine.Object.Instantiate(_0024self__0024551.Wood, _0024contact_0024543, _0024rotation_0024544);
							_0024hit_0024541.collider.SendMessageUpwards("ApplyDamage", _0024self__0024551.damage, SendMessageOptions.DontRequireReceiver);
							_0024woodHole_0024547.transform.parent = _0024hit_0024541.transform;
						}
						if (_0024hit_0024541.transform.tag == "Metal")
						{
							_0024metalHole_0024548 = UnityEngine.Object.Instantiate(_0024self__0024551.Metal, _0024contact_0024543, _0024rotation_0024544);
							_0024hit_0024541.collider.SendMessageUpwards("ApplyDamage", _0024self__0024551.damage, SendMessageOptions.DontRequireReceiver);
							_0024metalHole_0024548.transform.parent = _0024hit_0024541.transform;
						}
						if (_0024hit_0024541.transform.tag == "Dirt")
						{
							_0024dirtHole_0024549 = UnityEngine.Object.Instantiate(_0024self__0024551.Dirt, _0024contact_0024543, _0024rotation_0024544);
							_0024hit_0024541.collider.SendMessageUpwards("ApplyDamage", _0024self__0024551.damage, SendMessageOptions.DontRequireReceiver);
							_0024dirtHole_0024549.transform.parent = _0024hit_0024541.transform;
						}
						if (_0024hit_0024541.transform.tag == "canBeUsed")
						{
							_0024hit_0024541.collider.SendMessageUpwards("ApplyDamage", _0024self__0024551.damage, SendMessageOptions.DontRequireReceiver);
						}
						if (_0024hit_0024541.transform.tag == "Enemy")
						{
							_0024hit_0024541.collider.SendMessageUpwards("ApplyDamage", _0024self__0024551.damage, SendMessageOptions.DontRequireReceiver);
							num = (Yield(2, new WaitForSeconds(0.03f)) ? 1 : 0);
							goto IL_05e0;
						}
					}
				}
				else
				{
					_0024bloodHole_0024550 = UnityEngine.Object.Instantiate(_0024self__0024551.Blood, _0024contact_0024543, _0024rotation_0024544);
					if (Physics.Raycast(_0024position_0024542, _0024direction_0024540, out _0024hit_0024541, _0024self__0024551.range, _0024self__0024551.layerMask.value) && (bool)_0024hit_0024541.rigidbody)
					{
						_0024hit_0024541.rigidbody.AddForceAtPosition(_0024self__0024551.force * _0024direction_0024540, _0024hit_0024541.point);
					}
				}
				if ((bool)_0024self__0024551.GetComponent<AudioSource>())
				{
					_0024self__0024551.GetComponent<AudioSource>().clip = _0024self__0024551.soundFire;
					_0024self__0024551.GetComponent<AudioSource>().Play();
				}
				_0024self__0024551.m_LastFrameShot = Time.frameCount;
				_0024self__0024551.weaponAnim.GetComponent<Animation>().Rewind("ShotgunFire");
				_0024self__0024551.weaponAnim.GetComponent<Animation>().Play("ShotgunFire");
				YieldDefault(1);
				goto IL_0547;
				IL_0547:
				num = 0;
				goto IL_05e0;
				IL_05e0:
				return (byte)num != 0;
			}
		}

		internal FlamerScript _0024self__0024552;

		public _0024FireOneShot_0024539(FlamerScript self_)
		{
			_0024self__0024552 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024552);
		}
	}

	[Serializable]
	internal sealed class _0024OutOfAmmo_0024553 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal FlamerScript _0024self__0024554;

			public _0024(FlamerScript self_)
			{
				_0024self__0024554 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1 && !_0024self__0024554.reloading && !_0024self__0024554.playing)
					{
						_0024self__0024554.playing = true;
						_0024self__0024554.soundGO.GetComponent<AudioSource>().clip = _0024self__0024554.soundEmpty;
						_0024self__0024554.soundGO.GetComponent<AudioSource>().volume = 0.7f;
						_0024self__0024554.soundGO.GetComponent<AudioSource>().Play();
						_0024self__0024554.weaponAnim.GetComponent<Animation>()["Fire"].speed = 2f;
						_0024self__0024554.weaponAnim.GetComponent<Animation>().Play("Fire");
						num = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
						goto IL_011c;
					}
				}
				else
				{
					_0024self__0024554.playing = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_011c;
				IL_011c:
				return (byte)num != 0;
			}
		}

		internal FlamerScript _0024self__0024555;

		public _0024OutOfAmmo_0024553(FlamerScript self_)
		{
			_0024self__0024555 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024555);
		}
	}

	[Serializable]
	internal sealed class _0024Reload_0024556 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal FlamerScript _0024self__0024557;

			public _0024(FlamerScript self_)
			{
				_0024self__0024557 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1 || _0024self__0024557.reloading)
					{
						goto IL_014b;
					}
					_0024self__0024557.reloading = true;
					if (_0024self__0024557.magazines > 0 && _0024self__0024557.bulletsLeft < _0024self__0024557.bulletsPerMag)
					{
						_0024self__0024557.weaponAnim.GetComponent<Animation>()["ShotgunReload"].speed = 0.8f;
						_0024self__0024557.weaponAnim.GetComponent<Animation>().Play("ShotgunReload", PlayMode.StopAll);
						_0024self__0024557.weaponAnim.GetComponent<Animation>().CrossFade("ShotgunReload");
						_0024self__0024557.GetComponent<AudioSource>().PlayOneShot(_0024self__0024557.soundReload);
						num = (Yield(2, new WaitForSeconds(_0024self__0024557.reloadTime)) ? 1 : 0);
						goto IL_016b;
					}
				}
				else
				{
					_0024self__0024557.magazines--;
					_0024self__0024557.magazines--;
					_0024self__0024557.bulletsLeft = _0024self__0024557.bulletsPerMag;
				}
				_0024self__0024557.reloading = false;
				YieldDefault(1);
				goto IL_014b;
				IL_016b:
				return (byte)num != 0;
				IL_014b:
				num = 0;
				goto IL_016b;
			}
		}

		internal FlamerScript _0024self__0024558;

		public _0024Reload_0024556(FlamerScript self_)
		{
			_0024self__0024558 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024558);
		}
	}

	[Serializable]
	internal sealed class _0024DrawWeapon_0024559 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal FlamerScript _0024self__0024560;

			public _0024(FlamerScript self_)
			{
				_0024self__0024560 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024560.draw = true;
						if (_0024self__0024560.stScript.soundOn == 0)
						{
							_0024self__0024560.GetComponent<AudioSource>().clip = _0024self__0024560.soundDraw;
							_0024self__0024560.GetComponent<AudioSource>().Play();
						}
						_0024self__0024560.weaponAnim.GetComponent<Animation>().Play("Draw", PlayMode.StopAll);
						num = (Yield(2, new WaitForSeconds(_0024self__0024560.drawTime)) ? 1 : 0);
						goto IL_00e3;
					}
				}
				else
				{
					_0024self__0024560.draw = false;
					_0024self__0024560.reloading = false;
					_0024self__0024560.selected = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00e3;
				IL_00e3:
				return (byte)num != 0;
			}
		}

		internal FlamerScript _0024self__0024561;

		public _0024DrawWeapon_0024559(FlamerScript self_)
		{
			_0024self__0024561 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024561);
		}
	}

	public AudioClip fireSound;

	public bool sprayOn;

	public GameObject sprayObj;

	public SprayScript sprayScript;

	public AudioClip soundDraw;

	public AudioClip soundFire;

	public AudioClip soundReload;

	public GameObject soundGO;

	public AudioClip soundEmpty;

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

	public int pelletsPerShot;

	public int damage;

	public int bulletsPerMag;

	public int magazines;

	public float fireRate;

	public float reloadTime;

	public float drawTime;

	public float range;

	public float force;

	public float inacuracy;

	public Vector3 hipPosition;

	public Vector3 aimPosition;

	private bool aiming;

	private Vector3 curVect;

	public float aimSpeed;

	public float zoomSpeed;

	public int FOV;

	private int bulletsLeft;

	private int m_LastFrameShot;

	private float nextFireTime;

	private bool reloading;

	private bool draw;

	private GameObject weaponCamera;

	private GameObject mainCamera;

	private bool playing;

	[HideInInspector]
	public bool selected;

	public GUISkin mySkin;

	public Transform kickGO;

	public float kickUpside;

	public float kickSideways;

	public Texture2D crosshair;

	public SpriteText txt;

	private SaveTool stScript;

	public EZButtoncs mbt;

	public bool NoLimits { get { return PreviewLabs.PlayerPrefs.GetInt("w6") == 1; } }

	public FlamerScript()
	{
		pelletsPerShot = 10;
		damage = 50;
		bulletsPerMag = 50;
		magazines = 5;
		fireRate = 0.1f;
		reloadTime = 3f;
		drawTime = 1.5f;
		range = 250f;
		force = 200f;
		inacuracy = 0.2f;
		aimSpeed = 0.25f;
		zoomSpeed = 0.5f;
		FOV = 40;
		m_LastFrameShot = -10;
		kickUpside = 0.5f;
		kickSideways = 0.5f;
	}

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
		sprayScript = (SprayScript)sprayObj.GetComponent(typeof(SprayScript));
		sprayScript.isActive = false;
		mbt = (EZButtoncs)GameObject.Find("EZButtonController").GetComponent("EZButtoncs");
	}

	public virtual void Start()
	{
		weaponCamera = GameObject.FindWithTag("WeaponCamera");
		mainCamera = GameObject.FindWithTag("MainCamera");
		muzzleFlash.enabled = false;
		muzzleLight.enabled = false;
		bulletsLeft = bulletsPerMag;
		aiming = false;
	}

	public virtual void Update()
	{
		if (selected && mbt != null)
		{
			if (mbt.btactive)
			{
				Fire();
			}
			else
			{
				sprayOn = false;
				if (sprayScript != null)
				{
					sprayScript.ToggleActive(false);
				}
				GetComponent<AudioSource>().Stop();
				GetComponent<AudioSource>().loop = false;
			}
			if (Input.GetButtonDown("Reload"))
			{
				StartCoroutine(Reload());
			}
		}
		if (mbt != null && mbt.turnedoff1 && !Input.GetButton("Run") && !reloading)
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
				Component[] componentsInChildren = GetComponentsInChildren(typeof(Renderer));
				int i = 0;
				Component[] array = componentsInChildren;
				for (int num = array.Length; i < num; i++)
				{
					if (((Renderer)array[i]).name != "muzzle_flash")
					{
						((Renderer)array[i]).GetComponent<Renderer>().enabled = true;
					}
				}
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

	public virtual void Fire()
	{
		if (!sprayOn)
		{
			sprayOn = true;
			sprayScript.ToggleActive(true);
			if (stScript.soundOn == 0)
			{
				GetComponent<AudioSource>().clip = fireSound;
				GetComponent<AudioSource>().Play();
				GetComponent<AudioSource>().loop = true;
			}
		}
	}

	public virtual void FireShotgun()
	{
		if (reloading || (bulletsLeft <= 0 && !NoLimits) || draw)
		{
			if (bulletsLeft == 0 && !NoLimits)
			{
				StartCoroutine(OutOfAmmo());
			}
			return;
		}
		int i = 0;
		if (!(Time.time - fireRate <= nextFireTime))
		{
			nextFireTime = Time.time - Time.deltaTime;
		}
		if (!(Time.time <= nextFireTime))
		{
			for (; i < pelletsPerShot; i++)
			{
				StartCoroutine(FireOneShot());
			}
			if (!NoLimits)
			{
				bulletsLeft--;
			}
			nextFireTime = Time.time + fireRate;
			KickBack();
		}
	}

	public virtual IEnumerator FireOneShot()
	{
		return new _0024FireOneShot_0024539(this).GetEnumerator();
	}

	public virtual IEnumerator OutOfAmmo()
	{
		if (NoLimits)
		{
			yield break;
		}
		IEnumerator outRoutine = new _0024OutOfAmmo_0024553(this).GetEnumerator();
		while (outRoutine.MoveNext())
		{
			yield return outRoutine.Current;
		}
	}

	public virtual IEnumerator Reload()
	{
		if (NoLimits)
		{
			yield break;
		}
		IEnumerator reloadRoutine = new _0024Reload_0024556(this).GetEnumerator();
		while (reloadRoutine.MoveNext())
		{
			yield return reloadRoutine.Current;
		}
	}

	public virtual void KickBack()
	{
		kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
	}

	public virtual IEnumerator DrawWeapon()
	{
		return new _0024DrawWeapon_0024559(this).GetEnumerator();
	}

	public virtual void Deselect()
	{
		selected = false;
		if (mainCamera != null)
		{
			mainCamera.GetComponent<Camera>().fieldOfView = 60f;
		}
		if (weaponCamera != null)
		{
			weaponCamera.GetComponent<Camera>().fieldOfView = 50f;
		}
		base.transform.localPosition = hipPosition;
		sprayOn = false;
		if (sprayScript != null)
		{
			sprayScript.ToggleActive(false);
		}
		GetComponent<AudioSource>().Stop();
		GetComponent<AudioSource>().loop = false;
	}

	public virtual void Main()
	{
	}
}
