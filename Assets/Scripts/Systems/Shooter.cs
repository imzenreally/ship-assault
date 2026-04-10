using UnityEngine;

/// <summary>
/// Component for units that can shoot
/// </summary>
public class Shooter : MonoBehaviour
{
    [Header("Weapon Setup")]
    public Transform weaponMount;
    public LayerMask targetLayer;

    [Header("Aiming")]
    private Vector2 aimDirection;
    private Camera mainCamera;

    private Unit unit;

    protected virtual void Awake()
    {
        mainCamera = Camera.main;
        unit = GetComponent<Unit>();

        if (weaponMount == null)
        {
            weaponMount = transform;
        }
    }

    protected virtual void Update()
    {
        if (unit == null || !unit.isAI)
            return;

        // AI aiming logic
        AimAtNearestEnemy();
    }

    private void AimAtNearestEnemy()
    {
        Unit nearestEnemy = FindNearestEnemy();
        if (nearestEnemy != null)
        {
            Vector2 direction = (Vector2)nearestEnemy.transform.position - (Vector2)transform.position;
            aimDirection = direction.normalized;

            // Rotate to face target
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 90);
        }
    }

    private Unit FindNearestEnemy()
    {
        Unit nearest = null;
        float minDistance = Mathf.Infinity;

        foreach (Unit other in FindObjectsOfType<Unit>())
        {
            if (other == this.unit || other.Team == unit.Team)
                continue;

            float distance = Vector2.Distance(transform.position, other.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = other;
            }
        }

        return nearest;
    }

    public void Shoot()
    {
        if (unit != null && unit.currentWeapon != null && unit.currentWeapon.CanShoot)
        {
            unit.currentWeapon.Shoot(aimDirection);
        }
    }

    public Vector2 GetAimDirection()
    {
        return aimDirection;
    }
}
