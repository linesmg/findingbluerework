﻿// ShotGunScriptNEW.cs
using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class ShotGunScriptNEW : MonoBehaviour
{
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

    public int pelletsPerShot = 10;
    public int damage = 50;
    public int bulletsPerMag = 50;
    public int magazines = 5;

    public float fireRate = 0.1f;
    public float reloadTime = 3f;
    public float drawTime = 1.5f;
    public float range = 250f;
    public float force = 200f;
    public float inacuracy = 0.2f;

    public Vector3 hipPosition;
    public Vector3 aimPosition;
    private bool aiming;
    private Vector3 startLocalPosition;
    private Quaternion startLocalRotation;

    public float aimSpeed = 0.25f;
    public float zoomSpeed = 0.5f;
    public int FOV = 40;
    public int targetFov = 40;

    private int m_LastFrameShot = -10;
    private float nextFireTime;
    private bool reloading;
    private bool draw;

    private GameObject weaponCamera;
    private GameObject mainCamera;
    private Camera mainCam;
    private Camera weaponCam;
    private bool playing;

    [HideInInspector] public bool selected;
    public GUISkin mySkin;
    public Transform kickGO;
    public float kickUpside = 0.5f;
    public float kickSideways = 0.5f;

    public Texture2D crosshair;
    public SpriteText txt;
    private SaveTool stScript;
    public itemStatus item;
    public EZButtoncs mbt;
    private GameObject player;
    private bool reloadAxisMissing;

    private Quaternion kickStartLocalRotation = Quaternion.identity;
    private Vector3 kickRotationOffset = Vector3.zero;
    private Vector3 kickRotationVelocity = Vector3.zero;

    public bool NoLimits
    {
        get
        {
            if (Mirror.NetworkClient.active) return true;
            try { return PreviewLabs.PlayerPrefs.GetInt("w2", 0) == 1; }
            catch { return false; }
        }
    }

    private float SoundVolume => PlayerPrefs.GetFloat("SoundVolume", 1f);
    private bool SoundOn => SoundVolume > 0.01f && (stScript == null || stScript.soundOn != 0);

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
        if (mainCam != null && mainCam.gameObject.activeInHierarchy && mainCam.enabled) return mainCam;
        if (!gameObject.activeInHierarchy) return mainCam;

        if (Camera.main != null && Camera.main.gameObject.activeInHierarchy && Camera.main.enabled)
        {
            mainCam = Camera.main;
            return mainCam;
        }
        foreach (Camera c in FindObjectsOfType<Camera>())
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

    public virtual void Awake()
    {
        startLocalPosition = transform.localPosition;
        startLocalRotation = transform.localRotation;
        kickStartLocalRotation = kickGO != null ? kickGO.localRotation : Quaternion.identity;

        GameObject saveObj = GameObject.Find("SaveTool"); if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();
        GameObject itemObj = GameObject.Find("02ItemStatus"); if (itemObj != null) item = itemObj.GetComponent<itemStatus>();
        GameObject mbtObj = GameObject.Find("EZButtonController"); if (mbtObj != null) mbt = mbtObj.GetComponent<EZButtoncs>();
        player = GameObject.Find("Player");
    }

    public virtual void Start()
    {
        weaponCamera = GameObject.Find("Weapon Camera") ?? GameObject.Find("WeaponCamera");
        mainCamera = GameObject.Find("Main Camera") ?? GameObject.Find("MainCamera");
        if (weaponCamera != null) weaponCam = weaponCamera.GetComponent<Camera>();
        if (mainCamera != null) mainCam = mainCamera.GetComponent<Camera>();
        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;
        aiming = false;
    }

    public virtual void OnEnable()
    {
        StopAllCoroutines();
        ResetWeaponState();
        selected = true;
    }

    public virtual void Update()
    {
        if (txt != null && item != null)
            txt.Text = NoLimits ? "inf" : item.a3.ToString();

        if (Time.timeScale <= 0f) return;

        bool allowMouse = MobileInputBridge.AllowMouseShoot;
        bool fireDown = (allowMouse && Input.GetMouseButtonDown(0)) || MobileInputBridge.FireDown;

        if (selected)
        {
            if (fireDown) FireShotgun();

            if (IsReloadPressed() && !reloading && !draw && !NoLimits && item != null &&
                magazines > 0 && item.a3 < bulletsPerMag)
            {
                StartCoroutine(Reload());
            }
        }

        bool rightMouseAim = !MobileInputBridge.IsMobileUIActive && !MobileInputBridge.IsPointerOverUI() && Input.GetMouseButton(1);
        bool wantAim = (rightMouseAim || MobileInputBridge.ZoomToggled) && selected && !reloading && !draw;

        Camera cam = GetMainCamera();
        Camera wCam = GetWeaponCamera();
        float lerpT = Mathf.Clamp01(12f * Time.deltaTime);

        if (wantAim)
        {
            aiming = true;
            if (cam != null) cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, lerpT);
            if (wCam != null) wCam.fieldOfView = Mathf.Lerp(wCam.fieldOfView, targetFov, lerpT);
        }
        else
        {
            aiming = false;
            if (cam != null) cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 60f, lerpT);
            if (wCam != null) wCam.fieldOfView = Mathf.Lerp(wCam.fieldOfView, 50f, lerpT);
        }
    }

    private bool IsReloadPressed()
    {
        if (Input.GetKeyDown(KeyCode.R)) return true;
        if (reloadAxisMissing) return false;
        try { return Input.GetButtonDown("Reload"); }
        catch { reloadAxisMissing = true; return false; }
    }

    public virtual void LateUpdate()
    {
        if (kickGO != null)
        {
            kickRotationOffset = Vector3.SmoothDamp(
                kickRotationOffset, Vector3.zero, ref kickRotationVelocity, 0.1f);
            kickGO.localRotation = kickStartLocalRotation * Quaternion.Euler(kickRotationOffset);
        }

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

    public virtual void OnGUI() { }

    public virtual void FireShotgun()
    {
        if (reloading || draw) return;
        if (!NoLimits && item != null && item.a3 <= 0)
        {
            StartCoroutine(OutOfAmmo());
            return;
        }

        float rate = Mathf.Max(0.05f, fireRate);
        if (!(Time.time - rate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime;

        if (Time.time > nextFireTime)
        {
            int count = Mathf.Max(1, pelletsPerShot);
            for (int i = 0; i < count; i++)
                StartCoroutine(FireOneShot());

            if (SoundOn && soundFire != null)
            {
                AudioSource src = GetComponent<AudioSource>();
                if (src != null)
                {
                    src.volume = SoundVolume;
                    src.clip = soundFire;
                    src.Play();
                }
            }

            m_LastFrameShot = Time.frameCount;
            if (weaponAnim != null)
            {
                Animation anim = weaponAnim.GetComponent<Animation>();
                if (anim != null)
                {
                    string clip = anim["ShotgunFire"] != null ? "ShotgunFire" : "Fire";
                    if (anim[clip] != null)
                    {
                        anim.Rewind(clip);
                        anim.Play(clip);
                    }
                }
            }

            if (!NoLimits && item != null) item.a3 = Mathf.Max(0, item.a3 - 1);
            nextFireTime = Time.time + rate;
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
        Vector3 barrelPos = muzzle != null
            ? muzzle.position
            : cam.transform.position + cam.transform.right * 0.16f - cam.transform.up * 0.14f + cam.transform.forward * 0.45f;

        float spreadMultiplier = GetSpreadMultiplier();
        Vector3 spread = new Vector3(
            UnityEngine.Random.Range(-0.01f, 0.01f) * inacuracy * spreadMultiplier,
            UnityEngine.Random.Range(-0.01f, 0.01f) * inacuracy * spreadMultiplier, 0f);

        Vector3 dirFromBarrel = (hasAimHit && aimHit.distance < 2.0f)
            ? cam.transform.forward
            : (targetPoint - barrelPos).normalized;
        dirFromBarrel = (dirFromBarrel + cam.transform.right * spread.x + cam.transform.up * spread.y).normalized;

        Vector3 contact = Vector3.zero;
        Quaternion rotation = Quaternion.identity;
        bool enemyHit = false;
        RaycastHit hit = default(RaycastHit);

        int mask = Mirror.NetworkClient.active ? (layerMask.value | (1 << 0) | (1 << LayerMask.NameToLayer("Player"))) : layerMask.value;
if (Physics.Raycast(cam.transform.position, dirFromBarrel, out hit, range, mask))
        {
            contact = hit.point + hit.normal * UnityEngine.Random.Range(0.012f, 0.032f);
            rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
            if (hit.rigidbody != null && hit.transform.tag != "Player")
                hit.rigidbody.AddForceAtPosition(force * dirFromBarrel, hit.point);

            string tag = hit.transform.tag;
            GameObject decal = null;
            if (tag == "Untagged") decal = untagged;
            else if (tag == "Concrete") decal = Concrete;
            else if (tag == "Wood") decal = Wood;
            else if (tag == "Metal" || tag == "Vehicle") decal = Metal;
            else if (tag == "Dirt") decal = Dirt;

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
            else if (tag == "Enemy" || (tag == "Player" && hit.transform.root != transform.root))
            {
                if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
                enemyHit = true;
            }
        }

        Vector3 endPoint = hit.collider != null ? hit.point : barrelPos + dirFromBarrel * range;
        Vector3 start = barrelPos;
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
        StartCoroutine(SpawnBulletTracer(start, endPoint));
        NetworkPlayerSetup netSetup = GetComponentInParent<NetworkPlayerSetup>();
if (Mirror.NetworkClient.active && netSetup != null && netSetup.isLocalPlayer)
{
    int hitType = 0;
    if (hit.collider != null)
    {
        bool isLiving = hit.transform.CompareTag("Enemy") || hit.transform.CompareTag("Player") || hit.collider.GetComponentInParent<NetworkPlayerSetup>() != null;
        hitType = isLiving ? 2 : 1;
    }
    netSetup.CmdNotifyGunShot(cam.transform.position + dirFromBarrel * 0.7f, endPoint, hit.normal, hitType);
}


        if (enemyHit && Blood != null)
        {
            yield return new WaitForSeconds(0.03f);
            UnityEngine.Object.Instantiate(Blood, contact, rotation);
        }
    }

    private IEnumerator SpawnBulletTracer(Vector3 start, Vector3 end)
    {
        const float tracerLength = 2f;
        const float tracerSpeed = 220f;
        const float fadeTime = 0.06f;
        float distance = Vector3.Distance(start, end);
        if (distance < 0.01f) yield break;

        GameObject tracerObj = new GameObject("BulletTracer");
        UnityEngine.Object.Destroy(tracerObj, 1.5f);

        LineRenderer lr = tracerObj.AddComponent<LineRenderer>();
        lr.material = GetTracerMaterial();
        Color headColor = new Color(1f, 0.94f, 0.72f, 1f);
        Color tailColor = new Color(1f, 0.94f, 0.72f, 0.85f);
        lr.startColor = headColor;
        lr.endColor = tailColor;
        lr.startWidth = 0.015f;
        lr.endWidth = 0.005f;
        lr.positionCount = 2;

        Vector3 dir = (end - start).normalized;
        Vector3 headPos = start;
        while (Vector3.Dot(headPos - start, dir) < distance)
        {
            headPos += dir * tracerSpeed * Time.deltaTime;
            Vector3 tailPos = headPos - dir * tracerLength;
            if (Vector3.Dot(tailPos - start, dir) < 0f) tailPos = start;
            lr.SetPosition(0, tailPos);
            lr.SetPosition(1, headPos);
            yield return null;
        }
        lr.SetPosition(0, end - dir * tracerLength);
        lr.SetPosition(1, end);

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

    private float GetSpreadMultiplier()
    {
        if (player == null) player = GameObject.Find("Player");
        Rigidbody rb = player != null ? player.GetComponent<Rigidbody>() : null;
        bool inAir = rb != null && Mathf.Abs(rb.velocity.y) > 0.5f;
        bool moving = rb != null && new Vector3(rb.velocity.x, 0f, rb.velocity.z).magnitude > 1f;
        if (inAir) return 3.5f;
        if (moving) return 1.8f;
        if (aiming) return 0.5f;
        return 1f;
    }

    public virtual IEnumerator OutOfAmmo()
    {
        if (NoLimits || reloading || playing) yield break;
        playing = true;

        if (SoundOn && soundEmpty != null)
        {
            AudioSource src = soundGO != null ? soundGO.GetComponent<AudioSource>() : GetComponent<AudioSource>();
            if (src != null)
            {
                src.clip = soundEmpty;
                src.volume = 0.7f * SoundVolume;
                src.Play();
            }
        }

        if (weaponAnim != null)
        {
            Animation anim = weaponAnim.GetComponent<Animation>();
            if (anim != null && anim["Fire"] != null)
            {
                anim["Fire"].speed = 2f;
                anim.Play("Fire");
            }
        }

        yield return new WaitForSeconds(0.2f);
        playing = false;

        if (item == null || NoLimits) yield break;
        if (magazines > 0 && item.a3 < bulletsPerMag) yield return Reload();
    }

    public virtual IEnumerator Reload()
    {
        if (NoLimits || reloading) yield break;
        reloading = true;
        if (magazines > 0 && (item == null || item.a3 < bulletsPerMag))
        {
            if (weaponAnim != null)
            {
                Animation anim = weaponAnim.GetComponent<Animation>();
                if (anim != null && anim["ShotgunReload"] != null)
                {
                    anim["ShotgunReload"].speed = 0.8f;
                    anim.Play("ShotgunReload", PlayMode.StopAll);
                    anim.CrossFade("ShotgunReload");
                }
            }

            AudioSource src = GetComponent<AudioSource>();
            if (src != null && soundReload != null && SoundOn)
                src.PlayOneShot(soundReload, SoundVolume);

            yield return new WaitForSeconds(reloadTime);
            magazines--;
            if (item != null) item.a3 = bulletsPerMag;
        }
        reloading = false;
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
        selected = false;

        if (SoundOn && soundDraw != null)
        {
            AudioSource src = GetComponent<AudioSource>();
            if (src != null)
            {
                src.volume = SoundVolume;
                src.clip = soundDraw;
                src.Play();
            }
        }

        if (weaponAnim != null)
        {
            Animation anim = weaponAnim.GetComponent<Animation>();
            if (anim != null && anim["Draw"] != null)
                anim.Play("Draw", PlayMode.StopAll);
        }

        yield return new WaitForSeconds(drawTime);
        draw = false;
        reloading = false;
        selected = true;
    }

    public virtual void OnDisable()
    {
        StopAllCoroutines();
        MobileInputBridge.ZoomToggled = false;
        ResetWeaponState();
    }

    private void ResetWeaponState()
    {
        selected = false;
        reloading = false;
        draw = false;
        playing = false;
        aiming = false;
        nextFireTime = 0f;
        kickRotationOffset = Vector3.zero;
        kickRotationVelocity = Vector3.zero;

        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;

        if (!Application.isPlaying) return;

        transform.localPosition = (hipPosition != Vector3.zero) ? hipPosition : startLocalPosition;
        transform.localRotation = startLocalRotation;
        if (kickGO != null) kickGO.localRotation = kickStartLocalRotation;

        Camera cam = gameObject.activeInHierarchy ? GetMainCamera() : mainCam;
        if (cam != null && cam.gameObject.activeInHierarchy) cam.fieldOfView = 60f;
        Camera wCam = gameObject.activeInHierarchy ? GetWeaponCamera() : weaponCam;
        if (wCam != null && wCam.gameObject.activeInHierarchy) wCam.fieldOfView = 50f;
    }

    public virtual void Deselect()
    {
        MobileInputBridge.ZoomToggled = false;
        StopAllCoroutines();
        ResetWeaponState();
    }

    public virtual void Main() { }
}