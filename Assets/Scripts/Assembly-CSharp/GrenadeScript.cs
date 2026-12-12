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

    public float throwForce = 15f;
    public float powerIncreaseSpeed = 80f;
    private float powerBarFullWidth = 100f;
    private float thePower;
    private bool increasing;
    private bool throwingGrenade;

    public Rigidbody grenade;
    public Transform spawnPos;
    public Renderer grenadeRenderer;
    public Texture2D crosshair;
    public GUISkin mySkin;
    public bool selected;

    public SpriteText txt;
    private SaveTool stScript;
    public itemStatus item;
    public EZButtoncs mbt;

    public bool NoLimits => PreviewLabs.PlayerPrefs.GetInt("w4") == 1;

    public virtual void Awake()
    {
        GameObject stObj = GameObject.Find("SaveTool");
        if (stObj != null) stScript = stObj.GetComponent<SaveTool>();

        GameObject itemObj = GameObject.Find("02ItemStatus");
        if (itemObj != null) item = itemObj.GetComponent<itemStatus>();

        GameObject mbtObj = GameObject.Find("EZButtonController");
        if (mbtObj != null) mbt = mbtObj.GetComponent<EZButtoncs>();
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
        increasing = false;
        throwingGrenade = false;
        thePower = 0f;
        if (grenadeRenderer != null)
            grenadeRenderer.enabled = NoLimits || (item != null && item.a6 > 0);
    }

    public virtual void Update()
    {
        if (txt != null && item != null)
            txt.Text = NoLimits ? "inf" : item.a6.ToString();

        if (!selected || Time.timeScale <= 0f) return;

        bool hasAmmo = NoLimits || (item != null && item.a6 > 0);
        if (Input.GetMouseButtonDown(0) && !throwingGrenade && hasAmmo)
        {
            StartCoroutine(ThrowGrenade(5f));
        }
    }

    public virtual IEnumerator ThrowGrenade(float power)
    {
        throwingGrenade = true;
        PlayAnimClean(grenadeThrow, 1f);

        yield return new WaitForSeconds(0.22f);

        if (grenadeRenderer != null) grenadeRenderer.enabled = false;

        Camera cam = Camera.main != null ? Camera.main : FindObjectOfType<Camera>();
        Vector3 startPos = cam != null
            ? cam.transform.position + cam.transform.forward * 0.6f + cam.transform.right * 0.12f
            : spawnPos.position;
        Quaternion startRot = cam != null ? cam.transform.rotation : spawnPos.rotation;

        if (grenade != null)
        {
            Rigidbody instantGrenade = Instantiate(grenade, startPos, startRot);
            Vector3 fwd = cam != null
                ? (cam.transform.forward + Vector3.up * 0.08f).normalized
                : (spawnPos.forward + Vector3.up * 0.08f).normalized;
            instantGrenade.AddForce(fwd * 2.0f * throwForce, ForceMode.Impulse);

            Collider myCollider = transform.root.GetComponent<Collider>();
            Collider grenCol = instantGrenade.GetComponent<Collider>();
            if (myCollider != null && grenCol != null)
                Physics.IgnoreCollision(grenCol, myCollider);
        }

        if (!NoLimits && item != null)
            item.a6 = Mathf.Max(0, item.a6 - 1);

        yield return new WaitForSeconds(0.95f);

        throwingGrenade = false;
        StartCoroutine(DrawWeapon());
    }

    public virtual IEnumerator DrawWeapon()
    {
        thePower = 0f;
        increasing = false;
        selected = false;

        bool hasGrenade = NoLimits || (item != null && item.a6 > 0) || (item != null && item.weapon5 == 1);
        if (grenadeRenderer != null)
            grenadeRenderer.enabled = hasGrenade;

        if (stScript == null || stScript.soundOn == 0)
        {
            AudioSource audio = GetComponent<AudioSource>();
            if (audio != null && soundDraw != null)
            {
                audio.clip = soundDraw;
                audio.Play();
            }
        }

        PlayAnimClean(DrawAnimation, drawSpeed > 0f ? drawSpeed : 1f);
        yield return new WaitForSeconds(0.6f);

        PlayAnimClean(idleAnim, 1f);
        selected = true;
    }

    public virtual void Deselect()
    {
        ResetState();
    }

    private void PlayAnimClean(string clipName, float speed)
    {
        if (weaponAnim == null || string.IsNullOrEmpty(clipName)) return;
        Animation anim = weaponAnim.GetComponent<Animation>();
        if (anim == null || anim[clipName] == null) return;
        anim.Stop();
        anim[clipName].speed = speed;
        anim.Rewind(clipName);
        anim.Play(clipName, PlayMode.StopAll);
    }

    public virtual void Main() { }
}
