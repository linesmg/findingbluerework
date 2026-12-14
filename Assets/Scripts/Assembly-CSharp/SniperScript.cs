﻿// SniperScript.cs
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SniperScript : MonoBehaviour
{
    public FireMode Mode = FireMode.semi;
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
    public int damage = 50;
    public int bulletsPerMag = 5;
    public int magazines = 5;
    public int reloadTime = 2;
    public float drawTime = 1f;
    public float fireRate = 0.1f;
    public float range = 1000f;
    public float force = 500f;
    private float baseInaccuracy;
    public float inaccuracyIncreaseOverTime = 0.01f;
    public float inaccuracyDecreaseOverTime = 0.5f;
    private float maximumInaccuracy;
    private float triggerTime = 0.05f;
    public float baseInaccuracyAIM = 0.005f;
    public float baseInaccuracyHIP = 1.5f;
    public float maxInaccuracyHIP = 5f;
    public float maxInaccuracyAIM = 1f;
    public Vector3 hipPosition;
    private Quaternion startLocalRotation;
    public Vector3 aimPosition;
    private bool aiming;
    private Vector3 curVect;
    public float aimSpeed = 0.25f;
    public float scopeTime;
    private bool inScope;
    public Texture scopeTexture;
    public float zoomSpeed = 0.5f;
    public int FOV = 22;
    public Transform kickGO;
    public float kickUpside = 0.5f;
    public float kickSideways = 0.5f;
    public GUISkin mySkin;
    private int m_LastFrameShot = -1;
    private float nextFireTime;
    private bool reloading;
    private bool draw;
    private GameObject weaponCamera;
    private GameObject mainCamera;
    private Camera mainCam;
    private Camera weaponCam;
    private GameObject player;
    [HideInInspector] public bool selected;
    private bool isFiring;
    private bool playing;
    public Texture2D crosshairFirstModeHorizontal;
    public Texture2D crosshairFirstModeVertical;
    private float adjustMaxCroshairSize = 6f;
    public SimpleSprite sniperscope;
    public SpriteText txt;
    private SaveTool stScript;
    public itemStatus item;
    public EZButtoncs mbt;
    public int bulletsLeft;
    [HideInInspector] public int weaponSlot = -1;
    private bool runButtonMissing;
    private bool reloadAxisMissing;

    private Quaternion kickStartLocalRotation = Quaternion.identity;
    private Vector3 kickRotationOffset = Vector3.zero;
    private Vector3 kickRotationVelocity = Vector3.zero;

    public int CurrentAmmo => item != null ? item.a4 : bulletsLeft;
    public bool NoLimits
    {
        get
        {
            if (Mirror.NetworkClient.active) return true;
            try { return PreviewLabs.PlayerPrefs.GetInt("w3", 0) == 1; }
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

    public void SetWeaponSlot(int slot) { weaponSlot = slot; }

    private Camera GetMainCamera()
    {
        if (mainCam != null && mainCam.gameObject.activeInHierarchy && mainCam.enabled)
            return mainCam;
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
        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();
        GameObject itemObj = GameObject.Find("02ItemStatus");
        if (itemObj != null) item = itemObj.GetComponent<itemStatus>();

        startLocalRotation = transform.localRotation;
        kickStartLocalRotation = kickGO != null ? kickGO.localRotation : Quaternion.identity;
    }

    public virtual void OnEnable()
    {
        StopAllCoroutines();
        ResetWeaponState();
        selected = true;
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
        isFiring = false;
        aiming = false;
        inScope = false;
        nextFireTime = 0f;
        triggerTime = baseInaccuracyHIP;
        curVect = Vector3.zero;
        kickRotationOffset = Vector3.zero;
        kickRotationVelocity = Vector3.zero;

        if (sniperscope != null) sniperscope.Hide(true);
        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;
        if (!Application.isPlaying) return;

        if (hipPosition != Vector3.zero) transform.localPosition = hipPosition;
        transform.localRotation = startLocalRotation;
        if (kickGO != null) kickGO.localRotation = kickStartLocalRotation;

        ShowRenderers(true);
        if (gameObject.activeInHierarchy)
            ResetAnimationToIdle();
        RestoreCameraFov();
    }

    private void ShowRenderers(bool visible)
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in renderers)
        {
            if (r == null || r == muzzleFlash || r.name.ToLower().Contains("muzzle")) continue;
            r.enabled = visible;
        }
    }

    private void ResetAnimationToIdle()
    {
        if (!gameObject.activeInHierarchy || weaponAnim == null) return;
        Animation anim = weaponAnim.GetComponent<Animation>();
        if (anim == null)
        {
            Animator animator = weaponAnim.GetComponentInChildren<Animator>(true);
            if (animator != null && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null)
            {
                animator.Rebind();
                animator.Update(0f);
            }
            return;
        }
        anim.Stop();
        AnimationState idle = FindState(anim, "Idle") ?? FindState(anim, "Draw");
        if (idle != null)
        {
            idle.time = 0f;
            idle.speed = 1f;
            idle.weight = 1f;
            anim.Play(idle.name);
        }
        else anim.Rewind();
        anim.Sample();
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
        player = GameObject.Find("Player");
        if (weaponCamera != null) weaponCam = weaponCamera.GetComponent<Camera>();
        if (mainCamera != null) mainCam = mainCamera.GetComponent<Camera>();
        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;
        aiming = false;
        bulletsLeft = CurrentAmmo;
    }

    public virtual void Update()
    {
        if (!Application.isPlaying) return;
        bulletsLeft = CurrentAmmo;
        if (txt != null) txt.Text = NoLimits ? "inf" : bulletsLeft.ToString();
        if (!selected || Time.timeScale <= 0f) return;

        bool allowMouse = MobileInputBridge.AllowMouseShoot;
        bool fireDown = (allowMouse && Input.GetMouseButtonDown(0)) || MobileInputBridge.FireDown;
        bool fireHeld = (allowMouse && Input.GetMouseButton(0)) || MobileInputBridge.FireHeld;

        if (Mode == FireMode.semi && fireDown) { fireSniper(); if (CurrentAmmo > 0 || NoLimits) isFiring = true; }
        if (Mode == FireMode.auto && fireHeld) { fireSniper(); if (CurrentAmmo > 0 || NoLimits) isFiring = true; }

        if (IsReloadPressed() && !reloading && !draw && !NoLimits && item != null && magazines > 0 && item.a4 < bulletsPerMag)
            StartCoroutine(Reload());

        bool isRunning = IsRunPressed();
        bool wantsAim = ((allowMouse && Input.GetMouseButton(1)) || MobileInputBridge.ZoomToggled) && !isRunning && !reloading && !draw;

        if (wantsAim)
        {
            if (!aiming) { aiming = true; curVect = aimPosition - transform.localPosition; scopeTime = Time.time + aimSpeed; }
            if (transform.localPosition != aimPosition)
            {
                float step = curVect.magnitude / Mathf.Max(0.01f, aimSpeed) * Time.deltaTime;
                if (Vector3.Distance(transform.localPosition, aimPosition) < step) transform.localPosition = aimPosition;
                else transform.localPosition += curVect / Mathf.Max(0.01f, aimSpeed) * Time.deltaTime;
            }
            if (Time.time >= scopeTime && !inScope) { inScope = true; ShowRenderers(false); }
        }
        else
        {
            if (aiming) { aiming = false; inScope = false; curVect = hipPosition - transform.localPosition; ShowRenderers(true); }
            float step = curVect.magnitude / Mathf.Max(0.01f, aimSpeed) * Time.deltaTime;
            if (Vector3.Distance(transform.localPosition, hipPosition) < step) transform.localPosition = hipPosition;
            else transform.localPosition += curVect / Mathf.Max(0.01f, aimSpeed) * Time.deltaTime;
        }

        Camera cam = GetMainCamera();
        Camera wCam = GetWeaponCamera();
        if (inScope)
        {
            if (sniperscope != null) sniperscope.Hide(false);
            maximumInaccuracy = maxInaccuracyAIM;
            baseInaccuracy = baseInaccuracyAIM;
            if (cam != null) { cam.fieldOfView -= FOV * Time.deltaTime / Mathf.Max(0.01f, zoomSpeed); if (cam.fieldOfView < FOV) cam.fieldOfView = FOV; }
            if (wCam != null) { wCam.fieldOfView -= 40f * Time.deltaTime / Mathf.Max(0.01f, zoomSpeed); if (wCam.fieldOfView < 40f) wCam.fieldOfView = 40f; }
        }
        else
        {
            if (sniperscope != null) sniperscope.Hide(true);
            maximumInaccuracy = maxInaccuracyHIP;
            baseInaccuracy = baseInaccuracyHIP;
            if (cam != null) { cam.fieldOfView += 60f * Time.deltaTime / 0.2f; if (cam.fieldOfView > 60f) cam.fieldOfView = 60f; }
            if (wCam != null) { wCam.fieldOfView += 50f * Time.deltaTime / 0.2f; if (wCam.fieldOfView > 50f) wCam.fieldOfView = 50f; }
        }

        if (player != null)
        {
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null && rb.velocity.magnitude > 3f) triggerTime += inaccuracyDecreaseOverTime;
        }
        if (isFiring) triggerTime += inaccuracyIncreaseOverTime;
        else if (player != null)
        {
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null && rb.velocity.magnitude < 3f) triggerTime -= inaccuracyDecreaseOverTime;
        }

        if (triggerTime > maximumInaccuracy) triggerTime = maximumInaccuracy;
        if (triggerTime < baseInaccuracy) triggerTime = baseInaccuracy;
        if (nextFireTime > Time.time) isFiring = false;
    }

    private bool IsRunPressed()
    {
        if (runButtonMissing) return false;
        try { return Input.GetButton("Run"); }
        catch { runButtonMissing = true; return false; }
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

    public virtual void OnGUI() { }

    public virtual void fireSniper()
    {
        if (item == null || draw) return;
        if (!NoLimits && (reloading || item.a4 <= 0))
        {
            if (item.a4 <= 0) StartCoroutine(OutOfAmmo());
            return;
        }

        float rate = Mathf.Max(0.02f, fireRate);
        if (!(Time.time - rate <= nextFireTime)) nextFireTime = Time.time - Time.deltaTime;
        int guard = 0;
        while (nextFireTime < Time.time && guard++ < 8)
        {
            if (!NoLimits && item.a4 <= 0) break;
            StartCoroutine(fireOneBullet());
            nextFireTime = Time.time + rate;
        }
    }

    public virtual IEnumerator fireOneBullet()
    {
        if (draw)
        {
            if (item != null && item.a4 <= 0 && !NoLimits) StartCoroutine(OutOfAmmo());
            yield break;
        }

        Camera cam = GetMainCamera();
        if (cam == null) yield break;

        Transform muzzle = GetMuzzleTransform();
        Vector3 barrelPos = muzzle != null
            ? muzzle.position
            : cam.transform.position + cam.transform.right * 0.16f - cam.transform.up * 0.14f + cam.transform.forward * 0.45f;

        float spreadMultiplier = GetSpreadMultiplier();
        float spreadAmt = (spreadMultiplier <= 0.2f) ? 0f : (0.022f * spreadMultiplier);
        Vector3 spread = new Vector3(
            UnityEngine.Random.Range(-spreadAmt, spreadAmt),
            UnityEngine.Random.Range(-spreadAmt, spreadAmt), 0f);

        Vector3 dirFromBarrel = (cam.transform.forward + cam.transform.right * spread.x + cam.transform.up * spread.y).normalized;
        Vector3 rayOrigin = cam.transform.position + cam.transform.forward * 0.35f;

        Vector3 contact = Vector3.zero;
        Quaternion rotation = Quaternion.identity;
        bool enemyHit = false;

        RaycastHit hit;
        int mask = Mirror.NetworkClient.active ? (layerMask.value | (1 << 0) | (1 << LayerMask.NameToLayer("Player"))) : layerMask.value;
bool hitSolid = Physics.Raycast(rayOrigin, dirFromBarrel, out hit, range, mask, QueryTriggerInteraction.Ignore);
        float maxDist = hitSolid ? hit.distance + 0.05f : range;

        HashSet<Transform> damagedRoots = new HashSet<Transform>();

        if (hitSolid)
        {
            contact = hit.point + hit.normal * 0.015f;
            rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

            if (hit.rigidbody != null && hit.transform.tag != "Player")
                hit.rigidbody.AddForceAtPosition(Mathf.Min(force, 850f) * dirFromBarrel, hit.point);

            if (hit.collider != null && (hit.transform.tag != "Player" || hit.transform.root != transform.root))
{
    damagedRoots.Add(hit.transform.root);
    hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
    if (hit.transform.tag == "Player") enemyHit = true;
}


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
                hole.transform.parent = hit.transform;
            }
            else if (tag == "Enemy")
            {
                enemyHit = true;
            }
        }

        int fxLayer = LayerMask.NameToLayer("TransparentFX");
        if (fxLayer >= 0)
        {
            RaycastHit[] allHits = Physics.SphereCastAll(
                rayOrigin, 0.25f, dirFromBarrel, maxDist, 1 << fxLayer, QueryTriggerInteraction.Collide);

            for (int i = 0; i < allHits.Length; i++)
            {
                Collider col = allHits[i].collider;
                if (col == null) continue;
                Transform root = col.transform.root;
                if (root == transform.root || col.transform.tag == "Player") continue;
                if (damagedRoots.Add(root))
                    col.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
            }
        }

        Vector3 endPoint = hitSolid ? hit.point : barrelPos + dirFromBarrel * range;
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
    if (hitSolid)
    {
        bool isLiving = hit.transform.CompareTag("Enemy") || hit.transform.CompareTag("Player") || hit.collider.GetComponentInParent<NetworkPlayerSetup>() != null;
        hitType = isLiving ? 2 : 1;
    }
    netSetup.CmdNotifyGunShot(rayOrigin + dirFromBarrel * 0.5f, endPoint, hit.normal, hitType);
}


        if (SoundOn) PlayAudioClip(soundFire, transform.position, 0.7f * SoundVolume);
        m_LastFrameShot = Time.frameCount;
        PlayWeaponAnimation("sniperFire", true);

        if (item != null && !NoLimits)
        {
            item.a4 = Mathf.Max(0, item.a4 - 1);
            bulletsLeft = item.a4;
        }
        KickBack();

        if (enemyHit && Blood != null)
        {
            yield return new WaitForSeconds(0.02f);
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
        if (aiming || inScope) return 0.15f;
        return 1f;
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
        if (magazines > 0 && item.a4 < bulletsPerMag) yield return Reload();
    }

    public virtual IEnumerator Reload()
    {
        if (NoLimits || reloading || item == null) yield break;
        reloading = true;
        if (magazines > 0 && item.a4 < bulletsPerMag)
        {
            PlayWeaponAnimation("Reload", true, 1f, true);
            AudioSource a = GetComponent<AudioSource>();
            if (a != null && soundReload != null && SoundOn) a.PlayOneShot(soundReload, SoundVolume);
            yield return new WaitForSeconds(Mathf.Max(0.01f, reloadTime));
            magazines--;
            item.a4 = bulletsPerMag;
            bulletsLeft = item.a4;
        }
        reloading = false;
    }

    public virtual IEnumerator DrawWeapon()
    {
        draw = true;
        selected = false;
        ShowRenderers(true);
        if (SoundOn)
        {
            AudioSource a = GetComponent<AudioSource>();
            if (a != null && soundDraw != null)
            {
                a.volume = SoundVolume;
                a.clip = soundDraw;
                a.Play();
            }
        }
        PlayWeaponAnimation("Draw", true);
        yield return new WaitForSeconds(Mathf.Max(0.01f, drawTime));
        draw = false;
        reloading = false;
        selected = true;
    }

    public virtual void Deselect()
    {
        MobileInputBridge.ZoomToggled = false;
        ResetWeaponState();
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
        if (weaponAnim == null) return;
        Animation anim = weaponAnim.GetComponent<Animation>();
        if (anim == null)
        {
            Animator animator = weaponAnim.GetComponentInChildren<Animator>(true);
            if (animator != null && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null)
            {
                animator.Rebind();
                animator.Update(0f);
                animator.Play(clipName, 0, 0f);
            }
            return;
        }

        AnimationState state = FindState(anim, clipName);
        if (state == null && clipName == "sniperFire") state = FindState(anim, "Fire");
        if (state == null && clipName == "Fire") state = FindState(anim, "sniperFire");
        if (state == null && anim.clip != null) state = anim[anim.clip.name];
        if (state == null) return;

        state.speed = speed;
        if (rewind && !crossFade) anim.Rewind(state.name);
        if (crossFade) anim.CrossFade(state.name);
        else anim.Play(state.name);
    }

    public virtual void Main() { }
}