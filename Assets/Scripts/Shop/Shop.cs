using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Shop : MonoBehaviour
{
  public ShopScriptable shopScriptable;

  [Header("UI")]
  public Scrollbar scrollbar;

  [Header("UI - Item Display")]
  public RectTransform itemFrameSection;
  public Image itemImage;
  public ShopItemElement itemFramePrefab;
  public GameObject itemPlaceholderPrefab;

  [Header("UI - Item Description")]
  public TextMeshProUGUI itemDescription;

  [Header("UI - Item Price")]
  public GameObject priceTag;
  public TextMeshProUGUI priceText;
  
  private Color transparent = new Color(0, 0, 0, 0);
  private ShopItem[] shopItems;
  private ShopItemElement[] itemFrames;
  private ShopItemElement selectedShopItem = null;
  private Vector3 itemPlaceholderScale = new Vector3(1.2f , 1.2f, 1f);

  void Awake()
  {
    shopItems = shopScriptable.shopItems;
    itemFrames = new ShopItemElement[shopItems.Length];
  }

  void Start()
  {
    DrawUI();
    Initialize();
  }

  private void DrawUI()
  {
    DrawItemsFrames();
    DrawItems();
  }

  private void Initialize()
  {
    for (int i = 0; i < shopItems.Length; i++)
    {
      ShopItem shopItem = shopItems[i];
      ShopItemElement itemFrame = itemFrames[i];
      
      int index = i;

      // Initializations
      itemFrame.Init(shopItem);
    
      // Assign events
      itemFrame.onItemHighlighted += OnItemHighlighted;
      itemFrame.onItemUnhighlighed += OnItemUnhighlighted;
      itemFrame.onItemSelected += (shopItem) => OnItemSelected(shopItem, index);
    }
  }

  private void DrawItems()
  {
    for (int i = 0; i < shopItems.Length; i++)
    {
      ShopItem shopItem = shopItems[i];
      ShopItemElement itemFrame = itemFrames[i];

      GameObject itemPlaceholder = Instantiate(itemPlaceholderPrefab, Vector2.zero, Quaternion.identity);
      
      itemPlaceholder.transform.SetParent(itemFrame.transform);
      itemPlaceholder.transform.localPosition = Vector2.zero;
      itemPlaceholder.transform.localScale = itemPlaceholderScale;

      if (itemPlaceholder.TryGetComponent(out Image image))
      {
        image.sprite = shopItem.item.icon;
        image.SetNativeSize();
      }
    }
  }

  private void DrawItemsFrames(int itemsPerRow = 5)
  {
    int itemsTotal = shopItems.Length;
    int itemRowHeight = 36;
    int paddingBetweenRow = 4;

    GameObject itemsRow = null;

    for (int i = 0; i < itemsTotal; i++)
    {
      if (i % itemsPerRow == 0)
      {
        itemsRow = new GameObject("Items Row");

        itemsRow.transform.parent = itemFrameSection;
        itemsRow.transform.localScale = Vector3.one;

        RectTransform itemsRowRect = itemsRow.AddComponent<RectTransform>();

        itemsRowRect.sizeDelta = new Vector2(itemsRowRect.sizeDelta.x, itemRowHeight);

        HorizontalLayoutGroup horizontalLayout = itemsRow.AddComponent<HorizontalLayoutGroup>();

        horizontalLayout.spacing = 4;
        horizontalLayout.childAlignment = TextAnchor.MiddleCenter;
        horizontalLayout.childControlWidth = false;
        horizontalLayout.childControlHeight = false;
        horizontalLayout.childForceExpandWidth = false;
        horizontalLayout.childForceExpandHeight = true;
      }

      if (itemsRow != null)
      {
        ShopItemElement itemFrame = Instantiate(itemFramePrefab, transform.position, Quaternion.identity);

        // Set up appearance
        itemFrame.transform.SetParent(itemsRow.transform);
        itemFrame.transform.localScale = Vector3.one;

        itemFrames[i] = itemFrame;
      }

    }

    scrollbar.value = 1;
    
    RectTransform rectTransform = itemFrameSection;
    float height = (itemRowHeight + paddingBetweenRow) * ((int)Mathf.Ceil(itemsTotal / itemsPerRow) + 1);

    rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, height);
    rectTransform.localPosition = new Vector2(rectTransform.localPosition.x, -height / 2);
  }

  private void OnItemHighlighted(ShopItemElement shopItemEle)
  {
    ShopItem shopItem = shopItemEle.shopItem;

    itemImage.sprite = shopItem.item.icon;
    itemImage.color = Color.white;

    itemDescription.text = shopItem.item.description;

    priceTag.SetActive(true);
    priceText.text = shopItem.price.ToString();
  }

  private void OnItemUnhighlighted(ShopItemElement shopItemEle)
  {
    if (selectedShopItem != null)
    {
      ShopItem shopItem = selectedShopItem.shopItem;

      itemImage.sprite = shopItem.item.icon;
      itemImage.color = Color.white;
      itemDescription.text = shopItem.item.description;
    }
    else
    {
      itemImage.color = transparent;
      itemDescription.text = "";
      priceTag.SetActive(false);
    }
  }

  private void OnItemSelected(ShopItemElement selectedShopItem, int selectedIndex)
  {
    this.selectedShopItem = selectedShopItem;

    for (int i = 0; i < shopItems.Length; i++)
    {
      ShopItemElement shopItemEle = itemFrames[i];

      if (i != selectedIndex && shopItemEle.isSelected)
      {
        shopItemEle.OnDeselectEvent();
      }
    }

    ShopItem shopItem = selectedShopItem.shopItem;

    itemImage.sprite = shopItem.item.icon;
    itemImage.color = Color.white;
    itemDescription.text = shopItem.item.description;
  }
}
