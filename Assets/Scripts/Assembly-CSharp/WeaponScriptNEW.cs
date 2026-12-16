using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WeaponScriptNEW : MonoBehaviour
{
    [HideInInspector] public int weaponNo;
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

    public float aimSpeed = 0.25f;
    public float zoomSpeed = 0.5f;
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
    public float projectSpeed = 30f;
    public GameObject launchPosition;
    public GameObject fireLauncherAnimGO;
    public AudioClip soundReloadLauncher;

    private bool launcjerReload;
    public float launcherReloadTime = 2f;
    public string reloadlauncher = "reloadlauncher";
    public GameObject rocket;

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
    public Transform target;

    private Vector3 startLocalPosition;
    private Quaternion startLocalRotation;
    private Quaternion kickStartLocalRotation = Quaternion.identity;
    private Vector3 kickRotationOffset = Vector3.zero;
    private Vector3 kickRotationVelocity = Vector3.zero;

    private bool switchModeButtonMissing;
    private bool reloadAxisMissing;

    [HideInInspector] public int weaponSlot = -1;

    public bool LauncherActive => currentMode == fireMode.launcher;

    public int CurrentAmmo
    {
        get
        {
            if (item != null) return LauncherActive ? item.a5 : item.a1;
            return bulletsLeft;
        }
    }

    public bool NoLimits
    {
        get
        {
            if (Mirror.NetworkClient.active) return true;
            try
            {
                string key = "w" + Mathf.Max(0, weaponNo);
                return PreviewLabs.PlayerPrefs.GetInt(key, 0) == 1;
            }
            catch { return false; }
        }
    }

    private float SoundVolume => PlayerPrefs.GetFloat("SoundVolume", 1f);
    private bool SoundOn => SoundVolume > 0.01f && (stScript == null || stScript.soundOn != 0);

    private Camera GetMainCamera()
    {
        if (mainCam != null && mainCam.gameObject.activeInHierarchy && mainCam.enabled) return mainCam;
        if (!gameObject.activeInHierarchy) return mainCam;

        if (Camera.main != null && Camera.main.gameObject.activeInHierarchy && Camera.main.enabled)
        {
            mainCam = Camera.main;
            return mainCam;
        }

        Camera[] cams = FindObjectsOfType<Camera>();
        foreach (Camera c in cams)
        {
            if (c == null || !c.gameObject.activeInHierarchy || !c.enabled) continue;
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

    public void SetWeaponSlot(int slot) { weaponSlot = slot; }

    public virtual void Awake()
    {
        target = transform.root;
        player = transform.root.gameObject;

        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();
        GameObject itemObj = GameObject.Find("02ItemStatus");
        if (itemObj != null) item = itemObj.GetComponent<itemStatus>();
        GameObject mbtObj = GameObject.Find("EZButtonController");
        if (mbtObj != null) mbt = mbtObj.GetComponent<EZButtoncs>();

        startLocalPosition = transform.localPosition;
        startLocalRotation = transform.localRotation;
        kickStartLocalRotation = kickGO != null ? kickGO.localRotation : Quaternion.identity;
    }

    public virtual void OnEnable()
    {
        StopAllCoroutines();
        ResetWeaponState();

        draw = false;
        reloading = false;
        selected = true;

        SetWeaponRenderersEnabled(true);
    }

    public virtual void OnDisable()
    {
        StopAllCoroutines();
        MobileInputBridge.ZoomToggled = false;
        ResetWeaponState();
    }

    public virtual void ResetWeaponState()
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
        triggerTime = baseInaccuracyHIP;
        kickRotationOffset = Vector3.zero;
        kickRotationVelocity = Vector3.zero;

        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;
        if (!Application.isPlaying) return;

        transform.localPosition = (hipPosition != Vector3.zero) ? hipPosition : startLocalPosition;
        transform.localRotation = startLocalRotation;
        if (kickGO != null) kickGO.localRotation = kickStartLocalRotation;
        if (gameObject.activeInHierarchy)
            ResetAnimationToIdle();
        RestoreCameraFov();
    }

    private void ResetAnimationToIdle()
    {
        if (!gameObject.activeInHierarchy) return;

        List<Animation> anims = new List<Animation>();
        if (weaponAnim != null)
        {
            Animation rootAnim = weaponAnim.GetComponent<Animation>();
            if (rootAnim != null) anims.Add(rootAnim);
        }
        foreach (Animation childAnim in GetComponentsInChildren<Animation>(true))
        {
            if (childAnim != null && !anims.Contains(childAnim)) anims.Add(childAnim);
        }

        foreach (Animation anim in anims)
        {
            anim.Stop();
            anim.Rewind();
            AnimationState idle = FindState(anim, "Idle") ?? FindState(anim, "Draw");
            if (idle != null)
            {
                idle.time = 0f;
                idle.speed = 1f;
                idle.weight = 1f;
                anim.Play(idle.name, PlayMode.StopAll);
                anim.Sample();
            }
        }

        foreach (Animator animator in GetComponentsInChildren<Animator>(true))
        {
            if (animator != null && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null)
            {
                animator.Rebind();
                animator.Update(0f);
            }
        }
    }

    private void RestoreCameraFov()
    {
        Camera mCam = gameObject.activeInHierarchy ? GetMainCamera() : mainCam;
        Camera wCam = gameObject.activeInHierarchy ? GetWeaponCamera() : weaponCam;
        if (mCam != null && mCam.gameObject.activeInHierarchy) mCam.fieldOfView = 60f;
        if (wCam != null && wCam.gameObject.activeInHierarchy) wCam.fieldOfView = 50f;
    }

    public virtual void Start()
    {
        weaponCamera = GameObject.Find("Weapon Camera") ?? GameObject.Find("WeaponCamera");
        mainCamera = GameObject.Find("Main Camera") ?? GameObject.Find("MainCamera");
        player = transform.root.gameObject;
        if (target == null) target = transform.root;
        if (weaponCamera != null) weaponCam = weaponCamera.GetComponent<Camera>();
        if (mainCamera != null) mainCam = mainCamera.GetComponent<Camera>();
        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;
        currentMode = firstMode;
        fireRate = fireRateFirstMode;
        aiming = false;
        if (ammoMode == Ammo.Bullets) magazines *= bulletsPerMag;
        bulletsLeft = CurrentAmmo;
    }

    public virtual void Update()
    {
        if (!Application.isPlaying) return;

        bulletsLeft = CurrentAmmo;
        if (txt != null) txt.Text = NoLimits ? "inf" : bulletsLeft.ToString();

        if (Time.timeScale <= 0f) return;

        bool allowMouse = MobileInputBridge.AllowMouseShoot;
        if (selected)
        {
            bool isFiringInput = (allowMouse && Input.GetMouseButton(0)) || MobileInputBridge.FireHeld || (mbt != null && mbt.btactive);
            bool isFiringDown = (allowMouse && Input.GetMouseButtonDown(0)) || MobileInputBridge.FireDown || (mbt != null && mbt.btpress && !mbt.btactive);

            if (currentMode == fireMode.auto)
            {
                if (isFiringInput) { fireSemi(); if (CurrentAmmo > 0 || NoLimits) isFiring = true; }
            }
            else if (isFiringDown)
            {
                if (currentMode == fireMode.semi) fireSemi();
                else if (currentMode == fireMode.launcher) fireLauncher();
                else if (currentMode == fireMode.burst) StartCoroutine(fireBurst());
                if (CurrentAmmo > 0 || NoLimits) isFiring = true;
            }

            if (IsReloadPressed() && !reloading && !draw && !NoLimits && !LauncherActive &&
                item != null && magazines > 0 && item.a1 < bulletsPerMag)
            {
                StartCoroutine(Reload());
            }
        }

        bool rightMouseAim = !MobileInputBridge.IsMobileUIActive && !MobileInputBridge.IsPointerOverUI() && Input.GetMouseButton(1);
        bool wantAim = (rightMouseAim || MobileInputBridge.ZoomToggled) && selected && !reloading && !draw;

        Camera mCam = GetMainCamera();
        Camera wCam = GetWeaponCamera();

        if (wantAim)
        {
            aiming = true;
            float t = Mathf.Clamp01(12f * Time.deltaTime);
            if (mCam != null) mCam.fieldOfView = Mathf.Lerp(mCam.fieldOfView, targetFov, t);
            if (wCam != null) wCam.fieldOfView = Mathf.Lerp(wCam.fieldOfView, targetFov, t);
        }
        else
        {
            aiming = false;
            float t = Mathf.Clamp01(12f * Time.deltaTime);
            if (mCam != null) mCam.fieldOfView = Mathf.Lerp(mCam.fieldOfView, 60f, t);
            if (wCam != null) wCam.fieldOfView = Mathf.Lerp(wCam.fieldOfView, 50f, t);
        }

        if (aiming) { maximumInaccuracy = maxInaccuracyAIM; baseInaccuracy = baseInaccuracyAIM; }
        else { maximumInaccuracy = maxInaccuracyHIP; baseInaccuracy = baseInaccuracyHIP; }

        if (player != null)
        {
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                if (rb.velocity.magnitude > 3f) triggerTime += inaccuracyDecreaseOverTime;
                if (!isFiring && rb.velocity.magnitude < 3f) triggerTime -= inaccuracyDecreaseOverTime;
            }
        }

        if (isFiring) triggerTime += inaccuracyIncreaseOverTime;
        if (triggerTime > maximumInaccuracy) triggerTime = maximumInaccuracy;
        if (triggerTime < baseInaccuracy) triggerTime = baseInaccuracy;
        if (nextFireTime > Time.time) isFiring = false;

        if (SwitchModePressed() && secondMode != fireMode.none && canSwicthMode && selected && !reloading && !draw)
        {
            if (currentMode != firstMode) StartCoroutine(FirstFireMode());
            else StartCoroutine(SecondFireMode());
        }
    }

    private bool IsReloadPressed()
    {
        if (Input.GetKeyDown(KeyCode.R)) return true;
        if (reloadAxisMissing) return false;
        try { return Input.GetButtonDown("Reload"); }
        catch { reloadAxisMissing = true; return false; }
    }

    private bool SwitchModePressed()
    {
        if (switchModeButtonMissing) return false;
        try { return Input.GetButtonDown("switchFireMode"); }
        catch { switchModeButtonMissing = true; return false; }
    }

    public virtual void LateUpdate()
    {
        if (kickGO != null)
        {
            kickRotationOffset = Vector3.SmoothDamp(
                kickRotationOffset, Vector3.zero, ref kickRotationVelocity, 0.09f);
            kickGO.localRotation = kickStartLocalRotation * Quaternion.Euler(kickRotationOffset);
        }

        if (muzzleFlash == null || muzzleLight == null) return;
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

    public virtual void OnGUI() { }

    public virtual IEnumerator FirstFireMode()
    {
        canSwicthMode = false;
        selected = false;
        PlayWeaponAnimation("SwitchAnim", true);
        PlayClip(switchModeSound);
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
        PlayClip(switchModeSound);
        PlayWeaponAnimation("SwitchAnim", false);
        yield return new WaitForSeconds(0.6f);
        currentMode = secondMode;
        fireRate = fireRateSecondMode;
        selected = true;
        canSwicthMode = true;
    }

    public virtual void fireSemi()
    {
        if (item == null || draw) return;
        if (!NoLimits && (reloading || item.a1 <= 0))
        {
            if (item.a1 <= 0) StartCoroutine(OutOfAmmo());
            return;
        }

        float rate = Mathf.Max(0.02f, fireRate);
        if (!(Time.time - rate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime;
        int guard = 0;
        while (nextFireTime < Time.time && guard++ < 8)
        {
            if (!NoLimits && item.a1 <= 0) break;
            StartCoroutine(fireOneBullet());
            nextFireTime = Time.time + rate;
        }
    }

    public virtual void fireLauncher()
    {
        if (item == null || draw || launcjerReload) return;
        if (!NoLimits && (reloading || item.a5 <= 0))
        {
            if (item.a5 <= 0) StartCoroutine(OutOfAmmo());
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
        if (item == null || reloading || draw || bursting) yield break;
        if (!NoLimits && item.a1 <= 0) { StartCoroutine(OutOfAmmo()); yield break; }

        float rate = Mathf.Max(0.02f, fireRate);
        if (!(Time.time - rate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime;
        if (Time.time <= nextFireTime) yield break;

        bursting = true;
        int shotCounter = 0;
        while (shotCounter < shotsPerBurst)
        {
            shotCounter++;
            if (!NoLimits && item.a1 <= 0) break;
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
            if (item != null && item.a1 <= 0 && !NoLimits) StartCoroutine(OutOfAmmo());
            yield break;
        }

        Camera cam = GetMainCamera();
        if (cam == null) yield break;

        float spreadMultiplier = GetSpreadMultiplier();
        float spreadAmt = (spreadMultiplier <= 0.2f) ? 0f : (0.022f * spreadMultiplier);
        Vector3 spread = new Vector3(
            UnityEngine.Random.Range(-spreadAmt, spreadAmt),
            UnityEngine.Random.Range(-spreadAmt, spreadAmt), 0f);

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
        Vector3 start = position;
        Transform muzzle = GetMuzzleTransform();

        if (muzzle != null)
        {
            Camera wCam = GetWeaponCamera();
            if (wCam != null)
            {
                Vector3 sp = wCam.WorldToScreenPoint(muzzle.position);
                sp.z = 0.85f;
                start = cam.ScreenToWorldPoint(sp);
            }
            else start = muzzle.position;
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

        if (SoundOn && soundFire != null) PlayAudioClip(soundFire, transform.position, 0.7f * SoundVolume);
        m_LastFrameShot = Time.frameCount;
        PlayWeaponAnimation("Fire", true);
        KickBack();

        if (item != null && !NoLimits)
        {
            item.a1 = Mathf.Max(0, item.a1 - 1);
            bulletsLeft = item.a1;
        }

        if (enemyHit && Blood != null)
        {
            yield return new WaitForSeconds(0.01f);
            UnityEngine.Object.Instantiate(Blood, contact, rotation);
        }
    }

    private float GetSpreadMultiplier()
    {
        if (player == null) player = transform.root.gameObject;
        bool inAir = false;
        bool moving = false;
        if (player != null)
        {
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                moving = new Vector3(rb.velocity.x, 0f, rb.velocity.z).magnitude > 1f;
                if (Mathf.Abs(rb.velocity.y) > 0.35f) inAir = true;
            }
            if (!inAir && !Physics.Raycast(player.transform.position, Vector3.down, 1.08f))
                inAir = true;
        }
        if (inAir) return 6.0f;
        if (moving) return 2.2f;
        if (aiming) return 0.15f;
        return 1f;
    }

    public virtual void fireProjectile()
    {
        if (item == null || draw || launcjerReload || projectilePrefab == null) return;
        if (!NoLimits && item.a5 < 1) return;

        Camera cam = GetMainCamera();
        if (cam == null) return;

        Transform selfRoot = transform.root;
        Vector3 barrelPos = cam.transform.position + cam.transform.forward * 1.1f - cam.transform.up * 0.08f;

        Ray aimRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        int playerLayer = LayerMask.NameToLayer("Player");
        int mask = Mirror.NetworkClient.active
            ? (layerMask.value | (1 << 0) | (playerLayer >= 0 ? (1 << playerLayer) : 0))
            : layerMask.value;

        RaycastHit[] aimHits = Physics.RaycastAll(aimRay, range, mask, QueryTriggerInteraction.Ignore);
        Array.Sort(aimHits, (a, b) => a.distance.CompareTo(b.distance));

        Vector3 targetPoint = aimRay.GetPoint(100f);
        for (int i = 0; i < aimHits.Length; i++)
        {
            RaycastHit aimHit = aimHits[i];
            if (aimHit.collider == null) continue;
            if (aimHit.transform.root == selfRoot) continue;
            if (Vector3.Dot(aimHit.point - barrelPos, cam.transform.forward) > 0.05f)
            {
                targetPoint = aimHit.point;
            }
            break;
        }

        Vector3 dirFromBarrel = (targetPoint - barrelPos).normalized;
        if (dirFromBarrel.sqrMagnitude < 0.001f)
            dirFromBarrel = cam.transform.forward;

        Rigidbody rb = UnityEngine.Object.Instantiate(projectilePrefab, barrelPos, Quaternion.LookRotation(dirFromBarrel));
        rb.velocity = dirFromBarrel * projectSpeed;
        rb.SendMessage("SetLocalOwner", true, SendMessageOptions.DontRequireReceiver);

        Collider[] rocketCols = rb.GetComponentsInChildren<Collider>(true);
        Collider[] selfCols = selfRoot.GetComponentsInChildren<Collider>(true);
        for (int r = 0; r < rocketCols.Length; r++)
        {
            if (rocketCols[r] == null) continue;
            for (int s = 0; s < selfCols.Length; s++)
            {
                if (selfCols[s] == null) continue;
                Physics.IgnoreCollision(rocketCols[r], selfCols[s]);
            }
        }

        NetworkPlayerSetup netSetup = GetComponentInParent<NetworkPlayerSetup>();
        if (Mirror.NetworkClient.active && netSetup != null && netSetup.isLocalPlayer)
        {
            int slotToSync = weaponSlot;
            if (slotToSync < 0)
            {
                WeaponManager wm = selfRoot.GetComponentInChildren<WeaponManager>(true);
                slotToSync = wm != null ? wm.weaponToSelect : 5;
            }
            netSetup.CmdSpawnLauncherProjectile(slotToSync, barrelPos, dirFromBarrel, projectSpeed);
        }

        PlayAnimationSafe(fireLauncherAnimGO, "FireGL", false);

        if (SoundOn && soundFire != null)
            PlayAudioClip(soundFire, transform.position, 0.85f * SoundVolume);

        m_LastFrameShot = Time.frameCount;
        KickBack();

        if (!NoLimits) { item.a5 = Mathf.Max(0, item.a5 - 1); bulletsLeft = item.a5; }
        if (canReloadLauncher) StartCoroutine(ReloadLauncher());
    }

    public virtual IEnumerator OutOfAmmo()
    {
        if (NoLimits || reloading || playing) yield break;
        playing = true;
        if (SoundOn && soundEmpty != null) PlayAudioClip(soundEmpty, transform.position, 0.7f * SoundVolume);
        PlayWeaponAnimation("Fire", true, 2f);
        yield return new WaitForSeconds(0.2f);
        playing = false;

        if (item == null || NoLimits) yield break;
        if (LauncherActive)
        {
            if (canReloadLauncher && item.a5 > 0) yield return ReloadLauncher();
        }
        else if (magazines > 0 && item.a1 < bulletsPerMag)
        {
            yield return Reload();
        }
    }

    public virtual IEnumerator Reload()
    {
        if (NoLimits || reloading || item == null) yield break;
        if (ammoMode == Ammo.Magazines)
        {
            reloading = true;
            canSwicthMode = false;
            if (magazines > 0 && item.a1 != bulletsPerMag)
            {
                PlayWeaponAnimation("Reload", true, reloadAnimSpeed, true);
                PlayReloadSound();
                yield return new WaitForSeconds(reloadTime);
                magazines--;
                item.a1 = bulletsPerMag;
                bulletsLeft = item.a1;
            }
            reloading = false;
            canSwicthMode = true;
            isFiring = false;
        }
        else if (ammoMode == Ammo.Bullets && magazines > 0 && item.a1 != bulletsPerMag)
        {
            canSwicthMode = false;
            reloading = true;
            PlayWeaponAnimation("Reload", true, reloadAnimSpeed, true);
            PlayReloadSound();
            yield return new WaitForSeconds(reloadTime);
            if (magazines > bulletsPerMag)
            {
                magazines -= bulletsPerMag - item.a1;
                item.a1 = bulletsPerMag;
            }
            else
            {
                int bullet = Mathf.Clamp(bulletsPerMag, magazines, item.a1 + magazines);
                magazines -= bullet - item.a1;
                item.a1 = bullet;
            }
            bulletsLeft = item.a1;
            canSwicthMode = true;
            reloading = false;
        }
    }

    public virtual IEnumerator ReloadLauncher()
    {
        if (item == null) yield break;
        if (item.a5 > 0)
        {
            launcjerReload = true;
            canSwicthMode = false;
            StartCoroutine(DisableProjectileRenderer());
            PlayWeaponAnimation("Draw", true);
            if (SoundOn)
            {
                AudioClip reloadClip = soundReloadLauncher != null ? soundReloadLauncher : soundReload;
                if (reloadClip != null) PlayAudioClip(reloadClip, transform.position, SoundVolume);
            }
            yield return new WaitForSeconds(launcherReloadTime);
            canSwicthMode = true;
            launcjerReload = false;
        }
        else if (rocket != null && item.a5 == 0)
        {
            Renderer r = rocket.GetComponent<Renderer>();
            if (r != null) r.enabled = false;
        }
    }

    public virtual IEnumerator DisableProjectileRenderer()
    {
        if (rocket != null)
        {
            Renderer r = rocket.GetComponent<Renderer>();
            if (r != null) r.enabled = false;
        }
        yield return new WaitForSeconds(launcherReloadTime);
        if (rocket != null)
        {
            Renderer r = rocket.GetComponent<Renderer>();
            if (r != null) r.enabled = true;
        }
    }

    public virtual void EnableProjectileRenderer()
    {
        if (rocket == null) return;
        Renderer r = rocket.GetComponent<Renderer>();
        if (r != null) r.enabled = true;
    }

    public virtual IEnumerator DrawWeapon()
    {
        ResetAnimationToIdle();
        draw = true;
        reloading = false;
        canSwicthMode = false;
        selected = true;
        SetWeaponRenderersEnabled(true);

        if (weaponAnim != null)
        {
            Animation a = weaponAnim.GetComponent<Animation>();
            if (a != null && a["Draw"] != null)
            {
                a["Draw"].speed = 1f;
                a.Rewind("Draw");
                a.Play("Draw", PlayMode.StopAll);
            }
        }

        if (SoundOn && soundDraw != null)
        {
            AudioSource src = GetComponent<AudioSource>();
            if (src != null && src.enabled)
            {
                src.volume = SoundVolume;
                src.clip = soundDraw;
                src.Play();
            }
            else
            {
                PlayAudioClip(soundDraw, transform.position, SoundVolume);
            }
        }

        yield return new WaitForSeconds(drawTime);
        draw = false;
        canSwicthMode = true;
    }

    public virtual void Deselect()
    {
        MobileInputBridge.ZoomToggled = false;
        ResetWeaponState();
        selected = false;
        transform.localPosition = (hipPosition != Vector3.zero) ? hipPosition : startLocalPosition;
        if (firstMode == fireMode.launcher && item != null && rocket != null)
        {
            Renderer r = rocket.GetComponent<Renderer>();
            if (r != null) r.enabled = item.a5 > 0;
            launcjerReload = false;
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

    private void PlayClip(AudioClip clip)
    {
        if (clip == null || !SoundOn) return;
        AudioSource a = GetComponent<AudioSource>();
        if (a != null && a.enabled)
        {
            a.volume = SoundVolume;
            a.clip = clip;
            a.Play();
        }
        else
        {
            PlayAudioClip(clip, transform.position, SoundVolume);
        }
    }

    private void PlayReloadSound()
    {
        if (!SoundOn || soundReload == null) return;
        AudioSource a = GetComponent<AudioSource>();
        if (a != null && a.enabled) a.PlayOneShot(soundReload, SoundVolume);
        else PlayAudioClip(soundReload, transform.position, SoundVolume);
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
        UnityEngine.Object.Destroy(go, (clip.length / Mathf.Max(0.1f, audioSource.pitch)) + 0.05f);
        return audioSource;
    }

    private static AnimationState FindState(Animation anim, string clipName)
    {
        if (anim == null || string.IsNullOrEmpty(clipName)) return null;
        if (anim[clipName] != null) return anim[clipName];
        foreach (AnimationState s in anim)
        {
            if (s.name.StartsWith(clipName, StringComparison.OrdinalIgnoreCase)) return s;
        }
        return null;
    }

    private void PlayWeaponAnimation(string clipName, bool rewind, float speed = 1f, bool crossFade = false)
    {
        PlayAnimationSafe(weaponAnim, clipName, rewind, speed, crossFade);
    }

    private void PlayAnimationSafe(GameObject targetObj, string clipName, bool rewind, float speed = 1f, bool crossFade = false)
    {
        if (targetObj == null) return;
        Animation animation = targetObj.GetComponent<Animation>();
        if (animation == null)
        {
            Animator animator = targetObj.GetComponentInChildren<Animator>(true);
            if (animator != null && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null)
            {
                animator.Rebind();
                animator.Update(0f);
                animator.Play(clipName, 0, 0f);
            }
            return;
        }

        AnimationState state = FindState(animation, clipName);
        if (state == null && string.Equals(clipName, "Fire", StringComparison.OrdinalIgnoreCase) && animation.clip != null)
            state = animation[animation.clip.name];
        if (state == null) return;

        state.speed = speed;
        if (rewind && !crossFade) animation.Rewind(state.name);
        if (crossFade) animation.CrossFade(state.name);
        else animation.Play(state.name);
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

    public virtual void Main() { }

    private Transform GetMuzzleTransform()
    {
        Transform m = transform.Find("muzzle_flash") ?? transform.Find("muzzleFlash");
        if (m == null)
        {
            Transform[] all = GetComponentsInChildren<Transform>(true);
            foreach (Transform t in all)
            {
                if (t != null && (t.name == "muzzle_flash" || t.name == "muzzleFlash")) { m = t; break; }
            }
        }
        return m;
    }
}