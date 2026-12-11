using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public struct ShopItemData
{
    public string id;
    public string title;
    public string description;
    public int price;
    public Sprite icon;
    public string prefKey;
    public int targetValue;
    public bool isUpgradeTier;
}

public class ShopUI : MonoBehaviour
{
        private const string SaveUrl = "file.es?tag=gold&encrypt=true&password=enMoney";

    [Header("Баланс")]
    public TMP_Text goldBalanceText;

    [Header("Настройки магазина")]
    public GameObject shopPanel;

    [Header("Витрина (автогенерация или ручные карточки)")]
    public Transform itemsContainer;
    public ShopCardUI cardPrefab;
    public ShopCardUI[] manualCards;

    [Header("Каталог товаров (редактируй названия, описания, цены и иконки прямо здесь!)")]
    public ShopItemData[] allItems;

    [Header("Попап подтверждения")]
    public GameObject confirmBuyPopup;
    public Transform popupCard;
    public Image popupItemIcon;
    public TMP_Text popupTitleText;
    public TMP_Text popupDescriptionText;
    public TMP_Text popupPriceText;
    public Button confirmYesButton;
    public Button confirmNoButton;
    public TMP_Text confirmYesButtonText;

    [Header("Внешние ссылки")]
    public LevelSelectUI levelSelectUI;
    public Button removeAllPurchasesButton;

    private ShopCardUI[] activeCards;
    private int selectedItemIndex = -1;
    private int currentGold = 0;
    private bool isRefundMode = false;

    // Запоминаем исходные позиции для возврата
    private Vector2 defaultTitlePos;
    private Vector2 defaultDescPos;

    private void Start()
    {
        // 1. Инициализация экономики
        int alreadyC = PreviewLabs.PlayerPrefs.GetInt("already");
        if (alreadyC == 0)
        {
            ES2.Save(100, SaveUrl);
            PreviewLabs.PlayerPrefs.SetInt("already", 1);
            PreviewLabs.PlayerPrefs.Flush();
        }
        if (!ES2.Exists(SaveUrl))
        {
            ES2.Save(100, SaveUrl);
        }

        // 2. Заполнение каталога, если пусто
        if (allItems == null || allItems.Length == 0)
        {
            InitCatalog();
        }

        // 3. Строгая сортировка по категориям
        System.Array.Sort(allItems, (a, b) =>
        {
            int Cat(ShopItemData x)
            {
                if (x.prefKey == "openall") return 0;
                if (x.prefKey == "energy") return 1;
                if (x.prefKey.StartsWith("w") && x.price < 1000) return 2;
                return 3;
            }
            int ca = Cat(a), cb = Cat(b);
            return ca != cb ? ca.CompareTo(cb) : a.price.CompareTo(b.price);
        });

        // 4. Настройка UI
        if (confirmBuyPopup != null)
        {
            confirmBuyPopup.SetActive(false);
            confirmNoButton.onClick.AddListener(CloseConfirmPopup);
            confirmYesButton.onClick.AddListener(OnConfirmPurchase);
        }

        if (shopPanel != null)
            shopPanel.SetActive(false);

        if (removeAllPurchasesButton != null)
            removeAllPurchasesButton.onClick.AddListener(OnRemoveAllPurchasesClicked);

        // Запоминаем исходные позиции заголовка и описания
        if (popupTitleText != null)
            defaultTitlePos = popupTitleText.rectTransform.anchoredPosition;
        if (popupDescriptionText != null)
            defaultDescPos = popupDescriptionText.rectTransform.anchoredPosition;

        // 5. Создание карточек
        GenerateCards();

        // 6. Первое обновление
        UpdateGoldUI();
        RefreshShop();
    }

        private void Update()
    {
        if (shopPanel != null && shopPanel.activeInHierarchy)
        {
            try
            {
                int newGold = ES2.Exists(SaveUrl) ? ES2.Load<int>(SaveUrl) : currentGold;
                if (newGold != currentGold)
                {
                    currentGold = newGold;
                    UpdateGoldUI();
                    RefreshShop();
                }
            }
            catch { }
        }
    }


