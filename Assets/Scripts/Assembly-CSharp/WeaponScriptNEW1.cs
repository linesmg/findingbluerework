﻿using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class WeaponScriptNEW1 : MonoBehaviour
{
    public int weaponNo;
    public fireMode currentMode = fireMode.semi;
    public fireMode firstMode = fireMode.semi;
    public fireMode secondMode = fireMode.launcher;
    public Ammo ammoMode = Ammo.Magazines;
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

    public int damage = 50;
    public int bulletsPerMag = 50;
    public int magazines = 5;
    public bool enableAutoReload = false;

    private float fireRate = 0.1f;
    public float fireRateFirstMode = 0.1f;
    public float fireRateSecondMode = 0.1f;
    public float reloadTime = 3f;
    public float reloadAnimSpeed = 1.2f;
    public float drawTime = 1.5f;
    public float range = 250f;
    public float force = 200f;

    private float baseInaccuracy;
    public float baseInaccuracyAIM = 0.005f;
    public float baseInaccuracyHIP = 1.5f;
    public float inaccuracyIncreaseOverTime = 0.2f;
    public float inaccuracyDecreaseOverTime = 0.5f;

    private float maximumInaccuracy;
    public float maxInaccuracyHIP = 5f;
    public float maxInaccuracyAIM = 1f;
    private float triggerTime = 0.05f;

    public Vector3 hipPosition;
    public Vector3 aimPosition;
    private bool aiming;
    private Quaternion startLocalRotation;
    private Vector3 curVect;

    public float aimSpeed = 0.25f;
    public float zoomSpeed = 8f;
    public int FOV = 40;
    public int targetFov = 40;
    public int bulletsLeft;
    private int m_LastFrameShot = -10;
    private float nextFireTime;

    [HideInInspector] public bool reloading;
    private bool draw;

    private GameObject weaponCamera;
    private GameObject mainCamera;
    private Camera mainCam;
    private Camera weaponCam;
    private bool playing;

    [HideInInspector] public bool selected;
    private GameObject player;
    private bool isFiring;
    private bool bursting;

    public int shotsPerBurst = 3;
    public float burstTime = 0.07f;

    public GUISkin mySkin;
    public Rigidbody projectilePrefab;
    public float projectileSpeed = 30f;
    public int projectiles = 20;
    public GameObject launchPosition;
    public GameObject fireLauncherAnimGO;
    public AudioClip soundReloadLauncher;
    private bool launcjerReload;
    public float launcherReloadTime = 2f;
    public string reloadlauncher = "reloadlauncher  ";
    private GameObject rocket;

    public Transform kickGO;
    public float kickUpside = 0.5f;
    public float kickSideways = 0.5f;

    public Texture2D crosshairFirstModeHorizontal;
    public Texture2D crosshairFirstModeVertical;
    public Texture2D crosshairSecondMode;
    private float adjustMaxCroshairSize = 6f;

    private bool canSwicthMode = true;
    public SpriteText txt;
    private SaveTool stScript;
    public itemStatus item;
    public EZButtoncs mbt;
    public bool autoSelectWhenNoLegacyUi = true;

    private Animation weaponAnimation;
    private AudioSource audioSrc;
    private Rigidbody playerBody;
    private Renderer rocketRenderer;
    private int fallbackAmmo;
    private bool reloadAxisMissing;
    private bool switchAxisMissing;

    private float burstHeat = 0f;
    private float lastFireTime = -10f;

    [Header("Recoil (balanced PC/Mobile)")]
    public float recoilPitchPerShot = 0.9f;
    public float recoilYawPerShot = 0.35f;
    public float recoilPitchAccumMax = 0.55f;
    public float recoilSensitivity = 1.0f;
    public float recoilAdsMultiplier = 0.6f;

    private float recoilAccumPitch = 0f;
    private float lastShotForRecoil = -10f;

    private Vector3 kickRotationOffset = Vector3.zero;
    private Vector3 kickRotationVelocity = Vector3.zero;
    private Quaternion kickStartLocalRotation = Quaternion.identity;

    private MouseLook mouseLook;
    private Animator cachedAnimator;

    private int AmmoInMag
    {
        get { return item != null ? item.a2 : fallbackAmmo; }
        set { fallbackAmmo = value; if (item != null) item.a2 = value; }
    }

    private float SoundVolume => PlayerPrefs.GetFloat("SoundVolume", 1f);
    private bool SoundEnabled => SoundVolume > 0.01f && (stScript == null || stScript.soundOn != 0);

    public bool NoLimits
    {
        get
        {
            if (Mirror.NetworkClient.active) return true;
            try { return PreviewLabs.PlayerPrefs.GetInt("w1", 0) == 1; }
            catch { return false; }
        }
    }

    private Camera GetMainCamera()
    {
        if (mainCam != null && mainCam.gameObject.activeInHierarchy) return mainCam;
        if (!gameObject.activeInHierarchy) return mainCam;

        if (Camera.main != null && Camera.main.gameObject.activeInHierarchy)
        {
            mainCam = Camera.main;
            return mainCam;
        }
        Camera[] cams = FindObjectsOfType<Camera>();
        foreach (Camera c in cams)
        {
            if (c == null || !c.gameObject.activeInHierarchy) continue;
            string n = c.name.ToLower();
            if (n.Contains("weapon") || n.Contains("ui") || n.Contains("canvas")) continue;
            mainCam = c;
            return mainCam;
        }
        return null;
    }

    private Camera GetWeaponCamera()
    {
        if (weaponCam != null && weaponCam.gameObject.activeInHierarchy) return weaponCam;
        if (!gameObject.activeInHierarchy) return weaponCam;

        GameObject wObj = GameObject.Find("Weapon Camera") ?? GameObject.Find("WeaponCamera");
        if (wObj != null && wObj.activeInHierarchy) weaponCam = wObj.GetComponent<Camera>();
        return weaponCam;
    }

    private MouseLook GetActiveMouseLook()
    {
        if (mouseLook != null) return mouseLook;
        if (!gameObject.activeInHierarchy) return null;

        Camera cam = GetMainCamera();
        if (cam != null)
        {
            mouseLook = cam.GetComponent<MouseLook>();
            if (mouseLook != null) return mouseLook;

            mouseLook = cam.GetComponentInParent<MouseLook>();
            if (mouseLook != null) return mouseLook;
        }

        MouseLook[] all = FindObjectsOfType<MouseLook>();
        foreach (MouseLook ml in all)
        {
            if (ml == null) continue;
            Camera c = ml.GetComponent<Camera>();
            if (c == null) { mouseLook = ml; return ml; }
            if (c.CompareTag("MainCamera")) { mouseLook = ml; return ml; }
        }
        return null;
    }

    private Transform GetMuzzleTransform()
    {
        Transform scar = transform.Find("Scar");
        if (scar != null)
        {
            foreach (Transform t in scar.GetComponentsInChildren<Transform>(true))
            {
                if (t != null && (t.name == "muzzle_flash" || t.name == "muzzleFlash"))
                    return t;
            }
        }
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
        {
            if (t != null && (t.name == "muzzle_flash" || t.name == "muzzleFlash"))
                return t;
        }
        return null;
    }

    private Animation GetAnim() { if (weaponAnimation == null && weaponAnim != null) weaponAnimation = weaponAnim.GetComponent<Animation>(); return weaponAnimation; }
    private void PlayAnim(string clipName, bool rewind) { Animation a = GetAnim(); if (a == null || string.IsNullOrEmpty(clipName) || a[clipName] == null) return; if (rewind) a.Rewind(clipName); a.Play(clipName); }
    private void PlayAnimStopAll(string clipName) { Animation a = GetAnim(); if (a == null || string.IsNullOrEmpty(clipName) || a[clipName] == null) return; a.Play(clipName, PlayMode.StopAll); }
    private void CrossFadeAnim(string clipName) { Animation a = GetAnim(); if (a == null || string.IsNullOrEmpty(clipName) || a[clipName] == null) return; a.CrossFade(clipName); }
    private void SetAnimSpeed(string clipName, float speed) { Animation a = GetAnim(); if (a == null || string.IsNullOrEmpty(clipName) || a[clipName] == null) return; a[clipName].speed = speed; }
    private AudioSource GetAudio() { if (audioSrc == null) { audioSrc = GetComponent<AudioSource>(); if (audioSrc == null) audioSrc = gameObject.AddComponent<AudioSource>(); audioSrc.playOnAwake = false; } return audioSrc; }

    private void PlaySourceClip(AudioClip clip)
    {
        if (clip == null || !SoundEnabled) return;
        AudioSource a = GetAudio();
        if (a == null) return;
        a.volume = SoundVolume;
        a.clip = clip;
        a.Play();
    }

    private void PlayOneShotSafe(AudioClip clip)
    {
        if (clip == null || !SoundEnabled) return;
        AudioSource a = GetAudio();
        if (a != null) a.PlayOneShot(clip, SoundVolume);
    }

    private Renderer GetRocketRenderer() { if (rocket == null) rocket = GameObject.Find("RPGrocket2"); if (rocket != null && rocketRenderer == null) rocketRenderer = rocket.GetComponent<Renderer>(); return rocketRenderer; }

    public virtual void Awake()
    {
        startLocalRotation = transform.localRotation;
        if (kickGO != null) kickStartLocalRotation = kickGO.localRotation;

        GameObject go = GameObject.Find("SaveTool"); if (go != null) stScript = go.GetComponent<SaveTool>();
        go = GameObject.Find("02ItemStatus"); if (go != null) item = go.GetComponent<itemStatus>();
        go = GameObject.Find("EZButtonController"); if (go != null) mbt = go.GetComponent<EZButtoncs>();

        if (weaponAnim != null) weaponAnimation = weaponAnim.GetComponent<Animation>();
        audioSrc = GetComponent<AudioSource>();
        fallbackAmmo = bulletsPerMag;
        if (item != null) fallbackAmmo = item.a2;

        recoilSensitivity = Application.isMobilePlatform ? 0.85f : 1.0f;

        cachedAnimator = GetComponent<Animator>();
        if (cachedAnimator == null) cachedAnimator = GetComponentInChildren<Animator>();
    }

    public virtual void Start()
    {
        weaponCamera = GameObject.Find("Weapon Camera") ?? GameObject.Find("WeaponCamera");
        mainCamera = GameObject.Find("Main Camera") ?? GameObject.Find("MainCamera");
        player = GameObject.Find("Player");
        if (mainCamera != null) mainCam = mainCamera.GetComponent<Camera>();
        if (weaponCamera != null) weaponCam = weaponCamera.GetComponent<Camera>();
        if (player != null) playerBody = player.GetComponent<Rigidbody>();

        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;

        bulletsLeft = AmmoInMag;
        currentMode = firstMode;
        fireRate = fireRateFirstMode;
        aiming = false;

        if (firstMode == fireMode.launcher) GetRocketRenderer();
        if (ammoMode == Ammo.Bullets) magazines *= bulletsPerMag;
        if (item == null) AmmoInMag = bulletsPerMag;
    }

    public virtual void Update()
    {
        bulletsLeft = AmmoInMag;

        if (txt != null && txt.gameObject != null && txt.gameObject.activeInHierarchy)
        {
            if (firstMode == fireMode.launcher) txt.Text = NoLimits ? "inf" : projectiles.ToString();
            else txt.Text = NoLimits ? "inf" : AmmoInMag.ToString();
        }

        if (Time.timeScale <= 0f) return;

        bool allowMouse = MobileInputBridge.AllowMouseShoot;
        bool firePressed = (allowMouse && Input.GetMouseButtonDown(0)) || MobileInputBridge.FireDown;
        bool fireHeld = (allowMouse && Input.GetMouseButton(0)) || MobileInputBridge.FireHeld;

        if (selected)
        {
            if (firePressed)
            {
                if (currentMode == fireMode.semi) fireSemi();
                else if (currentMode == fireMode.launcher) fireLauncher();
                else if (currentMode == fireMode.burst) StartCoroutine(fireBurst());

                if (AmmoInMag > 0 || NoLimits) isFiring = true;
            }
            if (fireHeld && currentMode == fireMode.auto)
            {
                fireSemi();
                if (AmmoInMag > 0 || NoLimits) isFiring = true;
            }

            if (IsReloadPressed() && !reloading && !draw && !NoLimits && magazines > 0 && AmmoInMag < bulletsPerMag)
            {
                StartCoroutine(Reload());
            }

            if (IsSwitchModePressed() && secondMode != fireMode.none && canSwicthMode && !reloading && !draw)
            {
                if (currentMode != firstMode) StartCoroutine(FirstFireMode());
                else StartCoroutine(SecondFireMode());
            }
        }

        if (!fireHeld && burstHeat > 0f)
            burstHeat = Mathf.MoveTowards(burstHeat, 0f, 1.8f * Time.deltaTime);

        bool rightMouseAim = !MobileInputBridge.IsMobileUIActive && !MobileInputBridge.IsPointerOverUI() && Input.GetMouseButton(1);
        bool aimActive = (rightMouseAim || MobileInputBridge.ZoomToggled) && selected && !reloading && !draw;

        Camera mCam = GetMainCamera();
        Camera wCam = GetWeaponCamera();

        if (aimActive)
        {
            aiming = true;
            float t = Mathf.Clamp01(8f * Time.deltaTime);
            if (mCam != null) mCam.fieldOfView = Mathf.Lerp(mCam.fieldOfView, FOV, t);
            if (wCam != null) wCam.fieldOfView = Mathf.Lerp(wCam.fieldOfView, FOV, t);
        }
        else
        {
            aiming = false;
            float t = Mathf.Clamp01(8f * Time.deltaTime);
            if (mCam != null) mCam.fieldOfView = Mathf.Lerp(mCam.fieldOfView, 60f, t);
            if (wCam != null) wCam.fieldOfView = Mathf.Lerp(wCam.fieldOfView, 50f, t);
        }
    }

    private bool IsReloadPressed()
    {
        if (Input.GetKeyDown(KeyCode.R)) return true;
        if (reloadAxisMissing) return false;
        try { return Input.GetButtonDown("Reload"); }
        catch { reloadAxisMissing = true; return false; }
    }

    private bool IsSwitchModePressed()
    {
        if (switchAxisMissing) return false;
        try { return Input.GetButtonDown("switchFireMode"); }
        catch { switchAxisMissing = true; return false; }
    }

    private void ApplyRecoilKick()
    {
        if (Time.time - lastShotForRecoil < 0.25f)
            recoilAccumPitch = Mathf.Min(recoilAccumPitch + 0.12f, recoilPitchAccumMax);
        else
            recoilAccumPitch = 0f;
        lastShotForRecoil = Time.time;

        bool isCrouching = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C) || MobileInputBridge.CrouchHeld || MobileInputBridge.CrouchToggled;
        float stanceMult = isCrouching ? 0.72f : 1f;
        float adsMult = (aiming ? recoilAdsMultiplier : 1f) * stanceMult;
        float pitchKick = (recoilPitchPerShot + recoilAccumPitch) * recoilSensitivity * adsMult;
        float yawKick = UnityEngine.Random.Range(-recoilYawPerShot, recoilYawPerShot) * recoilSensitivity * adsMult;

        MouseLook ml = GetActiveMouseLook();
        if (ml != null) ml.AddRecoil(pitchKick, yawKick);

        KickBack();
    }

    public virtual void LateUpdate()
    {
        UpdateWeaponKickVisual();

        if (m_LastFrameShot == Time.frameCount)
        {
            if (muzzleFlash != null)
            {
                muzzleFlash.transform.localRotation = Quaternion.AngleAxis(UnityEngine.Random.value * 360f, Vector3.forward);
                muzzleFlash.enabled = true;
            }
            if (muzzleLight != null) muzzleLight.enabled = true;
        }
        else
        {
            if (muzzleFlash != null) muzzleFlash.enabled = false;
            if (muzzleLight != null) muzzleLight.enabled = false;
        }
    }

    private void UpdateWeaponKickVisual()
    {
        if (kickGO == null) return;

        kickRotationOffset = Vector3.SmoothDamp(
            kickRotationOffset, Vector3.zero, ref kickRotationVelocity, 0.09f);

        kickGO.localRotation = kickStartLocalRotation * Quaternion.Euler(kickRotationOffset);
    }

    public virtual void OnGUI() { }

    public virtual IEnumerator FirstFireMode()
    {
        canSwicthMode = false;
        selected = false;
        PlayAnim("SwitchAnim", true);
        PlaySourceClip(switchModeSound);
        yield return new WaitForSeconds(0.6f);
        currentMode = firstMode;
        fireRate = fireRateFirstMode;
        selected = true;
        canSwicthMode = true;
    }

    public virtual IEnumerator SecondFireMode()
    {
        canSwicthMode = false;
        selected = false;
        PlaySourceClip(switchModeSound);
        PlayAnim("SwitchAnim", false);
        yield return new WaitForSeconds(0.6f);
        currentMode = secondMode;
        fireRate = fireRateSecondMode;
        selected = true;
        canSwicthMode = true;
    }

    public virtual void fireSemi()
    {
        if (reloading || draw) return;
        if (!NoLimits && AmmoInMag <= 0)
        {
            if (enableAutoReload && magazines > 0) StartCoroutine(Reload());
            else StartCoroutine(OutOfAmmo());
            return;
        }

        float rate = Mathf.Max(0.02f, fireRate);
        if (!(Time.time - rate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime;
        int guard = 0;
        while (nextFireTime < Time.time && guard++ < 8)
        {
            if (!NoLimits && AmmoInMag <= 0) break;
            StartCoroutine(fireOneBullet());
            nextFireTime = Time.time + rate;
        }
    }

    public virtual void fireLauncher()
    {
        if (reloading || launcjerReload || draw) return;
        if (!NoLimits && projectiles <= 0)
        {
            if (canReloadLauncher) StartCoroutine(ReloadLauncher());
            else StartCoroutine(OutOfAmmo());
            return;
        }

        float rate = Mathf.Max(0.02f, fireRate);
        if (!(Time.time - rate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime;
        int guard = 0;
        while (nextFireTime < Time.time && guard++ < 8)
        {
            fireProjectile();
            nextFireTime = Time.time + rate;
        }
    }

    public virtual IEnumerator fireBurst()
    {
        if (reloading || draw || bursting) yield break;

        if (!NoLimits && AmmoInMag <= 0)
        {
            if (enableAutoReload && magazines > 0) StartCoroutine(Reload());
            else StartCoroutine(OutOfAmmo());
            yield break;
        }

        float rate = Mathf.Max(0.02f, fireRate);
        if (!(Time.time - rate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime;
        if (Time.time <= nextFireTime) yield break;

        bursting = true;
        int shotCounter = 0;
        while (shotCounter < shotsPerBurst)
        {
            shotCounter++;
            if (!NoLimits && AmmoInMag <= 0) break;
            StartCoroutine(fireOneBullet());
            yield return new WaitForSeconds(burstTime);
        }
        nextFireTime = Time.time + rate;
        bursting = false;
    }

    public virtual IEnumerator fireOneBullet()
    {
        if (nextFireTime > Time.time || draw)
        {
            if (AmmoInMag <= 0 && !NoLimits) StartCoroutine(OutOfAmmo());
            yield break;
        }

        if (Time.time - lastFireTime < 0.25f)
            burstHeat = Mathf.Min(burstHeat + 0.22f, 1.1f);
        else
            burstHeat = 0f;
        lastFireTime = Time.time;

        Camera cam = GetMainCamera();
        if (cam == null) yield break;

        float spreadMultiplier = GetSpreadMultiplier();
        float totalSpread = (0.008f + burstHeat * 0.022f) * spreadMultiplier;
        Vector3 spread = new Vector3(
            UnityEngine.Random.Range(-1f, 1f) * totalSpread,
            UnityEngine.Random.Range(-1f, 1f) * totalSpread, 0f);

        Vector3 baseDir = cam.transform.forward;
        Vector3 direction = (baseDir + cam.transform.right * spread.x + cam.transform.up * spread.y).normalized;

        Vector3 position = cam.transform.position;
        Vector3 contact = Vector3.zero;
        Quaternion rotation = Quaternion.identity;
        bool enemyHit = false;
        RaycastHit hit;

        int playerLayer = LayerMask.NameToLayer("Player");
        int mask = Mirror.NetworkClient.active
            ? (layerMask.value | (1 << 0) | (playerLayer >= 0 ? (1 << playerLayer) : 0))
            : layerMask.value;

        if (Physics.Raycast(position, direction, out hit, range, mask))
        {
            contact = hit.point + hit.normal * 0.015f;
            rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

            if (hit.rigidbody != null && hit.transform.tag != "Player")
                hit.rigidbody.AddForceAtPosition(force * direction, hit.point);

            string tag = hit.transform.tag;
            GameObject decal = null;
            if (tag == "Untagged") decal = untagged;
            else if (tag == "Concrete") decal = Concrete;
            else if (tag == "Wood") decal = Wood;
            else if (tag == "Metal" || tag == "Vehicle") decal = Metal;
            else if (tag == "Dirt") decal = Dirt;

            NetworkPlayerSetup hitNetPlayer = hit.collider != null ? hit.collider.GetComponentInParent<NetworkPlayerSetup>() : null;
            if (Mirror.NetworkClient.active && hitNetPlayer != null)
            {
                if (!hitNetPlayer.isLocalPlayer && !hitNetPlayer.syncedIsRespawning)
                {
                    hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
                    GameHUDController.TriggerHitmarker();
                    enemyHit = true;
                }
            }
            else if (decal != null)
            {
                GameObject hole = UnityEngine.Object.Instantiate(decal, contact, rotation);
                if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
                hole.transform.parent = hit.transform;
            }
            else if (tag == "canBeUsed")
            {
                if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
            }
            else if (tag == "Enemy" || (tag == "Player" && hit.transform.root != transform.root))
            {
                if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
                enemyHit = true;
            }
        }

        Vector3 endPoint = hit.collider != null ? hit.point : position + direction * range;
        Vector3 start = cam.transform.position + cam.transform.right * 0.28f - cam.transform.up * 0.22f + cam.transform.forward * 0.85f;

        Camera wCam = GetWeaponCamera();
        Transform muzzle = GetMuzzleTransform();
        if (muzzle != null && wCam != null)
        {
            Vector3 muzzleWorld = muzzle.position;
            Transform scar = transform.Find("Scar");
            if (scar != null && !muzzle.IsChildOf(scar))
                muzzleWorld += wCam.transform.right * 0.20f - wCam.transform.up * 0.08f;

            Vector3 vp = wCam.WorldToViewportPoint(muzzleWorld);
            if (vp.z > 0.01f)
                start = cam.ViewportToWorldPoint(new Vector3(vp.x, vp.y, 0.85f));
        }

        TracerRunner.Spawn(start, endPoint);

        NetworkPlayerSetup netSetup = GetComponentInParent<NetworkPlayerSetup>();
        if (Mirror.NetworkClient.active && netSetup != null && netSetup.isLocalPlayer)
        {
            int hitType = 0;
            if (hit.collider != null)
            {
                bool isLiving = hit.transform.CompareTag("Enemy") || hit.transform.CompareTag("Player") || hit.collider.GetComponentInParent<NetworkPlayerSetup>() != null;
                hitType = isLiving ? 2 : 1;
            }
            netSetup.CmdNotifyGunShot(position + direction * 0.7f, endPoint, hit.normal, hitType);
        }

        ApplyRecoilKick();

        if (SoundEnabled) PlayAudioClip(soundFire, transform.position, 0.7f * SoundVolume);
        m_LastFrameShot = Time.frameCount;
        PlayAnim("Fire", true);

        if (!NoLimits)
        {
            AmmoInMag = Mathf.Max(0, AmmoInMag - 1);
            bulletsLeft = AmmoInMag;
        }

        if (enemyHit && Blood != null)
        {
            yield return new WaitForSeconds(0.01f);
            UnityEngine.Object.Instantiate(Blood, contact, rotation);
        }
    }

    private float GetSpreadMultiplier()
    {
        if (player != null)
        {
            Rigidbody rb = player.GetComponent<Rigidbody>();
            Collider col = player.GetComponent<Collider>();

            float halfHeight = col != null ? col.bounds.extents.y : 0.9f;
            Vector3 origin = col != null ? col.bounds.center : player.transform.position;
            bool isGrounded = Physics.Raycast(origin, Vector3.down, halfHeight + 0.18f);

            if (!isGrounded) return 3.6f;
            if (rb != null && Mathf.Abs(rb.velocity.y) > 0.4f) return 3.6f;
            if (rb != null && rb.velocity.magnitude > 3.0f) return 1.65f;
        }
        if (aiming) return 0.45f;
        return 1f;
    }

    public virtual AudioSource PlayAudioClip(AudioClip clip, Vector3 position, float volume)
    {
        if (clip == null) return null;
        GameObject go = new GameObject("One shot audio");
        go.transform.position = position;
        AudioSource audioSource = go.AddComponent<AudioSource>();
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
        audioSource.Play();
        UnityEngine.Object.Destroy(go, clip.length);
        return audioSource;
    }

    public virtual void fireProjectile()
    {
        if ((!NoLimits && projectiles < 1) || draw || launcjerReload) return;
        if (projectilePrefab == null) return;

        Vector3 pos = launchPosition != null ? launchPosition.transform.position : transform.position;
        Quaternion rot = launchPosition != null ? launchPosition.transform.rotation : transform.rotation;

        Rigidbody rb = UnityEngine.Object.Instantiate(projectilePrefab, pos, rot);
        if (rb == null) return;

        if (fireLauncherAnimGO != null)
        {
            Animation a = fireLauncherAnimGO.GetComponent<Animation>();
            if (a != null && a["FireGL"] != null) a.Play("FireGL");
        }

        rb.velocity = transform.TransformDirection(new Vector3(0f, 0f, projectileSpeed));

        Collider rocketCol = rb.GetComponent<Collider>();
        GameObject pl = GameObject.Find("Player");
        if (rocketCol != null && pl != null && pl.transform.root != null)
        {
            Collider plCol = pl.transform.root.GetComponent<Collider>();
            if (plCol != null) Physics.IgnoreCollision(rocketCol, plCol);
        }

        if (!NoLimits) projectiles--;
        if (canReloadLauncher) StartCoroutine(ReloadLauncher());
    }

    public virtual IEnumerator OutOfAmmo()
    {
        if (NoLimits || reloading || playing) yield break;
        playing = true;
        if (SoundEnabled && soundEmpty != null) PlayAudioClip(soundEmpty, transform.position, 0.7f * SoundVolume);
        SetAnimSpeed("Fire", 2f);
        PlayAnim("Fire", true);
        yield return new WaitForSeconds(0.2f);
        playing = false;
    }

    public virtual IEnumerator ReloadLauncher()
    {
        if (projectiles > 0)
        {
            launcjerReload = true;
            canSwicthMode = false;
            StartCoroutine(DisableProjectileRenderer());
            yield return new WaitForSeconds(0.5f);
            PlayOneShotSafe(soundReloadLauncher);
            PlayAnimStopAll("Draw");
            yield return new WaitForSeconds(launcherReloadTime);
            canSwicthMode = true;
            launcjerReload = false;
        }
        else
        {
            Renderer r = GetRocketRenderer();
            if (r != null && projectiles == 0) r.enabled = false;
        }
    }

    public virtual IEnumerator DisableProjectileRenderer()
    {
        Renderer r = GetRocketRenderer();
        if (r != null) r.enabled = false;
        yield return new WaitForSeconds(launcherReloadTime / 1.5f);
        r = GetRocketRenderer();
        if (r != null) r.enabled = true;
    }

    public virtual void EnableProjectileRenderer()
    {
        Renderer r = GetRocketRenderer();
        if (r != null) r.enabled = true;
    }

    public virtual IEnumerator Reload()
    {
        if (NoLimits || reloading) yield break;

        if (ammoMode == Ammo.Magazines)
        {
            reloading = true;
            canSwicthMode = false;
            if (magazines > 0 && AmmoInMag != bulletsPerMag)
            {
                SetAnimSpeed("Reload", reloadAnimSpeed);
                PlayAnimStopAll("Reload");
                CrossFadeAnim("Reload");
                PlayOneShotSafe(soundReload);
                yield return new WaitForSeconds(reloadTime);
                magazines--;
                AmmoInMag = bulletsPerMag;
                bulletsLeft = AmmoInMag;
            }
            reloading = false;
            canSwicthMode = true;
            isFiring = false;
        }
        else if (ammoMode == Ammo.Bullets && magazines > 0 && AmmoInMag != bulletsPerMag)
        {
            canSwicthMode = false;
            reloading = true;
            SetAnimSpeed("Reload", reloadAnimSpeed);
            PlayAnimStopAll("Reload");
            CrossFadeAnim("Reload");
            PlayOneShotSafe(soundReload);
            yield return new WaitForSeconds(reloadTime);
            if (magazines > bulletsPerMag)
            {
                magazines -= bulletsPerMag - AmmoInMag;
                AmmoInMag = bulletsPerMag;
            }
            else
            {
                int bullet = Mathf.Clamp(bulletsPerMag, magazines, AmmoInMag + magazines);
                magazines -= bullet - AmmoInMag;
                AmmoInMag = bullet;
            }
            bulletsLeft = AmmoInMag;
            canSwicthMode = true;
            reloading = false;
        }
    }

    public virtual void KickBack()
    {
        if (kickGO == null) return;
        kickRotationOffset += new Vector3(
            -kickUpside,
            UnityEngine.Random.Range(-kickSideways, kickSideways),
            0f);
        kickRotationOffset.x = Mathf.Clamp(kickRotationOffset.x, -25f, 25f);
        kickRotationOffset.y = Mathf.Clamp(kickRotationOffset.y, -15f, 15f);
    }

    public virtual IEnumerator DrawWeapon()
    {
        draw = true;
        canSwicthMode = false;
        SetWeaponRenderersEnabled(true);
        PlaySourceClip(soundDraw);
        PlayAnimStopAll("Draw");
        yield return new WaitForSeconds(drawTime);
        draw = false;
        reloading = false;
        canSwicthMode = true;
        selected = true;
    }

    private void SetWeaponRenderersEnabled(bool on)
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in renderers)
        {
            if (r == null || r == muzzleFlash) continue;
            if (r.name.ToLower().Contains("muzzle")) continue;
            r.enabled = on;
        }

        SkinnedMeshRenderer[] skinned = GetComponentsInChildren<SkinnedMeshRenderer>(true);
        foreach (SkinnedMeshRenderer sr in skinned)
        {
            if (sr == null) continue;
            if (sr.name.ToLower().Contains("muzzle")) continue;
            sr.enabled = on;
        }

        if (muzzleFlash != null) muzzleFlash.enabled = false;
    }

    private void ForceStopAnimations()
    {
        Animation a = GetAnim();
        if (a != null)
        {
            a.Stop();
            if (a["Idle"] != null) a.Play("Idle");
            else if (a["Draw"] != null) a.Play("Draw");
        }

        kickRotationOffset = Vector3.zero;
        kickRotationVelocity = Vector3.zero;
        if (kickGO != null) kickGO.localRotation = kickStartLocalRotation;
    }

    public virtual void OnEnable()
    {
        Animation a = GetAnim();
        if (a != null)
        {
            a.Stop();
            a.Rewind();
            if (a["Idle"] != null) a.Play("Idle");
            else if (a["Draw"] != null) a.Play("Draw");
        }

        kickRotationOffset = Vector3.zero;
        kickRotationVelocity = Vector3.zero;
        if (kickGO != null) kickGO.localRotation = kickStartLocalRotation;

        draw = false;
        reloading = false;
        bursting = false;
        selected = true;

        SetWeaponRenderersEnabled(true);
    }

    public virtual void OnDisable()
    {
        StopAllCoroutines();
        ResetWeaponState();
        MobileInputBridge.ZoomToggled = false;

        if (mainCam != null && mainCam.gameObject.activeInHierarchy) mainCam.fieldOfView = 60f;
        if (weaponCam != null && weaponCam.gameObject.activeInHierarchy) weaponCam.fieldOfView = 50f;
        if (mouseLook != null) mouseLook.ResetRecoil();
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
        burstHeat = 0f;

        recoilAccumPitch = 0f;
        lastShotForRecoil = -10f;
        kickRotationOffset = Vector3.zero;
        kickRotationVelocity = Vector3.zero;

        if (hipPosition != Vector3.zero)
            transform.localPosition = hipPosition;

        transform.localRotation = startLocalRotation;
        if (kickGO != null) kickGO.localRotation = kickStartLocalRotation;
    }

    public virtual void Deselect()
    {
        selected = false;
        StopAllCoroutines();
        ResetWeaponState();
        if (gameObject.activeInHierarchy) ForceStopAnimations();
        MobileInputBridge.ZoomToggled = false;

        Camera cam = gameObject.activeInHierarchy ? GetMainCamera() : mainCam;
        if (cam != null && cam.gameObject.activeInHierarchy) cam.fieldOfView = 60f;
        Camera wCam = gameObject.activeInHierarchy ? GetWeaponCamera() : weaponCam;
        if (wCam != null && wCam.gameObject.activeInHierarchy) wCam.fieldOfView = 50f;

        if (hipPosition != Vector3.zero) transform.localPosition = hipPosition;

        if (firstMode == fireMode.launcher)
        {
            Renderer r = GetRocketRenderer();
            if (projectiles > 0)
            {
                if (r != null) r.enabled = true;
                launcjerReload = false;
            }
            else if (r != null && projectiles == 0)
            {
                r.enabled = false;
            }
        }

        MouseLook ml = GetActiveMouseLook();
        if (ml != null) ml.ResetRecoil();
    }

    public virtual void Main() { }
}