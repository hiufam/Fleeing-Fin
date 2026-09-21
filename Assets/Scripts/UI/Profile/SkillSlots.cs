using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class SkillSlots : MonoBehaviour
{
  [Header("Attributes")]
  public ItemSlotElement[] itemSlotElements;

  [Header("SFX")]
  [SerializeField] private AudioSource unequipSoundSource;

  private GameManager gameManager;

  private void Awake()
  {
    gameManager = GameManager.Instance;
    foreach (var itemSlotElement in itemSlotElements)
    {
      itemSlotElement.onSelected += (ItemSlotElement) => RemoveSkill(ItemSlotElement.item);
    }
  }

  private void Start()
  {
    PopulateSkillSlots(gameManager.skillsSet.skills.Select(i => (int)i).ToArray());
  }

  public void RemoveSkill(Item item)
  {   
    if (item == null) return;

    ItemSlotElement slot = Array.Find(itemSlotElements, (slot) => slot.item.attributes.id == item.attributes.id);
    slot.RemoveItem();

    gameManager.skillsSet.RemoveSkill(item.attributes.id);
    
    unequipSoundSource.Play();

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

    gameManager.SaveGame();
  }

  public void RemoveAllSkills()
  {
    gameManager.skillsSet.skills.Clear();

    for (int i = 0; i < itemSlotElements.Length; i++)
      itemSlotElements[i].RemoveItem();
  }

  public bool ContainSkill(Item item)
  {
    return itemSlotElements.Any((slotEle) => slotEle.item != null && slotEle.item.attributes.id == item.attributes.id);
  }

  public void AddSkill(Item item)
  {
    if (item.attributes.type != ItemType.Skill) return;
    if (ContainSkill(item)) return;

    foreach (var itemSlotElement in itemSlotElements)
    {
      if (itemSlotElement.item == null)
      {
        gameManager.skillsSet.AddSkill(item.attributes.id);
        itemSlotElement.AddItem(item);
        break;
      } 
    }

    gameManager.SaveGame();
  }

  public void PopulateSkillSlots(int[] ids)
  {
    for (int i = 0; i < ids.Length; i++)
    {
      int id = ids[i];

      if (i < itemSlotElements.Length)
      {
        ItemScriptable itemScriptable = gameManager.items.GetValueOrDefault(id);
        itemSlotElements[i].AddItem(new Item()
        {
          attributes = itemScriptable,
        });      
      }
    }
  }
}