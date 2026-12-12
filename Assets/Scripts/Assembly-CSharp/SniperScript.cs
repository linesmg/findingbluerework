﻿using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class SniperScript : MonoBehaviour
{
    public GameObject weaponAnim;
    public string fireAnim = "Fire";
    public float fireAnimSpeed = 1.1f;
    public string drawAnim = "Draw";
    public float drawAnimSpeed = 1f;
    public float drawTime = 1.5f;
    public string reloadAnim = "Reload";
    public float reloadAnimSpeed = 1f;
    public float reloadTime = 1.5f;
    public string emptyAnim = "Empty";
    public float emptyAnimSpeed = 1f;

    public AudioClip fireSound;
    public AudioClip drawSound;
    public AudioClip reloadSound;
    public AudioClip emptySound;

    public GameObject muzzleFlash;
    public GameObject muzzleLight;

    public Transform bulletPos;
    public float bulletTraceSpeed = 250f;
    public float fireRate = 1.2f;
    public int damage = 150;
    public float force = 40f;
    public float range = 300f;

    public bool infiniteAmmo;
    public int bulletsPerClip = 5;
    public int numberOfClips = 5;
    public int maxNumberOfClips = 10;
    private int bulletsLeft;
    public int CurrentAmmo => bulletsLeft;

    public float baseSpread = 0.1f;
    public float maxSpread = 2f;
    public float baseSpreadCrouch = 0.05f;
    public float maxSpreadCrouch = 1f;
    public float spreadPerSecond = 0.5f;
    public float decreaseSpreadPerSec = 1f;
    private float spread;

    public float zoomFactor = 4f;
    public float zoomSpeed = 12f;
    private float defaultFOV;
    private float maxFOV;
    public Vector3 aimPosition;
    public float aimSpeed = 12f;
    private Vector3 hipPosition;
    private bool aiming;

    public float kickBack = 0.25f;
    public float kickBackAim = 0.15f;
    public float kickBackSpeed = 8f;

    public Texture2D crosshair;
    public GameObject sniperscope; // оставлено для совместимости, но не используется

    public GameObject untaggedImpact;
    public GameObject woodImpact;
    public GameObject metalImpact;
    public GameObject concreteImpact;
    public GameObject dirtImpact;
    public GameObject waterImpact;
    public GameObject bloodImpact;

    private float nextFireTime;
    private bool reloading;
    public bool selected;
    private bool canFire = true;
    private bool playing;

    public GameObject player;
    public GameObject mainCamera;
    public GameObject wepCamera; // оставлено, но не трогаем

    public LayerMask layerMask;
    public SpriteText txt;
    public SaveTool stScript;
    public itemStatus item;

    public bool NoLimits => PreviewLabs.PlayerPrefs.GetInt("w3") == 1;

    public virtual void Awake()
    {
        hipPosition = transform.localPosition;

        GameObject pObj = GameObject.Find("Player");
        if (pObj != null) player = pObj;

        GameObject mcObj = GameObject.Find("Main Camera");
        if (mcObj != null) mainCamera = mcObj;

        GameObject wcObj = GameObject.Find("Weapon Camera");
        if (wcObj != null) wepCamera = wcObj;

        GameObject stObj = GameObject.Find("SaveTool");
        if (stObj != null) stScript = stObj.GetComponent<SaveTool>();

        GameObject itemObj = GameObject.Find("02ItemStatus");
        if (itemObj != null) item = itemObj.GetComponent<itemStatus>();
    }

    public virtual void Start()
    {
        if (hipPosition == Vector3.zero)
            hipPosition = transform.localPosition;

        if (mainCamera != null && mainCamera.GetComponent<Camera>() != null)
            defaultFOV = mainCamera.GetComponent<Camera>().fieldOfView;
        else
            defaultFOV = 60f;

        maxFOV = defaultFOV / Mathf.Max(0.1f, zoomFactor);
        bulletsLeft = bulletsPerClip;

        SafeSetActive(muzzleFlash, false);
        SafeSetActive(muzzleLight, false);
        // sniperscope больше не трогаем
    }

    public virtual void Update()
    {
        if (item != null) numberOfClips = item.a4;
        if (txt != null) txt.Text = NoLimits ? "inf" : numberOfClips.ToString();

        if (Time.timeScale <= 0f || !selected) return;

        transform.localPosition = Vector3.Lerp(transform.localPosition, hipPosition, Mathf.Max(1f, kickBackSpeed) * Time.deltaTime);

        bool fireHeld = (MobileInputBridge.AllowMouseShoot && Input.GetMouseButton(0)) || MobileInputBridge.FireHeld;
        bool fireDown = (MobileInputBridge.AllowMouseShoot && Input.GetMouseButtonDown(0)) || MobileInputBridge.FireDown;

        if (fireHeld)
        {
            if (canFire) fireSemi();
        }
        else
        {
            canFire = true;
            spread -= decreaseSpreadPerSec * Time.deltaTime;
        }

        if (fireDown && numberOfClips <= 0 && !reloading && !NoLimits)
        {
            if (!playing) StartCoroutine(PlayEmptySound());
        }

        // Сначала обновляем aiming, потом клампим spread
        bool rightMouseAim = !MobileInputBridge.IsMobileUIActive && !MobileInputBridge.IsPointerOverUI() && Input.GetMouseButton(1);
        bool aimActive = (rightMouseAim || MobileInputBridge.ZoomToggled) && !reloading;

        aiming = aimActive;

        spread = Mathf.Clamp(spread, aiming ? baseSpreadCrouch : baseSpread, aiming ? maxSpreadCrouch : maxSpread);

        // Только FOV-зум, как у AK/дробовика. Никаких SetActive.
        float t = Mathf.Clamp01(12f * Time.deltaTime);
        if (mainCamera != null && mainCamera.GetComponent<Camera>() != null)
        {
            Camera cam = mainCamera.GetComponent<Camera>();
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, aimActive ? maxFOV : defaultFOV, t);
        }
    }

    public virtual void fireSemi()
    {
        if (numberOfClips <= 0 && !NoLimits) return;
        if (Time.time < nextFireTime) return;

        fireOneBullet();
        nextFireTime = Time.time + Mathf.Max(0.1f, fireRate);
        canFire = false;
    }

    public virtual void fireOneBullet()
    {
        if (reloading) return;

        Camera cam = GetMainCamera();
        if (cam == null) return;

        Vector3 direction = cam.transform.TransformDirection(new Vector3(
            UnityEngine.Random.Range(-0.005f, 0.005f) * spread,
            UnityEngine.Random.Range(-0.005f, 0.005f) * spread,
            1f));
        Vector3 position = cam.transform.position;

        if (Physics.Raycast(position, direction, out RaycastHit hit, range, layerMask.value))
        {
            Vector3 contact = hit.point;
            Quaternion rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

            if (hit.rigidbody != null)
                hit.rigidbody.AddForceAtPosition(force * direction, hit.point);

            string tag = hit.transform.tag;
            if (tag == "Untagged" && untaggedImpact != null)
                Instantiate(untaggedImpact, contact, rotation);
            else if (tag == "Wood" && woodImpact != null)
                Instantiate(woodImpact, contact, rotation);
            else if (tag == "Metal" && metalImpact != null)
                Instantiate(metalImpact, contact, rotation);
            else if (tag == "Concrete" && concreteImpact != null)
                Instantiate(concreteImpact, contact, rotation);
            else if (tag == "Dirt" && dirtImpact != null)
                Instantiate(dirtImpact, contact, rotation);
            else if (tag == "Water" && waterImpact != null)
                Instantiate(waterImpact, contact, rotation);
            else if (tag == "Enemy" && bloodImpact != null)
                Instantiate(bloodImpact, contact, rotation);

            hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
        }

        if ((stScript == null || stScript.soundOn != 0) && fireSound != null)
            PlayAudioClip(fireSound, transform.position, 0.7f);

        StartCoroutine(MuzzleFlash());
        if (bulletPos != null)
            TracerRunner.Spawn(bulletPos.position, direction, bulletTraceSpeed);

        if (weaponAnim != null && weaponAnim.GetComponent<Animation>() != null)
        {
            Animation anim = weaponAnim.GetComponent<Animation>();
            if (anim[fireAnim] != null)
            {
                anim[fireAnim].speed = fireAnimSpeed;
                anim.Rewind(fireAnim);
                anim.Play(fireAnim);
            }
        }

        if (!NoLimits && item != null)
        {
            item.a4 = Mathf.Max(0, item.a4 - 1);
        }

        bulletsLeft--;
        spread += spreadPerSecond;
        ApplyKickBack();
    }

    private void ApplyKickBack()
    {
        float kick = aiming ? kickBackAim : kickBack;
        Vector3 pos = hipPosition;
        pos.z -= kick;
        transform.localPosition = pos;

        if (mainCamera != null)
        {
            MouseLook ml = mainCamera.GetComponent<MouseLook>();
            if (ml != null) ml.AddRecoil(kick * 16f, UnityEngine.Random.Range(-0.5f, 0.5f));
        }
    }

    private Camera GetMainCamera()
    {
        if (mainCamera != null && mainCamera.GetComponent<Camera>() != null)
            return mainCamera.GetComponent<Camera>();

        if (Camera.main != null && Camera.main.gameObject.activeInHierarchy)
            return Camera.main;

        foreach (Camera c in FindObjectsOfType<Camera>())
        {
            if (c != null && c.gameObject.activeInHierarchy && !c.name.Contains("Weapon") && !c.name.Contains("UI"))
                return c;
        }
        return null;
    }

    private static void SafeSetActive(GameObject go, bool active)
    {
        try
        {
            if (go != null) go.SetActive(active);
        }
        catch { }
    }

    public virtual IEnumerator Reload()
    {
        yield break;
    }

    public virtual IEnumerator MuzzleFlash()
    {
        SafeSetActive(muzzleFlash, true);
        SafeSetActive(muzzleLight, true);
        yield return new WaitForSeconds(0.03f);
        SafeSetActive(muzzleFlash, false);
        SafeSetActive(muzzleLight, false);
    }

    public virtual IEnumerator PlayEmptySound()
    {
        playing = true;

        if ((stScript == null || stScript.soundOn != 0) && emptySound != null)
            PlayAudioClip(emptySound, transform.position, 0.7f);

        if (weaponAnim != null && weaponAnim.GetComponent<Animation>() != null)
        {
            Animation anim = weaponAnim.GetComponent<Animation>();
            if (anim[emptyAnim] != null)
            {
                anim[emptyAnim].speed = emptyAnimSpeed;
                anim.Rewind(emptyAnim);
                anim.Play(emptyAnim);
            }
        }

        yield return new WaitForSeconds(0.3f);
        playing = false;
    }

    public virtual void DrawWeapon()
    {
        if ((stScript == null || stScript.soundOn != 0) && drawSound != null)
            PlayAudioClip(drawSound, transform.position, 0.7f);

        if (weaponAnim != null && weaponAnim.GetComponent<Animation>() != null)
        {
            Animation anim = weaponAnim.GetComponent<Animation>();
            if (anim[drawAnim] != null)
            {
                anim[drawAnim].speed = drawAnimSpeed;
                anim.Rewind(drawAnim);
                anim.Play(drawAnim);
            }
        }

        transform.localPosition = hipPosition;
        selected = true;
        reloading = false;
        canFire = true;
    }

    public virtual void Deselect()
    {
        StopAllCoroutines();
        selected = false;
        reloading = false;
        aiming = false;
        MobileInputBridge.ZoomToggled = false;
        transform.localPosition = hipPosition;
        SafeSetActive(muzzleFlash, false);
        SafeSetActive(muzzleLight, false);

        // Возвращаем FOV, если оружие убрали в прицеле
        if (mainCamera != null && mainCamera.GetComponent<Camera>() != null)
            mainCamera.GetComponent<Camera>().fieldOfView = defaultFOV;
    }

    public virtual AudioSource PlayAudioClip(AudioClip clip, Vector3 position, float volume)
    {
        GameObject go = new GameObject("One shot audio");
        go.transform.position = position;
        AudioSource audioSource = go.AddComponent<AudioSource>();
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
        audioSource.Play();
        Destroy(go, clip.length);
        return audioSource;
    }

    public virtual void OnGUI() { }
    public virtual void Main() { }
}