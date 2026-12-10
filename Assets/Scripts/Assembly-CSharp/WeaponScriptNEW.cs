// WeaponScriptNEW.cs
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[ExecuteInEditMode]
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
    private Vector3 curVect;
    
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
    private Quaternion kickStartLocalRotation;

    private bool switchModeButtonMissing;
    
    [HideInInspector] public int weaponSlot = -1;

    // Cached tracer material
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

    public bool LauncherActive { get { return currentMode == fireMode.launcher; } }
    
    public int CurrentAmmo { 
        get { 
            if (item != null) return LauncherActive ? item.a5 : item.a1; 
            return bulletsLeft; 
        } 
    }
    
    public bool NoLimits { get { return PreviewLabs.PlayerPrefs.GetInt("w0") >= 1; } }
    
    private bool SoundOn { get { return stScript == null || stScript.soundOn == 0; } }

   private Camera GetMainCamera() {
    if (mainCam != null && mainCam.gameObject.activeInHierarchy) return mainCam;
    Camera[] cams = FindObjectsOfType<Camera>();
    foreach (Camera c in cams) {
        if (c == null || !c.gameObject.activeInHierarchy) continue;
        string name = c.name.ToLower();
        if (name.Contains("weapon") || name.Contains("ui") || name.Contains("canvas")) continue;
        if (name == "maincamera") { mainCam = c; return mainCam; }
    }
    foreach (Camera c in cams) {
        if (c == null || !c.gameObject.activeInHierarchy) continue;
        string name = c.name.ToLower();
        if (!name.Contains("weapon") && !name.Contains("ui") && !name.Contains("canvas")) {
            mainCam = c;
            return mainCam;
        }
    }
    return Camera.main;
}

    public void SetWeaponSlot(int slot) { weaponSlot = slot; }
    
    public virtual void Awake()
    {
        GameObject playerObj = GameObject.Find("Player"); 
        if (playerObj != null) target = playerObj.transform;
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

        // ОБЯЗАТЕЛЬНЫЙ СБРОС
        draw = false;
        reloading = false;
        selected = true;

        // Гарантированно включаем все рендереры модели оружия, кроме muzzleFlash
        SetWeaponRenderersEnabled(true);
    }
    public virtual void OnDisable()
    {
        StopAllCoroutines();
        ResetWeaponState();
        Camera cam = GetMainCamera();
        if (cam != null) cam.fieldOfView = 60f;
    }
    
    public virtual void ResetWeaponState()
    {
        StopAllCoroutines();
        selected = true;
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
        curVect = Vector3.zero;
        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;
        if (!Application.isPlaying) return;
        transform.localPosition = (hipPosition != Vector3.zero) ? hipPosition : startLocalPosition;
        transform.localRotation = startLocalRotation;
        if (kickGO != null) kickGO.localRotation = kickStartLocalRotation;
        ResetAnimationToIdle();
        RestoreCameraFov();
    }
    
    private void ResetAnimationToIdle()
    {
        // Сбрасываем ВСЕ Animation (и на weaponAnim, и на дочерних мешах пистолета 1004colt-fire / FPS_Weapon)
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
            AnimationState idle = FindState(anim, "Idle");
            if (idle == null) idle = FindState(anim, "Draw");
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
    
    private void RestoreCameraFov() { 
        if (mainCam == null && mainCamera != null) mainCam = mainCamera.GetComponent<Camera>(); 
        if (weaponCam == null && weaponCamera != null) weaponCam = weaponCamera.GetComponent<Camera>(); 
        if (mainCam != null) mainCam.fieldOfView = 60f; 
        if (weaponCam != null) weaponCam.fieldOfView = 50f; 
    }
    
    public virtual void Start()
    {
        weaponCamera = GameObject.Find("Weapon Camera");
        mainCamera   = GameObject.Find("Main Camera");
        player       = GameObject.Find("Player");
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
    if (selected)
    {
        bool isFiringInput = Input.GetMouseButton(0) || (mbt != null && mbt.btactive);
        if (currentMode == fireMode.auto) { 
            if (isFiringInput) { fireSemi(); if (CurrentAmmo > 0 || NoLimits) isFiring = true; } 
        }
        else if (Input.GetMouseButtonDown(0) || (mbt != null && mbt.btpress && !mbt.btactive)) { 
            if (currentMode == fireMode.semi) fireSemi(); 
            else if (currentMode == fireMode.launcher) fireLauncher(); 
            else if (currentMode == fireMode.burst) StartCoroutine(fireBurst()); 
            if (CurrentAmmo > 0 || NoLimits) isFiring = true; 
        }
    }
    bool wantAim = Input.GetMouseButton(1) && selected && Time.timeScale > 0f;
    if (wantAim)
    {
        if (!aiming) { aiming = true; curVect = aimPosition - transform.localPosition; }
        if (mainCam != null) mainCam.fieldOfView = Mathf.Lerp(mainCam.fieldOfView, targetFov, Time.deltaTime * 12f);
    }
    else
    {
        if (aiming) { aiming = false; curVect = hipPosition - transform.localPosition; }
        if (mainCam != null) mainCam.fieldOfView = Mathf.Lerp(mainCam.fieldOfView, 60f, Time.deltaTime * 12f);
    }
    if (mainCam == null && mainCamera != null) mainCam = mainCamera.GetComponent<Camera>(); 
    if (weaponCam == null && weaponCamera != null) weaponCam = weaponCamera.GetComponent<Camera>();
    if (aiming) { maximumInaccuracy = maxInaccuracyAIM; baseInaccuracy = baseInaccuracyAIM; } 
    else { maximumInaccuracy = maxInaccuracyHIP; baseInaccuracy = baseInaccuracyHIP; }
    if (player != null) { 
        Rigidbody rb = player.GetComponent<Rigidbody>(); 
        if (rb != null) { 
            if (rb.velocity.magnitude > 3f) triggerTime += inaccuracyDecreaseOverTime; 
            if (!isFiring && rb.velocity.magnitude < 3f) triggerTime -= inaccuracyDecreaseOverTime; 
        } 
    }
    if (isFiring) triggerTime += inaccuracyIncreaseOverTime;
    if (triggerTime > maximumInaccuracy) triggerTime = maximumInaccuracy; 
    if (triggerTime < baseInaccuracy) triggerTime = baseInaccuracy; 
    if (nextFireTime > Time.time) isFiring = false;
    if (SwitchModePressed() && secondMode != fireMode.none && canSwicthMode && selected) { 
        if (currentMode != firstMode) StartCoroutine(FirstFireMode()); 
        else StartCoroutine(SecondFireMode()); 
    }
}
    
    private bool SwitchModePressed() { 
        if (switchModeButtonMissing) return false; 
        try { return Input.GetButtonDown("switchFireMode"); } 
        catch { switchModeButtonMissing = true; return false; } 
    }
    
    public virtual void LateUpdate() { 
        if (muzzleFlash == null || muzzleLight == null) return; 
        if (m_LastFrameShot == Time.frameCount) { 
            muzzleFlash.transform.localRotation = Quaternion.AngleAxis(UnityEngine.Random.value * 360f, Vector3.forward); 
            muzzleFlash.enabled = true; 
            muzzleLight.enabled = true; 
        } else { 
            muzzleFlash.enabled = false; 
            muzzleLight.enabled = false; 
        } 
    }
    
    public virtual void OnGUI() { }
    
    public virtual IEnumerator FirstFireMode() { 
        canSwicthMode = false; selected = false; 
        PlayWeaponAnimation("SwitchAnim", true); PlayClip(switchModeSound); 
        yield return new WaitForSeconds(0.6f); 
        currentMode = firstMode; fireRate = fireRateFirstMode; 
        selected = true; canSwicthMode = true; 
    }
    
    public virtual IEnumerator SecondFireMode() { 
        canSwicthMode = false; selected = false; 
        PlayClip(switchModeSound); PlayWeaponAnimation("SwitchAnim", false); 
        yield return new WaitForSeconds(0.6f); 
        currentMode = secondMode; fireRate = fireRateSecondMode; 
        selected = true; canSwicthMode = true; 
    }
    
    public virtual void fireSemi() { 
        if (item == null) return; 
        if (!NoLimits && (reloading || item.a1 <= 0)) { 
            if (item.a1 <= 0) StartCoroutine(OutOfAmmo()); 
            return; 
        } 
        float rate = Mathf.Max(0.02f, fireRate); 
        if (!(Time.time - rate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime; 
        int guard = 0; 
        while (nextFireTime < Time.time && guard++ < 8) { 
            StartCoroutine(fireOneBullet()); 
            nextFireTime = Time.time + rate; 
        } 
    }
    
    public virtual void fireLauncher() { 
        if (item == null) return; 
        if (!NoLimits && (reloading || item.a5 <= 0)) { 
            if (item.a5 <= 0) StartCoroutine(OutOfAmmo()); 
            return; 
        } 
        float rate = Mathf.Max(0.02f, fireRate); 
        if (!(Time.time - rate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime; 
        int guard = 0; 
        while (nextFireTime < Time.time && guard++ < 8) { 
            fireProjectile(); 
            nextFireTime = Time.time + rate; 
        } 
    }
    
    public virtual IEnumerator fireBurst() { 
        if (item == null) yield break; 
        if (reloading || bursting) yield break; 
        if (!NoLimits && item.a1 <= 0) { StartCoroutine(OutOfAmmo()); yield break; } 
        float rate = Mathf.Max(0.02f, fireRate); 
        if (!(Time.time - rate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime; 
        if (Time.time <= nextFireTime) yield break; 
        int shotCounter = 0; 
        while (shotCounter < shotsPerBurst) { 
            bursting = true; shotCounter++; 
            if (NoLimits || item.a1 > 0) StartCoroutine(fireOneBullet()); 
            yield return new WaitForSeconds(burstTime); 
        } 
        nextFireTime = Time.time + rate; bursting = false; 
    }
    
    public virtual IEnumerator fireOneBullet()
{
    if (nextFireTime > Time.time || draw) {
        if (item != null && item.a1 <= 0 && !NoLimits) StartCoroutine(OutOfAmmo());
        yield break;
    }
    Camera cam = GetMainCamera();
    if (cam == null) yield break;
    Ray aimRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
    Vector3 targetPoint = Physics.Raycast(aimRay, out RaycastHit aimHit, range, layerMask.value) ? aimHit.point : aimRay.GetPoint(range);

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
    if (Physics.Raycast(position, direction, out hit, range, layerMask.value))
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
        if (decal != null) { 
            GameObject hole = UnityEngine.Object.Instantiate(decal, contact, rotation); 
            if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver); 
            hole.transform.parent = hit.transform; 
        }
        else if (tag == "canBeUsed") { 
            if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver); 
        }
        else if (tag == "Enemy") { 
            if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver); 
            enemyHit = true; 
        }
    }

        // Трассер из дула
    Vector3 endPoint = hit.collider != null ? hit.point : position + direction * range;
    Vector3 start = position;
    Transform muzzle = GetMuzzleTransform();

    if (muzzle != null)
    {
        GameObject weaponCamObj = GameObject.Find("Weapon Camera");
        Camera weaponCamLocal = weaponCamObj != null ? weaponCamObj.GetComponent<Camera>() : null;
        if (weaponCamLocal != null)
        {
            Vector3 sp = weaponCamLocal.WorldToScreenPoint(muzzle.position);
            sp.z = 0.85f;
            start = cam.ScreenToWorldPoint(sp);
        }
        else start = muzzle.position;
    }

    // ВОТ ЭТА СТРОКА ОТВЕЧАЕТ ЗА ТРАССЕР:
    TracerRunner.Spawn(start, endPoint);

    if (enemyHit) { 
        yield return new WaitForSeconds(0.01f); 
        if (Blood != null) UnityEngine.Object.Instantiate(Blood, contact, rotation); 
        RaycastHit hit2; 
        if (Physics.Raycast(position, direction, out hit2, range, layerMask.value) && hit2.rigidbody != null) 
            hit2.rigidbody.AddForceAtPosition(force * direction, hit2.point); 
    }
    if (SoundOn) PlayAudioClip(soundFire, transform.position, 0.7f);
    m_LastFrameShot = Time.frameCount; 
    PlayWeaponAnimation("Fire", true); 
    KickBack();
    if (item != null && !NoLimits) { 
        item.a1 = Mathf.Max(0, item.a1 - 1); 
        bulletsLeft = item.a1; 
    }
}
    
        private float GetSpreadMultiplier()
    {
        if (player == null) player = GameObject.Find("Player");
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

    
    public virtual void fireProjectile() { 
    if (item == null || draw || launcjerReload || projectilePrefab == null || launchPosition == null) return; 
    if (!NoLimits && item.a5 < 1) return; 
    Camera cam = GetMainCamera();
    if (cam == null) return;
    Ray aimRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
    Vector3 targetPoint = Physics.Raycast(aimRay, out RaycastHit aimHit, range, layerMask.value) ? aimHit.point : aimRay.GetPoint(100f);
    Transform muzzle = launchPosition != null ? launchPosition.transform : transform.Find("muzzle_flash");
    if (muzzle == null) muzzle = transform.Find("muzzleFlash");
    Vector3 barrelPos = muzzle != null ? muzzle.position : cam.transform.position + cam.transform.right * 0.16f - cam.transform.up * 0.14f + cam.transform.forward * 0.45f;
    Vector3 dirFromBarrel = (targetPoint - barrelPos).normalized;
    Rigidbody rb = UnityEngine.Object.Instantiate(projectilePrefab, barrelPos, Quaternion.LookRotation(dirFromBarrel)); 
    rb.velocity = dirFromBarrel * projectSpeed;
    PlayAnimationSafe(fireLauncherAnimGO, "FireGL", false); 
    if (target != null) { 
        Collider col1 = rb.GetComponent<Collider>(); 
        Collider col2 = target.GetComponent<Collider>(); 
        if (col1 != null && col2 != null) Physics.IgnoreCollision(col1, col2); 
    } 
    if (!NoLimits) { item.a5 = Mathf.Max(0, item.a5 - 1); bulletsLeft = item.a5; } 
    if (canReloadLauncher) StartCoroutine(ReloadLauncher()); 
}
    
    public virtual IEnumerator OutOfAmmo() { 
        if (NoLimits || reloading || playing) yield break; 
        playing = true; 
        if (SoundOn) PlayAudioClip(soundEmpty, transform.position, 0.7f); 
        PlayWeaponAnimation("Fire", true, 2f); 
        yield return new WaitForSeconds(0.2f); 
        playing = false; 
        if (item == null || NoLimits) yield break; 
        if (LauncherActive) { if (canReloadLauncher && item.a5 > 0) yield return ReloadLauncher(); } 
        else if (magazines > 0 && item.a1 < bulletsPerMag) { yield return Reload(); } 
    }
    
    public virtual IEnumerator Reload() { 
        if (NoLimits || reloading || item == null) yield break; 
        if (ammoMode == Ammo.Magazines) { 
            reloading = true; canSwicthMode = false; 
            if (magazines > 0 && item.a1 != bulletsPerMag) { 
                PlayWeaponAnimation("Reload", true, reloadAnimSpeed, true); PlayReloadSound(); 
                yield return new WaitForSeconds(reloadTime); 
                magazines--; item.a1 = bulletsPerMag; bulletsLeft = item.a1; 
            } 
            reloading = false; canSwicthMode = true; isFiring = false; 
        } else if (ammoMode == Ammo.Bullets) { 
            if (magazines > 0 && item.a1 != bulletsPerMag) { 
                canSwicthMode = false; reloading = true; 
                PlayWeaponAnimation("Reload", true, reloadAnimSpeed, true); PlayReloadSound(); 
                yield return new WaitForSeconds(reloadTime); 
                if (magazines > bulletsPerMag) { magazines -= bulletsPerMag - item.a1; item.a1 = bulletsPerMag; } 
                else { int bullet = Mathf.Clamp(bulletsPerMag, magazines, item.a1 + magazines); magazines -= bullet - item.a1; item.a1 = bullet; } 
                bulletsLeft = item.a1; canSwicthMode = true; reloading = false; 
            } 
        } 
    }
    
    public virtual IEnumerator ReloadLauncher() { 
        if (item == null) yield break; 
        if (item.a5 > 0) { 
            launcjerReload = true; canSwicthMode = false; 
            StartCoroutine(DisableProjectileRenderer()); 
            PlayWeaponAnimation("Draw", true); 
            yield return new WaitForSeconds(launcherReloadTime); 
            canSwicthMode = true; launcjerReload = false; 
        } else if (rocket != null && item.a5 == 0) { 
            Renderer r = rocket.GetComponent<Renderer>(); if (r != null) r.enabled = false; 
        } 
    }
    
    public virtual IEnumerator DisableProjectileRenderer() { 
        if (rocket != null) { Renderer r = rocket.GetComponent<Renderer>(); if (r != null) r.enabled = false; } 
        yield return new WaitForSeconds(launcherReloadTime); 
        if (rocket != null) { Renderer r = rocket.GetComponent<Renderer>(); if (r != null) r.enabled = true; } 
    }
    
    public virtual void EnableProjectileRenderer() { if (rocket == null) return; Renderer r = rocket.GetComponent<Renderer>(); if (r != null) r.enabled = true; }
    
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
        if ((stScript == null || stScript.soundOn == 0) && soundDraw != null)
        {
            AudioSource src = GetComponent<AudioSource>();
            if (src != null)
            {
                src.clip = soundDraw;
                src.Play();
            }
        }
        yield return new WaitForSeconds(drawTime);
        draw = false;
        canSwicthMode = true;
    }
    public virtual void Deselect()
    {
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
    if (kickGO != null)
        kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
}
    
    private void PlayClip(AudioClip clip) { if (clip == null) return; AudioSource a = GetComponent<AudioSource>(); if (a == null) return; a.clip = clip; a.Play(); }
    private void PlayReloadSound() { AudioSource a = GetComponent<AudioSource>(); if (a != null && soundReload != null) a.PlayOneShot(soundReload); }
    public virtual AudioSource PlayAudioClip(AudioClip clip, Vector3 position, float volume) { 
        if (clip == null) return null; 
        GameObject go = new GameObject("One shot audio"); go.transform.position = position; 
        AudioSource audioSource = go.AddComponent<AudioSource>(); 
        audioSource.clip = clip; audioSource.volume = volume; 
        audioSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f); audioSource.Play(); 
        UnityEngine.Object.Destroy(go, clip.length); return audioSource; 
    }
    private static AnimationState FindState(Animation anim, string clipName) { 
        if (anim == null || string.IsNullOrEmpty(clipName)) return null; 
        if (anim[clipName] != null) return anim[clipName]; 
        foreach (AnimationState s in anim) { if (s.name.StartsWith(clipName, StringComparison.OrdinalIgnoreCase)) return s; } 
        return null; 
    }
    private void PlayWeaponAnimation(string clipName, bool rewind, float speed = 1f, bool crossFade = false) { PlayAnimationSafe(weaponAnim, clipName, rewind, speed, crossFade); }
    private void PlayAnimationSafe(GameObject targetObj, string clipName, bool rewind, float speed = 1f, bool crossFade = false) { 
        if (targetObj == null) return; 
        Animation animation = targetObj.GetComponent<Animation>(); 
        if (animation == null) { 
            Animator animator = targetObj.GetComponentInChildren<Animator>(true); 
            if (animator != null && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null) { 
                animator.Rebind(); animator.Update(0f); animator.Play(clipName, 0, 0f); 
            } 
            return; 
        } 
        AnimationState state = FindState(animation, clipName); 
        if (state == null && string.Equals(clipName, "Fire", StringComparison.OrdinalIgnoreCase) && animation.clip != null) state = animation[animation.clip.name]; 
        if (state == null) return; 
        state.speed = speed; 
        if (rewind && !crossFade) animation.Rewind(state.name); 
        if (crossFade) animation.CrossFade(state.name); else animation.Play(state.name); 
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

    public virtual void Main() { }

    private Transform GetMuzzleTransform()
    {
        Transform m = transform.Find("muzzle_flash");
        if (m == null) m = transform.Find("muzzleFlash");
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