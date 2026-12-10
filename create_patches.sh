#!/usr/bin/env bash
set -euo pipefail
mkdir -p patches

# --- WeaponScriptNEW ---
cat > patches/WeaponScriptNEW__OnEnable.txt <<'EOF'
    public virtual void OnEnable()
    {
        StopAllCoroutines();
        ResetWeaponState();

        // ОБЯЗАТЕЛЬНЫЙ СБРОС
        draw = false;
        reloading = false;
        selected = true;

        // Гарантированно включаем все рендереры модели оружия, кроме muzzleFlash
        SetWeaponRenderersEnabled(true);
    }
EOF

cat > patches/WeaponScriptNEW__Start.txt <<'EOF'
    public virtual void Start()
    {
        weaponCamera = GameObject.Find("Weapon Camera");
        mainCamera   = GameObject.Find("Main Camera");
        player       = GameObject.Find("Player");
        if (weaponCamera != null) weaponCam = weaponCamera.GetComponent<Camera>();
        if (mainCamera != null) mainCam = mainCamera.GetComponent<Camera>();
        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;
        currentMode = firstMode;
        fireRate = fireRateFirstMode;
        aiming = false;
        if (ammoMode == Ammo.Bullets) magazines *= bulletsPerMag;
        bulletsLeft = CurrentAmmo;
    }
EOF

cat > patches/WeaponScriptNEW__ResetWeaponState.txt <<'EOF'
    public virtual void ResetWeaponState()
    {
        StopAllCoroutines();
        selected = true;
        reloading = false;
        draw = false;
        playing = false;
        bursting = false;
        isFiring = false;
        aiming = false;
        launcjerReload = false;
        canSwicthMode = true;
        nextFireTime = 0f;
        triggerTime = baseInaccuracyHIP;
        curVect = Vector3.zero;
        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;
        if (!Application.isPlaying) return;
        if (hipPosition != Vector3.zero) transform.localPosition = hipPosition;
        transform.localRotation = startLocalRotation;
        if (kickGO != null) kickGO.localRotation = kickStartLocalRotation;
        ResetAnimationToIdle();
        RestoreCameraFov();
    }
EOF

cat > patches/WeaponScriptNEW__DrawWeapon.txt <<'EOF'
    public virtual IEnumerator DrawWeapon()
    {
        draw = true;
        selected = false;
        canSwicthMode = false;
        SetWeaponRenderersEnabled(true);
        if (SoundOn) PlayClip(soundDraw);
        PlayWeaponAnimation("Draw", true);
        yield return new WaitForSeconds(Mathf.Max(0.01f, drawTime));
        draw = false;
        reloading = false;
        canSwicthMode = true;
        selected = true;
    }
EOF

cat > patches/WeaponScriptNEW__Deselect.txt <<'EOF'
    public virtual void Deselect()
    {
        ResetWeaponState();
        selected = false;
        if (hipPosition != Vector3.zero) transform.localPosition = hipPosition;
        if (firstMode == fireMode.launcher && item != null && rocket != null)
        {
            Renderer r = rocket.GetComponent<Renderer>();
            if (r != null) r.enabled = item.a5 > 0;
            launcjerReload = false;
        }
    }
EOF

# --- WeaponScriptNEW1 ---
cat > patches/WeaponScriptNEW1__OnEnable.txt <<'EOF'
    public virtual void OnEnable()
    {
        Animation a = GetAnim();
        if (a != null)
        {
            a.Stop();
            a.Rewind();
            if (a["Idle"] != null) a.Play("Idle");
            else if (a["Draw"] != null) a.Play("Draw");
        }

        kickRotationOffset = Vector3.zero;
        kickRotationVelocity = Vector3.zero;
        if (kickGO != null) kickGO.localRotation = kickStartLocalRotation;

        // ОБЯЗАТЕЛЬНЫЙ СБРОС ФЛАГОВ ПРИ ВКЛЮЧЕНИИ
        draw = false;
        reloading = false;
        selected = true;

        // Модель АК-47 должна отрисовываться после переключения слота
        SetWeaponRenderersEnabled(true);
    }
EOF

cat > patches/WeaponScriptNEW1__Start.txt <<'EOF'
    public virtual void Start()
    {
        weaponCamera = GameObject.Find("Weapon Camera");
        mainCamera   = GameObject.Find("Main Camera");
        player       = GameObject.Find("Player");
        if (mainCamera != null) mainCam = mainCamera.GetComponent<Camera>();
        if (weaponCamera != null) weaponCam = weaponCamera.GetComponent<Camera>();
        if (player != null) playerBody = player.GetComponent<Rigidbody>();

        if (muzzleFlash != null) muzzleFlash.enabled = false;
        if (muzzleLight != null) muzzleLight.enabled = false;

        bulletsLeft = bulletsPerMag;
        currentMode = firstMode;
        fireRate    = fireRateFirstMode;
        aiming      = false;

        if (firstMode == fireMode.launcher) GetRocketRenderer();
        if (ammoMode == Ammo.Bullets) magazines *= bulletsPerMag;
        if (item == null) AmmoInMag = bulletsPerMag;
    }
