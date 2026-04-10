using UnityEngine;

/// <summary>
/// Data class storing weapon statistics
/// </summary>
[System.Serializable]
public class WeaponData
{
    public string weaponName;
    public Color color;
    public float damage;
    public float range;
    public float fireRate; // seconds between shots
    public float spread; // degrees
    public int ammo;
    public float bulletSpeed;
    public float knockback;
    public GameObject bulletPrefab;
    public string shootSoundName;
}
