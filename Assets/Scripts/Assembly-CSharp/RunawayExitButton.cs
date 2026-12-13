using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RunawayExitButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, ISubmitHandler
{
    [Header("Дрожь при наведении")]
    public float shakeAmplitude = 3.5f;
    public float shakeFrequency = 45f;
    public float tiltAmplitude = 3f;

    [Header("Побег от курсора / тапа")]
    public int maxDodges = 3;
    public float dodgeStep = 240f;
    public float moveSpeed = 24f;
    public Vector2 bounds = new Vector2(220f, 65f);

    [Header("Реакция кнопки Stay")]
    public RectTransform stayButtonRect;
    public static int lastDodgeCount;

    [Header("Вылетающие реплики кнопки")]
    public TMP_FontAsset fontAsset;
    public Color speechColor = Color.white;
    public float speechFontSize = 36f;
    public float speechLifetime = 1.15f;
    public string[] dodgePhrases = new string[] { "NOPE!", "TOO SLOW!", "STOP IT!" };
    public string surrenderPhrase = "FINE...";

    [Header("Физический обвал при выходе (≈ 5.7 сек)")]
    [Tooltip("Перетащи сюда все элементы UI (заголовки, кнопки, панели), которые должны упасть")]
    public List<RectTransform> uiElementsToCollapse = new List<RectTransform>();
    [Tooltip("Опционально: тёмный фон за попапом, чтобы плавно исчез при обвале")]
    public Graphic popupBackdropToFade;
    [Tooltip("Сколько секунд элементы держатся и трясутся перед тем, как начать падать")]
    public float hangDuration = 1.5f;
    [Tooltip("За сколько секунд элементы по очереди срываются вниз")]
    public float cascadeDuration = 2.2f;
    [Tooltip("Сколько секунд даётся последним элементам на падение и отскоки до выключения экрана")]
    public float afterFallDelay = 2.0f;
    public float gravityPower = 1800f;

    [Header("Прицельное падение сверху (например Play -> Multiplayer)")]
    [Tooltip("Верхняя кнопка, которая должна упасть сверху (перетащи PlayButton)")]
    public RectTransform fallingTopButton;
    [Tooltip("Нижняя кнопка, на которую нужно упасть (перетащи MultiplayerButton)")]
    public RectTransform targetBottomButton;
    [Tooltip("Сбить нижнюю кнопку вниз в момент удара сверху")]
    public bool knockTargetOnImpact = true;

    [Header("Замедление и выразительность эффектов")]
    [Range(0.2f, 1.5f)]
    [Tooltip("Скорость физики падения (0.55 = плавное слоу-мо, чтобы всё успеть разглядеть)")]
    public float physicsTimeScale = 0.55f;
    [Range(0.5f, 3f)]
    [Tooltip("Множитель длительности выключения ЭЛТ-телевизора в конце")]
    public float crtEffectScale = 1.6f;

    [Header("Эффект удерживания и разлёта")]
    public float hangShakeAmplitude = 7f;
    public float hangMaxTilt = 16f;
    public float hangSagDistance = 10f;
    [Tooltip("Игнорировать столкновения между элементами, которые перекрываются (убирает выстреливание вверх)")]
    public bool ignoreInitialOverlaps = true;
    [Tooltip("Если включить, элементы будут падать сквозь друг друга (кроме пары Play -> Multiplayer)")]
    public bool collideOnlyWithFloor = false;
    public float collapseHorizontalSpread = 75f;
    public Vector2 collapseVerticalImpulse = new Vector2(-30f, 35f);
    public float collapseAngularSpeed = 160f;

    private RectTransform rect;
    private Button button;
    private Vector2 initialAnchoredPos;
    private Vector2 currentAnchoredPos;
    private Vector2 targetAnchoredPos;
    private Vector3 initialStayScale = Vector3.one;

    private bool isHovered;
    private int dodgeCount;
    private float blockClickUntil;
    private float panicUntil;
    private bool surrenderedSpoken;
    private int lastTriggerFrame = -1;
    private bool initialized;
    private bool isCollapsing;

    private bool hasSavedPhysicsState;
    private SimulationMode2D prevSimulationMode;
    private Vector2 prevGravity;
    private readonly List<GameObject> spawnedCollapseObjects = new List<GameObject>();

    public bool IsEscaping => Time.unscaledTime < blockClickUntil;

    private sealed class SpeechRunner : MonoBehaviour { }

    private sealed class HangingItem
    {
        public RectTransform rect;
        public Rigidbody2D rb;
        public BoxCollider2D col;
        public Bounds initialWorldBounds;
        public Vector2 startAnchoredPos;
        public Quaternion startRotation;
        public Vector2 sagOffset;
        public float targetTilt;
        public float tremblePhase;
        public float dropTime;
        public bool dropped;
        public bool isTopImpactPair;
    }

    private void Init()
    {
        if (initialized) return;

        rect = GetComponent<RectTransform>();
        button = GetComponent<Button>();

        if (fontAsset == null)
        {
            TextMeshProUGUI btnTxt = GetComponentInChildren<TextMeshProUGUI>(true);
            if (btnTxt != null) fontAsset = btnTxt.font;
        }

        if (rect != null)
        {
            initialAnchoredPos = rect.anchoredPosition;
            currentAnchoredPos = initialAnchoredPos;
            targetAnchoredPos = initialAnchoredPos;
        }

        if (stayButtonRect != null)
            initialStayScale = stayButtonRect.localScale;

        initialized = true;
    }

    private void OnEnable()
    {
        Init();

        dodgeCount = 0;
        lastDodgeCount = 0;
        isHovered = false;
        blockClickUntil = 0f;
        panicUntil = 0f;
        surrenderedSpoken = false;
        isCollapsing = false;
        lastTriggerFrame = -1;

        if (button != null)
            button.interactable = true;

        if (stayButtonRect != null)
            stayButtonRect.localScale = initialStayScale;

        if (rect != null)
        {
            currentAnchoredPos = initialAnchoredPos;
            targetAnchoredPos = initialAnchoredPos;
            rect.anchoredPosition = initialAnchoredPos;
            rect.localRotation = Quaternion.identity;
        }
    }

    private void OnDisable()
    {
        RestorePhysicsState();

        for (int i = 0; i < spawnedCollapseObjects.Count; i++)
        {
            if (spawnedCollapseObjects[i] != null)
                Destroy(spawnedCollapseObjects[i]);
        }
        spawnedCollapseObjects.Clear();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isCollapsing) return;
        isHovered = true;
        TryDodge(eventData.position, eventData.pressEventCamera);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (isCollapsing) return;

        if (dodgeCount >= maxDodges && !IsEscaping)
        {
            StartCoroutine(CollapseAndQuitRoutine());
            return;
        }

        TryDodge(eventData.position, eventData.pressEventCamera);
    }

    public void OnSubmit(BaseEventData eventData)
    {
        if (isCollapsing) return;

        if (dodgeCount >= maxDodges && !IsEscaping)
        {
            StartCoroutine(CollapseAndQuitRoutine());
            return;
        }

        TryDodge(RectTransformUtility.WorldToScreenPoint(null, transform.position), null);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }

    private bool TryDodge(Vector2 pointerScreenPos, Camera eventCamera)
    {
        if (rect == null || isCollapsing) return false;
        if (IsEscaping) return true;

        if (lastTriggerFrame == Time.frameCount)
            return IsEscaping;
        lastTriggerFrame = Time.frameCount;

        if (dodgeCount >= maxDodges)
        {
            if (!surrenderedSpoken && !string.IsNullOrEmpty(surrenderPhrase))
            {
                surrenderedSpoken = true;
                SpawnSpeech(surrenderPhrase, GetTargetWorldPos());
            }
            return false;
        }

        int currentDodgeIndex = dodgeCount;
        dodgeCount++;
        lastDodgeCount = dodgeCount;

        blockClickUntil = Time.unscaledTime + 0.35f;

        Vector2 localPointer = targetAnchoredPos;
        RectTransform parentRect = rect.parent as RectTransform;
        if (parentRect != null)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRect,
                pointerScreenPos,
                eventCamera,
                out localPointer
            );
        }

        Vector2 bestPos = targetAnchoredPos;
        float bestScore = -1f;

        Vector2 fallbackPos = targetAnchoredPos;
        float fallbackScore = -1f;

        for (int i = 0; i < 24; i++)
        {
            float rx = Random.Range(-bounds.x, bounds.x);
            float ry = Random.Range(-bounds.y, bounds.y);
            Vector2 candidate = initialAnchoredPos + new Vector2(rx, ry);

            float distFromSelf = Vector2.Distance(candidate, targetAnchoredPos);
            float distFromPointer = Vector2.Distance(candidate, localPointer);

            if (distFromPointer > fallbackScore)
            {
                fallbackScore = distFromPointer;
                fallbackPos = candidate;
            }

            if (distFromSelf >= dodgeStep * 0.65f && distFromPointer > bestScore)
            {
                bestScore = distFromPointer;
                bestPos = candidate;
            }
        }

        if (bestScore < 0f)
            bestPos = fallbackPos;

        if (dodgePhrases != null && dodgePhrases.Length > 0)
        {
            string phrase = dodgePhrases[Mathf.Clamp(currentDodgeIndex, 0, dodgePhrases.Length - 1)];
            SpawnSpeech(phrase, transform.position);
        }

        targetAnchoredPos = bestPos;
        panicUntil = Time.unscaledTime + 0.45f;
        return true;
    }

    private IEnumerator CollapseAndQuitRoutine()
    {
        isCollapsing = true;
        isHovered = false;
        if (button != null) button.interactable = false;

        Canvas canvas = FindTargetCanvas();
        float canvasScale = canvas != null ? Mathf.Max(0.0001f, canvas.transform.lossyScale.y) : 1f;

        SpawnSpeech("BYE...", transform.position);

        if (popupBackdropToFade != null)
            StartCoroutine(FadeOutGraphic(popupBackdropToFade, Mathf.Max(0.4f, hangDuration * 0.9f)));

        SavePhysicsState();
        Physics2D.simulationMode = SimulationMode2D.Script;
        Physics2D.gravity = new Vector2(0f, -9.81f);

        // Собираем все падающие элементы (включая Play/Multiplayer, если их указали в полях выше)
        List<RectTransform> allItems = new List<RectTransform>();
        HashSet<RectTransform> collapsingSet = new HashSet<RectTransform>();

        foreach (var item in uiElementsToCollapse)
        {
            if (item == null || item == rect) continue;
            if (item.GetComponent<Canvas>() != null) continue;
            if (collapsingSet.Add(item))
                allItems.Add(item);
        }

        if (fallingTopButton != null && fallingTopButton != rect && collapsingSet.Add(fallingTopButton))
            allItems.Add(fallingTopButton);

        if (targetBottomButton != null && targetBottomButton != rect && collapsingSet.Add(targetBottomButton))
            allItems.Add(targetBottomButton);

        if (rect != null && collapsingSet.Add(rect))
            allItems.Add(rect);

        // Отключаем LayoutGroup и выносим вложенные элементы из PopupCard
        for (int i = 0; i < allItems.Count; i++)
            DisableItemAndParentLayouts(allItems[i], canvas);

        DetachNestedCollapsingItems(allItems, collapsingSet, canvas);

        // Пол по нижней границе Canvas
        if (canvas != null)
        {
            GameObject floorObj = new GameObject("UI_PhysicsFloor");
            spawnedCollapseObjects.Add(floorObj);
            floorObj.transform.SetParent(canvas.transform, false);

            RectTransform canvasRect = canvas.GetComponent<RectTransform>();
            RectTransform floorRect = floorObj.AddComponent<RectTransform>();
            floorRect.anchorMin = new Vector2(0.5f, 0f);
            floorRect.anchorMax = new Vector2(0.5f, 0f);
            floorRect.anchoredPosition = new Vector2(0f, -25f);

            float floorWidth = canvasRect != null ? canvasRect.rect.width * 2f : 4000f;
            BoxCollider2D floorCol = floorObj.AddComponent<BoxCollider2D>();
            floorCol.size = new Vector2(floorWidth, 50f);
        }

        PhysicsMaterial2D bounceMat = new PhysicsMaterial2D("UIBounce")
        {
            bounciness = 0.5f,
            friction = 0.3f
        };

        // Сама кнопка Exit отваливается сразу (без коллайдера)
        if (rect != null && rect.GetComponent<Rigidbody2D>() == null)
        {
            Rigidbody2D selfRb = rect.gameObject.AddComponent<Rigidbody2D>();
            selfRb.gravityScale = (gravityPower * 1.25f * canvasScale) / 9.81f;
            selfRb.angularVelocity = Random.Range(-280f, 280f);
            SetVelocity(selfRb, new Vector2(Random.Range(-80f, 80f), 140f) * canvasScale);
        }

        // Создаём Kinematic-физику и коллайдеры ДЛЯ ВСЕХ элементов сразу с t = 0,
        // чтобы висящие кнопки уже были твёрдыми и по ним можно было ударить!
        List<HangingItem> hangingItems = new List<HangingItem>();
        HangingItem topImpactItem = null;
        HangingItem bottomImpactItem = null;

        for (int i = 0; i < allItems.Count; i++)
        {
            RectTransform item = allItems[i];
            if (item == null || item == rect) continue;
            if (item.GetComponent<Rigidbody2D>() != null) continue;

            Rigidbody2D rb = item.gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = (gravityPower * canvasScale) / 9.81f;

            BoxCollider2D col = item.gameObject.AddComponent<BoxCollider2D>();
            col.size = item.rect.size;
            col.offset = item.rect.center;
            col.sharedMaterial = bounceMat;

            bool isTop = fallingTopButton != null && item == fallingTopButton;
            bool isBottom = targetBottomButton != null && item == targetBottomButton;

            float tiltDir = Random.value < 0.5f ? -1f : 1f;
            float tiltMag = Random.Range(Mathf.Min(5f, hangMaxTilt), Mathf.Max(5f, hangMaxTilt));
            if (isTop || isBottom) tiltMag = Mathf.Min(tiltMag, 7f);

            // Верхняя кнопка (Play) не проседает вниз, чтобы не залезть в нижнюю до удара
            Vector2 sag = isTop
                ? Vector2.zero
                : new Vector2(Random.Range(-6f, 6f), -Random.Range(hangSagDistance * 0.45f, hangSagDistance));

            HangingItem h = new HangingItem
            {
                rect = item,
                rb = rb,
                col = col,
                initialWorldBounds = GetWorldRectBounds(item),
                startAnchoredPos = item.anchoredPosition,
                startRotation = item.localRotation,
                sagOffset = sag,
                targetTilt = tiltDir * tiltMag,
                tremblePhase = Random.Range(0f, 100f),
                dropped = false,
                isTopImpactPair = isTop
            };

            hangingItems.Add(h);
            if (isTop) topImpactItem = h;
            if (isBottom) bottomImpactItem = h;
        }

        // Настраиваем игнорирование столкновений для наложенных элементов
        float shrinkMargin = 4f * canvasScale;
        for (int i = 0; i < hangingItems.Count; i++)
        {
            for (int j = i + 1; j < hangingItems.Count; j++)
            {
                HangingItem a = hangingItems[i];
                HangingItem b = hangingItems[j];

                bool isForcedPair = (a == topImpactItem && b == bottomImpactItem) ||
                                    (b == topImpactItem && a == bottomImpactItem);

                if (isForcedPair)
                {
                    // Пара Play <-> Multiplayer ВСЕГДА сталкивается
                    Physics2D.IgnoreCollision(a.col, b.col, false);
                    continue;
                }

                Bounds bA = ShrinkBounds(a.initialWorldBounds, shrinkMargin);
                Bounds bB = ShrinkBounds(b.initialWorldBounds, shrinkMargin);

                if (collideOnlyWithFloor || (ignoreInitialOverlaps && bA.Intersects(bB)))
                    Physics2D.IgnoreCollision(a.col, b.col, true);
            }
        }

        // Перемешиваем остальные элементы, но для пары Play -> Multiplayer задаём строгий порядок
        List<HangingItem> cascadeQueue = new List<HangingItem>();
        for (int i = 0; i < hangingItems.Count; i++)
        {
            if (hangingItems[i] == topImpactItem || hangingItems[i] == bottomImpactItem) continue;
            cascadeQueue.Add(hangingItems[i]);
        }

        for (int i = cascadeQueue.Count - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            var tmp = cascadeQueue[i];
            cascadeQueue[i] = cascadeQueue[rnd];
            cascadeQueue[rnd] = tmp;
        }

        float safeHang = Mathf.Max(0f, hangDuration);
        float safeCascade = Mathf.Max(0f, cascadeDuration);
        float safeAfter = Mathf.Max(0.2f, afterFallDelay);
        float totalDuration = safeHang + safeCascade + safeAfter;

        if (topImpactItem != null && bottomImpactItem != null)
        {
            // Play падает самой первой, а Multiplayer ждёт удара сверху
            topImpactItem.dropTime = safeHang;
            bottomImpactItem.dropTime = safeHang + safeCascade;

            for (int i = 0; i < cascadeQueue.Count; i++)
            {
                float tNorm = (float)(i + 1) / (cascadeQueue.Count + 1);
                cascadeQueue[i].dropTime = safeHang + tNorm * safeCascade;
            }
        }
        else
        {
            if (topImpactItem != null) cascadeQueue.Add(topImpactItem);
            if (bottomImpactItem != null) cascadeQueue.Add(bottomImpactItem);

            for (int i = 0; i < cascadeQueue.Count; i++)
            {
                float tNorm = cascadeQueue.Count > 1 ? (float)i / (cascadeQueue.Count - 1) : 0f;
                cascadeQueue[i].dropTime = safeHang + tNorm * safeCascade;
            }
        }

        float minY = Mathf.Min(collapseVerticalImpulse.x, collapseVerticalImpulse.y);
        float maxY = Mathf.Max(collapseVerticalImpulse.x, collapseVerticalImpulse.y);
        float simScale = Mathf.Clamp(physicsTimeScale, 0.2f, 1.5f);

        const float fixedStep = 1f / 60f;
        float elapsed = 0f;
        float accumulator = 0f;

        Physics2D.SyncTransforms();

        while (elapsed < totalDuration)
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            elapsed += dt;
            accumulator += dt * simScale;

            bool anyMovedOrDropped = false;

            for (int i = 0; i < hangingItems.Count; i++)
            {
                HangingItem h = hangingItems[i];
                if (h.dropped || h.rect == null) continue;

                if (elapsed >= h.dropTime)
                {
                    DropHangingItem(h, canvasScale, minY, maxY, knockedByHit: false);
                    anyMovedOrDropped = true;
                }
                else
                {
                    float snapP = Mathf.Clamp01(elapsed / 0.25f);
                    float easeSnap = 1f - Mathf.Pow(1f - snapP, 3f);

                    float panicP = h.dropTime > 0.01f ? Mathf.Clamp01(elapsed / h.dropTime) : 1f;
                    float shakeStrength = Mathf.Lerp(1.5f, hangShakeAmplitude, panicP * panicP);

                    Vector2 jitter = new Vector2(
                        Mathf.Sin(elapsed * 55f + h.tremblePhase),
                        Mathf.Cos(elapsed * 63f + h.tremblePhase)
                    ) * shakeStrength;

                    float tiltJitter = Mathf.Sin(elapsed * 47f + h.tremblePhase) * (4f * panicP);

                    h.rect.anchoredPosition = h.startAnchoredPos + h.sagOffset * easeSnap + jitter;
                    h.rect.localRotation = h.startRotation * Quaternion.Euler(0f, 0f, h.targetTilt * easeSnap + tiltJitter);
                    anyMovedOrDropped = true;
                }
            }

            if (anyMovedOrDropped)
                Physics2D.SyncTransforms();

            while (accumulator >= fixedStep)
            {
                Physics2D.Simulate(fixedStep);
                accumulator -= fixedStep;

                // Как только Play врезается в Multiplayer — сбиваем Multiplayer вниз!
                if (knockTargetOnImpact && topImpactItem != null && bottomImpactItem != null && !bottomImpactItem.dropped)
                {
                    if (topImpactItem.col != null && bottomImpactItem.col != null &&
                        topImpactItem.col.IsTouching(bottomImpactItem.col))
                    {
                        DropHangingItem(bottomImpactItem, canvasScale, minY, maxY, knockedByHit: true);
                    }
                }
            }

            yield return null;
        }

        if (accumulator > 0f)
            Physics2D.Simulate(accumulator);

        if (canvas != null)
            yield return StartCoroutine(CrtShutdownEffect(canvas));

        RestorePhysicsState();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void DropHangingItem(HangingItem h, float canvasScale, float minY, float maxY, bool knockedByHit)
    {
        if (h == null || h.dropped || h.rb == null) return;
        h.dropped = true;

        if (!knockedByHit)
        {
            h.rect.anchoredPosition = h.startAnchoredPos + h.sagOffset;
            h.rect.localRotation = h.startRotation * Quaternion.Euler(0f, 0f, h.targetTilt);
            Physics2D.SyncTransforms();
        }

        h.rb.bodyType = RigidbodyType2D.Dynamic;
        h.rb.gravityScale = (gravityPower * canvasScale) / 9.81f;

        if (knockedByHit)
        {
            // Импульс вниз при ударе сверху кнопкой Play
            h.rb.angularVelocity = Random.Range(-collapseAngularSpeed * 1.3f, collapseAngularSpeed * 1.3f);
            SetVelocity(h.rb, new Vector2(Random.Range(-65f, 65f), -220f) * canvasScale);
        }
        else if (h.isTopImpactPair)
        {
            // Play падает почти ровно вниз, чтобы точно попасть по Multiplayer
            h.rb.angularVelocity = Random.Range(-25f, 25f);
            SetVelocity(h.rb, new Vector2(Random.Range(-12f, 12f), 0f) * canvasScale);
        }
        else
        {
            h.rb.angularVelocity = Random.Range(-collapseAngularSpeed, collapseAngularSpeed);
            SetVelocity(
                h.rb,
                new Vector2(
                    Random.Range(-collapseHorizontalSpread, collapseHorizontalSpread),
                    Random.Range(minY, maxY)
                ) * canvasScale
            );
        }
    }

    private void DetachNestedCollapsingItems(List<RectTransform> collapseItems, HashSet<RectTransform> collapsingSet, Canvas canvas)
    {
        List<(RectTransform item, RectTransform highestAncestor)> toDetach = new List<(RectTransform, RectTransform)>();

        for (int i = 0; i < collapseItems.Count; i++)
        {
            RectTransform item = collapseItems[i];
            RectTransform highestAncestor = null;
            Transform current = item.parent;

            while (current != null)
            {
                if (current is RectTransform parentRect && collapsingSet.Contains(parentRect))
                    highestAncestor = parentRect;

                if (canvas != null && current == canvas.transform)
                    break;

                current = current.parent;
            }

            if (highestAncestor != null)
                toDetach.Add((item, highestAncestor));
        }

        Dictionary<RectTransform, int> siblingOffsets = new Dictionary<RectTransform, int>();
        for (int i = 0; i < toDetach.Count; i++)
        {
            var (item, ancestor) = toDetach[i];
            Transform targetParent = ancestor.parent != null ? ancestor.parent : (canvas != null ? canvas.transform : null);
            if (targetParent == null) continue;

            if (!siblingOffsets.TryGetValue(ancestor, out int offset))
                offset = 0;

            offset++;
            siblingOffsets[ancestor] = offset;

            item.SetParent(targetParent, true);
            item.SetSiblingIndex(ancestor.GetSiblingIndex() + offset);
        }
    }

    private static Bounds GetWorldRectBounds(RectTransform rt)
    {
        Vector3[] corners = new Vector3[4];
        rt.GetWorldCorners(corners);

        Bounds b = new Bounds(corners[0], Vector3.zero);
        for (int i = 1; i < 4; i++)
            b.Encapsulate(corners[i]);

        Vector3 center = b.center;
        center.z = 0f;
        Vector3 size = b.size;
        size.z = 1f;
        return new Bounds(center, size);
    }

    private static Bounds ShrinkBounds(Bounds b, float shrinkBy)
    {
        Vector3 s = b.size;
        s.x = Mathf.Max(0.001f, s.x - shrinkBy);
        s.y = Mathf.Max(0.001f, s.y - shrinkBy);
        b.size = s;
        return b;
    }

    private IEnumerator FadeOutGraphic(Graphic graphic, float duration)
    {
        Color startColor = graphic.color;
        float t = 0f;
        while (t < duration && graphic != null)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / Mathf.Max(0.01f, duration));
            graphic.color = new Color(startColor.r, startColor.g, startColor.b, Mathf.Lerp(startColor.a, 0f, p));
            yield return null;
        }
    }

    private IEnumerator CrtShutdownEffect(Canvas canvas)
    {
        float scale = Mathf.Clamp(crtEffectScale, 0.5f, 3f);

        GameObject blackBg = new GameObject("CRT_Blackout", typeof(RectTransform), typeof(Image));
        spawnedCollapseObjects.Add(blackBg);
        blackBg.transform.SetParent(canvas.transform, false);
        blackBg.transform.SetAsLastSibling();

        RectTransform bgRect = blackBg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        Image bgImg = blackBg.GetComponent<Image>();
        bgImg.color = Color.black;
        bgImg.raycastTarget = true;

        GameObject whiteLine = new GameObject("CRT_Line", typeof(RectTransform), typeof(Image));
        spawnedCollapseObjects.Add(whiteLine);
        whiteLine.transform.SetParent(canvas.transform, false);
        whiteLine.transform.SetAsLastSibling();

        RectTransform lineRect = whiteLine.GetComponent<RectTransform>();
        lineRect.anchorMin = Vector2.zero;
        lineRect.anchorMax = Vector2.one;
        lineRect.offsetMin = Vector2.zero;
        lineRect.offsetMax = Vector2.zero;
        lineRect.pivot = new Vector2(0.5f, 0.5f);

        Image lineImg = whiteLine.GetComponent<Image>();
        lineImg.color = Color.white;
        lineImg.raycastTarget = false;

        float duration = 0.24f * scale;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / duration);
            lineRect.localScale = new Vector3(1f, Mathf.Lerp(1f, 0.007f, p * p), 1f);
            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.08f * scale);

        t = 0f;
        duration = 0.18f * scale;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / duration);
            lineRect.localScale = new Vector3(Mathf.Lerp(1f, 0.01f, p * p), 0.007f, 1f);
            yield return null;
        }

        t = 0f;
        duration = 0.14f * scale;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / duration);
            lineImg.color = new Color(1f, 1f, 1f, 1f - p);
            lineRect.localScale = Vector3.Lerp(new Vector3(0.01f, 0.007f, 1f), Vector3.zero, p);
            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.15f);
    }

    private Vector3 GetTargetWorldPos()
    {
        RectTransform parentRect = rect != null ? rect.parent as RectTransform : null;
        if (parentRect != null)
            return parentRect.TransformPoint(targetAnchoredPos);
        return transform.position;
    }

    private void SpawnSpeech(string text, Vector3 originWorldPos)
    {
        Canvas canvas = FindTargetCanvas();
        if (canvas == null) return;

        GameObject go = new GameObject("ExitSpeechText", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(canvas.transform, false);
        go.transform.SetAsLastSibling();

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(500f, 100f);
        rt.position = originWorldPos;
        rt.anchoredPosition += Vector2.up * 25f;

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        if (fontAsset != null) tmp.font = fontAsset;
        tmp.fontSize = speechFontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = speechColor;
        tmp.raycastTarget = false;
        tmp.outlineWidth = 0.28f;
        tmp.outlineColor = new Color32(0, 0, 0, 255);

        float angleRad = Random.Range(45f, 135f) * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
        float speed = Random.Range(120f, 180f);
        float rotSpeed = Random.Range(-18f, 18f);

        SpeechRunner runner = go.AddComponent<SpeechRunner>();
        runner.StartCoroutine(AnimateSpeech(rt, tmp, dir * speed, rotSpeed));
    }

    private IEnumerator AnimateSpeech(RectTransform rt, TextMeshProUGUI tmp, Vector2 velocity, float rotSpeed)
    {
        float elapsed = 0f;
        Color startCol = tmp.color;
        float life = Mathf.Max(0.01f, speechLifetime);
        rt.localScale = Vector3.one * 0.65f;

        while (rt != null)
        {
            float dt = Time.unscaledDeltaTime;
            elapsed += dt;
            float t = Mathf.Clamp01(elapsed / life);

            rt.anchoredPosition += velocity * dt;
            rt.Rotate(0f, 0f, rotSpeed * dt);

            float popT = Mathf.Clamp01(t / 0.22f);
            rt.localScale = Vector3.one * Mathf.Lerp(0.65f, 1.15f, popT);

            float fadeT = Mathf.InverseLerp(0.45f, 1f, t);
            tmp.color = Color.Lerp(startCol, Color.clear, fadeT);

            if (t >= 1f) break;
            yield return null;
        }

        if (rt != null) Destroy(rt.gameObject);
    }

    private void Update()
    {
        if (rect == null || isCollapsing) return;

        if (button != null)
        {
            bool shouldBeInteractable = !IsEscaping;
            if (button.interactable != shouldBeInteractable)
                button.interactable = shouldBeInteractable;
        }

        float dt = Time.unscaledDeltaTime;
        float posLerp = 1f - Mathf.Exp(-moveSpeed * dt);
        currentAnchoredPos = Vector2.Lerp(currentAnchoredPos, targetAnchoredPos, posLerp);

        bool inPanic = Time.unscaledTime < panicUntil;
        if (isHovered || IsEscaping || inPanic)
        {
            float t = Time.unscaledTime * shakeFrequency;
            Vector2 jitter = new Vector2(
                Mathf.Sin(t * 1.3f) * shakeAmplitude,
                Mathf.Cos(t * 1.7f) * shakeAmplitude
            );
            rect.anchoredPosition = currentAnchoredPos + jitter;
            rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 1.5f) * tiltAmplitude);
        }
        else
        {
            rect.anchoredPosition = currentAnchoredPos;
            float rotLerp = 1f - Mathf.Exp(-10f * dt);
            rect.localRotation = Quaternion.Lerp(rect.localRotation, Quaternion.identity, rotLerp);
        }

        if (stayButtonRect != null && dodgeCount > 0)
        {
            float targetScaleFactor = 1f + dodgeCount * 0.12f;
            if (dodgeCount >= maxDodges && maxDodges > 0)
                targetScaleFactor += Mathf.Sin(Time.unscaledTime * 8f) * 0.04f;

            float scaleLerp = 1f - Mathf.Exp(-10f * dt);
            stayButtonRect.localScale = Vector3.Lerp(stayButtonRect.localScale, initialStayScale * targetScaleFactor, scaleLerp);
        }
    }

    private Canvas FindTargetCanvas()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null) return canvas.rootCanvas;

