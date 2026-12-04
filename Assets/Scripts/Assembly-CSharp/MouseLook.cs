using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Настройки чувствительности")]
    [Tooltip("Базовый множитель чувствительности (умножается на PortSettings.MouseSensitivity).")]
    public float baseSensitivity = 2.0f;

    [Tooltip("Ограничение вертикального угла (градусы).")]
    public float minPitch = -80f;
    public float maxPitch = 80f;

    [Header("Ссылки")]
    public Transform playerBody;
    public Transform cameraTransform;

    private float yaw = 0f;
    private float pitch = 0f;
    private bool cursorLocked = false;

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

    private void Update()
    {
        // Если MouseLook висит сразу на двух камерах (Main Camera и Weapon Camera),
        // крутим тело игрока только с основной камеры, чтобы не удваивать скорость.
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

        yaw += mouseX;
        pitch = Mathf.Clamp(pitch - mouseY, minPitch, maxPitch);

        if (playerBody != null)
        {
            playerBody.rotation = Quaternion.Euler(0f, yaw, 0f);
        }
        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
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
