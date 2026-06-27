using System;
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody2D))]

public class Player : MonoBehaviour
{
  [SerializeField] private FakeShadow fakeShadow;

  public float speed = 1;
  public Transform itemMount;
  public Transform arm;

  public Shotgun shotgun;
  public Weapon altWeapon;

  public Scroller backgroundImage;
  

  private Rigidbody2D rb;
  private SpriteRenderer sprite;
  private float movementX;
  private float movementY;
  private Vector2 lookVector = Vector2.right;
  private Vector2 mobileLookVector = Vector2.down; // Make so look for movement take priority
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

    if (shotgun)
    {
      EquipWeapon(shotgun);
    }

    if (altWeapon)
    {
      EquipWeapon(altWeapon);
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

    fakeShadow.UpdateShadowLocation();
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

  private void EquipWeapon(Weapon weapon)
  {
    if (weapon == null) return;

    if (weapon.isSkill)
    {
      weapon.transform.position = transform.position;
    }
    else
    {
      weapon.transform.position = itemMount.position;
    }

    weapon.transform.SetParent(itemMount.transform);
    weapon.SetHolder(transform);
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
      Vector2 lookVector = value.Get<Vector2>().normalized;
      if (lookVector != Vector2.zero)
      {
        mobileLookVector = lookVector;
        this.lookVector = mobileLookVector;
        
        arm.transform.right = lookVector;
      }
    }
  }

  private void OnAttack(InputValue inputValue)
  {
    if (playerInput.currentControlScheme == "Gamepad")
    {
      lookVector = mobileLookVector;
    }

    shotgun.UseMain(lookVector, gameObject, () =>
    {
      Vector2 forceVector = -1 * shotgun.knockbackForce * lookVector;
      rb.AddForce(forceVector);   
    });
  }

  // Secondary use. Apply no knockback
  private void OnAltAttack(InputValue inputValue)
  {
    if (playerInput.currentControlScheme == "Gamepad")
    {
      Vector2 lookVector = inputValue.Get<Vector2>().normalized;
      if (lookVector != Vector2.zero)
      {
        this.lookVector = lookVector;
        arm.transform.right = lookVector;
      }
    }

    Action<bool> onUse = (isUsed) =>
    {
      Vector2 forceVector = -1 * lookVector;
      rb.AddForce(forceVector);

      mobileLookVector = lookVector;
    };

    altWeapon.Use(lookVector, onUse: onUse);
  }
}
