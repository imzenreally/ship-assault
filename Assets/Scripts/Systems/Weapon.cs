using UnityEngine;

/// <summary>
/// Base Weapon class for all weapons in the game
/// </summary>
public abstract class Weapon : MonoBehaviour
{
    [Header("Weapon Stats")]
    public string weaponName;
    public Color weaponColor;
    public float damage = 10f;
    public float range = 10f;
    public float fireRate = 0.5f; // seconds between shots
    public float spread = 0f; // degrees
    public int maxAmmo = 30;
    private int currentAmmo;
    public float bulletSpeed = 10f;
    public float knockback = 0f;

    [Header("Audio")]
    public string shootSoundName;

    [Header("Visuals")]
    public GameObject bulletPrefab;
    public GameObject muzzleFlash;

    private float lastShotTime = 0f;
    protected Shooter shooter;

    public int CurrentAmmo { get { return currentAmmo; } }
    public bool CanShoot { get { return currentAmmo > 0 && Time.time >= lastShotTime + fireRate; } }

    protected virtual void Awake()
    {
        currentAmmo = maxAmmo;
    }

    public void Initialize(Shooter shooter)
    {
        this.shooter = shooter;
    }

    public virtual void Shoot(Vector2 direction)
    {
        if (!CanShoot) return;

        lastShotTime = Time.time;
        currentAmmo--;

        // Play sound
        AudioSystem.Instance.PlaySound(shootSoundName);

        // Create bullet
        if (bulletPrefab != null)
        {
            Vector2 spreadDirection = ApplySpread(direction, spread);
            GameObject bullet = Instantiate(bulletPrefab, shooter.transform.position, Quaternion.identity);
            Bullet bulletComp = bullet.GetComponent<Bullet>();

            if (bulletComp != null)
            {
                Unit unit = shooter.GetComponent<Unit>();
                bulletComp.Initialize(unit, spreadDirection, damage, knockback);
            }
        }

        // Show muzzle flash
        if (muzzleFlash != null)
        {
            GameObject flash = Instantiate(muzzleFlash, transform.position, Quaternion.identity);
            flash.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            Destroy(flash, 0.1f);
        }
    }

    public Vector2 ApplySpread(Vector2 direction, float spreadDegrees)
    {
        if (spreadDegrees <= 0) return direction;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float spreadAmount = Random.Range(-spreadDegrees / 2f, spreadDegrees / 2f);
        angle += spreadAmount;

        float rad = angle * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }

    public virtual void Reload()
    {
        currentAmmo = maxAmmo;
    }
}
