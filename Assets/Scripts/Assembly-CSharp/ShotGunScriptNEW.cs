﻿// ShotGunScriptNEW.cs
using System;
using System.Collections;
using UnityEngine;
[Serializable]
public class ShotGunScriptNEW : MonoBehaviour
{
public AudioClip soundDraw; public AudioClip soundFire; public AudioClip soundReload; public GameObject soundGO; public AudioClip soundEmpty;
public GameObject weaponAnim; public GameObject Concrete; public GameObject Wood; public GameObject Metal; public GameObject Dirt; public GameObject Blood; public GameObject untagged;
public LayerMask layerMask; public Renderer muzzleFlash; public Light muzzleLight;
public int pelletsPerShot = 10; public int damage = 50; public int bulletsPerMag = 50; public int magazines = 5;
public float fireRate = 0.1f; public float reloadTime = 3f; public float drawTime = 1.5f; public float range = 250f; public float force = 200f; public float inacuracy = 0.2f;
public Vector3 hipPosition; public Vector3 aimPosition; private bool aiming; private Quaternion startLocalRotation; private Vector3 curVect;
public float aimSpeed = 0.25f; public float zoomSpeed = 0.5f; public int FOV = 40; public int targetFov = 40;
private int m_LastFrameShot = -10; private float nextFireTime; private bool reloading; private bool draw;
private GameObject weaponCamera; private GameObject mainCamera; private Camera mainCam; private Camera weaponCam; private bool playing;
[HideInInspector] public bool selected; public GUISkin mySkin; public Transform kickGO; public float kickUpside = 0.5f; public float kickSideways = 0.5f;
public Texture2D crosshair; public SpriteText txt; private SaveTool stScript; public itemStatus item; public EZButtoncs mbt; private GameObject player;
public bool NoLimits { get { return PreviewLabs.PlayerPrefs.GetInt("w2") == 1; } }

// Cached tracer material (no per-shot Material leak)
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

private Camera GetMainCamera()
{
    Camera[] cams = FindObjectsOfType<Camera>();
    foreach (Camera c in cams)
    {
        if (c != null && c.name != "WeaponCamera" && c.name != "Weapon Camera" && c.name != "UICamera") return c;
    }
    return Camera.main;
}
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
public virtual void Awake()
{
    startLocalRotation = base.transform.localRotation;
    GameObject saveObj = GameObject.Find("SaveTool"); if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();
    GameObject itemObj = GameObject.Find("02ItemStatus"); if (itemObj != null) item = itemObj.GetComponent<itemStatus>();
    GameObject mbtObj = GameObject.Find("EZButtonController"); if (mbtObj != null) mbt = mbtObj.GetComponent<EZButtoncs>();
    player = GameObject.Find("Player");
}
public virtual void Start()
{
    weaponCamera = GameObject.Find("Weapon Camera");
    mainCamera = GameObject.Find("Main Camera");
    if (weaponCamera != null) weaponCam = weaponCamera.GetComponent<Camera>(); if (mainCamera != null) mainCam = mainCamera.GetComponent<Camera>();
    if (muzzleFlash != null) muzzleFlash.enabled = false; if (muzzleLight != null) muzzleLight.enabled = false; aiming = false;
}
public virtual void Update()
{
    if (txt != null && item != null) txt.Text = NoLimits ? "inf" : string.Empty + item.a3;
        bool allowMouse = MobileInputBridge.AllowMouseShoot;
    bool fireDown = (allowMouse && Input.GetMouseButtonDown(0)) || MobileInputBridge.FireDown;
    if (selected && Time.timeScale > 0f) { if (fireDown) FireShotgun(); }
    bool wantAim = ((allowMouse && Input.GetMouseButton(1)) || MobileInputBridge.ZoomToggled) && selected && !reloading && !draw && Time.timeScale > 0f;

    if (wantAim)
    {
        if (!aiming) { aiming = true; curVect = aimPosition - transform.localPosition; }
        Camera cam = GetMainCamera();
        if (cam != null) cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, Time.deltaTime * 12f);
    }
    else
    {
        if (aiming) { aiming = false; curVect = hipPosition - transform.localPosition; }
        Camera cam = GetMainCamera();
        if (cam != null) cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 60f, Time.deltaTime * 12f);
    }
}
public virtual void LateUpdate()
{
    if (m_LastFrameShot == Time.frameCount) { if (muzzleFlash != null) { muzzleFlash.transform.localRotation = Quaternion.AngleAxis(UnityEngine.Random.value * 360f, Vector3.forward); muzzleFlash.enabled = true; } if (muzzleLight != null) muzzleLight.enabled = true; }
    else { if (muzzleFlash != null) muzzleFlash.enabled = false; if (muzzleLight != null) muzzleLight.enabled = false; }
}
public virtual void OnGUI() { }
public virtual void FireShotgun()
{
    if (!NoLimits && (reloading || (item != null && item.a3 <= 0) || draw)) { if (item != null && item.a3 == 0) StartCoroutine(OutOfAmmo()); return; }
    if (!(Time.time - fireRate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime;
    if (!(Time.time <= nextFireTime))
    {
        for (int i = 0; i < pelletsPerShot; i++) StartCoroutine(FireOneShot());
        if (!NoLimits && item != null) item.a3--;
        nextFireTime = Time.time + fireRate;
        KickBack();
    }
}
public virtual IEnumerator FireOneShot()
{
    Camera cam = GetMainCamera();
    if (cam == null) yield break;
            Ray aimRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        bool hasAimHit = Physics.Raycast(aimRay, out RaycastHit aimHit, range, layerMask.value);
        Vector3 targetPoint = hasAimHit ? aimHit.point : aimRay.GetPoint(100f);
        Transform muzzle = GetMuzzleTransform();
        Vector3 barrelPos = muzzle != null ? muzzle.position : cam.transform.position + cam.transform.right * 0.16f - cam.transform.up * 0.14f + cam.transform.forward * 0.45f;
        float spreadMultiplier = GetSpreadMultiplier();
        Vector3 spread = new Vector3(
            UnityEngine.Random.Range(-0.01f, 0.01f) * inacuracy * spreadMultiplier,
            UnityEngine.Random.Range(-0.01f, 0.01f) * inacuracy * spreadMultiplier, 0f);
        Vector3 dirFromBarrel = (hasAimHit && aimHit.distance < 2.0f) ? cam.transform.forward : (targetPoint - barrelPos).normalized;
        dirFromBarrel = (dirFromBarrel + cam.transform.right * spread.x + cam.transform.up * spread.y).normalized;
        RaycastHit hit = default(RaycastHit);
        if (Physics.Raycast(cam.transform.position, dirFromBarrel, out hit, range, layerMask.value))
    {
        Vector3 contact = hit.point + hit.normal * UnityEngine.Random.Range(0.012f, 0.032f);
        Quaternion rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
        if (hit.rigidbody != null && hit.transform.tag != "Player")
            hit.rigidbody.AddForceAtPosition(force * dirFromBarrel, hit.point);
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
            yield return new WaitForSeconds(0.03f);
            if (Blood != null) UnityEngine.Object.Instantiate(Blood, contact, rotation);
            RaycastHit hit2;
            if (Physics.Raycast(cam.transform.position, dirFromBarrel, out hit2, range, layerMask.value) && hit2.rigidbody != null)
                hit2.rigidbody.AddForceAtPosition(force * dirFromBarrel, hit2.point);
        }
    }

    // --- Tracer from muzzle (CS2 style) ---
    Vector3 endPoint = hit.collider != null ? hit.point : barrelPos + dirFromBarrel * range;
    Vector3 start = barrelPos;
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
        else { start = muzzle.position; }
    }
    StartCoroutine(SpawnBulletTracer(start, endPoint));

    if (GetComponent<AudioSource>() != null && (stScript == null || stScript.soundOn == 0)) {
        GetComponent<AudioSource>().clip = soundFire;
        GetComponent<AudioSource>().Play();
    }
    m_LastFrameShot = Time.frameCount;
    weaponAnim.GetComponent<Animation>().Rewind("ShotgunFire");
    weaponAnim.GetComponent<Animation>().Play("ShotgunFire");
}

