using System;
using Unity.VisualScripting;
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
  private SpriteRenderer sprite;
  private float movementX;
  private float movementY;
  private Vector2 lookVector;
  private float bgDrag = 0.01f;

  void Start()
  {
    // InputSystem.actions.FindActionMap("Player").Disable();

    rb = GetComponent<Rigidbody2D>();
    sprite = GetComponent<SpriteRenderer>();

    if (weapon)
    {
      Vector3 offset = new(0, 0.7f);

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

    if (rb.linearVelocityX > 0)
    {
      sprite.flipX = false;
    }


    if (rb.linearVelocityX < 0)
    {
      sprite.flipX = true;
    }

    var angle = Vector2.SignedAngle((sprite.flipX ? -1 : 1) * Vector2.right, rb.linearVelocity);
    transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
  }

  private void OnDrawGizmos()
  {
    if (rb != null)
    {
      // Set the color for the line
      Gizmos.color = Color.red;

      // Draw line from this object's position to the target's position
      Gizmos.DrawLine(transform.position, rb.linearVelocity + (Vector2)transform.position);
      
    }
  }

  private void OnMove(InputValue movementValue)
  {
    Vector2 movementVector = movementValue.Get<Vector2>();

    movementX = movementVector.x;
    movementY = movementVector.y;
  }
}
