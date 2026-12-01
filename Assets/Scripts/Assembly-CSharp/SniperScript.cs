using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using Boo.Lang.Runtime;
using UnityEngine;

[Serializable]
public class SniperScript : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024fireOneBullet_0024660 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Vector3 _0024direction_0024661;

			internal RaycastHit _0024hit_0024662;

			internal Vector3 _0024position_0024663;

			internal Vector3 _0024contact_0024664;

			internal Quaternion _0024rotation_0024665;

			internal GameObject _0024default1_0024666;

			internal GameObject _0024bulletHole_0024667;

			internal GameObject _0024woodHole_0024668;

			internal GameObject _0024metalHole_0024669;

			internal GameObject _0024dirtHole_0024670;

			internal GameObject _0024bloodHole_0024671;

			internal SniperScript _0024self__0024672;

			public _0024(SniperScript self_)
			{
				_0024self__0024672 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						if (!(_0024self__0024672.nextFireTime > Time.time) && !_0024self__0024672.draw)
						{
							_0024direction_0024661 = _0024self__0024672.mainCamera.transform.TransformDirection(new Vector3(UnityEngine.Random.Range(-0.05f, 0.05f) * _0024self__0024672.triggerTime / 3f, UnityEngine.Random.Range(-0.05f, 0.05f) * _0024self__0024672.triggerTime / 3f, 1f));
							_0024hit_0024662 = default(RaycastHit);
							_0024position_0024663 = _0024self__0024672.transform.parent.position;
							if (Physics.Raycast(_0024position_0024663, _0024direction_0024661, out _0024hit_0024662, _0024self__0024672.range, _0024self__0024672.layerMask.value))
							{
								_0024contact_0024664 = _0024hit_0024662.point + _0024hit_0024662.normal * 0.015f;
								_0024rotation_0024665 = Quaternion.FromToRotation(Vector3.up, _0024hit_0024662.normal);
								if ((bool)_0024hit_0024662.rigidbody && _0024hit_0024662.transform.tag != "Player")
								{
									_0024hit_0024662.rigidbody.AddForceAtPosition(_0024self__0024672.force * _0024direction_0024661, _0024hit_0024662.point);
								}
								if (_0024hit_0024662.transform.tag == "Untagged")
								{
									_0024default1_0024666 = UnityEngine.Object.Instantiate(_0024self__0024672.untagged, _0024contact_0024664, _0024rotation_0024665);
									_0024hit_0024662.collider.SendMessageUpwards("ApplyDamage", _0024self__0024672.damage, SendMessageOptions.DontRequireReceiver);
									_0024default1_0024666.transform.parent = _0024hit_0024662.transform;
								}
								if (_0024hit_0024662.transform.tag == "Concrete")
								{
									_0024bulletHole_0024667 = UnityEngine.Object.Instantiate(_0024self__0024672.Concrete, _0024contact_0024664, _0024rotation_0024665);
									_0024hit_0024662.collider.SendMessageUpwards("ApplyDamage", _0024self__0024672.damage, SendMessageOptions.DontRequireReceiver);
									_0024bulletHole_0024667.transform.parent = _0024hit_0024662.transform;
								}
								if (_0024hit_0024662.transform.tag == "Wood")
								{
									_0024woodHole_0024668 = UnityEngine.Object.Instantiate(_0024self__0024672.Wood, _0024contact_0024664, _0024rotation_0024665);
									_0024hit_0024662.collider.SendMessageUpwards("ApplyDamage", _0024self__0024672.damage, SendMessageOptions.DontRequireReceiver);
									_0024woodHole_0024668.transform.parent = _0024hit_0024662.transform;
								}
								if (_0024hit_0024662.transform.tag == "Metal" || _0024hit_0024662.transform.tag == "Vehicle")
								{
									_0024metalHole_0024669 = UnityEngine.Object.Instantiate(_0024self__0024672.Metal, _0024contact_0024664, _0024rotation_0024665);
									_0024hit_0024662.collider.SendMessageUpwards("ApplyDamage", _0024self__0024672.damage, SendMessageOptions.DontRequireReceiver);
									_0024metalHole_0024669.transform.parent = _0024hit_0024662.transform;
								}
								if (_0024hit_0024662.transform.tag == "Dirt")
								{
									_0024dirtHole_0024670 = UnityEngine.Object.Instantiate(_0024self__0024672.Dirt, _0024contact_0024664, _0024rotation_0024665);
									_0024hit_0024662.collider.SendMessageUpwards("ApplyDamage", _0024self__0024672.damage, SendMessageOptions.DontRequireReceiver);
									_0024dirtHole_0024670.transform.parent = _0024hit_0024662.transform;
								}
								if (_0024hit_0024662.transform.tag == "canBeUsed")
								{
									_0024hit_0024662.collider.SendMessageUpwards("ApplyDamage", _0024self__0024672.damage, SendMessageOptions.DontRequireReceiver);
								}
								if (_0024hit_0024662.transform.tag == "Enemy")
								{
									_0024hit_0024662.collider.SendMessageUpwards("ApplyDamage", _0024self__0024672.damage, SendMessageOptions.DontRequireReceiver);
									num = (Yield(2, new WaitForSeconds(0.02f)) ? 1 : 0);
									goto IL_0690;
								}
							}
							goto IL_05d0;
						}
						if (_0024self__0024672.item.a4 <= 0)
						{
							_0024self__0024672.StartCoroutine(_0024self__0024672.OutOfAmmo());
						}
					}
					goto IL_05c9;
				}
				_0024bloodHole_0024671 = UnityEngine.Object.Instantiate(_0024self__0024672.Blood, _0024contact_0024664, _0024rotation_0024665);
				if (Physics.Raycast(_0024position_0024663, _0024direction_0024661, out _0024hit_0024662, _0024self__0024672.range, _0024self__0024672.layerMask.value) && (bool)_0024hit_0024662.rigidbody)
				{
					_0024hit_0024662.rigidbody.AddForceAtPosition(_0024self__0024672.force * _0024direction_0024661, _0024hit_0024662.point);
				}
				goto IL_05d0;
				IL_0690:
				return (byte)num != 0;
				IL_05d0:
				if (_0024self__0024672.stScript.soundOn == 0)
				{
					_0024self__0024672.PlayAudioClip(_0024self__0024672.soundFire, _0024self__0024672.transform.position, 0.7f);
				}
				_0024self__0024672.m_LastFrameShot = Time.frameCount;
				_0024self__0024672.weaponAnim.GetComponent<Animation>().Rewind("sniperFire");
				_0024self__0024672.weaponAnim.GetComponent<Animation>().Play("sniperFire");
				_0024self__0024672.item.a4 = _0024self__0024672.item.a4 - 1;
				_0024self__0024672.KickBack();
				YieldDefault(1);
				goto IL_05c9;
				IL_05c9:
				num = 0;
				goto IL_0690;
			}
		}

		internal SniperScript _0024self__0024673;

		public _0024fireOneBullet_0024660(SniperScript self_)
		{
			_0024self__0024673 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024673);
		}
	}

	[Serializable]
	internal sealed class _0024OutOfAmmo_0024674 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal SniperScript _0024self__0024675;

			public _0024(SniperScript self_)
			{
				_0024self__0024675 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024675.reloading || _0024self__0024675.playing)
					{
						goto case 1;
					}
					_0024self__0024675.playing = true;
					num = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
					break;
				case 2:
					if (_0024self__0024675.stScript.soundOn == 0)
					{
						_0024self__0024675.PlayAudioClip(_0024self__0024675.soundEmpty, _0024self__0024675.transform.position, 0.7f);
					}
					_0024self__0024675.weaponAnim.GetComponent<Animation>()["Fire"].speed = 2f;
					_0024self__0024675.weaponAnim.GetComponent<Animation>().Play("Fire");
					num = (Yield(3, new WaitForSeconds(0.2f)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024675.playing = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					num = 0;
					break;
				}
				return (byte)num != 0;
			}
		}

		internal SniperScript _0024self__0024676;

		public _0024OutOfAmmo_0024674(SniperScript self_)
		{
			_0024self__0024676 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024676);
		}
	}

	[Serializable]
	internal sealed class _0024Reload_0024677 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal SniperScript _0024self__0024678;

			public _0024(SniperScript self_)
			{
				_0024self__0024678 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1 || _0024self__0024678.reloading)
					{
						goto IL_0143;
					}
					_0024self__0024678.reloading = true;
					if (_0024self__0024678.magazines > 0 && _0024self__0024678.item.a4 < _0024self__0024678.bulletsPerMag)
					{
						_0024self__0024678.weaponAnim.GetComponent<Animation>()["Reload"].speed = 1f;
						_0024self__0024678.weaponAnim.GetComponent<Animation>().Play("Reload", PlayMode.StopAll);
						_0024self__0024678.weaponAnim.GetComponent<Animation>().CrossFade("Reload");
						_0024self__0024678.GetComponent<AudioSource>().PlayOneShot(_0024self__0024678.soundReload);
						num = (Yield(2, new WaitForSeconds(_0024self__0024678.reloadTime)) ? 1 : 0);
						goto IL_0163;
					}
				}
				else
				{
					_0024self__0024678.magazines--;
					_0024self__0024678.item.a4 = _0024self__0024678.bulletsPerMag;
				}
				_0024self__0024678.reloading = false;
				YieldDefault(1);
				goto IL_0143;
				IL_0163:
				return (byte)num != 0;
				IL_0143:
				num = 0;
				goto IL_0163;
			}
		}

		internal SniperScript _0024self__0024679;

		public _0024Reload_0024677(SniperScript self_)
		{
			_0024self__0024679 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024679);
		}
	}

	[Serializable]
	internal sealed class _0024DrawWeapon_0024680 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal SniperScript _0024self__0024681;

			public _0024(SniperScript self_)
			{
				_0024self__0024681 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024681.draw = true;
						if (_0024self__0024681.stScript.soundOn == 0)
						{
							_0024self__0024681.GetComponent<AudioSource>().clip = _0024self__0024681.soundDraw;
							_0024self__0024681.GetComponent<AudioSource>().Play();
						}
						_0024self__0024681.weaponAnim.GetComponent<Animation>().Play("Draw", PlayMode.StopAll);
						num = (Yield(2, new WaitForSeconds(_0024self__0024681.drawTime)) ? 1 : 0);
						goto IL_00e3;
					}
				}
				else
				{
					_0024self__0024681.draw = false;
					_0024self__0024681.reloading = false;
					_0024self__0024681.selected = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00e3;
				IL_00e3:
				return (byte)num != 0;
			}
		}

		internal SniperScript _0024self__0024682;

		public _0024DrawWeapon_0024680(SniperScript self_)
		{
			_0024self__0024682 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024682);
		}
	}

	public FireMode Mode;
    public AudioClip soundFire;
    public AudioClip soundReload;
    public AudioClip soundEmpty;
    public AudioClip soundDraw;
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
    public int reloadTime;
    public float drawTime;
    public float fireRate;
    public float range;
    public float force;
    private float baseInaccuracy;
    public float inaccuracyIncreaseOverTime;
    public float inaccuracyDecreaseOverTime;
    private float maximumInaccuracy;
    private float triggerTime;
    public float baseInaccuracyAIM;
    public float baseInaccuracyHIP;
    public float maxInaccuracyHIP;
    public float maxInaccuracyAIM;
    public Vector3 hipPosition;
    private Quaternion startLocalRotation;
    public Vector3 aimPosition;
    private bool aiming;
    private Vector3 curVect;
    public float aimSpeed;
    public float scopeTime;
    private bool inScope;
    public Texture scopeTexture;
    public float zoomSpeed;
    public int FOV;
    public Transform kickGO;
    public float kickUpside;
    public float kickSideways;
    public GUISkin mySkin;
    private int m_LastFrameShot;
    private float nextFireTime;
    private bool reloading;
    private bool draw;
    private GameObject weaponCamera;
    private GameObject mainCamera;
    private GameObject player;
    [HideInInspector] public bool selected;
    private bool isFiring;
    private bool playing;
    public Texture2D crosshairFirstModeHorizontal;
    public Texture2D crosshairFirstModeVertical;
    private float adjustMaxCroshairSize;
    public SimpleSprite sniperscope;
    public SpriteText txt;
    private SaveTool stScript;
    public itemStatus item;
    public EZButtoncs mbt;

    public SniperScript()
    {
        Mode = FireMode.semi;
        damage = 50;
        bulletsPerMag = 5;
        magazines = 5;
        reloadTime = 2;
        drawTime = 1f;
        fireRate = 0.1f;
        range = 1000f;
        force = 500f;
        inaccuracyIncreaseOverTime = 0.01f;
        inaccuracyDecreaseOverTime = 0.5f;
        triggerTime = 0.05f;
        baseInaccuracyAIM = 0.005f;
        baseInaccuracyHIP = 1.5f;
        maxInaccuracyHIP = 5f;
        maxInaccuracyAIM = 1f;
        aimSpeed = 0.25f;
        zoomSpeed = 0.5f;
        FOV = 40;
        kickUpside = 0.5f;
        kickSideways = 0.5f;
        m_LastFrameShot = -1;
        adjustMaxCroshairSize = 6f;
    }

    public virtual void Awake()
    {
        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();

        GameObject itemObj = GameObject.Find("02ItemStatus");
        if (itemObj != null) item = itemObj.GetComponent<itemStatus>();

        GameObject mbtObj = GameObject.Find("EZButtonController");
        if (mbtObj != null) mbt = mbtObj.GetComponent<EZButtoncs>();

        startLocalRotation = base.transform.localRotation;
    }

    public virtual void Start()
    {
        weaponCamera = GameObject.FindWithTag("WeaponCamera");
        mainCamera = GameObject.FindWithTag("MainCamera");
        player = GameObject.FindWithTag("Player");
        
        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;
        aiming = false;
    }

    public virtual void Update()
    {
        if (txt != null && item != null)
            txt.Text = string.Empty + item.a4;

        if (!selected) return;

        if (mbt != null && mbt.btpress)
        {
            if (Mode == FireMode.semi) fireSniper();
            if (item != null && item.a4 > 0) isFiring = true;
        }
        if (mbt != null && mbt.btactive && Mode == FireMode.auto)
        {
            fireSniper();
            if (item != null && item.a4 > 0) isFiring = true;
        }

        if (Input.GetButtonDown("Reload") || Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(Reload());
        }

        bool isRunning = Input.GetButton("Run");
        if (mbt != null && mbt.turnedoff1 && !isRunning && !reloading)
        {
            if (!aiming)
            {
                aiming = true;
                curVect = aimPosition - base.transform.localPosition;
                scopeTime = Time.time + aimSpeed;
            }
            if (base.transform.localPosition != aimPosition && aiming)
            {
                if (!(Mathf.Abs(Vector3.Distance(base.transform.localPosition, aimPosition)) >= curVect.magnitude / aimSpeed * Time.deltaTime))
                    base.transform.localPosition = aimPosition;
                else
                    base.transform.localPosition += curVect / aimSpeed * Time.deltaTime;
            }
            if (!(Time.time < scopeTime) && !inScope)
            {
                inScope = true;
                Component[] componentsInChildren = GetComponentsInChildren(typeof(Renderer));
                foreach (Renderer renderer in componentsInChildren)
                    renderer.enabled = false;
            }
        }
        else
        {
            if (aiming)
            {
                aiming = false;
                inScope = false;
                curVect = hipPosition - base.transform.localPosition;
                Component[] componentsInChildren2 = GetComponentsInChildren(typeof(Renderer));
                foreach (Renderer renderer in componentsInChildren2)
                {
                    if (renderer.name != "muzzle_flash")
                        renderer.enabled = true;
                }
            }
            if (!(Mathf.Abs(Vector3.Distance(base.transform.localPosition, hipPosition)) >= curVect.magnitude / aimSpeed * Time.deltaTime))
                base.transform.localPosition = hipPosition;
            else
                base.transform.localPosition += curVect / aimSpeed * Time.deltaTime;
        }

        if (inScope)
        {
            if (sniperscope != null) sniperscope.Hide(false);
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
            if (sniperscope != null) sniperscope.Hide(true);
            maximumInaccuracy = maxInaccuracyHIP;
            baseInaccuracy = baseInaccuracyHIP;
            
            if (mainCamera != null)
            {
                Camera cam = mainCamera.GetComponent<Camera>();
                cam.fieldOfView += 60f * Time.deltaTime / 0.2f;
                if (cam.fieldOfView > 60f) cam.fieldOfView = 60f;
            }
            if (weaponCamera != null)
            {
                Camera wCam = weaponCamera.GetComponent<Camera>();
                wCam.fieldOfView += 50f * Time.deltaTime / 0.2f;
                if (wCam.fieldOfView > 50f) wCam.fieldOfView = 50f;
            }
        }

        if (player != null)
        {
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null && rb.velocity.magnitude > 3f)
                triggerTime += inaccuracyDecreaseOverTime;
        }

        if (isFiring) triggerTime += inaccuracyIncreaseOverTime;
        else if (player != null)
        {
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null && rb.velocity.magnitude < 3f)
                triggerTime -= inaccuracyDecreaseOverTime;
        }

        if (triggerTime > maximumInaccuracy) triggerTime = maximumInaccuracy;
        if (triggerTime < baseInaccuracy) triggerTime = baseInaccuracy;
        if (nextFireTime > Time.time) isFiring = false;
    }

    public virtual void LateUpdate()
    {
        if (muzzleFlash == null || muzzleLight == null) return;

        if (m_LastFrameShot == Time.frameCount && !inScope)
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
        
        if (scopeTexture != null && inScope)
        {
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), scopeTexture, ScaleMode.StretchToFill);
        }
        else if (crosshairFirstModeHorizontal != null && crosshairFirstModeVertical != null)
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
    }

    public virtual void fireSniper()
    {
        if (item != null && item.weapon3 != 1 && (reloading || item.a4 <= 0))
        {
            if (item.a4 == 0) StartCoroutine(OutOfAmmo());
            return;
        }
        if (!(Time.time - fireRate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime;
        while (nextFireTime < Time.time)
        {
            StartCoroutine(fireOneBullet());
            nextFireTime = Time.time + fireRate;
        }
    }

    public virtual IEnumerator fireOneBullet() { return new _0024fireOneBullet_0024660(this).GetEnumerator(); }
    public virtual IEnumerator OutOfAmmo() { return new _0024OutOfAmmo_0024674(this).GetEnumerator(); }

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

    public virtual IEnumerator Reload() { return new _0024Reload_0024677(this).GetEnumerator(); }
    public virtual IEnumerator DrawWeapon() { return new _0024DrawWeapon_0024680(this).GetEnumerator(); }

    public virtual void KickBack()
    {
        if (kickGO != null)
            kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
    }

    public virtual void Deselect()
    {
        if (sniperscope != null) sniperscope.Hide(true);
        selected = false;
        if (mainCamera != null) mainCamera.GetComponent<Camera>().fieldOfView = 60f;
        if (weaponCamera != null) weaponCamera.GetComponent<Camera>().fieldOfView = 50f;
        inScope = false;
        aiming = false;
        base.transform.localPosition = hipPosition;
        base.transform.localRotation = startLocalRotation;
        
        Component[] componentsInChildren = GetComponentsInChildren(typeof(Renderer));
        foreach (Renderer renderer in componentsInChildren)
        {
            if (renderer.name != "muzzle_flash")
                renderer.enabled = true;
        }
    }

    public virtual void Main() { }
}