    [ContextMenu("Fill Default 25 Items")]
    private void FillDefaultCatalog()
    {
        InitCatalog();
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    private void InitCatalog()
    {
        allItems = new ShopItemData[]
        {
            new ShopItemData { id = "stage_open_all", title = "Unlock All Stages", description = "Unlocks all stages.", price = 300, prefKey = "openall", targetValue = 1, isUpgradeTier = false },
            new ShopItemData { id = "w1_lv2", title = "AK47 (20 Ammo)", description = "Upgrade weapon.", price = 30, prefKey = "w1", targetValue = 2, isUpgradeTier = true },
            new ShopItemData { id = "w2_lv2", title = "Shotgun (4 Ammo)", description = "Upgrade weapon.", price = 50, prefKey = "w2", targetValue = 2, isUpgradeTier = true },
            new ShopItemData { id = "w3_lv2", title = "Sniper Rifle (3 Ammo)", description = "Upgrade weapon.", price = 100, prefKey = "w3", targetValue = 2, isUpgradeTier = true },
            new ShopItemData { id = "w4_lv2", title = "RPG7 (2 Rockets)", description = "Upgrade weapon.", price = 100, prefKey = "w4", targetValue = 2, isUpgradeTier = true },
            new ShopItemData { id = "w5_lv2", title = "Grenade (2x)", description = "Upgrade weapon.", price = 50, prefKey = "w5", targetValue = 2, isUpgradeTier = true },
            new ShopItemData { id = "energy_lv1", title = "Medic Kit (+25% HP)", description = "Upgrade health.", price = 200, prefKey = "energy", targetValue = 1, isUpgradeTier = true },
            new ShopItemData { id = "w0_lv2", title = "Pistol (30 Ammo)", description = "Upgrade weapon.", price = 300, prefKey = "w0", targetValue = 2, isUpgradeTier = true },
            new ShopItemData { id = "w1_max", title = "AK47 (40 Ammo)", description = "Max upgrade weapon.", price = 500, prefKey = "w1", targetValue = 3, isUpgradeTier = true },
            new ShopItemData { id = "w2_max", title = "Shotgun (8 Ammo)", description = "Max upgrade weapon.", price = 500, prefKey = "w2", targetValue = 3, isUpgradeTier = true },
            new ShopItemData { id = "w3_max", title = "Sniper Rifle (15 Ammo)", description = "Max upgrade weapon.", price = 700, prefKey = "w3", targetValue = 3, isUpgradeTier = true },
            new ShopItemData { id = "w4_max", title = "RPG7 (6 Rockets)", description = "Max upgrade weapon.", price = 700, prefKey = "w4", targetValue = 3, isUpgradeTier = true },
            new ShopItemData { id = "w5_max", title = "Grenade (6x)", description = "Max upgrade weapon.", price = 500, prefKey = "w5", targetValue = 3, isUpgradeTier = true },
            new ShopItemData { id = "energy_lv2", title = "Medic Kit (+50% HP)", description = "Upgrade health.", price = 700, prefKey = "energy", targetValue = 2, isUpgradeTier = true },
            new ShopItemData { id = "energy_lv3", title = "Medic Kit (MAX HP)", description = "Max upgrade health.", price = 900, prefKey = "energy", targetValue = 3, isUpgradeTier = true },
            new ShopItemData { id = "w0_master", title = "Pistol (No Limits)", description = "Unlock master tier.", price = 1000, prefKey = "w0", targetValue = 1, isUpgradeTier = true },
            new ShopItemData { id = "w1_unlock", title = "AK47 (No Limits)", description = "Unlock weapon.", price = 1500, prefKey = "w1", targetValue = 1, isUpgradeTier = false },
            new ShopItemData { id = "w2_unlock", title = "Shotgun (No Limits)", description = "Unlock weapon.", price = 1500, prefKey = "w2", targetValue = 1, isUpgradeTier = false },
            new ShopItemData { id = "w3_unlock", title = "Sniper Rifle (No Limits)", description = "Unlock weapon.", price = 1500, prefKey = "w3", targetValue = 1, isUpgradeTier = false },
            new ShopItemData { id = "w4_unlock", title = "RPG7 (No Limits)", description = "Unlock weapon.", price = 1500, prefKey = "w4", targetValue = 1, isUpgradeTier = false },
            new ShopItemData { id = "w5_unlock", title = "Grenade (No Limits)", description = "Unlock weapon.", price = 1500, prefKey = "w5", targetValue = 1, isUpgradeTier = false },
            new ShopItemData { id = "w6_unlock", title = "Flamethrower (No Limits)", description = "Unlock weapon.", price = 1500, prefKey = "w6", targetValue = 1, isUpgradeTier = false },
            new ShopItemData { id = "w7_unlock", title = "Lightsaber (No Limits)", description = "Unlock weapon.", price = 1500, prefKey = "w7", targetValue = 1, isUpgradeTier = false },
            new ShopItemData { id = "w8_unlock", title = "Frozen Sword (No Limits)", description = "Unlock weapon.", price = 1500, prefKey = "w8", targetValue = 1, isUpgradeTier = false },
            new ShopItemData { id = "w9_unlock", title = "Flaming Sword (No Limits)", description = "Unlock weapon.", price = 1500, prefKey = "w9", targetValue = 1, isUpgradeTier = false }
        };
    }

    private void GenerateCards()
    {
        if (itemsContainer != null && cardPrefab != null)
        {
            activeCards = new ShopCardUI[allItems.Length];
            for (int i = 0; i < allItems.Length; i++)
            {
                ShopCardUI card = Instantiate(cardPrefab, itemsContainer);
                card.name = "Card_" + allItems[i].id;
                activeCards[i] = card;
                int index = i;
                card.cardButton.onClick.AddListener(() => OnCardClicked(index));
            }
        }
        else if (manualCards != null && manualCards.Length > 0)
        {
            activeCards = manualCards;
            for (int i = 0; i < activeCards.Length && i < allItems.Length; i++)
            {
                int index = i;
                activeCards[i].cardButton.onClick.AddListener(() => OnCardClicked(index));
            }
        }
    }

    private void OnCardClicked(int index)
    {
        if (index < 0 || index >= allItems.Length) return;

        ShopItemData item = allItems[index];
        int currentVal = PreviewLabs.PlayerPrefs.GetInt(item.prefKey);
        bool isOwned = IsItemOwned(item, currentVal);

        selectedItemIndex = index;

        if (isOwned)
        {
            OpenRefundPopup(item, currentVal);
        }
        else
        {
            OpenBuyPopup(item);
        }
    }

    private void OpenBuyPopup(ShopItemData item)
    {
        if (confirmBuyPopup == null) return;

        isRefundMode = false;
        confirmBuyPopup.SetActive(true);

        // Возвращаем исходные позиции
        if (popupTitleText != null) popupTitleText.rectTransform.anchoredPosition = defaultTitlePos;
        if (popupDescriptionText != null) popupDescriptionText.rectTransform.anchoredPosition = defaultDescPos;

        if (popupTitleText != null) popupTitleText.text = item.title;
        if (popupDescriptionText != null) popupDescriptionText.text = item.description;

        if (popupItemIcon != null)
        {
            popupItemIcon.sprite = item.icon;
            popupItemIcon.enabled = (item.icon != null);
            if (popupItemIcon.transform.parent != null)
                popupItemIcon.transform.parent.gameObject.SetActive(item.icon != null);
        }

        if (popupPriceText != null)
        {
            popupPriceText.text = $"Price: {item.price}";
            popupPriceText.color = currentGold >= item.price ? Color.white : Color.red;
        }

        if (confirmYesButtonText != null)
            confirmYesButtonText.text = "BUY";

        confirmYesButton.interactable = currentGold >= item.price;

        if (popupCard != null)
            StartCoroutine(AnimateSpring(popupCard));
    }

    private void OpenRefundPopup(ShopItemData item, int currentVal)
    {
        if (confirmBuyPopup == null) return;

        // Возвращаем исходные позиции
        if (popupTitleText != null) popupTitleText.rectTransform.anchoredPosition = defaultTitlePos;
        if (popupDescriptionText != null) popupDescriptionText.rectTransform.anchoredPosition = defaultDescPos;

        if (item.prefKey == "openall")
        {
            isRefundMode = false;
            confirmBuyPopup.SetActive(true);

            if (popupTitleText != null) popupTitleText.text = item.title;
            if (popupDescriptionText != null) popupDescriptionText.text = "Stage Unlock Key is non-refundable.";
            if (popupItemIcon != null)
            {
                popupItemIcon.sprite = item.icon;
                popupItemIcon.enabled = (item.icon != null);
                if (popupItemIcon.transform.parent != null)
                    popupItemIcon.transform.parent.gameObject.SetActive(item.icon != null);
            }
            if (popupPriceText != null)
            {
                popupPriceText.text = "NON-REFUNDABLE";
                popupPriceText.color = Color.red;
            }
            if (confirmYesButtonText != null) confirmYesButtonText.text = "OK";
            confirmYesButton.interactable = false;

            if (popupCard != null) StartCoroutine(AnimateSpring(popupCard));
            return;
        }

        bool isStaleTier = false;
        if (item.isUpgradeTier)
        {
            if (currentVal > item.targetValue)
                isStaleTier = true;
            if (item.prefKey.StartsWith("w") && currentVal == 1 && item.targetValue != 1)
                isStaleTier = true;
        }

        if (isStaleTier)
        {
            isRefundMode = false;
            confirmBuyPopup.SetActive(true);

            if (popupTitleText != null) popupTitleText.text = item.title;
            if (popupDescriptionText != null) popupDescriptionText.text = "Refund higher tier first.";
            if (popupItemIcon != null)
            {
                popupItemIcon.sprite = item.icon;
                popupItemIcon.enabled = (item.icon != null);
                if (popupItemIcon.transform.parent != null)
                    popupItemIcon.transform.parent.gameObject.SetActive(item.icon != null);
            }
            if (popupPriceText != null)
            {
                popupPriceText.text = "CANNOT REFUND";
                popupPriceText.color = Color.red;
            }
            if (confirmYesButtonText != null) confirmYesButtonText.text = "OK";
            confirmYesButton.interactable = false;

            if (popupCard != null) StartCoroutine(AnimateSpring(popupCard));
            return;
        }

        isRefundMode = true;
        confirmBuyPopup.SetActive(true);

        if (popupTitleText != null) popupTitleText.text = "REFUND: " + item.title;
        if (popupDescriptionText != null) popupDescriptionText.text = "Return this item and get your gold back?";
        if (popupItemIcon != null)
        {
            popupItemIcon.sprite = item.icon;
            popupItemIcon.enabled = (item.icon != null);
            if (popupItemIcon.transform.parent != null)
                popupItemIcon.transform.parent.gameObject.SetActive(item.icon != null);
        }

        if (popupPriceText != null)
        {
            popupPriceText.text = $"+{item.price} GOLD";
            popupPriceText.color = Color.green;
        }

        if (confirmYesButtonText != null)
            confirmYesButtonText.text = "REFUND";

        confirmYesButton.interactable = true;

        if (popupCard != null)
            StartCoroutine(AnimateSpring(popupCard));
    }

    private void CloseConfirmPopup()
    {
        if (confirmBuyPopup != null)
            confirmBuyPopup.SetActive(false);
        selectedItemIndex = -1;
        isRefundMode = false;

        if (popupTitleText != null) popupTitleText.color = Color.white;

        // Безопасное восстановление стандартного обработчика
        if (confirmYesButton != null)
        {
            confirmYesButton.onClick.RemoveAllListeners();
            confirmYesButton.onClick.AddListener(OnConfirmPurchase);
        }
    }

    private void OnConfirmPurchase()
    {
        if (selectedItemIndex < 0 || selectedItemIndex >= allItems.Length) return;

        ShopItemData item = allItems[selectedItemIndex];

        if (isRefundMode)
        {
            int newGold = currentGold + item.price;
            ES2.Save(newGold, SaveUrl);
            currentGold = newGold;

            if (item.prefKey == "energy")
            {
                PreviewLabs.PlayerPrefs.SetInt(item.prefKey, item.targetValue - 1);
            }
            else if (item.prefKey.StartsWith("w"))
            {
                if (item.targetValue == 3) PreviewLabs.PlayerPrefs.SetInt(item.prefKey, 2);
                else if (item.targetValue == 2) PreviewLabs.PlayerPrefs.SetInt(item.prefKey, 0);
                else PreviewLabs.PlayerPrefs.SetInt(item.prefKey, 0);
            }
            else
            {
                PreviewLabs.PlayerPrefs.SetInt(item.prefKey, 0);
            }
            PreviewLabs.PlayerPrefs.Flush();
        }
        else
        {
            if (currentGold < item.price) return;

            int newGold = currentGold - item.price;
            ES2.Save(newGold, SaveUrl);
            currentGold = newGold;

            PreviewLabs.PlayerPrefs.SetInt(item.prefKey, item.targetValue);
            PreviewLabs.PlayerPrefs.Flush();

            if (item.prefKey == "openall" && item.targetValue == 1)
            {
                if (levelSelectUI != null)
                {
                    levelSelectUI.UnlockAllProgress();
                }
                else
                {
                    PreviewLabs.PlayerPrefs.SetInt("MaxUnlockedLevel", 11);
                    for (int i = 1; i <= 11; i++)
                        PreviewLabs.PlayerPrefs.SetInt($"Level_{i}_UnlockedStage", 6);
                    PreviewLabs.PlayerPrefs.Flush();
                }
            }
        }

        UpdateGoldUI();
        RefreshShop();
        CloseConfirmPopup();
    }

    private void UpdateGoldUI()
    {
        if (goldBalanceText != null)
            goldBalanceText.text = currentGold.ToString();
    }

    public void RefreshShop()
    {
        if (activeCards == null) return;

        for (int i = 0; i < allItems.Length && i < activeCards.Length; i++)
        {
            ShopItemData item = allItems[i];
            ShopCardUI card = activeCards[i];

            int currentVal = PreviewLabs.PlayerPrefs.GetInt(item.prefKey);
            bool isOwned = IsItemOwned(item, currentVal);
            bool canAfford = currentGold >= item.price;

            card.Setup(item.icon, item.title, item.price, isOwned, canAfford);
        }
    }

    private bool IsItemOwned(ShopItemData item, int currentVal)
    {
        if (item.prefKey.StartsWith("w") && item.prefKey != "openall")
        {
            if (item.targetValue == 3) return currentVal == 1 || currentVal == 3;
            if (item.targetValue == 1) return currentVal == 1;
            if (item.targetValue == 2) return currentVal != 0;
        }

        if (item.prefKey == "energy") return currentVal >= item.targetValue;
        if (item.prefKey == "openall") return currentVal == 1;

        return currentVal == item.targetValue;
    }

    private IEnumerator AnimateSpring(Transform target)
    {
        target.gameObject.SetActive(true);
        target.localScale = Vector3.zero;

        float duration = 0.28f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float c1 = 1.70158f;
            float c3 = c1 + 1f;
            float scale = 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);

            target.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }

