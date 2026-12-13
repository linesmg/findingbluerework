using System.Collections;
using UnityEngine;

public class GrenadeScript : MonoBehaviour
{
    public float hitSpeed;
    public float drawSpeed = 1f;
    public GameObject weaponAnim;
    public string idleAnim = "Idle";
    public string DrawAnimation = "DrawAXE";
    public string grenadeThrow = "GrenadeThrow";
    public string grenadePull = "GrenadePull";
    public AudioClip soundDraw;

    [Header("Throw Timing")]
    public float throwAnimSpeed = 1.6f;
    [Range(0.05f, 0.95f)]
    public float throwReleasePoint = 0.5f;
    public float postThrowDelay = 0.05f;

    public float throwForce = 15f;
    public float powerIncreaseSpeed = 80f;

    public Rigidbody grenade;
    public Transform spawnPos;
    public Renderer grenadeRenderer;
    public Texture2D crosshair;
    public GUISkin mySkin;
    public bool selected;

    public SpriteText txt;
    private SaveTool stScript;
    public itemStatus item;

    private bool throwingGrenade;

    public bool NoLimits
    {
        get
        {
            try { return PreviewLabs.PlayerPrefs.GetInt("w5", 0) == 1; }
            catch { return false; }
        }
    }

    public virtual void Awake()
    {
        GameObject stObj = GameObject.Find("SaveTool");
        if (stObj != null) stScript = stObj.GetComponent<SaveTool>();

        GameObject itemObj = GameObject.Find("02ItemStatus");
        if (itemObj != null) item = itemObj.GetComponent<itemStatus>();
    }

    public virtual void Start()
    {
        if (weaponAnim != null)
        {
            Animation anim = weaponAnim.GetComponent<Animation>();
            if (anim != null)
            {
                if (!string.IsNullOrEmpty(idleAnim) && anim[idleAnim] != null)
                    anim[idleAnim].wrapMode = WrapMode.Loop;
                if (!string.IsNullOrEmpty(grenadeThrow) && anim[grenadeThrow] != null)
                    anim[grenadeThrow].wrapMode = WrapMode.Once;
                if (!string.IsNullOrEmpty(DrawAnimation) && anim[DrawAnimation] != null)
                    anim[DrawAnimation].wrapMode = WrapMode.Once;
            }
        }
    }

    public virtual void OnEnable()
    {
        ResetState();
    }

    public virtual void OnDisable()
    {
        ResetState();
    }

    private void ResetState()
    {
        StopAllCoroutines();
        selected = false;
        throwingGrenade = false;
        if (grenadeRenderer != null)
            grenadeRenderer.enabled = NoLimits || (item != null && item.a6 > 0);
    }

    public virtual void Update()
    {
        if (txt != null && item != null)
            txt.Text = NoLimits ? "inf" : item.a6.ToString();

        if (!selected || Time.timeScale <= 0f) return;

        bool hasAmmo = NoLimits || (item != null && item.a6 > 0);
        bool throwPressed = (MobileInputBridge.AllowMouseShoot && Input.GetMouseButtonDown(0))
                            || MobileInputBridge.FireDown;

        if (throwPressed && !throwingGrenade && hasAmmo)
        {
            StartCoroutine(ThrowGrenade(5f));
        }
    }

