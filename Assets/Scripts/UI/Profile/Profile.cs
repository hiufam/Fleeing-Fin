using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class ItemInventoryData
{
  public int id;
  public int quantity;
  public float price;
}

[Serializable]
public struct InventorySaveData
{
  public ItemInventoryData[] inventoryData;
}

public class Profile : MonoBehaviour, ISaveable<InventorySaveData>, IObserver
{
  public List<ItemInventoryData> inventorySavedItems = new();

  [Header("UI - Scroll")]
  public Scrollbar scrollbar;
  public RectTransform scrollRect;
  public RectTransform scrollContent;
  public ItemElement itemElementPrefab;

  [Header("UI - Item Display")]
  public GameObject itemPlaceholderPrefab;
  public ItemInfoOverlayElement itemInfoOverlayElement;

  [Header("UI - Item Modal")]
  public ItemInfoModal itemInfoModal;

  [Header("UI - Skill Slots")]
  public SkillSlots skillSlots;

  public Item[] items;

  private bool allowUIUpdate = false;
  private int totalItemElements = 0;
  private ItemElement selectedItemElement = null;
  private List<ItemElement> itemElements = new();
  private Vector3 itemPlaceholderScale = new Vector3(1.2f , 1.2f, 1f);

  private Player player;
  private GameManager gameManager;
  private SkillsSet skillsSet;

  private void Awake()
  {
    gameManager = GameManager.Instance;
  
    itemInfoOverlayElement.onOpenInfo += (itemElement) => itemInfoModal.Open(itemElement);
    itemInfoOverlayElement.onEquip += (itemElement) => skillSlots.AddSkill(itemElement.item);
    itemInfoOverlayElement.onRemove += (itemElement) => skillSlots.RemoveSkill(itemElement.item);
    itemInfoOverlayElement.onClose += (itemEle) =>
    {
      if (selectedItemElement != null && (selectedItemElement.item.attributes.id == itemEle.item.attributes.id))
        selectedItemElement.OnDeselectEvent();
    };
  }

  private void Start()
  {
    skillsSet = gameManager.skillsSet;

    gameManager.Attach(this);

    DrawUI();
  }

  public void AddToInventory(ItemInventoryData data)
  {
    ItemInventoryData existingItem = inventorySavedItems.Find((item) => item.id == data.id);

    if (existingItem != null)
    {
      existingItem.quantity += data.quantity;
    }
    else
    {
      inventorySavedItems.Add(data);
    }

    totalItemElements = inventorySavedItems.Count;

    items = inventorySavedItems.Select((storedItem) =>
    {
      return new Item()
      {
        price = storedItem.price,
        quantity = storedItem.quantity,
        attributes = gameManager.items.GetValueOrDefault(storedItem.id),
      };
    }).ToArray();

    allowUIUpdate = true;
  }

  private void DrawUI()
  {
    DrawScrollContent(scrollbar, scrollRect, scrollContent, itemElementPrefab, 25, ref itemElements,
      OnCreateScrollItem: (index, itemFrame) => itemFrame.SetDefault()
    );

    DrawItems();

    if (scrollRect.TryGetComponent(out ScrollRect scrollRectCom))
      scrollRectCom.verticalNormalizedPosition = 1;
  }

  private void UpdateUI()
  {
    DrawScrollContent(scrollbar, scrollRect, scrollContent, itemElementPrefab, 25, ref itemElements,
      OnCreateScrollItem: (index, itemFrame) => itemFrame.SetDefault()
    );

    DrawItems();

    if (scrollRect.TryGetComponent(out ScrollRect scrollRectCom))
      scrollRectCom.verticalNormalizedPosition = 1;
  }

