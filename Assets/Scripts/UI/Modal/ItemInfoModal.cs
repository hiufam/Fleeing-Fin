using TMPro;
using UnityEngine.UI;

public class ItemInfoModal : Modal
{
  public Image itemImageDisplay;
  public TextMeshProUGUI itemDescription;

  public void SetItem(Item item)
  {
    itemImageDisplay.sprite = item.attributes.icon;
    itemImageDisplay.SetNativeSize();

    itemDescription.text = item.attributes.description;
  }

  public void Open(ItemElement itemEle)
  {
    base.Open();
    SetItem(itemEle.item);
  }
}