    public virtual IEnumerator ThrowGrenade(float power)
    {
        throwingGrenade = true;

        float speed = throwAnimSpeed > 0.05f ? throwAnimSpeed : 1.6f;
        float animDuration = GetClipDuration(grenadeThrow, speed, 0.45f);
        float releaseDelay = animDuration * Mathf.Clamp(throwReleasePoint, 0.05f, 0.95f);
        float restDelay = Mathf.Max(0.05f, animDuration - releaseDelay) + Mathf.Max(0f, postThrowDelay);

        PlayAnimClean(grenadeThrow, speed, WrapMode.Once);

        yield return new WaitForSeconds(releaseDelay);

        if (grenadeRenderer != null) grenadeRenderer.enabled = false;

        Camera cam = Camera.main;
        if (cam == null)
        {
#if UNITY_2023_1_OR_NEWER
            cam = FindFirstObjectByType<Camera>();
#else
            cam = FindObjectOfType<Camera>();
#endif
        }

        Transform fallbackOrigin = spawnPos != null ? spawnPos : transform;
        Vector3 startPos = cam != null
            ? cam.transform.position + cam.transform.forward * 0.6f + cam.transform.right * 0.12f
            : fallbackOrigin.position;
        Quaternion startRot = cam != null ? cam.transform.rotation : fallbackOrigin.rotation;

        if (grenade != null)
        {
            Rigidbody instantGrenade = Instantiate(grenade, startPos, startRot);
            Vector3 fwd = cam != null
                ? (cam.transform.forward + Vector3.up * 0.08f).normalized
                : (fallbackOrigin.forward + Vector3.up * 0.08f).normalized;
            instantGrenade.AddForce(fwd * 2.0f * throwForce, ForceMode.Impulse);

            Collider myCollider = transform.root.GetComponent<Collider>();
            Collider grenCol = instantGrenade.GetComponent<Collider>();
            if (myCollider != null && grenCol != null)
                Physics.IgnoreCollision(grenCol, myCollider);
        }

        if (!NoLimits && item != null)
            item.a6 = Mathf.Max(0, item.a6 - 1);

        yield return new WaitForSeconds(restDelay);

        throwingGrenade = false;
        StartCoroutine(DrawWeapon());
    }

    public virtual IEnumerator DrawWeapon()
    {
        selected = false;

        bool hasGrenade = NoLimits || (item != null && item.a6 > 0);
        if (grenadeRenderer != null)
            grenadeRenderer.enabled = hasGrenade;

        float soundVol = PlayerPrefs.GetFloat("SoundVolume", 1f);
        bool soundEnabled = soundVol > 0.01f && (stScript == null || stScript.soundOn != 0);
        if (soundEnabled)
        {
            AudioSource audioSrc = GetComponent<AudioSource>();
            if (audioSrc != null && soundDraw != null)
            {
                audioSrc.volume = soundVol;
                audioSrc.clip = soundDraw;
                audioSrc.Play();
            }
        }

        float dSpeed = drawSpeed > 0f ? drawSpeed : 1f;
        float drawDuration = Mathf.Clamp(GetClipDuration(DrawAnimation, dSpeed, 0.35f), 0.15f, 0.6f);
        PlayAnimClean(DrawAnimation, dSpeed, WrapMode.Once, true);

        yield return new WaitForSeconds(drawDuration);

        PlayAnimClean(idleAnim, 1f, WrapMode.Loop, true);
        selected = true;
    }

    public virtual void Deselect()
    {
        ResetState();
    }

    private float GetClipDuration(string clipName, float speed, float fallback)
    {
        if (weaponAnim == null || string.IsNullOrEmpty(clipName)) return fallback;
        Animation anim = weaponAnim.GetComponent<Animation>();
        if (anim == null || anim[clipName] == null || anim[clipName].clip == null) return fallback;
        return anim[clipName].clip.length / Mathf.Max(0.1f, speed);
    }

    private void PlayAnimClean(string clipName, float speed, WrapMode wrap = WrapMode.Once, bool crossFade = false)
    {
        if (weaponAnim == null || string.IsNullOrEmpty(clipName)) return;
        Animation anim = weaponAnim.GetComponent<Animation>();
        if (anim == null || anim[clipName] == null) return;

        anim[clipName].wrapMode = wrap;
        anim[clipName].speed = speed;
        if (crossFade)
        {
            anim.CrossFade(clipName, 0.1f);
        }
        else
        {
            anim.Stop();
            anim.Rewind(clipName);
            anim.Play(clipName, PlayMode.StopAll);
        }
    }

    public virtual void Main() { }
}