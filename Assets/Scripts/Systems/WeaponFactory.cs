using UnityEngine;

/// <summary>
/// Create default weapon configurations for the game
/// </summary>
public static class WeaponFactory
{
    public static WeaponData CreateShotgun()
    {
        return new WeaponData
        {
            weaponName = "M500 Shotgun",
            color = new Color(0.8f, 0.2f, 0.2f), // Reddish
            damage = 25f,
            range = 8f,
            fireRate = 0.8f,
            spread = 20f,
            ammo = 8,
            bulletSpeed = 12f,
            knockback = 15f,
            shootSoundName = "shotgun_shoot"
        };
    }

    public static WeaponData CreatePistol()
    {
        return new WeaponData
        {
            weaponName = "M9 Pistol",
            color = new Color(0.6f, 0.6f, 0.4f), // Yellowish
            damage = 10f,
            range = 15f,
            fireRate = 0.25f,
            spread = 3f,
            ammo = 24,
            bulletSpeed = 15f,
            knockback = 2f,
            shootSoundName = "pistol_shoot"
        };
    }

    public static WeaponData CreateWaterCannon()
    {
        return new WeaponData
        {
            weaponName = "Water Cannon",
            color = new Color(0.2f, 0.4f, 0.9f), // Blue
            damage = 5f,
            range = 12f,
            fireRate = 0.5f,
            spread = 10f,
            ammo = 60,
            bulletSpeed = 10f,
            knockback = 25f,
            shootSoundName = "water_cannon_shoot"
        };
    }

    public static WeaponData CreateRifle()
    {
        return new WeaponData
        {
            weaponName = "M14 Rifle",
            color = new Color(0.4f, 0.6f, 0.4f), // Greenish
            damage = 18f,
            range = 25f,
            fireRate = 0.15f,
            spread = 5f,
            ammo = 40,
            bulletSpeed = 20f,
            knockback = 5f,
            shootSoundName = "rifle_shoot"
        };
    }
}
