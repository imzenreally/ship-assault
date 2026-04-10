using UnityEngine;

/// <summary>
/// M14 Rifle - long range, balanced damage and fire rate
/// </summary>
public class Rifle : Weapon
{
    protected override void Awake()
    {
        // Default rifle stats
        if (fireRate == 0) fireRate = 0.15f; // Semi-auto
        if (damage == 0) damage = 15f;
        if (maxAmmo == 0) maxAmmo = 30;
        if (range == 0) range = 20f;
    }

    public override void Shoot(Vector2 direction)
    {
        base.Shoot(direction);
    }
}
