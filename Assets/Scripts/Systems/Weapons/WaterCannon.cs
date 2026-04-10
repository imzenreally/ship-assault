using UnityEngine;

/// <summary>
/// Water Cannon - medium range, pushes back, low damage
/// </summary>
public class WaterCannon : Weapon
{
    protected override void Awake()
    {
        // Default water cannon stats
        if (fireRate == 0) fireRate = 0.6f;
        if (damage == 0) damage = 5f;
        if (maxAmmo == 0) maxAmmo = 50;
        if (knockback == 0) knockback = 20f;
    }

    public override void Shoot(Vector2 direction)
    {
        base.Shoot(direction);

        // Additional knockback effect at source
        if (shooter != null)
        {
            Vector2 sourcePos = shooter.transform.position;
            foreach (Unit other in FindObjectsOfType<Unit>())
            {
                if (other != shooter && other.Team != shooter.Team)
                {
                    float dist = Vector2.Distance(sourcePos, other.transform.position);
                    if (dist < range)
                    {
                        Vector2 knockbackDir = (other.transform.position - sourcePos).normalized;
                        other.GetComponent<Rigidbody2D>().AddForce(knockbackDir * knockback * 5f);
                    }
                }
            }
        }
    }
}
