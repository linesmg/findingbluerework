﻿// WeaponScriptNEW1.cs
using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class WeaponScriptNEW1 : MonoBehaviour
{
    public int weaponNo;
    public fireMode currentMode = fireMode.semi;
    public fireMode firstMode   = fireMode.semi;
    public fireMode secondMode  = fireMode.launcher;
    public Ammo ammoMode = Ammo.Magazines;
    public bool canReloadLauncher;

    public AudioClip soundDraw; public AudioClip soundFire; public AudioClip soundReload;
    public AudioClip soundEmpty; public AudioClip switchModeSound;

    public GameObject weaponAnim;
    public GameObject Concrete; public GameObject Wood; public GameObject Metal;
    public GameObject Dirt; public GameObject Blood; public GameObject untagged;

    public LayerMask layerMask;
    public Renderer muzzleFlash;
    public Light muzzleLight;

    public int damage = 50;
    public int bulletsPerMag = 50;
    public int magazines = 5;
    public bool enableAutoReload = false; // Включишь true для мультиплеера


    private float fireRate = 0.1f;
    public float fireRateFirstMode  = 0.1f;
    public float fireRateSecondMode = 0.1f;
    public float reloadTime = 3f;
    public float reloadAnimSpeed = 1.2f;
    public float drawTime = 1.5f;
    public float range = 250f;
    public float force = 200f;

    private float baseInaccuracy;
    public float baseInaccuracyAIM  = 0.005f;
    public float baseInaccuracyHIP  = 1.5f;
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

    // ---------------- Burst heat for live spread ----------------
    private float burstHeat    = 0f;
    private float lastFireTime = -10f;

    // ---------------- Recoil (передаётся в MouseLook) ----------------
    [Header("Recoil (balanced PC/Mobile)")]
    public float recoilPitchPerShot   = 0.9f;   // вертикальный импульс за выстрел, °
    public float recoilYawPerShot     = 0.35f;  // горизонтальный разброс, °
    public float recoilPitchAccumMax  = 0.55f;  // доп. накопление при зажиме
    public float recoilSensitivity    = 1.0f;   // 1.0 на ПК, 0.85 автоматически на мобиле
    public float recoilAdsMultiplier  = 0.6f;   // ослабление отдачи в прицеле

    private float recoilAccumPitch   = 0f;
    private float lastShotForRecoil  = -10f;

    // Визуальный подброс ствола (kickGO)
    private Vector3 kickRotationOffset   = Vector3.zero;
    private Vector3 kickRotationVelocity = Vector3.zero;
    private Quaternion kickStartLocalRotation = Quaternion.identity;

    private MouseLook mouseLook;

    private Animator cachedAnimator;

    // Кэш материала трассера
    private static Material cachedTracerMaterial;
    private static Material GetTracerMaterial()
    {
        if (cachedTracerMaterial == null)
        {
            Shader s = Shader.Find("Sprites/Default");
            cachedTracerMaterial = new Material(s);
        }
        return cachedTracerMaterial;
    }

    private int AmmoInMag
    {
        get { return item != null ? item.a2 : fallbackAmmo; }
        set { fallbackAmmo = value; if (item != null) item.a2 = value; }
    }
    private bool SoundEnabled { get { return !Mathf.Approximately(Mathf.Max(0f, PlayerPrefs.GetFloat("SoundVolume", 1f) - 0.01f), 0f); } }
    public bool NoLimits { get { return PreviewLabs.PlayerPrefs.GetInt("w1") == 1; } }

    private Camera GetMainCamera()
    {
        if (mainCam != null && mainCam.gameObject.activeInHierarchy) return mainCam;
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

    private MouseLook GetActiveMouseLook()
    {
        if (mouseLook != null) return mouseLook;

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
    private void PlaySourceClip(AudioClip clip) { if (clip == null) return; AudioSource a = GetAudio(); if (a == null) return; a.clip = clip; a.Play(); }
    private void PlayOneShotSafe(AudioClip clip) { if (clip == null) return; AudioSource a = GetAudio(); if (a != null) a.PlayOneShot(clip); }
    private Renderer GetRocketRenderer() { if (rocket == null) rocket = GameObject.Find("RPGrocket2"); if (rocket != null && rocketRenderer == null) rocketRenderer = rocket.GetComponent<Renderer>(); return rocketRenderer; }
    private bool LegacyUiAlive { get { bool m = mbt != null && mbt.gameObject != null && mbt.gameObject.activeInHierarchy; bool t = txt != null && txt.gameObject != null && txt.gameObject.activeInHierarchy; return m || t; } }

    public virtual void Awake()
    {
        startLocalRotation = base.transform.localRotation;
        if (kickGO != null) kickStartLocalRotation = kickGO.localRotation;

        GameObject go = GameObject.Find("SaveTool"); if (go != null) stScript = go.GetComponent<SaveTool>();
        go = GameObject.Find("02ItemStatus"); if (go != null) item = go.GetComponent<itemStatus>();
        go = GameObject.Find("EZButtonController"); if (go != null) mbt = go.GetComponent<EZButtoncs>();

        if (weaponAnim != null) weaponAnimation = weaponAnim.GetComponent<Animation>();
        audioSrc = GetComponent<AudioSource>();
        fallbackAmmo = bulletsPerMag;
        if (item != null) fallbackAmmo = item.a2;

        // Мобилка: чуть ослабляем отдачу, чтобы пальцем можно было её гасить
        recoilSensitivity = Application.isMobilePlatform ? 0.85f : 1.0f;

        cachedAnimator = GetComponent<Animator>();
        if (cachedAnimator == null) cachedAnimator = GetComponentInChildren<Animator>();
    }

    public virtual void Start()
    {
        weaponCamera = GameObject.Find("Weapon Camera");
        mainCamera   = GameObject.Find("Main Camera");
        player       = GameObject.Find("Player");
        if (mainCamera != null) mainCam = mainCamera.GetComponent<Camera>();
        if (weaponCamera != null) weaponCam = weaponCamera.GetComponent<Camera>();
        if (player != null) playerBody = player.GetComponent<Rigidbody>();

        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;

        bulletsLeft = bulletsPerMag;
        currentMode = firstMode;
        fireRate    = fireRateFirstMode;
        aiming      = false;

        if (firstMode == fireMode.launcher) GetRocketRenderer();
        if (ammoMode == Ammo.Bullets) magazines *= bulletsPerMag;
        if (item == null) AmmoInMag = bulletsPerMag;
    }

    public virtual void Update()
    {
        if (txt != null && txt.gameObject != null && txt.gameObject.activeInHierarchy)
        {
            if (firstMode == fireMode.launcher) txt.Text = NoLimits ? "inf" : string.Empty + projectiles;
            else                                txt.Text = NoLimits ? "inf" : string.Empty + AmmoInMag;
        }

        bool allowMouse  = MobileInputBridge.AllowMouseShoot;
        bool firePressed = (allowMouse && Input.GetMouseButtonDown(0)) || MobileInputBridge.FireDown;
        bool fireHeld    = (allowMouse && Input.GetMouseButton(0)) || MobileInputBridge.FireHeld;
        if (selected)
        {
            if (firePressed)
            {
                if (currentMode == fireMode.semi)     fireSemi();
                if (currentMode == fireMode.launcher) fireLauncher();
                if (currentMode == fireMode.burst)    StartCoroutine(fireBurst());
                if (AmmoInMag > 0 || NoLimits) isFiring = true;
            }
            if (fireHeld && currentMode == fireMode.auto)
            {
                fireSemi();
                if (AmmoInMag > 0 || NoLimits) isFiring = true;
            }
        }

        // Остывание burst-нагрева
        if (!fireHeld && burstHeat > 0f)
            burstHeat = Mathf.MoveTowards(burstHeat, 0f, 1.8f * Time.deltaTime);

        // --- ИСПРАВЛЕННЫЙ БЛОК ПРИЦЕЛИВАНИЯ ---
       bool rightMouseAim = !MobileInputBridge.IsMobileUIActive && !MobileInputBridge.IsPointerOverUI() && Input.GetMouseButton(1);
        bool aimActive = (rightMouseAim || MobileInputBridge.ZoomToggled) && selected && !reloading && !draw && Time.timeScale > 0f;

        if (aimActive)
        {
            aiming = true;
            // Оружие не двигается

            // Плавный переход к прицелу (FOV)
            float t = Mathf.Clamp01(8f * Time.deltaTime); // 8f - это скорость
            if (mainCam != null)
                mainCam.fieldOfView = Mathf.Lerp(mainCam.fieldOfView, FOV, t);
            if (weaponCam != null)
                weaponCam.fieldOfView = Mathf.Lerp(weaponCam.fieldOfView, FOV, t);
        }
        else
        {
            aiming = false;

            // Плавный возврат обратно
            float t = Mathf.Clamp01(8f * Time.deltaTime); // Скорость возврата
            if (mainCam != null)
                mainCam.fieldOfView = Mathf.Lerp(mainCam.fieldOfView, 60f, t);
            if (weaponCam != null)
                weaponCam.fieldOfView = Mathf.Lerp(weaponCam.fieldOfView, 50f, t);
        }
        // --------------------------------------
    }


    // ============================================================
    //  ОТДАЧА: импульс передаётся в MouseLook, визуал — на kickGO
    // ============================================================
    private void ApplyRecoilKick()
    {
        // Накопление доп. вертикали при зажиме
        if (Time.time - lastShotForRecoil < 0.25f)
            recoilAccumPitch = Mathf.Min(recoilAccumPitch + 0.12f, recoilPitchAccumMax);
        else
            recoilAccumPitch = 0f;
        lastShotForRecoil = Time.time;

        bool isCrouching = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C);
        float stanceMult = isCrouching ? 0.72f : 1f;
        float adsMult    = (aiming ? recoilAdsMultiplier : 1f) * stanceMult;
        float pitchKick  = (recoilPitchPerShot + recoilAccumPitch) * recoilSensitivity * adsMult;
        float yawKick    = UnityEngine.Random.Range(-recoilYawPerShot, recoilYawPerShot)
                           * recoilSensitivity * adsMult;

        // 1) Реальный подброс обзора — через MouseLook, без прямого вмешательства в камеру
        MouseLook ml = GetActiveMouseLook();
        if (ml != null) ml.AddRecoil(pitchKick, yawKick);

        // 2) Визуальный подброс ствола — на kickGO, пружина в LateUpdate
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

        // Плавно гасим накопленный импульс к нулю (короткий, но мягкий возврат)
        kickRotationOffset = Vector3.SmoothDamp(
            kickRotationOffset, Vector3.zero, ref kickRotationVelocity, 0.09f);

        kickGO.localRotation = kickStartLocalRotation * Quaternion.Euler(kickRotationOffset);
    }

    public virtual void OnGUI() { }

    public virtual IEnumerator FirstFireMode()
    {
        canSwicthMode = false; selected = false;
        PlayAnim("SwitchAnim", true);
        PlaySourceClip(switchModeSound);
        yield return new WaitForSeconds(0.6f);
        currentMode = firstMode; fireRate = fireRateFirstMode;
        selected = true; canSwicthMode = true;
    }

    public virtual IEnumerator SecondFireMode()
    {
        canSwicthMode = false; selected = false;
        PlaySourceClip(switchModeSound);
        PlayAnim("SwitchAnim", false);
        yield return new WaitForSeconds(0.6f);
        currentMode = secondMode; fireRate = fireRateSecondMode;
        selected = true; canSwicthMode = true;
    }

    public virtual void fireSemi()
    {
        if (reloading || draw) return;
        if (!NoLimits && AmmoInMag <= 0)
        {
            if (enableAutoReload && magazines > 0) StartCoroutine(Reload());
            else                                   StartCoroutine(OutOfAmmo());
            return;
        }
        if (!(Time.time - fireRate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime;
        while (nextFireTime < Time.time)
        {
            if (!NoLimits && AmmoInMag <= 0) break;
            StartCoroutine(fireOneBullet());
            nextFireTime = Time.time + fireRate;
        }
    }

    public virtual void fireLauncher()
    {
        if (reloading || launcjerReload) return;
        if (!NoLimits && projectiles <= 0)
        {
            if (canReloadLauncher) StartCoroutine(ReloadLauncher());
            else                   StartCoroutine(OutOfAmmo());
            return;
        }
        if (!(Time.time - fireRate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime;
        while (nextFireTime < Time.time)
        {
            fireProjectile();
            nextFireTime = Time.time + fireRate;
        }
    }

    public virtual IEnumerator fireBurst()
    {
        int shotCounter = 0;
        if (!reloading && !bursting && (AmmoInMag > 0 || NoLimits))
        {
            if (!(Time.time - fireRate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime;
            if (Time.time > nextFireTime)
            {
                while (shotCounter < shotsPerBurst)
                {
                    bursting = true; shotCounter++;
                    if (NoLimits || AmmoInMag > 0) StartCoroutine(fireOneBullet());
                    yield return new WaitForSeconds(burstTime);
                }
                nextFireTime = Time.time + fireRate;
            }
        }
        else if (!NoLimits && AmmoInMag <= 0)
        {
            if (enableAutoReload && magazines > 0) StartCoroutine(Reload());
            else                                   StartCoroutine(OutOfAmmo());
        }
    }

    public virtual IEnumerator fireOneBullet()
    {
        if (nextFireTime > Time.time || draw)
        {
            if (AmmoInMag <= 0 && !NoLimits) StartCoroutine(OutOfAmmo());
            yield break;
        }
                // Сбалансированный нагрев разброса при зажиме (как в CS2)
        if (!Mathf.Approximately(Mathf.Max(0f, 0.25f - (Time.time - lastFireTime)), 0f))
            burstHeat = Mathf.Min(burstHeat + 0.22f, 1.1f);
        else
            burstHeat = 0f;
        lastFireTime = Time.time;



        Camera cam = GetMainCamera();
        if (cam == null) yield break;

        Ray aimRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 targetPoint = Physics.Raycast(aimRay, out RaycastHit aimHit, range, layerMask.value)
            ? aimHit.point
            : aimRay.GetPoint(range);

                        float spreadMultiplier = GetSpreadMultiplier();
        float totalSpread      = (0.008f + burstHeat * 0.022f) * spreadMultiplier;
        Vector3 spread = new Vector3(
            UnityEngine.Random.Range(-1f, 1f) * totalSpread,
            UnityEngine.Random.Range(-1f, 1f) * totalSpread, 0f);


        Vector3 baseDir   = cam.transform.forward;
        Vector3 direction = (baseDir + cam.transform.right * spread.x + cam.transform.up * spread.y).normalized;

        Vector3 position  = cam.transform.position;
        Vector3 contact   = Vector3.zero;
        Quaternion rotation = Quaternion.identity;
        bool enemyHit = false;
        RaycastHit hit;
        if (Physics.Raycast(position, direction, out hit, range, layerMask.value))
        {
            contact  = hit.point + hit.normal * 0.015f;
            rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

            if (hit.rigidbody != null && hit.transform.tag != "Player")
                hit.rigidbody.AddForceAtPosition(force * direction, hit.point);

            string tag = hit.transform.tag;
            GameObject decal = null;
            if (tag == "Untagged")                  decal = untagged;
            else if (tag == "Concrete")             decal = Concrete;
            else if (tag == "Wood")                 decal = Wood;
            else if (tag == "Metal" || tag == "Vehicle") decal = Metal;
            else if (tag == "Dirt")                 decal = Dirt;

            if (decal != null)
            {
                GameObject hole = UnityEngine.Object.Instantiate(decal, contact, rotation);
                if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
                hole.transform.parent = hit.transform;
            }
            else if (tag == "canBeUsed")
            {
                if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
            }
            else if (tag == "Enemy")
            {
                if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
                enemyHit = true;
            }
        }

        // Железобетонный старт трассера строго из 3D-модели дула на экране
        Vector3 endPoint = hit.collider != null ? hit.point : position + direction * range;
        Vector3 start = cam.transform.position + cam.transform.right * 0.28f - cam.transform.up * 0.22f + cam.transform.forward * 0.85f;

        if (weaponCam == null)
        {
            GameObject wObj = GameObject.Find("Weapon Camera");
            if (wObj != null) weaponCam = wObj.GetComponent<Camera>();
        }

        Transform muzzle = GetMuzzleTransform();
        if (muzzle != null && weaponCam != null)
        {
            Vector3 muzzleWorld = muzzle.position;
            // Если muzzle_flash лежит вне сдвинутого Scar — применяем тот же сдвиг (+0.20 вправо, -0.08 вниз)
            Transform scar = transform.Find("Scar");
            if (scar != null && !muzzle.IsChildOf(scar))
            {
                muzzleWorld += weaponCam.transform.right * 0.20f - weaponCam.transform.up * 0.08f;
            }

            Vector3 vp = weaponCam.WorldToViewportPoint(muzzleWorld);
            if (vp.z > 0.01f)
            {
                start = cam.ViewportToWorldPoint(new Vector3(vp.x, vp.y, 0.85f));
            }
        }

        TracerRunner.Spawn(start, endPoint);

        // Отдача — один раз на пулю
        ApplyRecoilKick();

        if (enemyHit)
        {
            yield return new WaitForSeconds(0.01f);
            if (Blood != null) UnityEngine.Object.Instantiate(Blood, contact, rotation);
            RaycastHit hit2;
            if (Physics.Raycast(position, direction, out hit2, range, layerMask.value) && hit2.rigidbody != null)
                hit2.rigidbody.AddForceAtPosition(force * direction, hit2.point);
        }
        if (SoundEnabled) PlayAudioClip(soundFire, transform.position, 0.7f);
        m_LastFrameShot = Time.frameCount;
        PlayAnim("Fire", true);

        if (!NoLimits)
        {
            AmmoInMag = Mathf.Max(0, AmmoInMag - 1);
            bulletsLeft = AmmoInMag;
        }
    }


             private float GetSpreadMultiplier()
    {
        if (player != null)
        {
            Rigidbody rb = player.GetComponent<Rigidbody>();
            Collider col = player.GetComponent<Collider>();

            // Проверяем, стоит ли игрок на земле (работает даже в верхней точке прыжка)
            float halfHeight = col != null ? col.bounds.extents.y : 0.9f;
            Vector3 origin = col != null ? col.bounds.center : player.transform.position;
            bool isGrounded = Physics.Raycast(origin, Vector3.down, halfHeight + 0.18f);

            if (!isGrounded) return 3.6f;
            if (rb != null && !Mathf.Approximately(Mathf.Max(0f, Mathf.Abs(rb.velocity.y) - 0.4f), 0f)) return 3.6f;

            // На бегу — заметный разброс
            if (rb != null && !Mathf.Approximately(Mathf.Max(0f, rb.velocity.magnitude - 3.0f), 0f)) return 1.65f;
        }
        if (aiming) return 0.45f;
        return 1f;
    }

    public virtual AudioSource PlayAudioClip(AudioClip clip, Vector3 position, float volume)
    {
        if (clip == null) return null;
        GameObject gameObject = new GameObject("One shot audio");
        gameObject.transform.position = position;
        AudioSource audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip   = clip;
        audioSource.volume = volume;
        audioSource.pitch  = UnityEngine.Random.Range(0.95f, 1.05f);
        audioSource.Play();
        UnityEngine.Object.Destroy(gameObject, clip.length);
        return audioSource;
    }

    public virtual void fireProjectile()
    {
        if (!NoLimits && projectiles < 1 || draw || launcjerReload) return;
        if (projectilePrefab == null) return;

        Vector3 pos = launchPosition != null ? launchPosition.transform.position : base.transform.position;
        Quaternion rot = launchPosition != null ? launchPosition.transform.rotation : base.transform.rotation;

        Rigidbody rigidbody = UnityEngine.Object.Instantiate(projectilePrefab, pos, rot);
        if (rigidbody == null) return;

        if (fireLauncherAnimGO != null)
        {
            Animation a = fireLauncherAnimGO.GetComponent<Animation>();
            if (a != null && a["FireGL"] != null) a.Play("FireGL");
        }

        rigidbody.velocity = base.transform.TransformDirection(new Vector3(0f, 0f, projectileSpeed));

        Collider rocketCol = rigidbody.GetComponent<Collider>();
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
        if (SoundEnabled && soundEmpty != null) PlayAudioClip(soundEmpty, base.transform.position, 0.7f);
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
            canSwicthMode  = false;
            StartCoroutine(DisableProjectileRenderer());
            yield return new WaitForSeconds(0.5f);
            PlayOneShotSafe(soundReloadLauncher);
            PlayAnimStopAll("Draw");
            yield return new WaitForSeconds(launcherReloadTime);
            canSwicthMode  = true;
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
            reloading     = true;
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
            }
            reloading     = false;
            canSwicthMode = true;
            isFiring      = false;
        }

        if (ammoMode == Ammo.Bullets && magazines > 0 && AmmoInMag != bulletsPerMag)
        {
            canSwicthMode = false;
            reloading     = true;
            SetAnimSpeed("Reload", reloadAnimSpeed);
            PlayAnimStopAll("Reload");
            CrossFadeAnim("Reload");
            PlayOneShotSafe(soundReload);
            yield return new WaitForSeconds(reloadTime);
            if (magazines > bulletsPerMag)
            {
                magazines -= bulletsPerMag - AmmoInMag;
                AmmoInMag  = bulletsPerMag;
            }
            else
            {
                int bullet = Mathf.Clamp(bulletsPerMag, magazines, AmmoInMag + magazines);
                magazines -= bullet - AmmoInMag;
                AmmoInMag  = bullet;
            }
            canSwicthMode = true;
            reloading     = false;
        }
    }

    // Визуальный подброс: накапливаем импульс в kickRotationOffset,
    // а LateUpdate плавно гасит его в 0. Никакого ручного "отката" углов.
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
        if (SoundEnabled) PlaySourceClip(soundDraw);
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
            if (r == null) continue;
            if (r == muzzleFlash) continue;
            string n = r.name.ToLower();
            if (n.Contains("muzzle")) continue;
            r.enabled = on;
        }

        SkinnedMeshRenderer[] skinned = GetComponentsInChildren<SkinnedMeshRenderer>(true);
        foreach (SkinnedMeshRenderer sr in skinned)
        {
            if (sr == null) continue;
            string n = sr.name.ToLower();
            if (n.Contains("muzzle")) continue;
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
        if (a["Idle"] != null)
        {
            a.Play("Idle");
        }
        else if (a["Draw"] != null)
        {
            a.Play("Draw");
        }
    }

    kickRotationOffset = Vector3.zero;
    kickRotationVelocity = Vector3.zero;
    if (kickGO != null)
    {
        kickGO.localRotation = kickStartLocalRotation;
    }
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

        // ОБЯЗАТЕЛЬНЫЙ СБРОС ФЛАГОВ ПРИ ВКЛЮЧЕНИИ
        draw = false;
        reloading = false;
        selected = true;

        // Модель АК-47 должна отрисовываться после переключения слота
        SetWeaponRenderersEnabled(true);
    }

    public virtual void OnDisable()
    {
        StopAllCoroutines();
        ResetWeaponState();

        if (cachedAnimator != null)
        {
            cachedAnimator.Rebind();
            cachedAnimator.Update(0f);
        }

        Animation a = GetAnim();
        if (a != null)
        {
            a.Stop();
            a.Rewind();
            if (a["Idle"] != null) a.Play("Idle");
        }

        Camera cam = GetMainCamera();
        if (cam != null) cam.fieldOfView = 60f;

        MouseLook ml = GetActiveMouseLook();
        if (ml != null) ml.ResetRecoil();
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

        // ВАЖНО: Возвращаем оружие в hipPosition ТОЛЬКО если оно не ноль
        if (hipPosition != Vector3.zero)
        {
            base.transform.localPosition = hipPosition;
        }
        base.transform.localRotation = startLocalRotation;
        if (kickGO != null) kickGO.localRotation = kickStartLocalRotation;
    }

    public virtual void Deselect()
    {
        selected = false;
        StopAllCoroutines();
        ResetWeaponState();
        ForceStopAnimations();
        MobileInputBridge.ZoomToggled = false;

        Camera cam = GetMainCamera();
        if (cam != null) cam.fieldOfView = 60f;
        if (weaponCam != null) weaponCam.fieldOfView = 50f;

        if (hipPosition != Vector3.zero) base.transform.localPosition = hipPosition;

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