EOF

cat > patches/WeaponScriptNEW1__DrawWeapon.txt <<'EOF'
    public virtual IEnumerator DrawWeapon()
    {
        draw = true;
        canSwicthMode = false;
        SetWeaponRenderersEnabled(true);
        if (SoundEnabled) PlaySourceClip(soundDraw);
        PlayAnimStopAll("Draw");
        yield return new WaitForSeconds(drawTime);
        draw = false;
        reloading = false;
        canSwicthMode = true;
        selected = true;
    }
EOF

cat > patches/WeaponScriptNEW1__Deselect.txt <<'EOF'
    public virtual void Deselect()
    {
        selected = false;
        StopAllCoroutines();
        ResetWeaponState();
        ForceStopAnimations();

        Camera cam = GetMainCamera();
        if (cam != null) cam.fieldOfView = 60f;
        if (weaponCam != null) weaponCam.fieldOfView = 50f;

        if (hipPosition != Vector3.zero) base.transform.localPosition = hipPosition;

        if (firstMode == fireMode.launcher)
        {
            Renderer r = GetRocketRenderer();
            if (projectiles > 0)
            {
                if (r != null) r.enabled = true;
                launcjerReload = false;
            }
            else if (r != null && projectiles == 0)
            {
                r.enabled = false;
            }
        }

        MouseLook ml = GetActiveMouseLook();
        if (ml != null) ml.ResetRecoil();
    }
EOF

# --- WeaponManager ---
cat > patches/WeaponManager__SelectWeapon.txt <<'EOF'
    public virtual void SelectWeapon(int i)
    {
        if (i < 0 || i >= weaponsInUse.Length || weaponsInUse[i] == null)
        {
            canSwitch = true;
            return;
        }

        weaponsInUse[i].gameObject.SetActive(true);

        // Если активна Weapon Camera — принудительно выставляем слой Player
        GameObject weaponCamObj = GameObject.Find("Weapon Camera");
        if (weaponCamObj != null && weaponCamObj.activeInHierarchy)
        {
            int playerLayer = LayerMask.NameToLayer("Player");
            if (playerLayer < 0) playerLayer = 0;

            Transform[] all = weaponsInUse[i].GetComponentsInChildren<Transform>(true);
            foreach (Transform t in all)
            {
                if (t == null) continue;
                string n = t.name.ToLower();
                if (n.Contains("particle") || n.Contains("effect") || n.Contains("muzzle") ||
                    n.Contains("flash")    || n.Contains("smoke")  || n.Contains("shell"))
                    continue;
                t.gameObject.layer = playerLayer;
            }
        }

        weaponsInUse[i].gameObject.SendMessage("DrawWeapon", SendMessageOptions.DontRequireReceiver);

        WeaponIndex weaponIndex = (WeaponIndex)weaponsInUse[i].gameObject.transform.GetComponent("WeaponIndex");
        if (weaponIndex != null) weaponToDrop = weaponIndex.setWeapon;
    }
EOF

# --- SetWeaponRenderersEnabled (для ручного добавления) ---
cat > patches/WeaponScriptNEW__SetWeaponRenderersEnabled.txt <<'EOF'
    private void SetWeaponRenderersEnabled(bool on)
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in renderers)
        {
            if (r == null) continue;
            if (r == muzzleFlash) continue;
            string n = r.name.ToLower();
            if (n.Contains("muzzle")) continue;
            r.enabled = on;
        }

        SkinnedMeshRenderer[] skinned = GetComponentsInChildren<SkinnedMeshRenderer>(true);
        foreach (SkinnedMeshRenderer sr in skinned)
        {
            if (sr == null) continue;
            string n = sr.name.ToLower();
            if (n.Contains("muzzle")) continue;
            sr.enabled = on;
        }

        if (muzzleFlash != null) muzzleFlash.enabled = false;
    }
EOF
cp patches/WeaponScriptNEW__SetWeaponRenderersEnabled.txt \
   patches/WeaponScriptNEW1__SetWeaponRenderersEnabled.txt

echo "✓ Создано $(ls patches | wc -l) патчей в patches/"
ls -1 patches/