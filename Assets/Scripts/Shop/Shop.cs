using UnityEngine;
using UnityEngine.UI;

public class Shop : MonoBehaviour
{
  public ShopScriptable shopScriptable;

  [Header("UI")]
  public Scrollbar scrollbar;
  public RectTransform itemFrameSection;

  public GameObject itemFramePrefab;
  public GameObject itemPlaceholderPrefab;

  private ShopItem[] shopItems;
  private GameObject[] itemFrames;
  private Vector3 itemPlaceholderScale = new Vector3(1.5f , 1.5f, 1f);

  void Awake()
  {
    shopItems = shopScriptable.shopItems;
    itemFrames = new GameObject[shopItems.Length];
  }

  void Start()
  {
    SetupItemsFrames();
    SupplyItems();
  }

  private void SupplyItems()
  {
    for (int i = 0; i < shopItems.Length; i++)
    {
      ShopItem shopItem = shopItems[i];
      GameObject itemFrame = itemFrames[i];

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

  private void SetupItemsFrames(int itemsPerRow = 5)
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
        GameObject itemFrame = Instantiate(itemFramePrefab, transform.position, Quaternion.identity);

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
}
