using UnityEngine;

/// <summary>
/// Shotgun weapon - short range, high damage, spread
/// </summary>
public class Shotgun : Weapon
{
    public int pelletCount = 6;
    public float pelletSpread = 15f;

    public override void Shoot(Vector2 direction)
    {
        if (!CanShoot) return;

        lastShotTime = Time.time;
        currentAmmo--;
        AudioSystem.Instance.PlaySound(shootSoundName);

        // Create pellets
        for (int i = 0; i < pelletCount; i++)
        {
            Vector2 pelletDir = ApplySpread(direction, pelletSpread);
            GameObject pellet = Instantiate(bulletPrefab, shooter.transform.position, Quaternion.identity);
            Bullet bulletComp = pellet.GetComponent<Bullet>();

            if (bulletComp != null)
            {
                bulletComp.Initialize(shooter, pelletDir, damage / pelletCount, knockback);
            }
        }

        // Muzzle flash
        if (muzzleFlash != null)
        {
            GameObject flash = Instantiate(muzzleFlash, transform.position, Quaternion.identity);
            Destroy(flash, 0.1f);
        }
    }
}
