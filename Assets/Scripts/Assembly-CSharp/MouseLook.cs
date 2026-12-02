using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Настройки чувствительности")]
    [Tooltip("Базовый множитель чувствительности (умножается на PortSettings.MouseSensitivity).")]
    public float baseSensitivity = 2.0f;

    [Tooltip("Плавность сглаживания поворота. Чем больше — тем плавнее.")]
    public float smoothing = 10f;

    [Tooltip("Ограничение вертикального угла (градусы).")]
    public float minPitch = -80f;
    public float maxPitch = 80f;

    [Header("Ссылки")]
    public Transform playerBody;
    public Transform cameraTransform;

    private float yaw = 0f;
    private float pitch = 0f;
    private float currentYaw = 0f;
    private float currentPitch = 0f;

    private bool cursorLocked = false;

    private void Awake()
    {
        if (playerBody == null)
        {
            // Ищем родителя с RigidController или тегом Player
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
            Vector3 e = playerBody.eulerAngles;
            yaw = e.y;
            currentYaw = yaw;
        }
        if (cameraTransform != null)
        {
            float p = cameraTransform.localEulerAngles.x;
            if (p > 180f) p -= 360f;
            pitch = p;
            currentPitch = pitch;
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

    private void Update()
    {
        // Блокируем курсор, когда идёт игра (не пауза, не конец уровня).
        LockCursorIfPlaying();

        // Если курсор не заблокирован (пауза, конец уровня, меню) — не вращаем камеру.
        if (Cursor.lockState != CursorLockMode.Locked) return;
        if (Time.timeScale <= 0f) return;

        float sens = 1f;
        try { sens = PortSettings.MouseSensitivity; } catch { sens = 1f; }
        if (sens <= 0f) sens = 1f;

        float mouseX = Input.GetAxisRaw("Mouse X") * baseSensitivity * sens;
        float mouseY = Input.GetAxisRaw("Mouse Y") * baseSensitivity * sens;

        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // Плавное сглаживание
        currentYaw = Mathf.Lerp(currentYaw, yaw, Time.unscaledDeltaTime * smoothing);
        currentPitch = Mathf.Lerp(currentPitch, pitch, Time.unscaledDeltaTime * smoothing);

        if (playerBody != null)
        {
            playerBody.rotation = Quaternion.Euler(0f, currentYaw, 0f);
        }
        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(currentPitch, 0f, 0f);
        }
    }

    private void LockCursorIfPlaying()
    {
        // Курсор блокируется только когда Time.timeScale > 0 (идёт игра, не пауза и не конец уровня).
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