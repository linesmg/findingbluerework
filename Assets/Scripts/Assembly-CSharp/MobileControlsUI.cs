using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class MobileControlsUI : MonoBehaviour
{
    private RectTransform stickBg;
    private RectTransform stickKnob;
    private int moveFingerId = -1;
    private Vector2 stickStartPos;
    private float stickRadius = 110f;

    private int lookFingerId = -1;
    private Vector2 lastLookPos;

    private int fireFingerId = -1;
    private Vector2 lastFirePos;
    private RectTransform fireBtnRect;
    private Image aimBtnImage;

    private readonly HashSet<int> blockedFingers = new HashSet<int>();
    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();

    private static Sprite circleSprite;

    private void Awake()
    {
        Image selfImg = GetComponent<Image>();
        if (selfImg != null) selfImg.raycastTarget = false;
        BuildUI();
    }

    private void OnDisable()
    {
        moveFingerId = -1;
        lookFingerId = -1;
        fireFingerId = -1;
        blockedFingers.Clear();
        MobileInputBridge.ResetAll();
    }

    private void BuildUI()
    {
        if (transform.Find("JoystickBg") != null) return;

        GameObject bgGo = new GameObject("JoystickBg", typeof(RectTransform), typeof(Image));
        bgGo.transform.SetParent(transform, false);
        stickBg = bgGo.GetComponent<RectTransform>();
        stickBg.anchorMin = Vector2.zero;
        stickBg.anchorMax = Vector2.zero;
        stickBg.pivot = new Vector2(0.5f, 0.5f);
        stickBg.sizeDelta = new Vector2(220f, 220f);
        stickBg.anchoredPosition = new Vector2(220f, 220f);
        Image bgImg = bgGo.GetComponent<Image>();
        bgImg.sprite = GetCircleSprite();
        bgImg.color = new Color(1f, 1f, 1f, 0.16f);
        bgImg.raycastTarget = false;

        GameObject knobGo = new GameObject("JoystickKnob", typeof(RectTransform), typeof(Image));
        knobGo.transform.SetParent(bgGo.transform, false);
        stickKnob = knobGo.GetComponent<RectTransform>();
        stickKnob.anchorMin = new Vector2(0.5f, 0.5f);
        stickKnob.anchorMax = new Vector2(0.5f, 0.5f);
        stickKnob.pivot = new Vector2(0.5f, 0.5f);
        stickKnob.sizeDelta = new Vector2(90f, 90f);
        Image knobImg = knobGo.GetComponent<Image>();
        knobImg.sprite = GetCircleSprite();
        knobImg.color = new Color(1f, 1f, 1f, 0.55f);
        knobImg.raycastTarget = false;

        // FIRE
        fireBtnRect = CreateActionButton("Btn_Fire", "FIRE", new Vector2(-210f, 210f), new Vector2(165f, 165f), new Color(0.95f, 0.28f, 0.28f, 0.48f), null, null, out _);

        // JUMP
        CreateActionButton("Btn_Jump", "JUMP", new Vector2(-410f, 155f), new Vector2(115f, 115f), new Color(1f, 1f, 1f, 0.24f),
            () => { MobileInputBridge.JumpDown = true; MobileInputBridge.JumpHeld = true; },
            () => { MobileInputBridge.JumpHeld = false; }, out _);

        // CROUCH (Перенесена выше и левее)
        CreateActionButton("Btn_Crouch", "CROUCH", new Vector2(-480f, 280f), new Vector2(100f, 100f), new Color(0.5f, 0.5f, 1f, 0.24f),
            () => { MobileInputBridge.CrouchHeld = true; MobileInputBridge.CrouchToggled = !MobileInputBridge.CrouchToggled; },
            () => { MobileInputBridge.CrouchHeld = false; }, out _);

        // AIM
        CreateActionButton("Btn_Aim", "AIM", new Vector2(-380f, 320f), new Vector2(105f, 105f), new Color(0.22f, 0.62f, 1f, 0.32f),
            () =>
            {
                MobileInputBridge.ZoomDown = true;
                MobileInputBridge.ZoomToggled = !MobileInputBridge.ZoomToggled;
                Debug.Log("AIM pressed! Toggled: " + MobileInputBridge.ZoomToggled);
            }, null, out aimBtnImage);

        // USE
        CreateActionButton("Btn_Use", "USE", new Vector2(-210f, 405f), new Vector2(95f, 95f), new Color(0.25f, 0.85f, 0.45f, 0.35f),
            () =>
            {
                MobileInputBridge.InteractDown = true;
                TriggerMobileInteract();
            }, null, out _);

        // ПЕРЕКЛЮЧЕНИЕ ОРУЖИЯ
        CreateActionButton("Btn_PrevWep", "<", new Vector2(-230f, -150f), new Vector2(85f, 75f), new Color(1f, 1f, 1f, 0.22f),
            () => { MobileInputBridge.SwitchPrevDown = true; }, null, out _, true);

        CreateActionButton("Btn_NextWep", ">", new Vector2(-125f, -150f), new Vector2(85f, 75f), new Color(1f, 1f, 1f, 0.22f),
            () => { MobileInputBridge.SwitchNextDown = true; }, null, out _, true);
    }

    private RectTransform CreateActionButton(string name, string label, Vector2 anchoredPos, Vector2 size, Color color, System.Action onDown, System.Action onUp, out Image outImg, bool topAnchor = false)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(EventTrigger));
        go.transform.SetParent(transform, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = topAnchor ? new Vector2(1f, 1f) : new Vector2(1f, 0f);
        rt.anchorMax = topAnchor ? new Vector2(1f, 1f) : new Vector2(1f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Image img = go.GetComponent<Image>();
        img.sprite = GetCircleSprite();
        img.color = color;
        img.raycastTarget = true;
        outImg = img;

        GameObject txtGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        txtGo.transform.SetParent(go.transform, false);
        RectTransform trt = txtGo.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;
        TextMeshProUGUI tmp = txtGo.GetComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 24f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;

        EventTrigger trigger = go.GetComponent<EventTrigger>();
        if (onDown != null)
        {
            var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            entry.callback.AddListener(_ => { rt.localScale = Vector3.one * 0.9f; onDown(); });
            trigger.triggers.Add(entry);
        }
        if (onUp != null || onDown != null)
        {
            var entryUp = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            entryUp.callback.AddListener(_ => { rt.localScale = Vector3.one; onUp?.Invoke(); });
            trigger.triggers.Add(entryUp);
        }

        return rt;
    }

    private bool IsInteractiveButtonHit(Vector2 screenPos)
    {
        if (EventSystem.current == null) return false;
        PointerEventData ped = new PointerEventData(EventSystem.current) { position = screenPos };
        uiHits.Clear();
        EventSystem.current.RaycastAll(ped, uiHits);
        for (int i = 0; i < uiHits.Count; i++)
        {
            GameObject hitGo = uiHits[i].gameObject;
            if (hitGo == null) continue;
            if (hitGo.GetComponentInParent<Button>() != null || hitGo.GetComponentInParent<EventTrigger>() != null || hitGo.GetComponentInParent<Slider>() != null)
                return true;
        }
        return false;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
        {
            moveFingerId = -1;
            lookFingerId = -1;
            fireFingerId = -1;
            blockedFingers.Clear();
            MobileInputBridge.ResetAll();
            return;
        }

        if (aimBtnImage != null)
            aimBtnImage.color = MobileInputBridge.ZoomToggled ? new Color(0.22f, 0.72f, 1f, 0.78f) : new Color(0.22f, 0.62f, 1f, 0.32f);

        float halfScreen = Screen.width * 0.5f;

        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                ProcessPointer(t.fingerId, t.phase, t.position, halfScreen);
            }
        }
        else if (MobileInputBridge.IsMobileUIActive)
        {
            if (Input.GetMouseButtonDown(0))
                ProcessPointer(99, TouchPhase.Began, Input.mousePosition, halfScreen);
            else if (Input.GetMouseButton(0))
                ProcessPointer(99, TouchPhase.Moved, Input.mousePosition, halfScreen);
            else if (Input.GetMouseButtonUp(0))
                ProcessPointer(99, TouchPhase.Ended, Input.mousePosition, halfScreen);
        }
    }

    private void ProcessPointer(int id, TouchPhase phase, Vector2 pos, float halfScreen)
    {
        if (phase == TouchPhase.Began)
        {
            if (fireFingerId == -1 && fireBtnRect != null && RectTransformUtility.RectangleContainsScreenPoint(fireBtnRect, pos))
            {
                fireFingerId = id;
                lastFirePos = pos;
                fireBtnRect.localScale = Vector3.one * 0.9f;
                MobileInputBridge.FireDown = true;
                MobileInputBridge.FireHeld = true;
                return;
            }

            if (IsInteractiveButtonHit(pos))
            {
                blockedFingers.Add(id);
                return;
            }

            if (pos.x < halfScreen && moveFingerId == -1)
            {
                moveFingerId = id;
                stickStartPos = pos;
                if (stickBg != null) stickBg.position = stickStartPos;
                if (stickKnob != null) stickKnob.anchoredPosition = Vector2.zero;
            }
            else if (pos.x >= halfScreen && lookFingerId == -1)
            {
                lookFingerId = id;
                lastLookPos = pos;
            }
        }
        else if (phase == TouchPhase.Moved || phase == TouchPhase.Stationary)
        {
            if (blockedFingers.Contains(id)) return;

            if (id == moveFingerId)
            {
                Vector2 delta = pos - stickStartPos;
                Vector2 clamped = Vector2.ClampMagnitude(delta, stickRadius);
                if (stickKnob != null) stickKnob.anchoredPosition = clamped;

                Vector2 norm = clamped / stickRadius;
                MobileInputBridge.MoveX = norm.x;
                MobileInputBridge.MoveY = norm.y;
                MobileInputBridge.IsRunning = norm.y > 0.82f;
            }
            else if (id == lookFingerId)
            {
                Vector2 d = pos - lastLookPos;
                lastLookPos = pos;
                MobileInputBridge.LookDeltaX += d.x * 0.22f;
                MobileInputBridge.LookDeltaY += d.y * 0.22f;
            }
            else if (id == fireFingerId)
            {
                // Камера при стрельбе больше не крутится (убран LookDelta)
                MobileInputBridge.FireHeld = true;
            }
        }
        else if (phase == TouchPhase.Ended || phase == TouchPhase.Canceled)
        {
            blockedFingers.Remove(id);
            if (id == moveFingerId)
            {
                moveFingerId = -1;
                MobileInputBridge.MoveX = 0f;
                MobileInputBridge.MoveY = 0f;
                MobileInputBridge.IsRunning = false;
                if (stickKnob != null) stickKnob.anchoredPosition = Vector2.zero;
                if (stickBg != null) stickBg.anchoredPosition = new Vector2(220f, 220f);
            }
            else if (id == lookFingerId)
            {
                lookFingerId = -1;
            }
            else if (id == fireFingerId)
            {
                fireFingerId = -1;
                MobileInputBridge.FireHeld = false;
                if (fireBtnRect != null) fireBtnRect.localScale = Vector3.one;
            }
        }
    }

    private void LateUpdate()
    {
        // Возвращаем сброс флагов нажатий (без сброса камеры)
        MobileInputBridge.ResetFrameTriggers();
    }

    private static Sprite GetCircleSprite()
    {
        if (circleSprite != null) return circleSprite;
        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float r = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(r, r));
                float a = Mathf.Clamp01((r - d) * 0.5f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        return circleSprite;
    }

    private void TriggerMobileInteract()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            foreach (Camera c in FindObjectsOfType<Camera>())
            {
                if (c != null && c.gameObject.activeInHierarchy && !c.name.Contains("Weapon") && !c.name.Contains("UI"))
                {
                    cam = c;
                    break;
                }
            }
        }
        if (cam == null) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, 3.8f))
        {
            if (hit.collider != null && hit.transform.tag != "Player")
            {
                hit.collider.SendMessageUpwards("ApplyDamage", 1f, SendMessageOptions.DontRequireReceiver);
            }
        }
    }
}