using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemElement : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
  [Header("Attributes")]
  public bool isSelected = false;
  public bool isSelectable = true;
  public Item item;

  [Header("SFX")]
  [SerializeField] private AudioSource highlightSoundSource;
  [SerializeField] private AudioSource equipSoundSource;
  [SerializeField] private AudioSource unequipSoundSource;

  [Header("UI")]
  public GameObject soldOutOverlay;

  public Action<ItemElement> onItemHighlighted;
  public Action<ItemElement> onItemUnhighlighed;
  public Action<ItemElement> onItemSelected;

  private Image frame;

  private void Awake()
  {
    frame = GetComponent<Image>();
  }

  public void Init(Item item)
  {
    this.item = item;
  }

  public void SetDefault()
  {
    isSelectable = false;
    isSelectable = false;
    soldOutOverlay.SetActive(false);
  }

  public void SetQuantityAvailablity(bool has)
  {
    if (has)
    {
      soldOutOverlay.SetActive(false);
    }
    else
    {
      soldOutOverlay.SetActive(true);
      soldOutOverlay.transform.SetAsLastSibling();
    }
  }

  public void OnPointerEnterEvent()
  {
    if (!isSelectable) return;

    frame.color = Color.yellow;
    onItemHighlighted?.Invoke(this);

    highlightSoundSource.Play();
  }

  public void OnPointerExitEvent()
  {
    if (isSelected || !isSelectable) return;

    frame.color = Color.white;    
    onItemUnhighlighed?.Invoke(this);
  }

  public void OnSelectEvent()
  {
    if (!isSelectable) return;

    Select();
    onItemSelected?.Invoke(this);
  }

  public void Select()
  {
    frame.color = Color.yellow;
    isSelected = true;
  }

  public void OnDeselectEvent ()
  {
    frame.color = Color.white;
    isSelected = false;
  }

  public void PlayEquipSound()
  {
    equipSoundSource.Play();
  }


  public void PlayUnequipSound()
  {
    unequipSoundSource.Play();
  }

  // Using interface so event can be bubbled
  public void OnPointerDown(PointerEventData eventData)
  {
    OnSelectEvent();
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    OnPointerEnterEvent();
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    OnPointerExitEvent();
  }
}