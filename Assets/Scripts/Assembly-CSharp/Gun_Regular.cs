using System;
using UnityEngine;

public class Gun_Regular : MonoBehaviour
{
	[Serializable]
	public class WeaponInfo
	{
		public float fireRate = 0.2f;

		[HideInInspector]
		public float fireCounter;

		public Transform bullet;

		public GameObject gunGraphic;

		public Transform muzzleFlash;

		public Transform muzzleObj;

		public int bulletsPerMag = 65;

		public int bulletsTotal = 350;

		public Transform camObj;

		public TextMesh ammoCountTxt;

		public int bulletCounter;

		public AudioClip reloadSFX;

		public Material crosshair;

		public GameObject crosshairObj;
	}

	public WeaponInfo weaponInfo = new WeaponInfo();

	public FPS_Weapons.Weapon weaponFPSObj = new FPS_Weapons.Weapon();

	public O_AnimationObj weaponAnimObj = new O_AnimationObj();

	public O_Spring.SimpleSpring simpleSpring = new O_Spring.SimpleSpring();

	private Transform tBullTrans;

	private bool canFire;

	private void Awake()
	{
		weaponFPSObj.Fire = InputFire;
		weaponFPSObj.ShowWeapon = ShowWeapon;
		weaponFPSObj.HideWeapon = HideWeapon;
		weaponFPSObj.Reload = Reload;
		weaponAnimObj.Init();
		simpleSpring.Init();
		FPS_Weapons.AddWeapon(weaponFPSObj);
		base.gameObject.SetActive(false);
	}

	private void Update()
	{
		simpleSpring.FixPosition();
	}

	private void InputFire()
	{
		if (Time.time - weaponInfo.fireCounter > weaponInfo.fireRate && canFire && weaponInfo.bulletCounter > 0)
		{
			weaponInfo.fireCounter = Time.time;
			weaponAnimObj.InputName("Fire");
			FPS_Events.WeaponFire();
			try
			{
				weaponInfo.bulletCounter--;
				if (weaponInfo.bullet != null)
				{
					tBullTrans = S_ObjectSpawner<Transform, M_GenericBullet>.SpawnObject(weaponInfo.bullet, weaponInfo.camObj.position, weaponInfo.camObj.rotation);
					S_ObjectSpawner<Transform, M_GenericBullet>.GetSavedComp(tBullTrans).Shoot();
				}
				if (weaponInfo.muzzleFlash != null)
				{
					tBullTrans = S_ObjectSpawner<Transform>.SpawnObject(weaponInfo.muzzleFlash, weaponInfo.muzzleObj.position, weaponInfo.muzzleObj.rotation);
					tBullTrans.parent = weaponInfo.muzzleObj;
				}
				weaponInfo.ammoCountTxt.text = "Bullets: " + weaponInfo.bulletCounter + "/" + weaponInfo.bulletsTotal;
				return;
			}
			catch (Exception message)
			{
				Debug.Log(message);
				return;
			}
		}
		if (weaponInfo.bulletCounter == 0 && weaponInfo.bulletsTotal != 0 && canFire)
		{
			Reload();
		}
	}

	private void Reload()
	{
		CancelInvoke();
		if (canFire)
		{
			canFire = false;
			Invoke("DoneReloading", weaponAnimObj.InputName("Reload"));
			GetComponent<AudioSource>().clip = weaponInfo.reloadSFX;
			GetComponent<AudioSource>().Play(22050uL);
		}
	}

	private void DoneReloading()
	{
		canFire = true;
		int num = Mathf.Min(weaponInfo.bulletsPerMag, weaponInfo.bulletsTotal);
		weaponInfo.bulletCounter += num;
		weaponInfo.bulletsTotal -= num;
		weaponInfo.ammoCountTxt.text = "Bullets: " + weaponInfo.bulletCounter + "/" + weaponInfo.bulletsTotal;
	}

	private void ShowWeapon()
	{
		CancelInvoke();
		base.gameObject.SetActive(true);
		canFire = false;
		Invoke("DoneShowingWeapon", weaponAnimObj.InputName("MoveIn"));
		weaponInfo.ammoCountTxt.text = "Bullets: " + weaponInfo.bulletCounter + "/" + weaponInfo.bulletsTotal;
		weaponInfo.crosshairObj.GetComponent<Renderer>().material = weaponInfo.crosshair;
	}

	private void DoneShowingWeapon()
	{
		canFire = true;
	}

	private void HideWeapon()
	{
		CancelInvoke();
		canFire = false;
		Invoke("FinishedHiding", weaponAnimObj.InputName("MoveOut"));
	}

	private void FinishedHiding()
	{
		FPS_Weapons.FinishedHiding();
		base.gameObject.SetActive(false);
	}

	private void OnEnable()
	{
		weaponAnimObj.Enable();
		simpleSpring.Enable();
	}

	private void OnDisable()
	{
		weaponAnimObj.Disable();
		simpleSpring.Disable();
		CancelInvoke();
	}

	private void OnDestroy()
	{
		FPS_Weapons.RemoveWeapon(weaponFPSObj);
		S_ObjectSpawner<Transform, M_GenericBullet>.ClearOutDictionary();
		S_ObjectSpawner<Transform>.ClearOutDictionary();
	}
}
