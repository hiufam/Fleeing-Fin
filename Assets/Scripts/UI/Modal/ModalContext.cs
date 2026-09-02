using System.Collections.Generic;
using UnityEngine;

public class ModalContext : MonoBehaviour
{
  public static List<Modal> modals = new();
  
  public static void Register(Modal modal)
  {
    modals.Add(modal);
  }
 
  public static void CloseAll()
  {
    foreach (var modal in modals)
    {
      modal.Close();
    }
  }  
}
