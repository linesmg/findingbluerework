// WeaponScriptNEW1.cs
using System;
using System.Collections;
using UnityEngine;
[Serializable]
public class WeaponScriptNEW1 : MonoBehaviour
{
    public int weaponNo;
    public fireMode currentMode = fireMode.semi; public fireMode firstMode = fireMode.semi; public fireMode secondMode = fireMode.launcher;
    public Ammo ammoMode = Ammo.Magazines; public bool canReloadLauncher;
    public AudioClip soundDraw; public AudioClip soundFire; public AudioClip soundReload; public AudioClip soundEmpty; public AudioClip switchModeSound;
    public GameObject weaponAnim; public GameObject Concrete; public GameObject Wood; public GameObject Metal; public GameObject Dirt; public GameObject Blood; public GameObject untagged;
    public LayerMask layerMask; public Renderer muzzleFlash; public Light muzzleLight;
    public int damage = 50; public int bulletsPerMag = 50; public int magazines = 5;
    private float fireRate = 0.1f; public float fireRateFirstMode = 0.1f; public float fireRateSecondMode = 0.1f;
    public float reloadTime = 3f; public float reloadAnimSpeed = 1.2f; public float drawTime = 1.5f; public float range = 250f; public float force = 200f;
    private float baseInaccuracy; public float baseInaccuracyAIM = 0.005f; public float baseInaccuracyHIP = 1.5f;
    public float inaccuracyIncreaseOverTime = 0.2f; public float inaccuracyDecreaseOverTime = 0.5f;
    private float maximumInaccuracy; public float maxInaccuracyHIP = 5f; public float maxInaccuracyAIM = 1f; private float triggerTime = 0.05f;
    public Vector3 hipPosition; public Vector3 aimPosition; private bool aiming; private Quaternion startLocalRotation; private Vector3 curVect;
    public float aimSpeed = 0.25f; public float zoomSpeed = 0.5f; public int FOV = 40; public int targetFov = 40;
    public int bulletsLeft; private int m_LastFrameShot = -10; private float nextFireTime;
    [HideInInspector] public bool reloading; private bool draw;
    private GameObject weaponCamera; private GameObject mainCamera; private Camera mainCam; private Camera weaponCam; private bool playing;
    [HideInInspector] public bool selected; private GameObject player; private bool isFiring; private bool bursting;
    public int shotsPerBurst = 3; public float burstTime = 0.07f;
    public GUISkin mySkin; public Rigidbody projectilePrefab; public float projectileSpeed = 30f; public int projectiles = 20; public GameObject launchPosition; public GameObject fireLauncherAnimGO; public AudioClip soundReloadLauncher;
    private bool launcjerReload; public float launcherReloadTime = 2f; public string reloadlauncher = "reloadlauncher "; private GameObject rocket;
    public Transform kickGO; public float kickUpside = 0.5f; public float kickSideways = 0.5f;
    public Texture2D crosshairFirstModeHorizontal; public Texture2D crosshairFirstModeVertical; public Texture2D crosshairSecondMode; private float adjustMaxCroshairSize = 6f;
    private bool canSwicthMode = true; public SpriteText txt; private SaveTool stScript; public itemStatus item; public EZButtoncs mbt; public bool autoSelectWhenNoLegacyUi = true;
    private Animation weaponAnimation; private AudioSource audioSrc; private Rigidbody playerBody; private Renderer rocketRenderer; private int fallbackAmmo;

