using UnityEngine;

/// <summary>
/// ScriptableObject for weapon configurations
/// </summary>
[CreateAssetMenu(fileName = "NewWeapon", menuName = "Weapons/Create New Weapon")]
public class WeaponConfig : ScriptableObject
{
    public string weaponName;
    public Color weaponColor;

    // Combat stats
    public float damage = 10f;
    public float range = 10f;
    public float fireRate = 0.5f; // seconds between shots
    public float spread = 0f; // degrees
    public int maxAmmo = 30;
    public float bulletSpeed = 10f;
    public float knockback = 0f;

    // Visuals
    public GameObject bulletPrefab;
    public GameObject muzzleFlash;

    // Audio
    public string shootSoundName;

    // Type-specific settings
    public int shotgunPelletCount = 6;
    public float shotgunSpread = 15f;
}
