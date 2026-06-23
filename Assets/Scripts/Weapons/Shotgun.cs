using System;
using UnityEngine;

public class Shotgun : Weapon
{
  public float reloadTime = 3f; 
  public int maxSecondaryAmmoCount = 3;
  public int bulletsCount = 1;
  public int secondaryBulletsCount = 1;
  public Projectile bulletPrefab;
  public Projectile secondaryBulletPrefab;
  public Transform projectileSpawnPosition;
  public float shotSpread = 0f;
  public float secondaryShotSpread = 0f;
  public float secondaryShotInitSpread = 0f;

  private int secondaryAmmoCount = 3;
  private float reloadTimer = 0f;
  private bool secondaryShotInitSpreadUsed = false;

  private Animation anim;

  // Reloading percentage from 0 to 1
  public Action<float> onReloading;

  public int GetSecondaryAmmoCount()
  {
    return secondaryAmmoCount;
  }

  void Start()
  {
    anim = gameObject.GetComponent<Animation>();
  }
  void Update()
  {
    if (secondaryAmmoCount >= 0 && secondaryAmmoCount < maxSecondaryAmmoCount)
    {
      reloadTimer += Time.deltaTime;

      if (reloadTimer >= reloadTime)
      {
        secondaryAmmoCount++;
        reloadTimer = 0;
      }

      onReloading?.Invoke(reloadTimer / reloadTime);
    }
  }


  public override void OnUse(int type, Vector2 direction, GameObject origin)
  {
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
      if (secondaryAmmoCount <= 0) return;

      projectilePrefab = secondaryBulletPrefab;
      projectilesCount = secondaryBulletsCount;
      projectileSpread = secondaryShotSpread;

      if (secondaryAmmoCount > 0 && secondaryAmmoCount <= maxSecondaryAmmoCount)
      {
        secondaryAmmoCount -= 1;
      }
    }

    if (projectileSpawnPosition != null && projectilePrefab != null)
    {
      for (int i = 0; i < projectilesCount; i++)
      {

        Projectile projectile = Instantiate(projectilePrefab, projectileSpawnPosition.position, Quaternion.identity);

        // Set projectile origin
        projectile.origin = origin;

        float spreadAngle = UnityEngine.Random.Range(-projectileSpread, projectileSpread) * Mathf.Deg2Rad;
        
        if (type == 1 && secondaryShotInitSpreadUsed == false)
        {
          spreadAngle = 0f;
          secondaryShotInitSpreadUsed = true;
        }

        // https://matthew-brett.github.io/teaching/rotation_2d.html
        Vector2 newDirection = new Vector2(
          Mathf.Cos(spreadAngle) * direction.x - Mathf.Sin(spreadAngle) * direction.y,
          Mathf.Sin(spreadAngle) * direction.x + Mathf.Cos(spreadAngle) * direction.y
        );

        projectile.direction = newDirection;

        float angle = Vector2.SignedAngle(Vector2.right, newDirection);
        projectile.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
      }

      secondaryShotInitSpreadUsed = false;
    }

    anim.Play("Shoot");
  }
}