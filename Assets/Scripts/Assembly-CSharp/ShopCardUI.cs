using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopCardUI : MonoBehaviour
{
    [Header("UI Элементы карточки")]
    public Button cardButton;
    public Image iconImage;
    public TMP_Text titleText;
    public TMP_Text priceText;
    public GameObject ownedBadge;

    public void Setup(Sprite icon, string title, int price, bool isOwned, bool canAfford)
    {
        if (iconImage != null)
        {
            iconImage.sprite = icon;
            iconImage.enabled = (icon != null);
        }

        if (titleText != null) titleText.text = title;

        if (isOwned)
        {
            if (priceText != null) priceText.gameObject.SetActive(false);
            if (ownedBadge != null) ownedBadge.SetActive(true);
            
            // ВАЖНО: Разрешаем клик, чтобы игрок мог запросить возврат (REFUND)
            if (cardButton != null) cardButton.interactable = true; 
        }
        else
        {
            if (ownedBadge != null) ownedBadge.SetActive(false);
            if (priceText != null)
            {
                priceText.gameObject.SetActive(true);
                priceText.text = price.ToString();
                priceText.color = canAfford ? Color.white : Color.red;
            }
            if (cardButton != null) cardButton.interactable = true;
        }
    }
}