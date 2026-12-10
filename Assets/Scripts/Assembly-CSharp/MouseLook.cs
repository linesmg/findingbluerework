using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Настройки чувствительности")]
    [Tooltip("Базовый множитель чувствительности (умножается на PortSettings.MouseSensitivity).")]
    public float baseSensitivity = 2.0f;

    [Tooltip("Ограничение вертикального угла (градусы).")]
    public float minPitch = -80f;
    public float maxPitch = 80f;

    [Header("Отдача (Recoil)")]
    [Tooltip("Скорость возврата отдачи, градусов в секунду.")]
    public float recoilRecoverySpeed = 8f;

    [Tooltip("Задержка перед началом возврата отдачи после последнего выстрела, сек.")]
    public float recoilRecoveryDelay = 0.12f;

    [Tooltip("Максимальная накопленная отдача вверх, градусы.")]
    public float recoilMaxPitch = 20f;

    [Tooltip("Максимальная накопленная отдача в стороны, градусы.")]
    public float recoilMaxYaw = 10f;

    [Header("Ссылки")]
    public Transform playerBody;
    public Transform cameraTransform;

    private float yaw = 0f;
    private float pitch = 0f;
    private bool cursorLocked = false;

    // ---- Отдача (живёт отдельно от pitch/yaw мыши, чтобы не было конфликта) ----
    private float recoilPitchOffset = 0f;   // <0 = камера смотрит вверх
    private float recoilYawOffset = 0f;
    private float lastRecoilTime = -10f;

    private void Awake()
    {
        if (playerBody == null)
        {
            RigidController rc = GetComponentInParent<RigidController>();
            if (rc != null) playerBody = rc.transform;
            else
            {
                GameObject p = GameObject.FindWithTag("Player");
                if (p != null) playerBody = p.transform;
            }
        }

        if (cameraTransform == null)
        {
            Camera cam = GetComponent<Camera>();
            if (cam == null) cam = GetComponentInChildren<Camera>();
            if (cam != null) cameraTransform = cam.transform;
            else
            {
                GameObject camObj = GameObject.FindWithTag("MainCamera");
                if (camObj != null) cameraTransform = camObj.transform;
            }
        }

        if (playerBody != null)
        {
            yaw = playerBody.eulerAngles.y;
        }
        if (cameraTransform != null)
        {
            float p = cameraTransform.localEulerAngles.x;
            if (p > 180f) p -= 360f;
            pitch = p;
        }

        LockCursorIfPlaying();
    }

    private void OnEnable()
    {
        LockCursorIfPlaying();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus) LockCursorIfPlaying();
    }

    /// <summary>
    /// Импульс отдачи от оружия. Положительный pitchUp = дёрнуть камеру вверх,
    /// положительный yawRight = дёрнуть камеру вправо.
    /// Внутри поля offset независимы от полей pitch/yaw, управляемых мышью.
    /// </summary>
    public void AddRecoil(float pitchUp, float yawRight)
    {
        recoilPitchOffset -= pitchUp;   // отрицательный offset = камера смотрит вверх
        recoilYawOffset += yawRight;

        recoilPitchOffset = Mathf.Clamp(recoilPitchOffset, -recoilMaxPitch, 5f);
        recoilYawOffset = Mathf.Clamp(recoilYawOffset, -recoilMaxYaw, recoilMaxYaw);

        lastRecoilTime = Time.time;
    }

    /// <summary>Полный сброс отдачи (для смены оружия/меню).</summary>
    public void ResetRecoil()
    {
        recoilPitchOffset = 0f;
        recoilYawOffset = 0f;
        lastRecoilTime = -10f;
    }

    private void Update()
    {
        // Если MouseLook висит сразу на двух камерах — крутим тело только с главной.
        Camera cam = GetComponent<Camera>();
        if (cam != null && !cam.CompareTag("MainCamera")) return;

        LockCursorIfPlaying();

        if (Cursor.lockState != CursorLockMode.Locked) return;
        if (Time.timeScale <= 0f) return;

        float sens = 1f;
        try { sens = PortSettings.MouseSensitivity; } catch { sens = 1f; }
        if (sens <= 0f) sens = 1f;

        float mouseX = Input.GetAxisRaw("Mouse X") * baseSensitivity * sens;
        float mouseY = Input.GetAxisRaw("Mouse Y") * baseSensitivity * sens;

        // pitchDelta > 0 → прибавка к pitch (взгляд вниз).
        float pitchDelta = -mouseY;
        float yawDelta   =  mouseX;

        // ---- Поглощение компенсации отдачи: если игрок тянет мышь ПРОТИВ отдачи,
        // сначала гасим offset, остаток идёт в базовый прицел ----
        if (recoilPitchOffset < 0f && pitchDelta > 0f)          // отдача вверх, игрок тянет вниз
        {
            float absorb = Mathf.Min(pitchDelta, -recoilPitchOffset);
            recoilPitchOffset += absorb;
            pitchDelta        -= absorb;
        }
        else if (recoilPitchOffset > 0f && pitchDelta < 0f)
        {
            float absorb = Mathf.Min(-pitchDelta, recoilPitchOffset);
            recoilPitchOffset -= absorb;
            pitchDelta        += absorb;
        }

        if (recoilYawOffset < 0f && yawDelta > 0f)
        {
            float absorb = Mathf.Min(yawDelta, -recoilYawOffset);
            recoilYawOffset += absorb;
            yawDelta        -= absorb;
        }
        else if (recoilYawOffset > 0f && yawDelta < 0f)
        {
            float absorb = Mathf.Min(-yawDelta, recoilYawOffset);
            recoilYawOffset -= absorb;
            yawDelta        += absorb;
        }

        // ---- Применяем ввод мыши ----
        yaw   += yawDelta;
        pitch  = Mathf.Clamp(pitch + pitchDelta, minPitch, maxPitch);

                // ---- Плавный подъём при зажиме (delay > 0.10s) и быстрый возврат после очереди ----
        if (Time.time - lastRecoilTime > 0.13f)
        {
            float recSpeed = Mathf.Max(recoilRecoverySpeed, 20f);
            recoilPitchOffset = Mathf.MoveTowards(recoilPitchOffset, 0f, recSpeed * Time.deltaTime);
            recoilYawOffset   = Mathf.MoveTowards(recoilYawOffset,   0f, recSpeed * 1.4f * Time.deltaTime);
        }



        // ---- Итоговый взгляд: pitch мыши + offset отдачи ----
        float finalPitch = Mathf.Clamp(pitch + recoilPitchOffset, minPitch - 5f, maxPitch + 5f);
        float finalYaw   = yaw + recoilYawOffset;

        if (playerBody != null)
            playerBody.rotation = Quaternion.Euler(0f, finalYaw, 0f);

        if (cameraTransform != null)
            cameraTransform.localRotation = Quaternion.Euler(finalPitch, 0f, 0f);
    }

    private void LockCursorIfPlaying()
    {
        if (Time.timeScale > 0f)
        {
            if (!cursorLocked || Cursor.lockState != CursorLockMode.Locked || Cursor.visible)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                cursorLocked = true;
            }
        }
        else
        {
            if (cursorLocked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                cursorLocked = false;
            }
        }
    }
}