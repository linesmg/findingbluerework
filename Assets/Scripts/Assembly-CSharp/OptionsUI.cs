using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsUI : MonoBehaviour
{
    [Header("Слайдеры настроек")]
    public Slider soundSlider;
    public Slider musicSlider;
    public Slider sensitivitySlider;

    [Header("Подписи со счётчиками")]
    public TMP_Text soundLabelText;
    public TMP_Text musicLabelText;
    public TMP_Text sensitivityLabelText;

    [Header("Динамические иконки громкости")]
    public Image soundIconImage;
    public Sprite volumeMuteSprite;
    public Sprite volumeLowSprite;
    public Sprite volumeHighSprite;

    [Header("Динамические иконки музыки (4 ноты)")]
    public Image musicIconImage;
    public Sprite musicMuteSprite;
    public Sprite musicLowSprite;
    public Sprite musicMidSprite;
    public Sprite musicHighSprite;

    [Header("Источники музыки")]
    public AudioSource[] musicSources;

    [Header("Превью звука громкости")]
    public AudioClip previewSoundClip;

    [Header("Кнопки читов")]
    public Button unlockProgressButton;
    public Button resetProgressButton;
    public Button addGoldButton;
    public Button removeGoldButton;
    public LevelSelectUI levelSelectUI;

    [Header("Общий попап подтверждения")]
    public Button cheatsButton;
    public GameObject cheatsWarningPopup;
    public Transform popupCard;
    public TMP_Text warningTitleText;
    public TMP_Text warningBodyText;
    public Button cheatYesButton;
    public Button cheatNoButton;
    public GameObject progressButtonsGrid;
    public GameObject cheatButtonsGrid;

    [Header("Статичные иконки, которые тоже перекрашиваем в белый")]
    public Image[] extraWhiteIcons;

    private Action pendingConfirmAction;
    private float lastPreviewSoundVal = -1f;
    private AudioSource previewAudioSource;
    private AudioSource[] cachedAudioSources;
    private bool prefsDirty;

    private readonly Dictionary<Transform, Coroutine> activeSprings = new Dictionary<Transform, Coroutine>();
    private static readonly Dictionary<Sprite, Sprite> whiteSpriteCache = new Dictionary<Sprite, Sprite>();

    private Sprite whiteVolumeMute, whiteVolumeLow, whiteVolumeHigh;
    private Sprite whiteMusicMute, whiteMusicLow, whiteMusicMid, whiteMusicHigh;

    private void Awake()
    {
        previewAudioSource = gameObject.AddComponent<AudioSource>();
        previewAudioSource.playOnAwake = false;
        previewAudioSource.loop = false;
        previewAudioSource.spatialBlend = 0f; // Чистый 2D звук для UI
    }

    private void Start()
    {
        if (cheatsWarningPopup != null) cheatsWarningPopup.SetActive(false);
        if (progressButtonsGrid != null) progressButtonsGrid.SetActive(false);
        if (cheatButtonsGrid != null) cheatButtonsGrid.SetActive(false);

        float savedSound = PlayerPrefs.GetFloat("SoundVolume", 1f);
        float savedMusic = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float savedSens  = PortSettings.MouseSensitivity;

        lastPreviewSoundVal = savedSound;

        whiteVolumeMute = MakeSpriteWhite(volumeMuteSprite);
        whiteVolumeLow  = MakeSpriteWhite(volumeLowSprite);
        whiteVolumeHigh = MakeSpriteWhite(volumeHighSprite);
        whiteMusicMute  = MakeSpriteWhite(musicMuteSprite);
        whiteMusicLow   = MakeSpriteWhite(musicLowSprite);
        whiteMusicMid   = MakeSpriteWhite(musicMidSprite);
        whiteMusicHigh  = MakeSpriteWhite(musicHighSprite);

        if (soundIconImage != null) soundIconImage.color = Color.white;
        if (musicIconImage != null) musicIconImage.color = Color.white;

        if (extraWhiteIcons != null)
        {
            foreach (Image icon in extraWhiteIcons)
                MakeIconWhite(icon);
        }

        if (soundSlider != null)
        {
            soundSlider.minValue = 0f;
            soundSlider.maxValue = 1f;
            soundSlider.value = savedSound;
            soundSlider.onValueChanged.AddListener(OnSoundChanged);
        }

        if (musicSlider != null)
        {
            musicSlider.minValue = 0f;
            musicSlider.maxValue = 1f;
            musicSlider.value = savedMusic;
            musicSlider.onValueChanged.AddListener(OnMusicChanged);
        }

        if (sensitivitySlider != null)
        {
            sensitivitySlider.minValue = 0.2f;
            sensitivitySlider.maxValue = 3.0f;
            sensitivitySlider.value = savedSens;
            sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
        }

        if (cheatsButton != null)
            cheatsButton.onClick.AddListener(() => AskConfirmation(
                "DEVELOPER CHEATS",
                "Are you sure you want to enable Developer Cheats? Using these tools can ruin your progression and game balance.",
                ConfirmEnableCheats));

        if (unlockProgressButton != null)
            unlockProgressButton.onClick.AddListener(() => AskConfirmation(
                "UNLOCK ALL",
                "Are you sure you want to unlock all 11 Levels and 66 Stages?",
                UnlockAllProgress));

        if (resetProgressButton != null)
            resetProgressButton.onClick.AddListener(() => AskConfirmation(
                "RESET PROGRESS",
                "Are you sure you want to reset all unlocked levels back to Level 1?",
                ResetAllProgress));

        if (addGoldButton != null)
            addGoldButton.onClick.AddListener(() => AskConfirmation(
                "ADD GOLD",
                "Add +500 Gold to your account balance?",
                () => ChangeGold(500)));

        if (removeGoldButton != null)
            removeGoldButton.onClick.AddListener(() => AskConfirmation(
                "REMOVE GOLD",
                "Remove 500 Gold from your account balance?",
                () => ChangeGold(-500)));

        if (cheatNoButton != null)
            cheatNoButton.onClick.AddListener(() =>
            {
                pendingConfirmAction = null;
                if (cheatsWarningPopup != null)
                    cheatsWarningPopup.SetActive(false);
            });

        if (cheatYesButton != null)
            cheatYesButton.onClick.AddListener(() =>
            {
                if (cheatsWarningPopup != null)
                    cheatsWarningPopup.SetActive(false);

                pendingConfirmAction?.Invoke();
                pendingConfirmAction = null;
            });

        RefreshAudioSourcesCache();
        ApplyAll(savedSound, savedMusic, savedSens);
        prefsDirty = false;
    }

    private void OnEnable()
    {
        RefreshAudioSourcesCache();
    }

    private void OnDisable()
    {
        if (prefsDirty)
        {
            PlayerPrefs.Save();
            prefsDirty = false;
        }
    }

    private void RefreshAudioSourcesCache()
    {
        cachedAudioSources = FindObjectsOfType<AudioSource>(true);
    }

    private void AskConfirmation(string title, string message, Action onConfirm)
    {
        pendingConfirmAction = onConfirm;

        if (warningTitleText != null) warningTitleText.text = title;
        if (warningBodyText  != null) warningBodyText.text  = message;

        if (cheatsWarningPopup != null)
        {
            cheatsWarningPopup.SetActive(true);
            Transform target = popupCard != null ? popupCard : cheatsWarningPopup.transform;
            PlaySpringAnimation(target);
        }
    }

    private void OnSoundChanged(float val)
    {
        PlayerPrefs.SetFloat("SoundVolume", val);
        PlayerPrefs.SetInt("soundON", val > 0.01f ? 1 : 0);
        prefsDirty = true;

        AudioListener.volume = 1f;
        ApplyAudioVolumes();

        if (soundLabelText != null)
            soundLabelText.text = $"Sound Volume: {Mathf.RoundToInt(val * 100f)}%";

        if (soundIconImage != null)
        {
            if (val <= 0.01f && (whiteVolumeMute ?? volumeMuteSprite) != null)
                soundIconImage.sprite = whiteVolumeMute ?? volumeMuteSprite;
            else if (val <= 0.5f && (whiteVolumeLow ?? volumeLowSprite) != null)
                soundIconImage.sprite = whiteVolumeLow ?? volumeLowSprite;
            else
                soundIconImage.sprite = whiteVolumeHigh ?? volumeHighSprite;
        }

        if (previewSoundClip != null && previewAudioSource != null && val > 0.01f &&
            Mathf.Abs(val - lastPreviewSoundVal) >= 0.08f)
        {
            previewAudioSource.volume = 1f;
            previewAudioSource.PlayOneShot(previewSoundClip, val);
            lastPreviewSoundVal = val;
        }
    }

    private void OnMusicChanged(float val)
    {
        PlayerPrefs.SetFloat("MusicVolume", val);
        PlayerPrefs.SetInt("musicON", val > 0.01f ? 1 : 0);
        prefsDirty = true;

        ApplyAudioVolumes();

        if (musicLabelText != null)
            musicLabelText.text = $"Music Volume: {Mathf.RoundToInt(val * 100f)}%";

        if (musicIconImage != null)
        {
            if (val <= 0.01f && (whiteMusicMute ?? musicMuteSprite) != null)
                musicIconImage.sprite = whiteMusicMute ?? musicMuteSprite;
            else if (val <= 0.35f && (whiteMusicLow ?? musicLowSprite) != null)
                musicIconImage.sprite = whiteMusicLow ?? musicLowSprite;
            else if (val <= 0.70f && (whiteMusicMid ?? musicMidSprite) != null)
                musicIconImage.sprite = whiteMusicMid ?? musicMidSprite;
            else
                musicIconImage.sprite = whiteMusicHigh ?? musicHighSprite;
        }
    }

    private void ApplyAudioVolumes()
    {
        float soundVol = PlayerPrefs.GetFloat("SoundVolume", 1f);
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);

        if (cachedAudioSources == null)
            RefreshAudioSourcesCache();

        if (cachedAudioSources == null) return;

        foreach (AudioSource src in cachedAudioSources)
        {
            if (src == null || src == previewAudioSource) continue;

            bool isMusic = false;
            if (musicSources != null)
            {
                foreach (AudioSource m in musicSources)
                {
                    if (m == src) { isMusic = true; break; }
                }
            }

            if (!isMusic)
            {
                string n = src.gameObject.name.ToLower();
                if (n.Contains("music") || (n.Contains("sound") && src.loop))
                    isMusic = true;
            }

            src.volume = isMusic ? musicVol : soundVol;
        }
    }

    private void OnSensitivityChanged(float val)
    {
        PortSettings.MouseSensitivity = val;
        prefsDirty = true;

        if (sensitivityLabelText != null)
            sensitivityLabelText.text = $"Sensitivity: {val:F1}";
    }

    private void ApplyAll(float sound, float music, float sens)
    {
        lastPreviewSoundVal = sound;
        OnSoundChanged(sound);
        OnMusicChanged(music);
        OnSensitivityChanged(sens);
    }

    private void ConfirmEnableCheats()
    {
        if (cheatsButton != null && cheatsButton.transform.parent != null)
        {
            Transform spacer = cheatsButton.transform.parent.Find("CheatsSpacer");
            if (spacer != null) spacer.gameObject.SetActive(false);
        }

        if (cheatsButton != null)
            cheatsButton.gameObject.SetActive(false);

        if (progressButtonsGrid != null)
            PlaySpringAnimation(progressButtonsGrid.transform);

        if (cheatButtonsGrid != null)
            PlaySpringAnimation(cheatButtonsGrid.transform);
    }

    private void PlaySpringAnimation(Transform target)
    {
        if (target == null) return;

        if (activeSprings.TryGetValue(target, out Coroutine running) && running != null)
            StopCoroutine(running);

        activeSprings[target] = StartCoroutine(AnimateSpring(target));
    }

    private IEnumerator AnimateSpring(Transform target)
    {
        target.gameObject.SetActive(true);
        target.localScale = Vector3.zero;

        float duration = 0.28f;
        float elapsed = 0f;

        while (elapsed < duration && target != null)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float c1 = 1.70158f;
            float c3 = c1 + 1f;
            float scale = 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);

            target.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }

        if (target != null)
            target.localScale = Vector3.one;

        activeSprings.Remove(target);
    }

    public void ResetAllProgress()
    {
        PlayerPrefs.SetInt("MaxUnlockedLevel", 1);
        PlayerPrefs.SetInt("AllUnlocked", 0);
        PlayerPrefs.SetInt("FinalBonusClaimed", 0);
        PreviewLabs.PlayerPrefs.SetInt("MaxUnlockedLevel", 1);
        PreviewLabs.PlayerPrefs.SetInt("openall", 0);

        for (int i = 1; i <= 11; i++)
        {
            PlayerPrefs.SetInt($"Level_{i}_UnlockedStage", 1);
            PreviewLabs.PlayerPrefs.SetInt($"Level_{i}_UnlockedStage", 1);

            for (int s = 1; s <= 6; s++)
            {
                PlayerPrefs.SetInt($"Level_{i - 1}Stage{s - 1}Stars", 0);
                PlayerPrefs.SetInt($"Level_{i}_Stage_{s}_Stars", 0);
            }
        }

        PlayerPrefs.Save();
        PreviewLabs.PlayerPrefs.Flush();
        prefsDirty = false;

        if (levelSelectUI == null)
            levelSelectUI = FindObjectOfType<LevelSelectUI>(true);

        if (levelSelectUI != null)
            levelSelectUI.RefreshLevelLocks();
    }

    public void UnlockAllProgress()
    {
        PlayerPrefs.SetInt("MaxUnlockedLevel", 11);
        PreviewLabs.PlayerPrefs.SetInt("MaxUnlockedLevel", 11);

        for (int i = 1; i <= 11; i++)
        {
            PlayerPrefs.SetInt($"Level_{i}_UnlockedStage", 6);
            PreviewLabs.PlayerPrefs.SetInt($"Level_{i}_UnlockedStage", 6);
        }

        PlayerPrefs.Save();
        PreviewLabs.PlayerPrefs.Flush();
        prefsDirty = false;

        if (levelSelectUI == null)
            levelSelectUI = FindObjectOfType<LevelSelectUI>(true);

        if (levelSelectUI != null)
            levelSelectUI.RefreshLevelLocks();
    }

    public void ChangeGold(int delta)
    {
        const string saveUrl = "file.es?tag=gold&encrypt=true&password=enMoney";
        int currentGold = ES2.Exists(saveUrl) ? ES2.Load<int>(saveUrl) : 0;
        currentGold = Mathf.Max(0, currentGold + delta);
        ES2.Save(currentGold, saveUrl);

        var shop = FindObjectOfType<shopcontrol1>(true);
        if (shop != null)
            shop.moneyC = currentGold;

        Debug.Log($"[OptionsUI] Текущее золото (ES2): {currentGold}");
    }

    private static Sprite MakeSpriteWhite(Sprite original)
    {
        if (original == null) return null;

        if (whiteSpriteCache.TryGetValue(original, out Sprite cached) && cached != null)
            return cached;

        Texture2D src = original.texture;
        if (src == null || !src.isReadable)
        {
            whiteSpriteCache[original] = original;
            return original;
        }

        Rect r = original.rect;
        int x0 = Mathf.RoundToInt(r.x);
        int y0 = Mathf.RoundToInt(r.y);
        int w  = Mathf.RoundToInt(r.width);
        int h  = Mathf.RoundToInt(r.height);
        if (w <= 0 || h <= 0)
        {
            whiteSpriteCache[original] = original;
            return original;
        }

        Color[] pixels = src.GetPixels(x0, y0, w, h);
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color(1f, 1f, 1f, pixels[i].a);

        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            filterMode = src.filterMode,
            wrapMode   = src.wrapMode,
            name       = src.name + "_White"
        };
        tex.SetPixels(pixels);
        tex.Apply();

        Sprite white = Sprite.Create(
            tex,
            new Rect(0f, 0f, w, h),
            new Vector2(0.5f, 0.5f),
            original.pixelsPerUnit,
            0,
            SpriteMeshType.FullRect);

        white.name = original.name + "_White";
        whiteSpriteCache[original] = white;
        return white;
    }

    private static void MakeIconWhite(Image img)
    {
        if (img == null || img.sprite == null) return;

        Sprite white = MakeSpriteWhite(img.sprite);
        if (white != null)
        {
            img.sprite = white;
            img.color  = Color.white;
        }
    }
}