private IEnumerator SpawnBulletTracer(Vector3 start, Vector3 end)
{
    const float tracerLength = 2f;
    const float tracerSpeed = 220f;
    const float fadeTime = 0.06f;
    float distance = Vector3.Distance(start, end);
    if (distance < 0.01f) yield break;

    GameObject tracerObj = new GameObject("BulletTracer");
    LineRenderer lr = tracerObj.AddComponent<LineRenderer>();
    lr.material = GetTracerMaterial();
    Color headColor = new Color(1f, 0.94f, 0.72f, 1f);
    Color tailColor = new Color(1f, 0.94f, 0.72f, 0.85f);
    lr.startColor = headColor; lr.endColor = tailColor;
    lr.startWidth = 0.015f; lr.endWidth = 0.005f;
    lr.positionCount = 2;

    Vector3 dir = (end - start).normalized;
    Vector3 headPos = start;
    while (Vector3.Dot(headPos - start, dir) < distance)
    {
        headPos += dir * tracerSpeed * Time.deltaTime;
        Vector3 tailPos = headPos - dir * tracerLength;
        if (Vector3.Dot(tailPos - start, dir) < 0f) tailPos = start;
        lr.SetPosition(0, tailPos); lr.SetPosition(1, headPos);
        yield return null;
    }
    lr.SetPosition(0, end - dir * tracerLength); lr.SetPosition(1, end);

    float t = 0f;
    while (t < fadeTime)
    {
        t += Time.deltaTime;
        float a = 1f - Mathf.Clamp01(t / fadeTime);
        lr.startColor = new Color(headColor.r, headColor.g, headColor.b, headColor.a * a);
        lr.endColor = new Color(tailColor.r, tailColor.g, tailColor.b, tailColor.a * a);
        yield return null;
    }
    UnityEngine.Object.Destroy(tracerObj);
}

