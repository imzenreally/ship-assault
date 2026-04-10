using UnityEngine;

/// <summary>
/// Pistol weapon - medium range, low damage, fast fire rate
/// </summary>
public class Pistol : Weapon
{
    protected override void Awake()
    {
        // Default pistol stats
        if (fireRate == 0) fireRate = 0.3f;
        if (damage == 0) damage = 8f;
        if (maxAmmo == 0) maxAmmo = 12;
    }

    public override void Shoot(Vector2 direction)
    {
        base.Shoot(direction);
    }
}
