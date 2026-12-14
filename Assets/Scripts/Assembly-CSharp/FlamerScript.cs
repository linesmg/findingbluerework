using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FlamerScript : MonoBehaviour
{
    public AudioClip fireSound;
    public bool sprayOn;
    public GameObject sprayObj;
    public SprayScript sprayScript;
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
    public int pelletsPerShot;
    public int damage;
    public int bulletsPerMag;
    public int magazines;
    public float fireRate;
    public float reloadTime;
    public float drawTime;
    public float range;
    public float force;
    public float inacuracy;
    public Vector3 hipPosition;
    public Vector3 aimPosition;
    private bool aiming;
    private Vector3 curVect;
    public float aimSpeed;
    public float zoomSpeed;
    public int FOV;
    private int bulletsLeft;
    private int m_LastFrameShot;
    private float nextFireTime;
    private bool reloading;
    private bool draw;
    private GameObject weaponCamera;
    private GameObject mainCamera;
    private bool playing;
    [HideInInspector]
    public bool selected;
    public GUISkin mySkin;
    public Transform kickGO;
    public float kickUpside;
    public float kickSideways;
    public Texture2D crosshair;
    public SpriteText txt;
    private SaveTool stScript;
    public EZButtoncs mbt;

    [Header("Flame FX Placement (Relative to Main Camera)")]
    public Vector3 flameLocalPosition = new Vector3(0.18f, -0.20f, 0.95f);
    public Vector3 flameOffset = Vector3.zero;

    private float nextBurnTime;
    private GameObject runtimeFlameObj;
    private ParticleSystem runtimeFlamePS;
    private ParticleSystem.Particle[] particleBuffer = new ParticleSystem.Particle[450];
    private readonly Dictionary<int, float> nextBurnPerTarget = new Dictionary<int, float>();

    public bool NoLimits { get { return PreviewLabs.PlayerPrefs.GetInt("w6") == 1; } }
    private float SoundVolume => PlayerPrefs.GetFloat("SoundVolume", 1f);
    private bool SoundOn => SoundVolume > 0.01f && (stScript == null || stScript.soundOn != 0);

    public FlamerScript()
    {
        pelletsPerShot = 10;
        damage = 50;
        bulletsPerMag = 50;
        magazines = 5;
        fireRate = 0.1f;
        reloadTime = 3f;
        drawTime = 1.5f;
        range = 8.5f;
        force = 200f;
        inacuracy = 0.2f;
        aimSpeed = 0.25f;
        zoomSpeed = 0.5f;
        FOV = 40;
        m_LastFrameShot = -10;
        kickUpside = 0.5f;
        kickSideways = 0.5f;
    }

    public virtual void Awake()
    {
        GameObject stObj = GameObject.Find("SaveTool");
        if (stObj != null) stScript = stObj.GetComponent<SaveTool>();

        GameObject mbtObj = GameObject.Find("EZButtonController");
        if (mbtObj != null) mbt = mbtObj.GetComponent<EZButtoncs>();
    }

    public virtual void OnEnable()
    {
        StopAllCoroutines();
        draw = false;
        reloading = false;
        playing = false;
        selected = true;
        SetWeaponRenderersEnabled(true);
        StopFlame();
    }

    public virtual void OnDisable()
    {
        Deselect();
    }

    public virtual void OnDestroy()
    {
        if (runtimeFlameObj != null)
            Destroy(runtimeFlameObj);
    }

    public virtual void Start()
    {
        weaponCamera = GameObject.Find("Weapon Camera") ?? GameObject.Find("WeaponCamera");
        Camera cam = GetMainCamera();
        mainCamera = cam != null ? cam.gameObject : GameObject.Find("Main Camera");
        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;
        bulletsLeft = bulletsPerMag;
        aiming = false;
        EnsureRuntimeFlameParticles();
    }

    public virtual void Update()
    {
        if (!selected || Time.timeScale <= 0f)
        {
            if (sprayOn) StopFlame();
            return;
        }

        bool fireHeld = (MobileInputBridge.AllowMouseShoot && Input.GetMouseButton(0))
                        || (mbt != null && mbt.btactive)
                        || MobileInputBridge.FireHeld;

        if (fireHeld)
        {
            Fire();
        }
        else if (sprayOn)
        {
            StopFlame();
        }
    }

    public virtual void LateUpdate()
    {
        if (muzzleFlash != null)
        {
            if (m_LastFrameShot == Time.frameCount)
            {
                muzzleFlash.transform.localRotation = Quaternion.AngleAxis(UnityEngine.Random.value * 360f, Vector3.forward);
                muzzleFlash.enabled = true;
            }
            else
            {
                muzzleFlash.enabled = false;
            }
        }

        if (muzzleLight != null)
        {
            muzzleLight.enabled = (m_LastFrameShot == Time.frameCount);
        }
    }

    public virtual void Fire()
    {
        if (!sprayOn || (runtimeFlamePS != null && (!runtimeFlamePS.isPlaying || !runtimeFlamePS.emission.enabled)))
        {
            sprayOn = true;
            SetFlameActive(true);
        }

        ApplyFlameLocalTransform();
        UpdateLoopingFireAudio();

        if (Time.time >= nextBurnTime)
        {
            nextBurnTime = Time.time + 0.15f;
            BurnAtLiveParticles();
        }
    }

    private void BurnAtLiveParticles()
    {
        if (runtimeFlamePS == null) return;

        int count = runtimeFlamePS.GetParticles(particleBuffer);
        if (count <= 0) return;

        int burnMask = GetWorldFlameMask();
        int step = Mathf.Max(1, count / 25);

        for (int i = 0; i < count; i += step)
        {
            Vector3 pos = particleBuffer[i].position;
            Collider[] cols = Physics.OverlapSphere(pos, 0.45f, burnMask, QueryTriggerInteraction.Collide);
            for (int j = 0; j < cols.Length; j++)
            {
                Collider col = cols[j];
                if (col == null || col.transform.root == transform.root)
    continue;

                TryApplyBurnDamage(col.transform, col);
            }
        }
    }

    public void HandleParticleHit(GameObject other)
    {
        if (!selected || other == null) return;
       if (other.transform.root == transform.root) return;


        Collider col = other.GetComponent<Collider>();
        TryApplyBurnDamage(other.transform, col);
    }

    private void TryApplyBurnDamage(Transform hitTransform, Collider col)
    {
        if (hitTransform == null) return;

        int key = GetBurnTargetKey(hitTransform);
        if (nextBurnPerTarget.TryGetValue(key, out float allowedTime) && Time.time < allowedTime)
            return;

        if (nextBurnPerTarget.Count > 64)
            nextBurnPerTarget.Clear();

        nextBurnPerTarget[key] = Time.time + 0.15f;

        GameObject targetGo = col != null ? col.gameObject : hitTransform.gameObject;
        targetGo.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
    }

    private int GetWorldFlameMask()
    {
        int mask = ~0;
        int playerLayer = LayerMask.NameToLayer("Player");
        if (playerLayer > 0) mask &= ~(1 << playerLayer);
        int weaponLayer = LayerMask.NameToLayer("Weapon");
        if (weaponLayer > 0) mask &= ~(1 << weaponLayer);
        return mask;
    }

    private static int GetBurnTargetKey(Transform t)
    {
        Transform cur = t;
        Transform enemyRoot = null;
        int depth = 0;
        while (cur != null && depth++ < 6)
        {
            if (cur.CompareTag("Enemy")) enemyRoot = cur;
            cur = cur.parent;
        }
        return enemyRoot != null ? enemyRoot.GetInstanceID() : t.GetInstanceID();
    }

    private void StopFlame()
    {
        sprayOn = false;
        SetFlameActive(false);
        AudioSource src = GetComponent<AudioSource>();
        if (src != null)
        {
            if (src.isPlaying && src.loop) src.Stop();
            src.loop = false;
        }
    }

    private void UpdateLoopingFireAudio()
    {
        AudioSource src = GetComponent<AudioSource>();
        if (src == null) return;

        AudioClip clip = fireSound != null ? fireSound : soundFire;
        if (!SoundOn || clip == null)
        {
            if (src.isPlaying && src.loop) src.Stop();
            src.loop = false;
            return;
        }

        src.volume = SoundVolume;
        if (!src.isPlaying || src.clip != clip || !src.loop)
        {
            src.clip = clip;
            src.loop = true;
            src.Play();
        }
    }

    private void EnsureRuntimeFlameParticles()
    {
        Camera mCam = GetMainCamera();
        if (mCam == null) return;

        if (runtimeFlamePS == null)
        {
            Transform existing = mCam.transform.Find("RuntimeFlameFX");
            if (existing != null)
            {
                runtimeFlameObj = existing.gameObject;
                runtimeFlamePS = runtimeFlameObj.GetComponent<ParticleSystem>();
            }
        }

        if (runtimeFlamePS != null)
        {
            if (runtimeFlameObj.transform.parent != mCam.transform)
                runtimeFlameObj.transform.SetParent(mCam.transform, false);

            var existingCol = runtimeFlamePS.collision;
            existingCol.sendCollisionMessages = true;
            existingCol.collidesWith = GetWorldFlameMask();

            FlamerCollisionRelay existingRelay = runtimeFlameObj.GetComponent<FlamerCollisionRelay>();
            if (existingRelay == null) existingRelay = runtimeFlameObj.AddComponent<FlamerCollisionRelay>();
            existingRelay.owner = this;

            ApplyFlameLocalTransform();
            return;
        }

        runtimeFlameObj = new GameObject("RuntimeFlameFX");
        runtimeFlameObj.transform.SetParent(mCam.transform, false);
        runtimeFlameObj.layer = (mCam.cullingMask & 1) != 0 ? 0 : gameObject.layer;

        runtimeFlamePS = runtimeFlameObj.AddComponent<ParticleSystem>();
        runtimeFlamePS.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = runtimeFlamePS.main;
        main.duration = 1f;
        main.loop = true;
        main.playOnAwake = false;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.85f, 1.3f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(14f, 17f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.35f, 0.75f);
        main.gravityModifier = -0.04f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Local;
        main.maxParticles = 400;

        var emission = runtimeFlamePS.emission;
        emission.enabled = false;
        emission.rateOverTime = 100f;

        var shape = runtimeFlamePS.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 6f;
        shape.radius = 0.04f;

        var limitVel = runtimeFlamePS.limitVelocityOverLifetime;
        limitVel.enabled = true;
        limitVel.limit = new ParticleSystem.MinMaxCurve(22f);
        limitVel.dampen = 0f;
        limitVel.drag = new ParticleSystem.MinMaxCurve(1.4f);

        var collision = runtimeFlamePS.collision;
        collision.enabled = true;
        collision.type = ParticleSystemCollisionType.World;
        collision.mode = ParticleSystemCollisionMode.Collision3D;
        collision.dampen = 0.8f;
        collision.bounce = 0.05f;
        collision.lifetimeLoss = 0.02f;
        collision.radiusScale = 0.25f;
        collision.sendCollisionMessages = true;
        collision.collidesWith = GetWorldFlameMask();

        FlamerCollisionRelay relay = runtimeFlameObj.AddComponent<FlamerCollisionRelay>();
        relay.owner = this;

        var col = runtimeFlamePS.colorOverLifetime;
        col.enabled = true;
        Gradient grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(new Color(1f, 0.8f, 0.35f), 0f),
                new GradientColorKey(new Color(1f, 0.4f, 0.1f), 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, 0.12f),
                new GradientAlphaKey(0.6f, 0.6f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        col.color = grad;

        var size = runtimeFlamePS.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.35f, 1f, 1.35f));

        ParticleSystemRenderer psr = runtimeFlamePS.GetComponent<ParticleSystemRenderer>();
        if (psr != null)
        {
            Material mat = Resources.Load<Material>("FlamerFireMat");
            if (mat == null)
            {
                Shader sh = Shader.Find("Legacy Shaders/Particles/Additive");
                if (sh != null) mat = new Material(sh);
            }
            if (mat != null) psr.sharedMaterial = mat;
        }

        ApplyFlameLocalTransform();
    }

    private void ApplyFlameLocalTransform()
    {
        if (runtimeFlameObj == null) return;
        Vector3 localOrigin = flameLocalPosition + flameOffset;
        Vector3 localTarget = new Vector3(0f, -0.05f, 7.5f);
        runtimeFlameObj.transform.localPosition = localOrigin;
        runtimeFlameObj.transform.localRotation = Quaternion.LookRotation((localTarget - localOrigin).normalized);
        runtimeFlameObj.transform.localScale = Vector3.one;
    }

    private void SetFlameActive(bool active)
{
    {

NetworkPlayerSetup netSetup = GetComponentInParent<NetworkPlayerSetup>();
if (netSetup != null && netSetup.isLocalPlayer)
    netSetup.SetLocalFlamerActive(active);


        if (active)
        {
            EnsureRuntimeFlameParticles();
        }

        if (runtimeFlamePS != null)
        {
            var emission = runtimeFlamePS.emission;
            if (active)
            {
                if (!runtimeFlameObj.activeSelf) runtimeFlameObj.SetActive(true);
                Renderer r = runtimeFlamePS.GetComponent<Renderer>();
                if (r != null) r.enabled = true;
                emission.enabled = true;
                if (!runtimeFlamePS.isPlaying) runtimeFlamePS.Play(true);
                runtimeFlamePS.Emit(3);
            }
            else
            {
                emission.enabled = false;
            }
        }

        if (sprayScript == null)
            sprayScript = GetComponentInChildren<SprayScript>(true);

        if (sprayScript != null)
        {
            if (active && !sprayScript.gameObject.activeSelf)
                sprayScript.gameObject.SetActive(true);
            sprayScript.enabled = true;
            sprayScript.ToggleActive(active);
        }
    }
}

    public virtual void FireShotgun()
    {
        if (reloading || (bulletsLeft <= 0 && !NoLimits) || draw)
        {
            if (bulletsLeft == 0 && !NoLimits)
                StartCoroutine(OutOfAmmo());
            return;
        }

        if (!(Time.time - fireRate <= nextFireTime))
            nextFireTime = Time.time - Time.deltaTime;

        if (!(Time.time <= nextFireTime))
        {
            for (int i = 0; i < pelletsPerShot; i++)
                StartCoroutine(FireOneShot());

            if (!NoLimits)
                bulletsLeft--;

            nextFireTime = Time.time + fireRate;
        }
    }

    public virtual IEnumerator FireOneShot()
    {
        Camera cam = GetMainCamera();
        Vector3 spread = new Vector3(
            UnityEngine.Random.Range(-0.01f, 0.01f) * inacuracy,
            UnityEngine.Random.Range(-0.01f, 0.01f) * inacuracy,
            1f);
        Vector3 direction = cam != null
            ? cam.transform.TransformDirection(spread)
            : gameObject.transform.TransformDirection(spread);
        Vector3 position = cam != null ? cam.transform.position : transform.parent.position;

        RaycastHit hit;
        if (Physics.Raycast(position, direction, out hit, range, layerMask.value))
        {
            Vector3 contact = hit.point + hit.normal * 0.015f;
            Quaternion rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

            if (hit.rigidbody != null && hit.transform.tag != "Player")
                hit.rigidbody.AddForceAtPosition(force * direction, hit.point);

            string tag = hit.transform.tag;
            GameObject decal = null;
            if (tag == "Untagged") decal = untagged;
            else if (tag == "Concrete") decal = Concrete;
            else if (tag == "Wood") decal = Wood;
            else if (tag == "Metal") decal = Metal;
            else if (tag == "Dirt") decal = Dirt;

            if (decal != null)
            {
                GameObject hole = UnityEngine.Object.Instantiate(decal, contact, rotation);
                hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
                hole.transform.parent = hit.transform;
            }
            else if (tag == "canBeUsed")
            {
                hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
            }
            else if (tag == "Enemy")
            {
                hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
                yield return new WaitForSeconds(0.03f);
                if (Blood != null)
                    UnityEngine.Object.Instantiate(Blood, contact, rotation);
                if (Physics.Raycast(position, direction, out hit, range, layerMask.value) && hit.rigidbody != null)
                    hit.rigidbody.AddForceAtPosition(force * direction, hit.point);
            }
        }

        if (SoundOn && soundFire != null)
        {
            AudioSource src = GetComponent<AudioSource>();
            if (src != null)
            {
                src.volume = SoundVolume;
                src.PlayOneShot(soundFire);
            }
        }

        m_LastFrameShot = Time.frameCount;
    }

    public virtual IEnumerator OutOfAmmo()
    {
        if (NoLimits || reloading || playing) yield break;
        playing = true;
        if (SoundOn && soundEmpty != null && soundGO != null)
        {
            AudioSource src = soundGO.GetComponent<AudioSource>();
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
    }

    public virtual IEnumerator Reload()
    {
        if (NoLimits || reloading) yield break;
        reloading = true;
        if (magazines > 0 && bulletsLeft < bulletsPerMag)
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
            if (SoundOn && src != null && soundReload != null)
                src.PlayOneShot(soundReload, SoundVolume);

            yield return new WaitForSeconds(reloadTime);
            magazines--;
            bulletsLeft = bulletsPerMag;
        }
        reloading = false;
    }

    public virtual void KickBack()
    {
        if (kickGO == null) return;
        kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
    }

    public virtual IEnumerator DrawWeapon()
    {
        draw = true;
        selected = true;
        SetWeaponRenderersEnabled(true);
        StopFlame();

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

    public virtual void Deselect()
    {
        selected = false;
        if (mainCamera != null && mainCamera.activeInHierarchy)
        {
            Camera mCam = mainCamera.GetComponent<Camera>();
            if (mCam != null) mCam.fieldOfView = 60f;
        }
        if (weaponCamera != null && weaponCamera.activeInHierarchy)
        {
            Camera wCam = weaponCamera.GetComponent<Camera>();
            if (wCam != null) wCam.fieldOfView = 50f;
        }
        base.transform.localPosition = hipPosition;
        StopFlame();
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

    private Camera GetMainCamera()
    {
        if (mainCamera != null && mainCamera.activeInHierarchy)
        {
            Camera mc = mainCamera.GetComponent<Camera>();
            if (mc != null && mc.enabled) return mc;
        }
        if (!gameObject.activeInHierarchy) return mainCamera != null ? mainCamera.GetComponent<Camera>() : null;

        if (Camera.main != null && Camera.main.gameObject.activeInHierarchy && Camera.main.enabled)
        {
            mainCamera = Camera.main.gameObject;
            return Camera.main;
        }
        foreach (Camera c in FindObjectsOfType<Camera>())
        {
            if (c == null || !c.gameObject.activeInHierarchy || !c.enabled) continue;
            string n = c.name.ToLower();
            if (n.Contains("weapon") || n.Contains("ui") || n.Contains("canvas")) continue;
            mainCamera = c.gameObject;
            return c;
        }
        return null;
    }

    private Camera GetWeaponCamera()
    {
        if (weaponCamera != null && weaponCamera.activeInHierarchy)
        {
            Camera wc = weaponCamera.GetComponent<Camera>();
            if (wc != null) return wc;
        }
        if (!gameObject.activeInHierarchy) return weaponCamera != null ? weaponCamera.GetComponent<Camera>() : null;

        GameObject wObj = GameObject.Find("Weapon Camera") ?? GameObject.Find("WeaponCamera");
        if (wObj != null && wObj.activeInHierarchy)
        {
            weaponCamera = wObj;
            return wObj.GetComponent<Camera>();
        }
        return null;
    }

    public virtual void Main() { }
}

public class FlamerCollisionRelay : MonoBehaviour
{
    public FlamerScript owner;

    private void OnParticleCollision(GameObject other)
    {
        if (owner != null && other != null)
        {
            owner.HandleParticleHit(other);
        }
    }
}