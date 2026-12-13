using System.Collections;
using UnityEngine;

public class MeleeScriptFire : MonoBehaviour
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
    public GameObject stObject;
    public GameObject launchPosition;
    public Rigidbody projectilePrefab;
    public float projectSpeed = 30f;
    private SaveTool stScript;

    private float SoundVolume => PlayerPrefs.GetFloat("SoundVolume", 1f);
    private bool SoundOn => SoundVolume > 0.01f && (stScript == null || stScript.soundOn != 0);

    public virtual void Awake()
    {
        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();
    }

    public virtual void OnEnable()
    {
        StopAllCoroutines();
        inAttack = false;
        selected = true;
    }

    public virtual void OnDisable()
    {
        Deselect();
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

        PlaySound(soundAxeSlash);

        yield return new WaitForSeconds(0.1f);

        StartCoroutine(MeleeAttackHit());
        fireProjectile();
    }

    public virtual IEnumerator MeleeAttackHit()
    {
        Camera cam = GetMainCamera();
        Vector3 rayPos = cam != null ? cam.transform.position : transform.position;
        Vector3 direction = cam != null ? cam.transform.forward : transform.forward;
        int meleeMask = layerMask.value | 1 | (1 << LayerMask.NameToLayer("TransparentFX"));
        float reach = Mathf.Max(meleeAttackRange, 3.8f);

        RaycastHit[] hits = Physics.SphereCastAll(rayPos, 0.35f, direction, reach, meleeMask, QueryTriggerInteraction.Collide);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        bool hitWallOrProp = false;
        for (int i = 0; i < hits.Length; i++)
        {
            RaycastHit hit = hits[i];
            if (hit.collider == null || hit.transform.root == transform.root) continue;

            if (hit.rigidbody != null)
                hit.rigidbody.AddForceAtPosition(force * direction, hit.point);

            string tag = hit.transform.tag;
            if (!hitWallOrProp && !hit.collider.isTrigger)
            {
                hitWallOrProp = true;
                if (tag == "Wood")
                {
                    SpawnHitDecal(meleeHitWood, hit);
                    PlaySlashSound();
                }
                else if (tag == "Enemy")
                {
                    if (meleeHitEnemy != null)
                        Instantiate(meleeHitEnemy, hit.point, Quaternion.FromToRotation(Vector3.up, hit.normal));
                }
                else if (tag == "Untagged" || tag == "Concrete" || tag == "Dirt" || tag == "Metal" || tag == "canBeUsed" || tag == "Vehicle")
                {
                    SpawnHitDecal(meleeHitUntagged, hit);
                    PlaySlashSound();
                }
            }

            hit.collider.SendMessageUpwards("ApplyDamage", meleeDamage, SendMessageOptions.DontRequireReceiver);

            if (!hit.collider.isTrigger && tag != "Enemy")
                break;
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
        PlaySound(meleeSlash);
    }

    private void PlaySound(AudioClip clip)
    {
        if (!SoundOn || clip == null) return;
        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null && audio.enabled)
        {
            audio.volume = SoundVolume;
            audio.PlayOneShot(clip);
        }
        else
        {
            Camera cam = GetMainCamera();
            Vector3 pos = cam != null ? cam.transform.position : transform.position;
            AudioSource.PlayClipAtPoint(clip, pos, SoundVolume);
        }
    }

    public virtual void DrawWeapon()
    {
        PlaySound(soundDraw);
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

    public virtual void fireProjectile()
    {
        if (projectilePrefab == null) return;
        Camera cam = GetMainCamera();

        Vector3 spawnPos = cam != null
            ? (cam.transform.position + cam.transform.forward * 0.85f - cam.transform.up * 0.1f)
            : (launchPosition != null ? launchPosition.transform.position : transform.position);

        Vector3 dir = cam != null ? cam.transform.forward : transform.forward;
        if (cam != null)
        {
            Ray aimRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(aimRay, out RaycastHit aimHit, 250f, layerMask.value))
            {
                dir = (aimHit.point - spawnPos).normalized;
            }
        }

        Rigidbody rb = Instantiate(projectilePrefab, spawnPos, Quaternion.LookRotation(dir));
        rb.velocity = dir * projectSpeed;

        Collider col1 = rb.GetComponent<Collider>();
        Collider col2 = transform.root.GetComponent<Collider>();
        if (col1 != null && col2 != null) Physics.IgnoreCollision(col1, col2);
    }

    private Camera GetMainCamera()
    {
        if (Camera.main != null && Camera.main.gameObject.activeInHierarchy) return Camera.main;
        foreach (Camera c in FindObjectsOfType<Camera>())
        {
            if (c != null && c.gameObject.activeInHierarchy && !c.name.Contains("Weapon") && !c.name.Contains("UI"))
                return c;
        }
        return null;
    }

    public virtual void Main() { }
}