// ============================================================
// SniperScript.cs — Finding Blue Remaster (Unity 2022.3 LTS)
// ============================================================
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
    public int FOV = 40;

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
    public EZButtoncs mbt; // совместимость, логикой не используется

    public int bulletsLeft;
    [HideInInspector] public int weaponSlot = -1;
    private bool runButtonMissing;

    // --- Реальные патроны снайперки: item.a4 ---
    public int CurrentAmmo { get { return item != null ? item.a4 : bulletsLeft; } }

    public bool NoLimits
    {
        get
        {
            if (item == null) return false;
            int idx = weaponSlot - 1;
            if (idx < 0 || idx > 9) idx = 3;
            switch (idx)
            {
                case 0: return item.weapon0 == 1;
                case 1: return item.weapon1 == 1;
                case 2: return item.weapon2 == 1;
                case 3: return item.weapon3 == 1;
                case 4: return item.weapon4 == 1;
                case 5: return item.weapon5 == 1;
                case 6: return item.weapon6 == 1;
                case 7: return item.weapon7 == 1;
                case 8: return item.weapon8 == 1;
                case 9: return item.weapon9 == 1;
                default: return false;
            }
        }
    }

    private bool SoundOn { get { return stScript == null || stScript.soundOn == 0; } }

    public void SetWeaponSlot(int slot) { weaponSlot = slot; }

    public virtual void Awake()
    {
        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();
        GameObject itemObj = GameObject.Find("02ItemStatus");
        if (itemObj != null) item = itemObj.GetComponent<itemStatus>();
        startLocalRotation = transform.localRotation;
    }

    public virtual void OnEnable()
    {
        StopAllCoroutines();
        ResetWeaponState();
    }

    public virtual void OnDisable()
    {
        StopAllCoroutines();
        ResetWeaponState();
    }

    // Сброс флагов + поза/анимация, чтобы ствол не замирал при быстром свапе
    public virtual void ResetWeaponState()
    {
        StopAllCoroutines();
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

        if (sniperscope != null) sniperscope.Hide(true);
        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;

        if (!Application.isPlaying) return;

        transform.localPosition = hipPosition;
        transform.localRotation = startLocalRotation;
        if (kickGO != null) kickGO.localRotation = startLocalRotation;

        ShowRenderers(true);
        ResetAnimationToIdle();
        RestoreCameraFov();
    }

    private void ShowRenderers(bool visible)
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in renderers)
        {
            if (r == null) continue;
            if (r.name == "muzzle_flash") continue;
            r.enabled = visible;
        }
    }

    private void ResetAnimationToIdle()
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
            }
            return;
        }

        anim.Stop();
        AnimationState idle = FindState(anim, "Idle");
        if (idle == null) idle = FindState(anim, "Draw");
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
        if (mainCam == null && mainCamera != null) mainCam = mainCamera.GetComponent<Camera>();
        if (weaponCam == null && weaponCamera != null) weaponCam = weaponCamera.GetComponent<Camera>();
        if (mainCam != null) mainCam.fieldOfView = 60f;
        if (weaponCam != null) weaponCam.fieldOfView = 50f;
    }

    public virtual void Start()
    {
        weaponCamera = GameObject.FindWithTag("WeaponCamera");
        mainCamera = GameObject.FindWithTag("MainCamera");
        player = GameObject.FindWithTag("Player");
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
        if (txt != null) txt.Text = bulletsLeft.ToString();

        if (!selected) return;

        if (Mode == FireMode.semi && Input.GetMouseButtonDown(0))
        {
            fireSniper();
            if (CurrentAmmo > 0 || NoLimits) isFiring = true;
        }
        if (Mode == FireMode.auto && Input.GetMouseButton(0))
        {
            fireSniper();
            if (CurrentAmmo > 0 || NoLimits) isFiring = true;
        }

        bool isRunning = IsRunPressed();
        bool wantsAim = Input.GetMouseButton(1) && !isRunning && !reloading && !draw;

        if (wantsAim)
        {
            if (!aiming)
            {
                aiming = true;
                curVect = aimPosition - transform.localPosition;
                scopeTime = Time.time + aimSpeed;
            }
            if (transform.localPosition != aimPosition)
            {
                float step = curVect.magnitude / Mathf.Max(0.01f, aimSpeed) * Time.deltaTime;
                if (Vector3.Distance(transform.localPosition, aimPosition) < step)
                    transform.localPosition = aimPosition;
                else
                    transform.localPosition += curVect / Mathf.Max(0.01f, aimSpeed) * Time.deltaTime;
            }
            if (Time.time >= scopeTime && !inScope)
            {
                inScope = true;
                ShowRenderers(false);
            }
        }
        else
        {
            if (aiming)
            {
                aiming = false;
                inScope = false;
                curVect = hipPosition - transform.localPosition;
                ShowRenderers(true);
            }
            float step = curVect.magnitude / Mathf.Max(0.01f, aimSpeed) * Time.deltaTime;
            if (Vector3.Distance(transform.localPosition, hipPosition) < step)
                transform.localPosition = hipPosition;
            else
                transform.localPosition += curVect / Mathf.Max(0.01f, aimSpeed) * Time.deltaTime;
        }

        if (mainCam == null && mainCamera != null) mainCam = mainCamera.GetComponent<Camera>();
        if (weaponCam == null && weaponCamera != null) weaponCam = weaponCamera.GetComponent<Camera>();

        if (inScope)
        {
            if (sniperscope != null) sniperscope.Hide(false);
            maximumInaccuracy = maxInaccuracyAIM;
            baseInaccuracy = baseInaccuracyAIM;
            if (mainCam != null)
            {
                mainCam.fieldOfView -= FOV * Time.deltaTime / Mathf.Max(0.01f, zoomSpeed);
                if (mainCam.fieldOfView < FOV) mainCam.fieldOfView = FOV;
            }
            if (weaponCam != null)
            {
                weaponCam.fieldOfView -= 40f * Time.deltaTime / Mathf.Max(0.01f, zoomSpeed);
                if (weaponCam.fieldOfView < 40f) weaponCam.fieldOfView = 40f;
            }
        }
        else
        {
            if (sniperscope != null) sniperscope.Hide(true);
            maximumInaccuracy = maxInaccuracyHIP;
            baseInaccuracy = baseInaccuracyHIP;
            if (mainCam != null)
            {
                mainCam.fieldOfView += 60f * Time.deltaTime / 0.2f;
                if (mainCam.fieldOfView > 60f) mainCam.fieldOfView = 60f;
            }
            if (weaponCam != null)
            {
                weaponCam.fieldOfView += 50f * Time.deltaTime / 0.2f;
                if (weaponCam.fieldOfView > 50f) weaponCam.fieldOfView = 50f;
            }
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

    // Прицел и курсор — CombatCanvas / GameHUDController
    public virtual void OnGUI() { }

    public virtual void fireSniper()
    {
        if (item == null) return;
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
            StartCoroutine(fireOneBullet());
            nextFireTime = Time.time + rate;
        }
    }

    public virtual IEnumerator fireOneBullet()
    {
        if (nextFireTime > Time.time || draw)
        {
            if (item != null && item.a4 <= 0 && !NoLimits) StartCoroutine(OutOfAmmo());
            yield break;
        }

        Transform aimSource = mainCamera != null ? mainCamera.transform : transform;
        Vector3 direction = aimSource.TransformDirection(new Vector3(
            UnityEngine.Random.Range(-0.05f, 0.05f) * triggerTime / 3f,
            UnityEngine.Random.Range(-0.05f, 0.05f) * triggerTime / 3f,
            1f));

        Vector3 position = transform.parent != null ? transform.parent.position : transform.position;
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

            if (decal != null)
            {
                GameObject hole = UnityEngine.Object.Instantiate(decal, contact, rotation);
                if (hit.collider != null)
                    hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
                hole.transform.parent = hit.transform;
            }
            else if (tag == "canBeUsed")
            {
                if (hit.collider != null)
                    hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
            }
            else if (tag == "Enemy")
            {
                if (hit.collider != null)
                    hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
                enemyHit = true;
            }
        }

        if (enemyHit)
        {
            yield return new WaitForSeconds(0.02f);
            if (Blood != null) UnityEngine.Object.Instantiate(Blood, contact, rotation);
            RaycastHit hit2;
            if (Physics.Raycast(position, direction, out hit2, range, layerMask.value) && hit2.rigidbody != null)
                hit2.rigidbody.AddForceAtPosition(force * direction, hit2.point);
        }

        if (SoundOn) PlayAudioClip(soundFire, transform.position, 0.7f);
        m_LastFrameShot = Time.frameCount;
        PlayWeaponAnimation("sniperFire", true);

        if (item != null && !NoLimits)
        {
            item.a4 = Mathf.Max(0, item.a4 - 1);
            bulletsLeft = item.a4;
        }

        KickBack();
    }

    public virtual IEnumerator OutOfAmmo()
    {
        if (reloading || playing) yield break;

        playing = true;
        yield return new WaitForSeconds(0.2f);
        if (SoundOn) PlayAudioClip(soundEmpty, transform.position, 0.7f);
        PlayWeaponAnimation("Fire", true, 2f);
        yield return new WaitForSeconds(0.2f);
        playing = false;

        if (item == null || NoLimits) yield break;
        if (magazines > 0 && item.a4 < bulletsPerMag) yield return Reload();
    }

    public virtual IEnumerator Reload()
    {
        if (reloading || item == null) yield break;

        reloading = true;
        if (magazines > 0 && item.a4 < bulletsPerMag)
        {
            PlayWeaponAnimation("Reload", true, 1f, true);
            AudioSource a = GetComponent<AudioSource>();
            if (a != null && soundReload != null) a.PlayOneShot(soundReload);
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
        ResetWeaponState();
    }

    public virtual void KickBack()
    {
        if (kickGO != null)
            kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles -
                new Vector3(kickUpside, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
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