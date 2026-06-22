using UnityEngine;

public class Shotgun : Weapon
{
  public int bulletsCount = 1;
  public int secondaryBulletsCount = 1;
  public Projectile bulletPrefab;
  public Projectile secondaryBulletPrefab;
  public Transform projectileSpawnPosition;
  public float shotSpread = 0f;
  public float secondaryShotSpread = 0f;

  private Animation anim;


  void Start()
  {
    anim = gameObject.GetComponent<Animation>();
  }

  public override void OnUse(int type, Vector2 direction)
  {
    anim.Play("Shoot");

    Projectile projectilePrefab = null;
    int projectilesCount = 0;
    float projectileSpread = shotSpread;

    if (type == 0)
    {
      projectilePrefab = bulletPrefab;
      projectilesCount = bulletsCount;
    }
    if (type == 1)
    {
      projectilePrefab = secondaryBulletPrefab;
      projectilesCount = secondaryBulletsCount;
      projectileSpread = secondaryShotSpread;
    }

    if (projectileSpawnPosition != null && projectilePrefab != null)
    {
      for (int i = 0; i < projectilesCount; i++)
      {

        Projectile projectile = Instantiate(projectilePrefab, projectileSpawnPosition.position, Quaternion.identity);

        float spreadAngle = Random.Range(-projectileSpread, projectileSpread) * Mathf.Deg2Rad;
        
        // https://matthew-brett.github.io/teaching/rotation_2d.html
        Vector2 newDirection = new Vector2(
          Mathf.Cos(spreadAngle) * direction.x - Mathf.Sin(spreadAngle) * direction.y,
          Mathf.Sin(spreadAngle) * direction.x + Mathf.Cos(spreadAngle) * direction.y
        );

        projectile.direction = newDirection;

        float angle = Vector2.SignedAngle(Vector2.right, newDirection);
        projectile.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
      }
    }

  }
}