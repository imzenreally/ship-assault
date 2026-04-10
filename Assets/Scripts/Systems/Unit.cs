using UnityEngine;

/// <summary>
/// Base class for all units in the game
/// </summary>
public class Unit : MonoBehaviour
{
    [Header("Unit Stats")]
    public UnitData unitData;
    public WeaponData weaponData;

    [Header("Health")]
    private float currentHealth;
    public float CurrentHealth { get { return currentHealth; } }

    [Header("Combat")]
    public Weapon currentWeapon;
    private Shooter shooter;

    [Header("Unit Type")]
    public Team team;
    public bool isAI = true;

    public Team Team { get { return team; } }

    protected virtual void Awake()
    {
        currentHealth = unitData.maxHealth;
    }

    public void Initialize(Team team, WeaponData weaponData, UnitData unitData)
    {
        this.team = team;
        this.weaponData = weaponData;
        this.unitData = unitData;

        // Set visual color
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.color = unitData.teamColor;
        }

        // Create weapon if not already created
        if (currentWeapon == null)
        {
            CreateWeapon();
        }
    }

    public void TakeDamage(float damage, float knockback)
    {
        currentHealth -= damage;

        // Play hit sound
        AudioSystem.Instance.PlaySound(AudioSystem.HIT);

        // Apply knockback
        if (knockback > 0)
        {
            Vector2 knockbackDir = (transform.position - shooter.transform.position).normalized;
            GetComponent<Rigidbody2D>().AddForce(knockbackDir * knockback * 10f);
        }

        // Death check
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        // Death effect
        DeathEffect();

        // Remove from game
        Destroy(gameObject);
    }

    private void DeathEffect()
    {
        // Particle effect for death
        GameObject death = new GameObject("Death");
        death.transform.position = transform.position;

        ParticleSystem ps = death.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startSize = 0.8f;
        main.startLifetime = 0.8f;
        main.maxParticles = 20;
        main.playOnAwake = true;

        var color = ps.colorOverLifetime;
        color.enabled = true;
        color.color = new ParticleSystem.MinMaxGradient(Color.red, Color.yellow);

        ps.Emit(20);
        Destroy(death, 1f);
    }

    public Weapon CreateWeapon()
    {
        if (currentWeapon != null) return currentWeapon;

        // Create weapon based on weapon data
        switch (weaponData.weaponName.ToLower())
        {
            case "m500":
                currentWeapon = gameObject.AddComponent<Shotgun>();
                break;
            case "m9":
                currentWeapon = gameObject.AddComponent<Pistol>();
                break;
            case "water cannon":
                currentWeapon = gameObject.AddComponent<WaterCannon>();
                break;
            case "m14":
                currentWeapon = gameObject.AddComponent<Rifle>();
                break;
            default:
                currentWeapon = gameObject.AddComponent<Pistol>();
                break;
        }

        currentWeapon.weaponName = weaponData.weaponName;
        currentWeapon.weaponColor = weaponData.color;
        currentWeapon.damage = weaponData.damage;
        currentWeapon.range = weaponData.range;
        currentWeapon.fireRate = weaponData.fireRate;
        currentWeapon.maxAmmo = weaponData.ammo;
        currentWeapon.bulletSpeed = weaponData.bulletSpeed;
        currentWeapon.knockback = weaponData.knockback;
        currentWeapon.shootSoundName = weaponData.shootSoundName;

        return currentWeapon;
    }

    public void SetShooter(Shooter shooter)
    {
        this.shooter = shooter;
        if (currentWeapon != null)
        {
            currentWeapon.shooter = this.shooter;
        }
    }
}