    private int AmmoInMag { get { return item != null ? item.a2 : fallbackAmmo; } set { fallbackAmmo = value; if (item != null) item.a2 = value; } }
    private bool SoundEnabled { get { return stScript == null || stScript.soundOn == 0; } }
    public bool NoLimits { get { return PreviewLabs.PlayerPrefs.GetInt("w1") == 1; } }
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
        GameObject go = GameObject.Find("SaveTool"); if (go != null) stScript = go.GetComponent<SaveTool>();
        go = GameObject.Find("02ItemStatus"); if (go != null) item = go.GetComponent<itemStatus>();
        go = GameObject.Find("EZButtonController"); if (go != null) mbt = go.GetComponent<EZButtoncs>();
        if (weaponAnim != null) weaponAnimation = weaponAnim.GetComponent<Animation>(); audioSrc = GetComponent<AudioSource>(); fallbackAmmo = bulletsPerMag; if (item != null) fallbackAmmo = item.a2;
    }

    public virtual void Start()
    {
        weaponCamera = GameObject.FindWithTag("WeaponCamera"); mainCamera = GameObject.FindWithTag("MainCamera"); player = GameObject.FindWithTag("Player");
        if (mainCamera != null) mainCam = mainCamera.GetComponent<Camera>(); if (weaponCamera != null) weaponCam = weaponCamera.GetComponent<Camera>();
        if (player != null) playerBody = player.GetComponent<Rigidbody>();
        if (muzzleFlash != null) muzzleFlash.enabled = false; if (muzzleLight != null) muzzleLight.enabled = false;
        bulletsLeft = bulletsPerMag; currentMode = firstMode; fireRate = fireRateFirstMode; aiming = false;
        if (firstMode == fireMode.launcher) GetRocketRenderer(); if (ammoMode == Ammo.Bullets) magazines *= bulletsPerMag; if (item == null) AmmoInMag = bulletsPerMag;
        if (autoSelectWhenNoLegacyUi && !LegacyUiAlive) { selected = true; StartCoroutine(DrawWeapon()); }
    }

    public virtual void Update()
    {
        if (txt != null && txt.gameObject != null && txt.gameObject.activeInHierarchy)
        {
            if (firstMode == fireMode.launcher) txt.Text = NoLimits ? "inf" : string.Empty + projectiles;
            else txt.Text = NoLimits ? "inf" : string.Empty + AmmoInMag;
        }
        bool uiPress = mbt != null && mbt.gameObject != null && mbt.gameObject.activeInHierarchy && mbt.btpress;
        bool uiActive = mbt != null && mbt.gameObject != null && mbt.gameObject.activeInHierarchy && mbt.btactive;
        bool firePressed = Input.GetMouseButtonDown(0) || uiPress; bool fireHeld = Input.GetMouseButton(0) || uiActive;
        if (selected)
        {
            if (firePressed) { if (currentMode == fireMode.semi) fireSemi(); if (currentMode == fireMode.launcher) fireLauncher(); if (currentMode == fireMode.burst) StartCoroutine(fireBurst()); if (AmmoInMag > 0 || NoLimits) isFiring = true; }
            if (fireHeld && currentMode == fireMode.auto) { fireSemi(); if (AmmoInMag > 0 || NoLimits) isFiring = true; }
        }
        bool wantAim = Input.GetMouseButton(1) && selected && !reloading && !draw && Time.timeScale > 0f;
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

        if (mainCam == null && mainCamera != null) mainCam = mainCamera.GetComponent<Camera>(); if (weaponCam == null && weaponCamera != null) weaponCam = weaponCamera.GetComponent<Camera>();
        if (aiming) { maximumInaccuracy = maxInaccuracyAIM; baseInaccuracy = baseInaccuracyAIM; } else { maximumInaccuracy = maxInaccuracyHIP; baseInaccuracy = baseInaccuracyHIP; }
        if (playerBody == null && player != null) playerBody = player.GetComponent<Rigidbody>();
        float speed = playerBody != null ? playerBody.velocity.magnitude : 0f;
        if (speed > 3f) triggerTime += inaccuracyDecreaseOverTime; if (isFiring) triggerTime += inaccuracyIncreaseOverTime; else if (speed < 3f) triggerTime -= inaccuracyDecreaseOverTime;
        if (triggerTime > maximumInaccuracy) triggerTime = maximumInaccuracy; if (triggerTime < baseInaccuracy) triggerTime = baseInaccuracy; if (nextFireTime > Time.time) isFiring = false;
        if (Input.GetKeyDown(KeyCode.B) && secondMode != fireMode.none && canSwicthMode) { if (currentMode != firstMode) StartCoroutine(FirstFireMode()); else StartCoroutine(SecondFireMode()); }
    }

    public virtual void LateUpdate() { if (m_LastFrameShot == Time.frameCount) { if (muzzleFlash != null) { muzzleFlash.transform.localRotation = Quaternion.AngleAxis(UnityEngine.Random.value * 360f, Vector3.forward); muzzleFlash.enabled = true; } if (muzzleLight != null) muzzleLight.enabled = true; } else { if (muzzleFlash != null) muzzleFlash.enabled = false; if (muzzleLight != null) muzzleLight.enabled = false; } }
    public virtual void OnGUI() { }
    public virtual IEnumerator FirstFireMode() { canSwicthMode = false; selected = false; PlayAnim("SwitchAnim", true); PlaySourceClip(switchModeSound); yield return new WaitForSeconds(0.6f); currentMode = firstMode; fireRate = fireRateFirstMode; selected = true; canSwicthMode = true; }
    public virtual IEnumerator SecondFireMode() { canSwicthMode = false; selected = false; PlaySourceClip(switchModeSound); PlayAnim("SwitchAnim", false); yield return new WaitForSeconds(0.6f); currentMode = secondMode; fireRate = fireRateSecondMode; selected = true; canSwicthMode = true; }

    public virtual void fireSemi() { if (reloading || draw) return; if (!NoLimits && AmmoInMag <= 0) { if (magazines > 0) StartCoroutine(Reload()); else StartCoroutine(OutOfAmmo()); return; } if (!(Time.time - fireRate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime; while (nextFireTime < Time.time) { StartCoroutine(fireOneBullet()); nextFireTime = Time.time + fireRate; } }
    public virtual void fireLauncher() { if (reloading || launcjerReload) return; if (!NoLimits && projectiles <= 0) { if (canReloadLauncher) StartCoroutine(ReloadLauncher()); else StartCoroutine(OutOfAmmo()); return; } if (!(Time.time - fireRate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime; while (nextFireTime < Time.time) { fireProjectile(); nextFireTime = Time.time + fireRate; } }
    public virtual IEnumerator fireBurst() { int shotCounter = 0; if (!reloading && !bursting && (AmmoInMag > 0 || NoLimits)) { if (!(Time.time - fireRate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime; if (Time.time > nextFireTime) { while (shotCounter < shotsPerBurst) { bursting = true; shotCounter++; if (NoLimits || AmmoInMag > 0) StartCoroutine(fireOneBullet()); yield return new WaitForSeconds(burstTime); } nextFireTime = Time.time + fireRate; } } else if (!NoLimits && AmmoInMag <= 0) { if (magazines > 0) StartCoroutine(Reload()); else StartCoroutine(OutOfAmmo()); } bursting = false; }

    public virtual IEnumerator fireOneBullet()
    {
        if (nextFireTime > Time.time || draw) { if (!NoLimits && AmmoInMag <= 0) StartCoroutine(OutOfAmmo()); yield break; }
        float spreadMultiplier = GetSpreadMultiplier();
        Vector3 direction = base.transform.TransformDirection(new Vector3(UnityEngine.Random.Range(-0.01f, 0.01f) * triggerTime * spreadMultiplier, UnityEngine.Random.Range(-0.01f, 0.01f) * triggerTime * spreadMultiplier, 1f));
        RaycastHit hit; Vector3 position = base.transform.parent != null ? base.transform.parent.position : base.transform.position;
        Vector3 contact = Vector3.zero; Quaternion rotation = Quaternion.identity;
        if (Physics.Raycast(position, direction, out hit, range, layerMask.value))
        {
            contact = hit.point + hit.normal * 0.015f; rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
            Rigidbody rb = hit.collider != null ? hit.collider.attachedRigidbody : null;
            if (rb != null && hit.transform.tag != "Player") rb.AddForceAtPosition(force * direction, hit.point);
            string tag = hit.transform.tag; GameObject holePrefab = null; bool applyDamage = false;
            if (tag == "Untagged") { holePrefab = untagged; applyDamage = true; } else if (tag == "Concrete") { holePrefab = Concrete; applyDamage = true; } else if (tag == "Wood") { holePrefab = Wood; applyDamage = true; } else if (tag == "Metal" || tag == "Vehicle") { holePrefab = Metal; applyDamage = true; } else if (tag == "Dirt") { holePrefab = Dirt; applyDamage = true; } else if (tag == "canBeUsed" || tag == "Enemy") { applyDamage = true; }
            if (holePrefab != null) { GameObject hole = UnityEngine.Object.Instantiate(holePrefab, contact, rotation); if (hole != null) hole.transform.parent = hit.transform; }
            if (applyDamage && hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
            if (tag == "Enemy") { yield return new WaitForSeconds(0.01f); if (Blood != null) UnityEngine.Object.Instantiate(Blood, contact, rotation); RaycastHit hit2; if (Physics.Raycast(position, direction, out hit2, range, layerMask.value)) { Rigidbody rb2 = hit2.collider != null ? hit2.collider.attachedRigidbody : null; if (rb2 != null) rb2.AddForceAtPosition(force * direction, hit2.point); } }
        }
        
        SpawnTracer(direction, hit);

        if (SoundEnabled && soundFire != null) PlayAudioClip(soundFire, base.transform.position, 0.7f);
        m_LastFrameShot = Time.frameCount; PlayAnim("Fire", true); KickBack();
        if (!NoLimits) AmmoInMag = AmmoInMag - 1;
    }

    private void SpawnTracer(Vector3 direction, RaycastHit hit)
    {
        if (Camera.main == null) return;
        Vector3 start = Camera.main.transform.position + Camera.main.transform.right * 0.15f - Camera.main.transform.up * 0.12f + Camera.main.transform.forward * 0.5f;
        Vector3 end = hit.collider != null ? hit.point : start + direction * 60f;
        GameObject lineObj = new GameObject("Tracer");
        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = new Color(1f, 0.94f, 0.72f, 0.22f); lr.endColor = new Color(1f, 0.94f, 0.72f, 0.22f);
        lr.startWidth = 0.012f; lr.endWidth = 0.004f; lr.positionCount = 2;
        lr.SetPosition(0, start); lr.SetPosition(1, end);
        UnityEngine.Object.Destroy(lineObj, 0.055f);
    }

    private float GetSpreadMultiplier() { if (aiming) return 0.5f; Rigidbody rb = playerBody != null ? playerBody : (player != null ? player.GetComponent<Rigidbody>() : null); if (rb != null) { if (Mathf.Abs(rb.velocity.y) > 0.5f) return 3.0f; if (rb.velocity.magnitude > 1f) return 1.8f; } return 1f; }
    public virtual AudioSource PlayAudioClip(AudioClip clip, Vector3 position, float volume) { if (clip == null) return null; GameObject gameObject = new GameObject("One shot audio"); gameObject.transform.position = position; AudioSource audioSource = (AudioSource)gameObject.AddComponent(typeof(AudioSource)); audioSource.clip = clip; audioSource.volume = volume; audioSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f); audioSource.Play(); UnityEngine.Object.Destroy(gameObject, clip.length); return audioSource; }
    public virtual void fireProjectile() { if (!NoLimits && projectiles < 1 || draw || launcjerReload) return; if (projectilePrefab == null) return; Vector3 pos = launchPosition != null ? launchPosition.transform.position : base.transform.position; Quaternion rot = launchPosition != null ? launchPosition.transform.rotation : base.transform.rotation; Rigidbody rigidbody = UnityEngine.Object.Instantiate(projectilePrefab, pos, rot); if (rigidbody == null) return; if (fireLauncherAnimGO != null) { Animation a = fireLauncherAnimGO.GetComponent<Animation>(); if (a != null && a["FireGL"] != null) a.Play("FireGL"); } rigidbody.velocity = base.transform.TransformDirection(new Vector3(0f, 0f, projectileSpeed)); Collider rocketCol = rigidbody.GetComponent<Collider>(); GameObject pl = GameObject.FindWithTag("Player"); if (rocketCol != null && pl != null && pl.transform.root != null) { Collider plCol = pl.transform.root.GetComponent<Collider>(); if (plCol != null) Physics.IgnoreCollision(rocketCol, plCol); } if (!NoLimits) projectiles--; if (canReloadLauncher) StartCoroutine(ReloadLauncher()); }
    public virtual IEnumerator OutOfAmmo() { if (NoLimits || reloading || playing) yield break; playing = true; if (SoundEnabled && soundEmpty != null) PlayAudioClip(soundEmpty, base.transform.position, 0.7f); SetAnimSpeed("Fire", 2f); PlayAnim("Fire", true); yield return new WaitForSeconds(0.2f); playing = false; }
    public virtual IEnumerator ReloadLauncher() { if (projectiles > 0) { launcjerReload = true; canSwicthMode = false; StartCoroutine(DisableProjectileRenderer()); yield return new WaitForSeconds(0.5f); PlayOneShotSafe(soundReloadLauncher); PlayAnimStopAll("Draw"); yield return new WaitForSeconds(launcherReloadTime); canSwicthMode = true; launcjerReload = false; } else { Renderer r = GetRocketRenderer(); if (r != null && projectiles == 0) r.enabled = false; } }
    public virtual IEnumerator DisableProjectileRenderer() { Renderer r = GetRocketRenderer(); if (r != null) r.enabled = false; yield return new WaitForSeconds(launcherReloadTime / 1.5f); r = GetRocketRenderer(); if (r != null) r.enabled = true; }
    public virtual void EnableProjectileRenderer() { Renderer r = GetRocketRenderer(); if (r != null) r.enabled = true; }
    public virtual IEnumerator Reload() { if (NoLimits || reloading) yield break; if (ammoMode == Ammo.Magazines) { reloading = true; canSwicthMode = false; if (magazines > 0 && AmmoInMag != bulletsPerMag) { SetAnimSpeed("Reload", reloadAnimSpeed); PlayAnimStopAll("Reload"); CrossFadeAnim("Reload"); PlayOneShotSafe(soundReload); yield return new WaitForSeconds(reloadTime); magazines--; AmmoInMag = bulletsPerMag; } reloading = false; canSwicthMode = true; isFiring = false; } if (ammoMode == Ammo.Bullets && magazines > 0 && AmmoInMag != bulletsPerMag) { canSwicthMode = false; reloading = true; SetAnimSpeed("Reload", reloadAnimSpeed); PlayAnimStopAll("Reload"); CrossFadeAnim("Reload"); PlayOneShotSafe(soundReload); yield return new WaitForSeconds(reloadTime); if (magazines > bulletsPerMag) { magazines -= bulletsPerMag - AmmoInMag; AmmoInMag = bulletsPerMag; } else { int bullet = Mathf.Clamp(bulletsPerMag, magazines, AmmoInMag + magazines); magazines -= bullet - AmmoInMag; AmmoInMag = bullet; } canSwicthMode = true; reloading = false; } }
    public virtual void KickBack() { if (kickGO == null) return; kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f)); }
    public virtual IEnumerator DrawWeapon() { draw = true; canSwicthMode = false; if (SoundEnabled) PlaySourceClip(soundDraw); PlayAnimStopAll("Draw"); yield return new WaitForSeconds(drawTime); draw = false; reloading = false; canSwicthMode = true; selected = true; }
    public virtual void OnDisable() { StopAllCoroutines(); ResetWeaponState(); if (mainCam != null) mainCam.fieldOfView = 60f; }
    private void ResetWeaponState() { selected = false; reloading = false; draw = false; playing = false; bursting = false; isFiring = false; aiming = false; launcjerReload = false; canSwicthMode = true; nextFireTime = 0f; base.transform.localPosition = hipPosition; base.transform.localRotation = startLocalRotation; }
    public virtual void Deselect() { selected = false; StopAllCoroutines(); ResetWeaponState(); if (mainCam != null) mainCam.fieldOfView = 60f; if (weaponCam != null) weaponCam.fieldOfView = 50f; base.transform.localPosition = hipPosition; if (firstMode == fireMode.launcher) { Renderer r = GetRocketRenderer(); if (projectiles > 0) { if (r != null) r.enabled = true; launcjerReload = false; } else if (r != null && projectiles == 0) { r.enabled = false; } } }
    public virtual void Main() { }
}