private float GetSpreadMultiplier() {
    Rigidbody rb = player != null ? player.GetComponent<Rigidbody>() : null;
    bool inAir = rb != null && Mathf.Abs(rb.velocity.y) > 0.5f;
    bool moving = rb != null && rb.velocity.magnitude > 1f;
    if (inAir) return 3.5f;
    if (moving) return 1.8f;
    if (aiming) return 0.5f;
    return 1f;
}
public virtual IEnumerator OutOfAmmo()
{
    if (NoLimits || reloading || playing) yield break;
    playing = true;
    if (stScript == null || stScript.soundOn == 0) { soundGO.GetComponent<AudioSource>().clip = soundEmpty; soundGO.GetComponent<AudioSource>().volume = 0.7f; soundGO.GetComponent<AudioSource>().Play(); }
    weaponAnim.GetComponent<Animation>()["Fire"].speed = 2f; weaponAnim.GetComponent<Animation>().Play("Fire");
    yield return new WaitForSeconds(0.2f); playing = false;
    if (item == null || NoLimits) yield break;
    if (magazines > 0 && item.a3 < bulletsPerMag) yield return Reload();
}
public virtual IEnumerator Reload()
{
    if (NoLimits || reloading) yield break;
    reloading = true;
    if (magazines > 0 && (item == null || item.a3 < bulletsPerMag))
    {
        weaponAnim.GetComponent<Animation>()["ShotgunReload"].speed = 0.8f; weaponAnim.GetComponent<Animation>().Play("ShotgunReload", PlayMode.StopAll); weaponAnim.GetComponent<Animation>().CrossFade("ShotgunReload");
        GetComponent<AudioSource>().PlayOneShot(soundReload); yield return new WaitForSeconds(reloadTime); magazines--; if (item != null) item.a3 = bulletsPerMag;
    }
    reloading = false;
}
public virtual void KickBack()
{
    if (kickGO != null)
        kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
}

public virtual IEnumerator DrawWeapon() { draw = true; if (stScript == null || stScript.soundOn == 0) { GetComponent<AudioSource>().clip = soundDraw; GetComponent<AudioSource>().Play(); } weaponAnim.GetComponent<Animation>().Play("Draw", PlayMode.StopAll); yield return new WaitForSeconds(drawTime); draw = false; reloading = false; selected = true; }
public virtual void OnDisable() { StopAllCoroutines(); ResetWeaponState(); Camera cam = GetMainCamera(); if (cam != null) cam.fieldOfView = 60f; }
private void ResetWeaponState() { selected = false; reloading = false; draw = false; aiming = false; nextFireTime = 0f; base.transform.localPosition = hipPosition; base.transform.localRotation = startLocalRotation; }
public virtual void Deselect() { selected = false; MobileInputBridge.ZoomToggled = false; StopAllCoroutines(); ResetWeaponState(); Camera cam = GetMainCamera(); if (cam != null) cam.fieldOfView = 60f; if (weaponCam != null) weaponCam.fieldOfView = 50f; base.transform.localPosition = hipPosition; }
public virtual void Main() { }
}