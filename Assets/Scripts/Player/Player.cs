using System;
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody2D))]

public class Player : MonoBehaviour
{
  public float speed = 1;
  public Transform itemMount;
  public Weapon weapon;
  public Scroller backgroundImage;
  

  private Rigidbody2D rb;
  private float movementX;
  private float movementY;
  private Vector2 lookVector;
  private float bgDrag = 0.1f;

  void Start()
  {
    // InputSystem.actions.FindActionMap("Player").Disable();

    rb = GetComponent<Rigidbody2D>();

    if (weapon)
    {
      Vector3 offset = new(0, 1);

      weapon.transform.SetParent(itemMount.transform);
      weapon.transform.position = itemMount.position + offset;
    }
  }

  void Update()
  {
    if (Mouse.current != null)
    {
      Vector2 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
      lookVector = (pos - (Vector2)transform.position).normalized;
      
      itemMount.transform.up = lookVector;
    }

    if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
    {
      Action<bool> onUse = (isUsed) =>
      {
        Vector2 forceVector = -1 * weapon.knockbackForce * lookVector;
        rb.AddForce(forceVector);      
      };

      weapon.Use(onUse);
    }
  }

  void FixedUpdate()
  {
    Vector3 movement = new Vector3(movementX, movementY);
    transform.position += speed * Time.deltaTime * movement;

    if (backgroundImage != null)
    {
      backgroundImage.ScrollImage(rb.linearVelocityX * bgDrag * Time.deltaTime, rb.linearVelocityY * bgDrag * Time.deltaTime);
    }
  }

  private void OnMove(InputValue movementValue)
  {
    Vector2 movementVector = movementValue.Get<Vector2>();

    movementX = movementVector.x;
    movementY = movementVector.y;
  }
}
