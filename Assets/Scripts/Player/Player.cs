using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody2D))]

public class Player : MonoBehaviour
{
  public float speed = 1;
  public Transform itemMount;
  public Transform arm;

  public Weapon weapon;
  public Scroller backgroundImage;
  

  private Rigidbody2D rb;
  private SpriteRenderer sprite;
  private float movementX;
  private float movementY;
  private Vector2 lookVector;
  private float bgDrag = 0.01f;
  private PlayerInput playerInput;

  void Start()
  {
    playerInput = GetComponent<PlayerInput>();

    if (playerInput)
    {
      playerInput.actions.Disable();
      playerInput.actions.FindActionMap("Player").Enable();

      if (Application.isMobilePlatform)
      {
        playerInput.SwitchCurrentControlScheme("Gamepad", Gamepad.current);
      } 
      else
      {
        playerInput.SwitchCurrentControlScheme("Keyboard&Mouse", Mouse.current, Keyboard.current);
      }
    }

    rb = GetComponent<Rigidbody2D>();
    sprite = GetComponent<SpriteRenderer>();

    if (weapon)
    {
      weapon.transform.SetParent(itemMount.transform);
      weapon.transform.position = itemMount.position;
    }

  }

  void Update()
  {
    if (playerInput.currentControlScheme == "Gamepad")
    {
      var weaponAngle = Vector2.SignedAngle(Vector2.right, lookVector);
      arm.rotation = Quaternion.Euler(new Vector3(0, 0, weaponAngle));
    }
    else if (Mouse.current != null)
    {
      Vector2 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
      lookVector = (pos - (Vector2)transform.position).normalized;
      
      arm.transform.right = lookVector;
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

  private void OnLook(InputValue value)
  { 
    if (playerInput.currentControlScheme == "Gamepad")
    {
      Vector2 lookVector = value.Get<Vector2>();
      if (lookVector != Vector2.zero)
      {
        this.lookVector = lookVector;
        arm.transform.right = lookVector;
      }
    }
  }

  private void OnAttack(InputValue inputValue)
  {
    Action<bool> onUse = (isUsed) =>
    {
      Vector2 forceVector = -1 * weapon.knockbackForce * lookVector;
      rb.AddForce(forceVector);      
    };

    weapon.Use(lookVector, 0, onUse: onUse);
  }

  
  // Secondary use. Apply no knockback
  // if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
  // {
  //   Action<bool> onUse = (isUsed) =>
  //   {
  //     Vector2 forceVector = -1 * lookVector;
  //     rb.AddForce(forceVector);      
  //   };

  //   weapon.Use(lookVector, 1, onUse: onUse);
  // }
}
