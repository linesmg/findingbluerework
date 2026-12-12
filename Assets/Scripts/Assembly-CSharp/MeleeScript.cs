using System.Collections;
using UnityEngine;

public class MeleeScript : MonoBehaviour
{
    public float hitSpeed = 0.5f;
    public float drawSpeed = 1f;
    public GameObject weaponAnim;
    public string idleAnim = "Idle";
    public float meleeAttackRange = 3f;
    public float meleeDamage = 300f;
    public AudioClip meleeSlash;
    public GameObject meleeHitUntagged;
    public GameObject meleeHitEnemy;
    public GameObject meleeHitWood;
    private bool inAttack;
    public string axeHit = "HitAnim";
    public string DrawAnimation = "DrawAXE";
    public AudioClip soundDraw;
    public AudioClip soundAxeSlash;
    public Texture2D crosshair;
    public GUISkin mySkin;
    public float force = 400f;
    public bool selected;
    public LayerMask layerMask;
    public SaveTool stScript;

    public virtual void Awake()
    {
        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();
    }

    public virtual void Start()
    {
        if (weaponAnim != null)
        {
            Animation anim = weaponAnim.GetComponent<Animation>();
            if (anim != null)
            {
                anim.wrapMode = WrapMode.Loop;
                if (anim[axeHit] != null)
                {
                    anim[axeHit].wrapMode = WrapMode.Once;
                    anim[axeHit].layer = 1;
                }
            }
        }
        inAttack = false;
    }

    public virtual void Update()
    {
        if (Time.timeScale <= 0f || !selected) return;

        bool attackPressed = (MobileInputBridge.AllowMouseShoot && Input.GetMouseButtonDown(0))
                             || MobileInputBridge.FireDown
                             || MobileInputBridge.FireHeld;

        if (attackPressed && !inAttack)
        {
            StartCoroutine(MeleeAttack());
        }

        if (!inAttack && weaponAnim != null)
        {
            Animation anim = weaponAnim.GetComponent<Animation>();
            if (anim != null && anim[idleAnim] != null)
                anim.CrossFade(idleAnim);
        }
    }

    public virtual void OnGUI() { }

    public virtual IEnumerator MeleeAttack()
    {
        if (inAttack) yield break;
        inAttack = true;

        if (!string.IsNullOrEmpty(axeHit) && weaponAnim != null)
        {
            Animation anim = weaponAnim.GetComponent<Animation>();
            if (anim != null && anim[axeHit] != null)
            {
                anim[axeHit].speed = anim[axeHit].clip.length / Mathf.Max(0.05f, hitSpeed);
                anim.Rewind(axeHit);
                anim.Play(axeHit);
            }
        }

        yield return new WaitForSeconds(0.1f);

        if (stScript == null || stScript.soundOn == 0)
        {
            AudioSource audio = GetComponent<AudioSource>();
            if (audio != null && soundAxeSlash != null)
            {
                audio.clip = soundAxeSlash;
                audio.Play();
            }
        }

        yield return new WaitForSeconds(0.1f);
        StartCoroutine(MeleeAttackHit());
    }

    public virtual IEnumerator MeleeAttackHit()
    {
        Camera cam = Camera.main;
        Vector3 rayPos = cam != null ? cam.transform.position : transform.position;
        Vector3 direction = cam != null ? cam.transform.forward : transform.forward;
        int meleeMask = layerMask.value | 1 | (1 << LayerMask.NameToLayer("TransparentFX"));
        float reach = Mathf.Max(meleeAttackRange, 3.8f);

        if (Physics.SphereCast(rayPos, 0.35f, direction, out RaycastHit hit, reach, meleeMask))
        {
            if (hit.transform.root != transform.root && hit.distance <= reach)
            {
                Vector3 contact = hit.point;
                Quaternion rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

                if (hit.rigidbody != null)
                    hit.rigidbody.AddForceAtPosition(force * direction, hit.point);

                string tag = hit.transform.tag;
                if (tag == "Wood")
                {
                    SpawnHitDecal(meleeHitWood, hit);
                    PlaySlashSound();
                }
                else if (tag == "Enemy")
                {
                    if (meleeHitEnemy != null)
                        Instantiate(meleeHitEnemy, contact, rotation);
                }
                else if (tag == "Untagged" || tag == "Concrete" || tag == "Dirt" || tag == "Metal" || tag == "canBeUsed" || tag == "Vehicle")
                {
                    SpawnHitDecal(meleeHitUntagged, hit);
                    PlaySlashSound();
                }

                hit.collider.SendMessageUpwards("ApplyDamage", meleeDamage, SendMessageOptions.DontRequireReceiver);
            }
        }

        yield return new WaitForSeconds(0.5f);
        inAttack = false;
    }

    private void SpawnHitDecal(GameObject prefab, RaycastHit hit)
    {
        if (prefab == null) return;
        Instantiate(prefab, hit.point + 0.02f * hit.normal, Quaternion.FromToRotation(Vector3.up, hit.normal));
    }

    private void PlaySlashSound()
    {
        if (stScript == null || stScript.soundOn == 0)
        {
            AudioSource audio = GetComponent<AudioSource>();
            if (audio != null && meleeSlash != null)
            {
                audio.clip = meleeSlash;
                audio.Play();
            }
        }
    }

    public virtual void DrawWeapon()
    {
        if (stScript == null || stScript.soundOn == 0)
        {
            AudioSource audio = GetComponent<AudioSource>();
            if (audio != null && soundDraw != null)
            {
                audio.clip = soundDraw;
                audio.Play();
            }
        }
        if (weaponAnim != null)
        {
            Animation anim = weaponAnim.GetComponent<Animation>();
            if (anim != null && anim[DrawAnimation] != null)
            {
                anim[DrawAnimation].speed = drawSpeed;
                anim.Rewind(DrawAnimation);
                anim.Play(DrawAnimation);
            }
        }
        selected = true;
    }

    public virtual void Deselect()
    {
        StopAllCoroutines();
        inAttack = false;
        selected = false;
    }

    public virtual void Main() { }
}
