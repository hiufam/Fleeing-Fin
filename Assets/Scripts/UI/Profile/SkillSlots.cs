using System.Linq;
using UnityEngine;

public class SkillSlots : MonoBehaviour
{
  public ItemSlotElement[] itemSlotElements;

  private void Awake()
  {
    foreach (var itemSlotElement in itemSlotElements)
    {
      itemSlotElement.onSelected += RemoveSkill;
    }
  }

  public void RemoveSkill(ItemSlotElement itemSlotElement)
  {
    Item item = itemSlotElement.item;
   
    if (item == null) return;

    itemSlotElement.RemoveItem();

    // Rearrange items in skill slots
    int emptyIndex = 0;
    bool hasEmpty = false;

    for (int i = 0; i < itemSlotElements.Length; i++)
    {
      if (!hasEmpty)
      {
        // Sniff out empty slot
        while (emptyIndex < i)
        {
          if (itemSlotElements[emptyIndex].item == null)
          {
            hasEmpty = true;
            break;
          }
          emptyIndex++;
        }
      }

      // Do swapping
      if (i > emptyIndex && itemSlotElements[i].item != null && itemSlotElements[emptyIndex].item == null)
      {
        Item tempItem = itemSlotElements[i].item;

        itemSlotElements[i].RemoveItem();
        itemSlotElements[emptyIndex].AddItem(tempItem);
      
        hasEmpty = false;
      } 
    }
  }

  public void AddSkill(Item item)
  {
    if (item.attributes.type != ItemType.Skill) return;
    if (itemSlotElements.Any((slotEle) => slotEle.item != null && slotEle.item.attributes.id == item.attributes.id)) return;

    foreach (var itemSlotElement in itemSlotElements)
    {
      if (itemSlotElement.item == null)
      {
        itemSlotElement.AddItem(item);
        break;
      } 
    }
  }
}