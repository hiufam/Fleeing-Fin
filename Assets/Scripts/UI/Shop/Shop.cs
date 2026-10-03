using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class ShopItemData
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
  public UnityEngine.UI.Button buyButton;

  [Header("SFX")]
  [SerializeField] private AudioSource purchaseAudioSource;

  [Header("UI - Scroll")]
  public Scrollbar scrollbar;
  public RectTransform scrollRect;
  public RectTransform scrollContent;
  public ItemElement itemFramePrefab;

  [Header("UI - Item Display")]
  public RectTransform itemFrameSection;
  public Image itemImage;
  public GameObject itemPlaceholderPrefab;

  [Header("UI - Item Description")]
  public TextMeshProUGUI itemDescription;
  public TextMeshProUGUI itemTitle;

  [Header("UI - Item Price")]
  public GameObject priceTag;
  public TextMeshProUGUI priceText;

  [Header("UI - Balance")]
  public TextMeshProUGUI balanceText;
  
  private int prevBalance = 0;
  private int itemFramesCount = 20;

  private Color transparent = new Color(0, 0, 0, 0);
  private Item[] shopItems;
  private ItemElement[] itemFrames;
  private ItemElement selectedShopItemEle = null;
  private Vector3 itemPlaceholderScale = new Vector3(1.2f , 1.2f, 1f);

  private Player player;
  private Profile profile;
  private GameManager gameManager;

  private void Awake()
  {
    gameManager = GameManager.Instance;
    // Initialize shop Items without price and quanitiy (Do it in Load method)
    shopItems = shopScriptable.shopItemsScriptable.Select((scriptableItem) => new Item()
    {
      quantity = scriptableItem.quantity,
      price = scriptableItem.price,
      attributes = scriptableItem.item,
    }).ToArray();

    itemFrames = new ItemElement[itemFramesCount];
  }

  private void Start()
  {
    profile = gameManager.profle;
    player = gameManager.player;
  
    prevBalance = player.balance;

    gameManager.Attach(this);
    
    DrawUI();
  }

  public void PurchaseItem()
  {
    if (!selectedShopItemEle) return;

    Item shopItem = selectedShopItemEle.item;


    if (GameManager.Instance.Balance < shopItem.price) return;
    if (shopItem.quantity <= 0) return;

    shopItem.quantity -= 1;

    profile.AddToInventory(new()
    {
      id = shopItem.attributes.id,
      price = shopItem.price,
      quantity = 1,
    });

    purchaseAudioSource.Play();

    GameManager.Instance.Balance -= (int)shopItem.price;
    GameManager.Instance.SaveGame();  
  }

  private void DrawUI()
  {
    DrawScrollContent(scrollbar, scrollRect, scrollContent, itemFramePrefab, itemFrames, 
      itemsTotal: itemFramesCount, 
      OnCreateScrollItem: (index, itemFrame) => itemFrame.SetDefault()
    );

    DrawItems();
    DrawStats();

    if (scrollRect.TryGetComponent(out ScrollRect scrollRectCom))
      scrollRectCom.verticalNormalizedPosition = 1;

    AddUIEvents();
  }

  private void UpdateUI()
  {
    DrawStats();    
    DrawItems();
  }

  private void AddUIEvents()
  {
    for (int i = 0; i < shopItems.Length; i++)
    {
      Item shopItem = shopItems[i];
      ItemElement itemFrame = itemFrames[i];
      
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
    balanceText.text = string.Format("BALANCE: {0}", gameManager.Balance.ToString());
  }

  private void DrawItems()
  {
    if (shopItems == null) return;

    for (int i = 0; i < shopItems.Length; i++)
    {
      Item shopItem = shopItems[i];

      // Create
      if (shopItem.element == null)
      {
        ItemElement itemFrame = itemFrames[i];
        itemFrame.isSelectable = true;

        GameObject itemPlaceholder = Instantiate(itemPlaceholderPrefab, Vector2.zero, Quaternion.identity);
        
        itemPlaceholder.transform.SetParent(itemFrame.transform);
        itemPlaceholder.transform.localPosition = Vector2.zero;
        itemPlaceholder.transform.localScale = itemPlaceholderScale;

        if (itemPlaceholder.TryGetComponent(out Image image))
        {
          image.sprite = shopItem.attributes.icon;
          image.SetNativeSize();
        }

        shopItem.element = itemFrame;
      }

      ItemElement ItemElement = shopItem.element;

      // Update
      ItemElement.SetQuantityAvailablity(shopItem.quantity > 0);
    }
  }

  private void DrawScrollContent<T>(
    Scrollbar scrollbar, 
    RectTransform scrollRect,
    RectTransform scrollContent,
    T itemPrefab, 
    T[] itemsArray,
    Action<int, T> OnCreateScrollItem = null,
    int itemsPerRow = 5,
    int itemsTotal = 25
  ) where T : MonoBehaviour
  {
    int itemRowHeight = 36;
    int paddingBetweenRow = 5;

    GameObject itemsRow = null;

    for (int i = 0; i < itemsTotal; i++)
    {
      if (i % itemsPerRow == 0)
      {
        itemsRow = new GameObject("Items Row");

        itemsRow.transform.parent = scrollContent;
        itemsRow.transform.localScale = Vector3.one;

        RectTransform itemsRowRect = itemsRow.AddComponent<RectTransform>();

        itemsRowRect.sizeDelta = new Vector2(itemsRowRect.sizeDelta.x, itemRowHeight);

        HorizontalLayoutGroup horizontalLayout = itemsRow.AddComponent<HorizontalLayoutGroup>();

        horizontalLayout.spacing = 5;
        horizontalLayout.padding.left = 2;
        horizontalLayout.childAlignment = TextAnchor.MiddleLeft;
        horizontalLayout.childControlWidth = false;
        horizontalLayout.childControlHeight = false;
        horizontalLayout.childForceExpandWidth = false;
        horizontalLayout.childForceExpandHeight = true;
      }

      if (itemsRow != null)
      {
        T item = Instantiate(itemPrefab, transform.position, Quaternion.identity);

        // Set up appearance
        item.transform.SetParent(itemsRow.transform);
        item.transform.localScale = Vector3.one;

        itemsArray[i] = item;
        OnCreateScrollItem?.Invoke(i, item);
      }
    }

    // Scroll to top by default
    scrollbar.value = 1;

    RectTransform rectTransform = scrollContent;
    float height = (itemRowHeight + paddingBetweenRow) * ((int)Mathf.Ceil(itemsTotal / (float)itemsPerRow));

    rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, Math.Max(height, scrollRect.rect.size.y));
    // rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, height);
    // rectTransform.localPosition = new Vector2(rectTransform.localPosition.x, -height / 2);
  }

  private void OnItemHighlighted(ItemElement shopItemEle)
  {
    Item shopItem = shopItemEle.item;

    itemImage.sprite = shopItem.attributes.icon;
    itemImage.color = Color.white;
    itemImage.SetNativeSize();

    itemDescription.text = shopItem.attributes.description;
    itemTitle.text = shopItem.attributes.title;

    priceTag.SetActive(true);
    priceText.text = shopItem.price.ToString();

    buyButton.interactable = shopItem.quantity > 0;
  }

  private void OnItemUnhighlighted(ItemElement shopItemEle)
  {
    if (selectedShopItemEle != null)
    {
      Item shopItem = selectedShopItemEle.item;

      itemImage.sprite = shopItem.attributes.icon;
      itemImage.color = Color.white;
      itemImage.SetNativeSize();

      itemDescription.text = shopItem.attributes.description;
      itemTitle.text = shopItem.attributes.title;
    }
    else
    {
      itemImage.color = transparent;
      itemDescription.text = "";
      itemTitle.text = "";
      priceTag.SetActive(false);
    }

    buyButton.interactable = selectedShopItemEle && selectedShopItemEle.item.quantity > 0;
  }

  private void OnItemSelected(ItemElement selectedShopItemEle, int selectedIndex)
  {
    this.selectedShopItemEle = selectedShopItemEle;

    for (int i = 0; i < shopItems.Length; i++)
    {
      ItemElement shopItemEle = itemFrames[i];

      if (i != selectedIndex && shopItemEle.isSelected)
      {
        shopItemEle.OnDeselectEvent();
      }
    }

    Item shopItem = selectedShopItemEle.item;

    itemImage.sprite = shopItem.attributes.icon;
    itemImage.color = Color.white;
    itemImage.SetNativeSize();

    itemDescription.text = shopItem.attributes.description;
    itemTitle.text = shopItem.attributes.title;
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
      id = shopItem.attributes.id,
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
        Item foundShopItem = Array.Find(shopItems, (shopItem) => shopItem.attributes.id == shopItemScriptable.item.id);
        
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
      Item foundShopItem = Array.Find(shopItems, (shopItem) => shopItem.attributes.id == shopItemData.id);
      
      if (foundShopItem != null)
      {
        // foundShopItem.price = shopItemData.price;
        foundShopItem.quantity = shopItemData.quantity;
      }
    }
  }
  #endregion
}