#if UNITY_2023_1_OR_NEWER
        canvas = FindFirstObjectByType<Canvas>();
#else
        canvas = FindObjectOfType<Canvas>();
#endif
        return canvas != null ? canvas.rootCanvas : null;
    }

    private void DisableItemAndParentLayouts(RectTransform item, Canvas stopAtCanvas)
    {
        ContentSizeFitter csf = item.GetComponent<ContentSizeFitter>();
        if (csf != null) csf.enabled = false;

        LayoutGroup selfLg = item.GetComponent<LayoutGroup>();
        if (selfLg != null) selfLg.enabled = false;

        Transform current = item.parent;
        while (current != null)
        {
            LayoutGroup lg = current.GetComponent<LayoutGroup>();
            if (lg != null) lg.enabled = false;

            ContentSizeFitter parentCsf = current.GetComponent<ContentSizeFitter>();
            if (parentCsf != null) parentCsf.enabled = false;

            if (stopAtCanvas != null && current == stopAtCanvas.transform)
                break;

            current = current.parent;
        }
    }

    private static void SetVelocity(Rigidbody2D rb, Vector2 velocity)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = velocity;
#else
        rb.velocity = velocity;
#endif
    }

    private void SavePhysicsState()
    {
        if (hasSavedPhysicsState) return;
        prevSimulationMode = Physics2D.simulationMode;
        prevGravity = Physics2D.gravity;
        hasSavedPhysicsState = true;
    }

    private void RestorePhysicsState()
    {
        if (!hasSavedPhysicsState) return;
        Physics2D.simulationMode = prevSimulationMode;
        Physics2D.gravity = prevGravity;
        hasSavedPhysicsState = false;
    }
}