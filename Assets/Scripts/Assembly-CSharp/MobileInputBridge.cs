using System;
using UnityEngine;
using UnityEngine.EventSystems;

public static class MobileInputBridge
{
    public static float MoveX;
    public static float MoveY;
    public static bool IsRunning;

    public static float LookDeltaX;
    public static float LookDeltaY;

    public static bool FireHeld;
    public static bool FireDown;
    public static bool JumpDown;
    public static bool JumpHeld;

    public static bool ZoomDown;
    public static bool ZoomToggled;

    public static bool SwitchNextDown;
    public static bool SwitchPrevDown;

    public static bool InteractDown;

    public static bool CrouchToggled;
    public static bool CrouchHeld;

    // Событие, которое срабатывает при переключении мобильного UI
    public static event Action OnMobileUIChanged;

    public static bool IsMobileUIActive
    {
        get
        {
            if (Application.isMobilePlatform) return true;
#if UNITY_EDITOR
            if (UnityEngine.Device.SystemInfo.deviceType == DeviceType.Handheld) return true;
#endif
            return PlayerPrefs.GetInt("MobileUI", 0) == 1;
        }
        set
        {
            PlayerPrefs.SetInt("MobileUI", value ? 1 : 0);
            PlayerPrefs.Save();
            // Вызываем событие при изменении
            OnMobileUIChanged?.Invoke();
        }
    }

    public static bool AllowMouseShoot => !IsMobileUIActive && Input.touchCount == 0 && !IsPointerOverUI();

    public static bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(i).fingerId))
                    return true;
            }
            return false;
        }
        return EventSystem.current.IsPointerOverGameObject();
    }

    public static void ResetFrameTriggers()
    {
        // LookDeltaX и LookDeltaY НЕ сбрасываем здесь, камера делает это сама!
        FireDown = false;
        JumpDown = false;
        ZoomDown = false;
        SwitchNextDown = false;
        SwitchPrevDown = false;
        InteractDown = false;
    }

    public static void ResetAll()
    {
        MoveX = 0f;
        MoveY = 0f;
        IsRunning = false;
        FireHeld = false;
        JumpHeld = false;
        ZoomToggled = false;
        CrouchToggled = false;
        CrouchHeld = false;
        ResetFrameTriggers();
    }
}