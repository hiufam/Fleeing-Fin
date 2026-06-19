using UnityEngine;

public class Shotgun : Weapon
{
  public int bulletsCount = 1;
  public Projectile bulletPrefab;
  public Transform projectileSpawnPosition;
  public float shotSpread = 0f;

  private Animation anim;


  void Start()
  {
    anim = gameObject.GetComponent<Animation>();
  }

  public override void OnUse(int type, Vector2 direction)
  {
    anim.Play("Shoot");

    if (projectileSpawnPosition != null && bulletPrefab != null)
    {
      for (int i = 0; i < bulletsCount; i++)
      {
        float spread = Random.Range(-shotSpread, shotSpread) * Mathf.Deg2Rad;

        Projectile projectile = Instantiate(bulletPrefab, projectileSpawnPosition.position, Quaternion.identity);

        // https://matthew-brett.github.io/teaching/rotation_2d.html
        Vector2 newDirection = new Vector2(
          Mathf.Cos(spread) * direction.x - Mathf.Sin(spread) * direction.y,
          Mathf.Sin(spread) * direction.x + Mathf.Cos(spread) * direction.y
        );
        projectile.direction = newDirection;

        float angle = Vector2.SignedAngle(Vector2.right, newDirection);
        projectile.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
      }
    }

  }
}