  private void DrawItems()
  {
    // Clear
    selectedItemElement = null;
    if (items == null) return;

    for (int i = 0; i < items.Length; i++)
    {
      Item item = items[i];
      ItemElement itemElement = itemElements[i];

      if (item == null || itemElement == null) continue;

      // Create
      if (item.element == null)
      {
        GameObject itemPlaceholder = Instantiate(itemPlaceholderPrefab, Vector2.zero, Quaternion.identity);
        
        itemPlaceholder.transform.SetParent(itemElement.transform);
        itemPlaceholder.transform.localPosition = Vector2.zero;
        itemPlaceholder.transform.localScale = itemPlaceholderScale;

        if (itemPlaceholder.TryGetComponent(out Image image))
        {
          image.sprite = item.attributes.icon;
          image.SetNativeSize();
        }

        item.element = itemElement;
        item.element.SetQuantityAvailablity(true);
        item.element.isSelectable = true;

        itemElement.Init(item);

        int index = i;

        // Assign events
        itemElement.onItemHighlighted += OnItemHighlighted;
        itemElement.onItemUnhighlighed += OnItemUnhighlighted;
        itemElement.onItemSelected += (item) => OnItemSelected(item, index);
      }

        // Update
      // ItemElement ItemElement = item.element;
    }
  }

  private void DrawScrollContent<T>(
    Scrollbar scrollbar, 
    RectTransform scrollRect,
    RectTransform scrollContent,
    T itemPrefab, 
    int itemsTotal,
    ref List<T> itemsArray,
    Action<int, T> OnCreateScrollItem = null,
    int itemsPerRow = 5
  ) where T : MonoBehaviour
  {
    // Clear scroll content
    RemoveItemInfoOverlay();
    foreach (Transform child in scrollContent.transform)
      Destroy(child.gameObject);

    itemsArray = new(itemsTotal); 

    // int itemsTotal = itemsArray.Count;
    int itemRowHeight = 36;
    int paddingBetweenRow = 4;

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
        horizontalLayout.padding.left = 0;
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
        
        // itemElements[i] = itemElement;
        itemsArray.Add(item);
        OnCreateScrollItem?.Invoke(i, item);
      }
    }

    scrollbar.value = 1;
    
    RectTransform rectTransform = scrollContent;
    float height = (itemRowHeight + paddingBetweenRow) * ((int)Mathf.Ceil(itemsTotal / itemsPerRow) + 1);

    rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, Math.Max(height, scrollRect.rect.size.y));
    // rectTransform.localPosition = new Vector2(rectTransform.localPosition.x, -height / 2);
  }

  private void OnItemHighlighted(ItemElement itemElement)
  {
  }

  private void OnItemUnhighlighted(ItemElement itemElement)
  {
  }

  private void OnItemSelected(ItemElement selectedItemElement, int selectedIndex)
  {
    this.selectedItemElement = selectedItemElement;

    for (int i = 0; i < items.Length; i++)
    {
      ItemElement itemElement = itemElements[i];

      if (i != selectedIndex && itemElement.isSelected)
      {
        itemElement.OnDeselectEvent();
      }
    }

    AddItemInfoOverlay(selectedItemElement);
  }

  private void AddItemInfoOverlay(ItemElement itemElement)
  {
    itemInfoOverlayElement.element = itemElement;

    itemInfoOverlayElement.gameObject.SetActive(true);
    itemInfoOverlayElement.gameObject.transform.SetParent(itemElement.gameObject.transform);
    itemInfoOverlayElement.transform.localPosition = Vector2.zero;    
    itemInfoOverlayElement.transform.localScale = Vector3.one;

    if (skillSlots.ContainSkill(itemElement.item))
    {
      itemInfoOverlayElement.EnableRemoveOption();
    }
    else
    {
      itemInfoOverlayElement.EnableEquipOption();      
    }
  }

  private void RemoveItemInfoOverlay()
  {
    itemInfoOverlayElement.gameObject.SetActive(false);
    itemInfoOverlayElement.gameObject.transform.SetParent(scrollRect.gameObject.transform);
  }


  public void ObserserUpdate(IObserverableSubject subject)
  {
    if (allowUIUpdate)
    {
      UpdateUI();
      allowUIUpdate = false;
    } 
  }

  #region Save and Load
  public void Save(ref InventorySaveData data)
  {
    data.inventoryData = inventorySavedItems.ToArray();
  }

  public void Load(InventorySaveData data)
  {
    if (data.inventoryData == null) return;
    
    inventorySavedItems = new(data.inventoryData);

    items = inventorySavedItems.Select((storedItem) =>
    {
      return new Item()
      {
        price = storedItem.price,
        quantity = storedItem.quantity,
        attributes = gameManager.items.GetValueOrDefault(storedItem.id),
      };
    }).ToArray();

    totalItemElements = items.Length;
  }
  #endregion
}