        target.localScale = Vector3.one;
    }

    private void OnRemoveAllPurchasesClicked()
    {
        if (confirmBuyPopup != null)
        {
            isRefundMode = false;
            confirmBuyPopup.SetActive(true);

            if (popupTitleText != null)
            {
                popupTitleText.text = "WARNING";
                popupTitleText.color = Color.red;
                // Поднимаем заголовок вверх
                popupTitleText.rectTransform.anchoredPosition = new Vector2(defaultTitlePos.x, 115f);
            }
            if (popupDescriptionText != null)
            {
                popupDescriptionText.text = "This action will permanently remove ALL your weapon and health upgrades without refunding gold. Are you sure?";
                // Поднимаем описание вверх
                popupDescriptionText.rectTransform.anchoredPosition = new Vector2(defaultDescPos.x, 25f);
            }

            // Скрываем рамку превью
            if (popupItemIcon != null)
            {
                popupItemIcon.enabled = false;
                if (popupItemIcon.transform.parent != null)
                    popupItemIcon.transform.parent.gameObject.SetActive(false);
            }

            if (popupPriceText != null) popupPriceText.text = "";

            if (confirmYesButtonText != null) confirmYesButtonText.text = "REMOVE";

            confirmYesButton.interactable = true;

            confirmYesButton.onClick.RemoveAllListeners();
            confirmYesButton.onClick.AddListener(() => {
                ResetShopPurchases();
                CloseConfirmPopup();
            });

            if (popupCard != null) StartCoroutine(AnimateSpring(popupCard));
        }
    }

        public void ResetShopPurchases()
    {
        string[] keys = { "openall", "w0", "w1", "w2", "w3", "w4", "w5", "w6", "w7", "w8", "w9", "energy" };
        foreach (string key in keys)
        {
            PreviewLabs.PlayerPrefs.SetInt(key, 0);
        }
        PreviewLabs.PlayerPrefs.Flush();

        PlayerPrefs.SetInt("AllUnlocked", 0);
        PlayerPrefs.SetInt("MaxUnlockedLevel", 1);
        for (int i = 1; i <= 11; i++)
            PlayerPrefs.SetInt($"Level_{i}_UnlockedStage", 1);
        PlayerPrefs.Save();

        if (levelSelectUI != null)
            levelSelectUI.RefreshLevelLocks();

        RefreshShop();
        Debug.Log("[ShopUI] Все покупки (включая ключ) и прогресс сброшены.");
    }

}