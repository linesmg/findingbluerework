﻿using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class WeaponScriptNEW : MonoBehaviour
{
    public enum weaponType { Semi, Auto, Launcher }

    public weaponType typeOfWeapon;
    public int currentMode = 1;
    public int firstMode = 1;
    public int secondMode = 2;
    public bool canSwicthMode = true;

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
    public AudioClip swicthSound;

    public GameObject muzzleFlash;
    public GameObject muzzleLight;

    public Transform bulletPos;
    public float bulletTraceSpeed = 200f;
    public float fireRate = 0.1f;
    public int damage = 30;
    public float force = 20f;
    public float range = 100f;

    public bool infiniteAmmo;
    public int bulletsPerClip = 50;
    public int numberOfClips = 5;
    public int maxNumberOfClips = 10;
    private int bulletsLeft;
    public int CurrentAmmo => bulletsLeft;

    public float baseSpread = 1f;
    public float maxSpread = 4f;
    public float baseSpreadCrouch = 0.75f;
    public float maxSpreadCrouch = 3f;
    public float spreadPerSecond = 0.2f;
    public float decreaseSpreadPerSec = 0.5f;
    private float spread;

    public float zoomFactor = 1f;
    public float zoomSpeed = 10f;
    private float defaultFOV;
    private float maxFOV;
    public Vector3 aimPosition;
    public float aimSpeed = 10f;
    private Vector3 hipPosition;
    private bool aiming;

    public float kickBack = 0.1f;
    public float kickBackAim = 0.05f;
    public float kickBackSpeed = 8f;

    public Rigidbody projectilePrefab;
    public float projectSpeed = 20f;
    public GameObject launchPosition;

    public Texture2D crosshairFirstMode;
    public Texture2D crosshairSecondMode;
    private Texture2D crosshair;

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
    public GameObject wepCamera;

    public LayerMask layerMask;
    public SpriteText txt;
    public SaveTool stScript;
    public itemStatus item;

    public bool NoLimits => PreviewLabs.PlayerPrefs.GetInt("w" + (ammoIndex - 1)) == 1;

    private int ammoIndex
    {
        get
        {
            if (bulletsPerClip == 6) return 1;
            if (bulletsPerClip == 20) return 2;
            if (bulletsPerClip == 3) return 5;
            return 1;
        }
    }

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

        if (weaponAnim != null && weaponAnim.GetComponent<Animation>() != null)
        {
            Animation anim = weaponAnim.GetComponent<Animation>();
            if (anim[fireAnim] != null) anim[fireAnim].layer = 1;
        }

        if (firstMode == 1) typeOfWeapon = weaponType.Semi;
        else if (firstMode == 2) typeOfWeapon = weaponType.Auto;
        else if (firstMode == 3) typeOfWeapon = weaponType.Launcher;
    }

    public virtual void Update()
    {
        if (item != null)
        {
            if (bulletsPerClip == 6) numberOfClips = item.a1;
            else if (bulletsPerClip == 20) numberOfClips = item.a2;
            else if (bulletsPerClip == 3) numberOfClips = item.a5;
        }

        if (txt != null)
        {
            txt.Text = NoLimits ? "inf" : numberOfClips.ToString();
        }

        if (Time.timeScale <= 0f || !selected) return;

        transform.localPosition = Vector3.Lerp(transform.localPosition, hipPosition, Mathf.Max(1f, kickBackSpeed) * Time.deltaTime);

        bool fireHeld = (MobileInputBridge.AllowMouseShoot && Input.GetMouseButton(0)) || MobileInputBridge.FireHeld;
        bool fireDown = (MobileInputBridge.AllowMouseShoot && Input.GetMouseButtonDown(0)) || MobileInputBridge.FireDown;

        if (fireHeld)
        {
            if (typeOfWeapon == weaponType.Auto)
            {
                if (canFire) fireAuto();
            }
            else if (typeOfWeapon == weaponType.Semi)
            {
                if (canFire) fireSemi();
            }
            else if (typeOfWeapon == weaponType.Launcher)
            {
                if (canFire) fireLauncher();
            }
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

        if (Input.GetKeyDown(KeyCode.F) && canSwicthMode && !reloading)
        {
            if (currentMode == 1)
            {
                currentMode = 2;
                if (secondMode == 1) typeOfWeapon = weaponType.Semi;
                else if (secondMode == 2) typeOfWeapon = weaponType.Auto;
                else if (secondMode == 3) typeOfWeapon = weaponType.Launcher;
                if ((stScript == null || stScript.soundOn != 0) && swicthSound != null)
                    PlayAudioClip(swicthSound, transform.position, 0.7f);
            }
            else
            {
                currentMode = 1;
                if (firstMode == 1) typeOfWeapon = weaponType.Semi;
                else if (firstMode == 2) typeOfWeapon = weaponType.Auto;
                else if (firstMode == 3) typeOfWeapon = weaponType.Launcher;
                if ((stScript == null || stScript.soundOn != 0) && swicthSound != null)
                    PlayAudioClip(swicthSound, transform.position, 0.7f);
            }
        }

        crosshair = (currentMode == 1) ? crosshairFirstMode : crosshairSecondMode;
        if (player != null && player.GetComponent<Rigidbody>() != null)
        {
            if (player.GetComponent<Rigidbody>().velocity.magnitude < 3f)
                spread = Mathf.Clamp(spread, baseSpreadCrouch, maxSpreadCrouch);
            else
                spread = Mathf.Clamp(spread, baseSpread, maxSpread);
        }

        bool rightMouseAim = !MobileInputBridge.IsMobileUIActive && !MobileInputBridge.IsPointerOverUI() && Input.GetMouseButton(1);
        bool aimActive = (rightMouseAim || MobileInputBridge.ZoomToggled) && !reloading;

        if (aimActive)
        {
            aiming = true;
            if (mainCamera != null && mainCamera.GetComponent<Camera>() != null)
                mainCamera.GetComponent<Camera>().fieldOfView = Mathf.Lerp(mainCamera.GetComponent<Camera>().fieldOfView, maxFOV, zoomSpeed * Time.deltaTime);
            if (wepCamera != null && wepCamera.GetComponent<Camera>() != null)
                wepCamera.GetComponent<Camera>().fieldOfView = Mathf.Lerp(wepCamera.GetComponent<Camera>().fieldOfView, maxFOV, zoomSpeed * Time.deltaTime);
        }
        else
        {
            aiming = false;
            if (mainCamera != null && mainCamera.GetComponent<Camera>() != null)
                mainCamera.GetComponent<Camera>().fieldOfView = Mathf.Lerp(mainCamera.GetComponent<Camera>().fieldOfView, defaultFOV, zoomSpeed * Time.deltaTime);
            if (wepCamera != null && wepCamera.GetComponent<Camera>() != null)
                wepCamera.GetComponent<Camera>().fieldOfView = Mathf.Lerp(wepCamera.GetComponent<Camera>().fieldOfView, defaultFOV, zoomSpeed * Time.deltaTime);
        }
    }

    public virtual void fireAuto()
    {
        if (numberOfClips <= 0 && !NoLimits) return;
        if (Time.time - fireRate > nextFireTime)
            nextFireTime = Time.time - Time.deltaTime;

        while (nextFireTime < Time.time)
        {
            fireOneBullet();
            nextFireTime += Mathf.Max(0.02f, fireRate);
        }
    }

    public virtual void fireSemi()
    {
        if (numberOfClips <= 0 && !NoLimits) return;
        if (Time.time < nextFireTime) return;

        fireOneBullet();
        nextFireTime = Time.time + Mathf.Max(0.05f, fireRate);
        canFire = false;
    }

    public virtual void fireLauncher()
    {
        if (numberOfClips <= 0 && !NoLimits) return;
        if (Time.time < nextFireTime) return;

        fireProjectile();
        nextFireTime = Time.time + Mathf.Max(0.1f, fireRate);
        canFire = false;
    }

    public virtual void fireOneBullet()
    {
        if (reloading) return;
        Camera cam = GetMainCamera();
        if (cam == null) return;

        Vector3 direction = cam.transform.TransformDirection(new Vector3(
            UnityEngine.Random.Range(-0.01f, 0.01f) * spread,
            UnityEngine.Random.Range(-0.01f, 0.01f) * spread,
            1f));
        Vector3 position = cam.transform.position;

        if (Physics.Raycast(position, direction, out RaycastHit hit, range, layerMask.value))
        {
            Vector3 contact = hit.point;
            Quaternion rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

            if (hit.rigidbody != null)
                hit.rigidbody.AddForceAtPosition(force * direction, hit.point);

            string tag = hit.transform.tag;
            if (tag == "Untagged" && untaggedImpact != null) Instantiate(untaggedImpact, contact, rotation);
            else if (tag == "Wood" && woodImpact != null) Instantiate(woodImpact, contact, rotation);
            else if (tag == "Metal" && metalImpact != null) Instantiate(metalImpact, contact, rotation);
            else if (tag == "Concrete" && concreteImpact != null) Instantiate(concreteImpact, contact, rotation);
            else if (tag == "Dirt" && dirtImpact != null) Instantiate(dirtImpact, contact, rotation);
            else if (tag == "Water" && waterImpact != null) Instantiate(waterImpact, contact, rotation);
            else if (tag == "Enemy" && bloodImpact != null) Instantiate(bloodImpact, contact, rotation);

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
            if (bulletsPerClip == 6) item.a1 = Mathf.Max(0, item.a1 - 1);
            else if (bulletsPerClip == 20) item.a2 = Mathf.Max(0, item.a2 - 1);
            else if (bulletsPerClip == 3) item.a5 = Mathf.Max(0, item.a5 - 1);
        }

        spread += spreadPerSecond;
        ApplyKickBack();
    }

    public virtual void fireProjectile()
    {
        if (reloading) return;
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

        if (projectilePrefab != null)
        {
            Rigidbody rb = Instantiate(projectilePrefab, spawnPos, Quaternion.LookRotation(dir));
            rb.velocity = dir * projectSpeed;

            Collider col1 = rb.GetComponent<Collider>();
            Collider col2 = transform.root.GetComponent<Collider>();
            if (col1 != null && col2 != null) Physics.IgnoreCollision(col1, col2);
        }

        if ((stScript == null || stScript.soundOn != 0) && fireSound != null)
            PlayAudioClip(fireSound, transform.position, 0.7f);

        StartCoroutine(MuzzleFlash());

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
            if (bulletsPerClip == 6) item.a1 = Mathf.Max(0, item.a1 - 1);
            else if (bulletsPerClip == 20) item.a2 = Mathf.Max(0, item.a2 - 1);
            else if (bulletsPerClip == 3) item.a5 = Mathf.Max(0, item.a5 - 1);
        }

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
            if (ml != null) ml.AddRecoil(kick * 12f, UnityEngine.Random.Range(-0.4f, 0.4f));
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