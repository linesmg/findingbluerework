using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ShotGunScriptNEW : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024FireOneShot_0024637 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Vector3 _0024direction_0024638;

			internal RaycastHit _0024hit_0024639;

			internal Vector3 _0024position_0024640;

			internal Vector3 _0024contact_0024641;

			internal Quaternion _0024rotation_0024642;

			internal GameObject _0024default1_0024643;

			internal GameObject _0024bulletHole_0024644;

			internal GameObject _0024woodHole_0024645;

			internal GameObject _0024metalHole_0024646;

			internal GameObject _0024dirtHole_0024647;

			internal GameObject _0024bloodHole_0024648;

			internal ShotGunScriptNEW _0024self__0024649;

			public _0024(ShotGunScriptNEW self_)
			{
				_0024self__0024649 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_0566;
					}
					_0024direction_0024638 = _0024self__0024649.gameObject.transform.TransformDirection(new Vector3(UnityEngine.Random.Range(-0.01f, 0.01f) * _0024self__0024649.inacuracy, UnityEngine.Random.Range(-0.01f, 0.01f) * _0024self__0024649.inacuracy, 1f));
					_0024hit_0024639 = default(RaycastHit);
					_0024position_0024640 = _0024self__0024649.transform.parent.position;
					if (Physics.Raycast(_0024position_0024640, _0024direction_0024638, out _0024hit_0024639, _0024self__0024649.range, _0024self__0024649.layerMask.value))
					{
						_0024contact_0024641 = _0024hit_0024639.point;
						_0024rotation_0024642 = Quaternion.FromToRotation(Vector3.up, _0024hit_0024639.normal);
						if ((bool)_0024hit_0024639.rigidbody && _0024hit_0024639.transform.tag != "Player")
						{
							_0024hit_0024639.rigidbody.AddForceAtPosition(_0024self__0024649.force * _0024direction_0024638, _0024hit_0024639.point);
						}
						if (_0024hit_0024639.transform.tag == "Untagged")
						{
							_0024default1_0024643 = UnityEngine.Object.Instantiate(_0024self__0024649.untagged, _0024contact_0024641, _0024rotation_0024642);
							_0024hit_0024639.collider.SendMessageUpwards("ApplyDamage", _0024self__0024649.damage, SendMessageOptions.DontRequireReceiver);
							_0024default1_0024643.transform.parent = _0024hit_0024639.transform;
						}
						if (_0024hit_0024639.transform.tag == "Concrete")
						{
							_0024bulletHole_0024644 = UnityEngine.Object.Instantiate(_0024self__0024649.Concrete, _0024contact_0024641, _0024rotation_0024642);
							_0024hit_0024639.collider.SendMessageUpwards("ApplyDamage", _0024self__0024649.damage, SendMessageOptions.DontRequireReceiver);
							_0024bulletHole_0024644.transform.parent = _0024hit_0024639.transform;
						}
						if (_0024hit_0024639.transform.tag == "Wood")
						{
							_0024woodHole_0024645 = UnityEngine.Object.Instantiate(_0024self__0024649.Wood, _0024contact_0024641, _0024rotation_0024642);
							_0024hit_0024639.collider.SendMessageUpwards("ApplyDamage", _0024self__0024649.damage, SendMessageOptions.DontRequireReceiver);
							_0024woodHole_0024645.transform.parent = _0024hit_0024639.transform;
						}
						if (_0024hit_0024639.transform.tag == "Metal" || _0024hit_0024639.transform.tag == "Vehicle")
						{
							_0024metalHole_0024646 = UnityEngine.Object.Instantiate(_0024self__0024649.Metal, _0024contact_0024641, _0024rotation_0024642);
							_0024hit_0024639.collider.SendMessageUpwards("ApplyDamage", _0024self__0024649.damage, SendMessageOptions.DontRequireReceiver);
							_0024metalHole_0024646.transform.parent = _0024hit_0024639.transform;
						}
						if (_0024hit_0024639.transform.tag == "Dirt")
						{
							_0024dirtHole_0024647 = UnityEngine.Object.Instantiate(_0024self__0024649.Dirt, _0024contact_0024641, _0024rotation_0024642);
							_0024hit_0024639.collider.SendMessageUpwards("ApplyDamage", _0024self__0024649.damage, SendMessageOptions.DontRequireReceiver);
							_0024dirtHole_0024647.transform.parent = _0024hit_0024639.transform;
						}
						if (_0024hit_0024639.transform.tag == "canBeUsed")
						{
							_0024hit_0024639.collider.SendMessageUpwards("ApplyDamage", _0024self__0024649.damage, SendMessageOptions.DontRequireReceiver);
						}
						if (_0024hit_0024639.transform.tag == "Enemy")
						{
							_0024hit_0024639.collider.SendMessageUpwards("ApplyDamage", _0024self__0024649.damage, SendMessageOptions.DontRequireReceiver);
							num = (Yield(2, new WaitForSeconds(0.03f)) ? 1 : 0);
							goto IL_0614;
						}
					}
				}
				else
				{
					_0024bloodHole_0024648 = UnityEngine.Object.Instantiate(_0024self__0024649.Blood, _0024contact_0024641, _0024rotation_0024642);
					if (Physics.Raycast(_0024position_0024640, _0024direction_0024638, out _0024hit_0024639, _0024self__0024649.range, _0024self__0024649.layerMask.value) && (bool)_0024hit_0024639.rigidbody)
					{
						_0024hit_0024639.rigidbody.AddForceAtPosition(_0024self__0024649.force * _0024direction_0024638, _0024hit_0024639.point);
					}
				}
				if ((bool)_0024self__0024649.GetComponent<AudioSource>() && _0024self__0024649.stScript.soundOn == 0)
				{
					_0024self__0024649.GetComponent<AudioSource>().clip = _0024self__0024649.soundFire;
					_0024self__0024649.GetComponent<AudioSource>().Play();
				}
				_0024self__0024649.m_LastFrameShot = Time.frameCount;
				_0024self__0024649.weaponAnim.GetComponent<Animation>().Rewind("ShotgunFire");
				_0024self__0024649.weaponAnim.GetComponent<Animation>().Play("ShotgunFire");
				YieldDefault(1);
				goto IL_0566;
				IL_0566:
				num = 0;
				goto IL_0614;
				IL_0614:
				return (byte)num != 0;
			}
		}

		internal ShotGunScriptNEW _0024self__0024650;

		public _0024FireOneShot_0024637(ShotGunScriptNEW self_)
		{
			_0024self__0024650 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024650);
		}
	}

	[Serializable]
	internal sealed class _0024OutOfAmmo_0024651 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ShotGunScriptNEW _0024self__0024652;

			public _0024(ShotGunScriptNEW self_)
			{
				_0024self__0024652 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1 && !_0024self__0024652.reloading && !_0024self__0024652.playing)
					{
						_0024self__0024652.playing = true;
						if (_0024self__0024652.stScript.soundOn == 0)
						{
							_0024self__0024652.soundGO.GetComponent<AudioSource>().clip = _0024self__0024652.soundEmpty;
							_0024self__0024652.soundGO.GetComponent<AudioSource>().volume = 0.7f;
							_0024self__0024652.soundGO.GetComponent<AudioSource>().Play();
						}
						_0024self__0024652.weaponAnim.GetComponent<Animation>()["Fire"].speed = 2f;
						_0024self__0024652.weaponAnim.GetComponent<Animation>().Play("Fire");
						num = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
						goto IL_0131;
					}
				}
				else
				{
					_0024self__0024652.playing = false;
					YieldDefault(1);
				}
				num = 0;
				goto IL_0131;
				IL_0131:
				return (byte)num != 0;
			}
		}

		internal ShotGunScriptNEW _0024self__0024653;

		public _0024OutOfAmmo_0024651(ShotGunScriptNEW self_)
		{
			_0024self__0024653 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024653);
		}
	}

	[Serializable]
	internal sealed class _0024Reload_0024654 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ShotGunScriptNEW _0024self__0024655;

			public _0024(ShotGunScriptNEW self_)
			{
				_0024self__0024655 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1 || _0024self__0024655.reloading)
					{
						goto IL_0155;
					}
					_0024self__0024655.reloading = true;
					if (_0024self__0024655.magazines > 0 && _0024self__0024655.item.a3 < _0024self__0024655.bulletsPerMag)
					{
						_0024self__0024655.weaponAnim.GetComponent<Animation>()["ShotgunReload"].speed = 0.8f;
						_0024self__0024655.weaponAnim.GetComponent<Animation>().Play("ShotgunReload", PlayMode.StopAll);
						_0024self__0024655.weaponAnim.GetComponent<Animation>().CrossFade("ShotgunReload");
						_0024self__0024655.GetComponent<AudioSource>().PlayOneShot(_0024self__0024655.soundReload);
						num = (Yield(2, new WaitForSeconds(_0024self__0024655.reloadTime)) ? 1 : 0);
						goto IL_0175;
					}
				}
				else
				{
					_0024self__0024655.magazines--;
					_0024self__0024655.magazines--;
					_0024self__0024655.item.a3 = _0024self__0024655.bulletsPerMag;
				}
				_0024self__0024655.reloading = false;
				YieldDefault(1);
				goto IL_0155;
				IL_0175:
				return (byte)num != 0;
				IL_0155:
				num = 0;
				goto IL_0175;
			}
		}

		internal ShotGunScriptNEW _0024self__0024656;

		public _0024Reload_0024654(ShotGunScriptNEW self_)
		{
			_0024self__0024656 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024656);
		}
	}

	[Serializable]
	internal sealed class _0024DrawWeapon_0024657 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ShotGunScriptNEW _0024self__0024658;

			public _0024(ShotGunScriptNEW self_)
			{
				_0024self__0024658 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024658.draw = true;
						if (_0024self__0024658.stScript.soundOn == 0)
						{
							_0024self__0024658.GetComponent<AudioSource>().clip = _0024self__0024658.soundDraw;
							_0024self__0024658.GetComponent<AudioSource>().Play();
						}
						_0024self__0024658.weaponAnim.GetComponent<Animation>().Play("Draw", PlayMode.StopAll);
						num = (Yield(2, new WaitForSeconds(_0024self__0024658.drawTime)) ? 1 : 0);
						goto IL_00e3;
					}
				}
				else
				{
					_0024self__0024658.draw = false;
					_0024self__0024658.reloading = false;
					_0024self__0024658.selected = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00e3;
				IL_00e3:
				return (byte)num != 0;
			}
		}

		internal ShotGunScriptNEW _0024self__0024659;

		public _0024DrawWeapon_0024657(ShotGunScriptNEW self_)
		{
			_0024self__0024659 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024659);
		}
	}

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

	private Quaternion startLocalRotation;

	private Vector3 curVect;

	public float aimSpeed;

	public float zoomSpeed;

	public int FOV;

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

	public itemStatus item;

	public EZButtoncs mbt;

	public ShotGunScriptNEW()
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
		startLocalRotation = base.transform.localRotation;
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
		item = (itemStatus)GameObject.Find("02ItemStatus").GetComponent("itemStatus");
		mbt = (EZButtoncs)GameObject.Find("EZButtonController").GetComponent("EZButtoncs");
	}

	public virtual void Start()
	{
		weaponCamera = GameObject.FindWithTag("WeaponCamera");
		mainCamera = GameObject.FindWithTag("MainCamera");
		muzzleFlash.enabled = false;
		muzzleLight.enabled = false;
		aiming = false;
	}

	public virtual void Update()
	{
		txt.Text = string.Empty + item.a3;
		if (selected)
		{
			if (mbt.btpress)
			{
				FireShotgun();
			}
			if (Input.GetButtonDown("Reload") || Input.GetKeyDown(KeyCode.R))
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

	public virtual void OnGUI()
	{
		if (!selected)
		{
			return;
		}
		GUI.skin = mySkin;
		GUIStyle gUIStyle = mySkin.customStyles[0];
	}

	public virtual void FireShotgun()
	{
		if (item.weapon2 != 1 && (reloading || item.a3 <= 0 || draw))
		{
			if (item.a3 == 0)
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
			item.a3--;
			nextFireTime = Time.time + fireRate;
			KickBack();
		}
	}

	public virtual IEnumerator FireOneShot()
	{
		return new _0024FireOneShot_0024637(this).GetEnumerator();
	}

	public virtual IEnumerator OutOfAmmo()
	{
		return new _0024OutOfAmmo_0024651(this).GetEnumerator();
	}

	public virtual IEnumerator Reload()
	{
		return new _0024Reload_0024654(this).GetEnumerator();
	}

	public virtual void KickBack()
	{
		kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
	}

	public virtual IEnumerator DrawWeapon()
	{
		return new _0024DrawWeapon_0024657(this).GetEnumerator();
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
		aiming = false;
		nextFireTime = 0f;
		base.transform.localPosition = hipPosition;
		base.transform.localRotation = startLocalRotation;
	}

	public virtual void Deselect()
	{
		selected = false;
		StopAllCoroutines();
		ResetWeaponState();
		mainCamera.GetComponent<Camera>().fieldOfView = 60f;
		weaponCamera.GetComponent<Camera>().fieldOfView = 50f;
		base.transform.localPosition = hipPosition;
	}

	public virtual void Main()
	{
	}
}
