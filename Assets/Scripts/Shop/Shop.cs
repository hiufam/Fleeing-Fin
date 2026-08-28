using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public struct ShopItemData
{
  public int id;
  public int quantity;
  public float price;
}

[Serializable]
public struct ShopSaveData
{
  public ShopItemData[] shopItemsData;
}

public class Shop : MonoBehaviour, IObserver, ISaveable<ShopSaveData>
{
  public ShopScriptable shopScriptable;

  [Header("UI")]
  public Scrollbar scrollbar;
  public UnityEngine.UI.Button buyButton;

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

  [Header("UI - Balance")]
  public TextMeshProUGUI balanceText;
  
  public int prevBalance = 0;

  private Color transparent = new Color(0, 0, 0, 0);
  private ShopItem[] shopItems;
  private ShopItemElement[] itemFrames;
  private ShopItemElement selectedShopItemEle = null;
  private Vector3 itemPlaceholderScale = new Vector3(1.2f , 1.2f, 1f);
  private Player player;
  private GameManager gameManager;

  private void Awake()
  {
    Setup();
  }

  private void Start()
  {
    player = Player.GetPlayers()[0];

    gameManager = GameManager.Instance;
    
    prevBalance = player.balance;

    gameManager.Attach(this);
    
    DrawUI();
    Initialize();
  }

  public void PurchaseItem()
  {
    if (!selectedShopItemEle) return;

    ShopItem shopItem = selectedShopItemEle.shopItem;

    if (GameManager.Instance.Balance < shopItem.price) return;
    if (shopItem.quantity <= 0) return;

    bool isPurchased = false;
    switch (shopItem.item.type)
    {
      case ItemType.Skill:
        isPurchased = player.skillsSet.AddSkill(shopItem.item.id);
        break;

      default:
        break;
    }

    if (isPurchased)
    {
      shopItem.quantity -= 1;
      GameManager.Instance.Balance -= (int)shopItem.price;
      GameManager.Instance.SaveGame();  
    }
  }

  private void DrawUI()
  {
    DrawItemsFrames();
    DrawItems();
    DrawStats();
  }

  private void UpdateUI()
  {
    DrawStats();    
    DrawItems();
  }


  private void Setup()
  {
    // Initialize shop Items without price and quanitiy (Do it in Load method)
    shopItems = shopScriptable.shopItemsScriptable.Select((scriptableItem) => new ShopItem()
    {
      item = scriptableItem.item,
    }).ToArray();

    itemFrames = new ShopItemElement[shopItems.Length];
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

  private void DrawStats()
  {
    balanceText.text = string.Format("Balance:  {0}", gameManager.Balance.ToString());
  }

  private void DrawItems()
  {
    for (int i = 0; i < shopItems.Length; i++)
    {
      ShopItem shopItem = shopItems[i];

      // Create
      if (shopItem.element == null)
      {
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

        shopItem.element = itemFrame;
      }

      ShopItemElement shopItemElement = shopItem.element;

      // Update
      shopItemElement.SetQuantityAvailablity(shopItem.quantity <= 0);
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

    buyButton.interactable = shopItem.quantity > 0;
  }

  private void OnItemUnhighlighted(ShopItemElement shopItemEle)
  {
    if (selectedShopItemEle != null)
    {
      ShopItem shopItem = selectedShopItemEle.shopItem;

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

    buyButton.interactable = selectedShopItemEle && selectedShopItemEle.shopItem.quantity > 0;
  }

  private void OnItemSelected(ShopItemElement selectedShopItemEle, int selectedIndex)
  {
    this.selectedShopItemEle = selectedShopItemEle;

    for (int i = 0; i < shopItems.Length; i++)
    {
      ShopItemElement shopItemEle = itemFrames[i];

      if (i != selectedIndex && shopItemEle.isSelected)
      {
        shopItemEle.OnDeselectEvent();
      }
    }

    ShopItem shopItem = selectedShopItemEle.shopItem;

    itemImage.sprite = shopItem.item.icon;
    itemImage.color = Color.white;
    itemDescription.text = shopItem.item.description;
  }


  // NOTE: i don't know how to handle this UI shit
  public void ObserserUpdate(IObserverableSubject subject)
  {
    if (subject.GetType() == typeof(GameManager))
    {
      GameManager gameManager = (GameManager)subject;
      int coinCount = gameManager.Balance;


      // Update UI if something changes
      if (coinCount != prevBalance)
      {
        prevBalance = coinCount;
        UpdateUI();
      }
    }
  }

  #region Save and Load
  public void Save(ref ShopSaveData data)
  {
    ShopItemData[] savedShopItemsData = shopItems.Select((shopItem) => new ShopItemData()
    {
      id = shopItem.item.id,
      price = shopItem.price,
      quantity = shopItem.quantity,
    }).ToArray();

    data.shopItemsData = savedShopItemsData;
  }

  public void Load(ShopSaveData data)
  {
    if (data.shopItemsData == null || data.shopItemsData.Length == 0)
    {
      // Set default values
      foreach (var shopItemScriptable in shopScriptable.shopItemsScriptable)
      {
        ShopItem foundShopItem = Array.Find(shopItems, (shopItem) => shopItem.item.id == shopItemScriptable.item.id);
        
        if (foundShopItem != null)
        {
          foundShopItem.price = shopItemScriptable.price;
          foundShopItem.quantity = shopItemScriptable.quantity;
        }
      }

      return;
    }

    foreach (var shopItemData in data.shopItemsData)
    {
      ShopItem foundShopItem = Array.Find(shopItems, (shopItem) => shopItem.item.id == shopItemData.id);
      
      if (foundShopItem != null)
      {
        foundShopItem.price = shopItemData.price;
        foundShopItem.quantity = shopItemData.quantity;
      }
    }
  }
  #endregion
}
