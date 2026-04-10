using UnityEngine;

/// <summary>
/// Projectile bullet class
/// </summary>
public class Bullet : MonoBehaviour
{
    private Vector2 direction;
    private float speed;
    private float damage;
    private float knockback;
    private Unit shooterUnit;
    private float lifeTime = 2f;

    public void Initialize(Unit shooterUnit, Vector2 direction, float damage, float knockback)
    {
        this.shooterUnit = shooterUnit;
        this.direction = direction;
        this.damage = damage;
        this.knockback = knockback;
        this.speed = shooterUnit.unitData.moveSpeed * 2f; // Bullet is faster than unit

        // Set rotation to face direction
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 90);

        // Set color based on weapon
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.color = shooterUnit.weaponData.color;
        }

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += (Vector3)direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Ignore self-collision with shooter
        Unit unit = collision.GetComponent<Unit>();
        if (unit != null && unit == shooterUnit)
            return;

        // Hit something - apply damage
        Unit hitUnit = collision.GetComponent<Unit>();
        if (hitUnit != null)
        {
            hitUnit.TakeDamage(damage, knockback);
        }

        // Create impact effect
        ImpactEffect();

        // Destroy bullet
        Destroy(gameObject);
    }

    private void ImpactEffect()
    {
        // Simple particle effect
        GameObject impact = new GameObject("Impact");
        impact.transform.position = transform.position;

        ParticleSystem ps = impact.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startSize = 0.3f;
        main.startLifetime = 0.3f;
        main.maxParticles = 10;
        main.playOnAwake = true;

        var color = ps.colorOverLifetime;
        color.enabled = true;
        color.color = new ParticleSystem.MinMaxGradient(Color.white, Color.yellow);

        ps.Emit(10);
        Destroy(impact, 0.5f);
    }
}
