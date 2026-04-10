using UnityEngine;

/// <summary>
/// Manager for creating and configuring units
/// </summary>
public class UnitManager : MonoBehaviour
{
    public static UnitManager Instance { get; private set; }

    [Header("Unit Prefabs")]
    public GameObject assaultUnitPrefab;
    public GameObject defenseUnitPrefab;

    [Header("Weapon Configs")]
    public WeaponConfig shotgunConfig;
    public WeaponConfig pistolConfig;
    public WeaponConfig waterCannonConfig;
    public WeaponConfig rifleConfig;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public WeaponData GetWeaponData(string weaponName)
    {
        switch (weaponName.ToLower())
        {
            case "m500":
            case "shotgun":
                return WeaponFactory.CreateShotgun();
            case "m9":
            case "pistol":
                return WeaponFactory.CreatePistol();
            case "water cannon":
                return WeaponFactory.CreateWaterCannon();
            case "m14":
            case "rifle":
                return WeaponFactory.CreateRifle();
            default:
                return WeaponFactory.CreatePistol();
        }
    }

    public GameObject SpawnUnit(Transform spawnPoint, Team team, WeaponData weaponData)
    {
        GameObject prefab = team == Team.Assault ? assaultUnitPrefab : defenseUnitPrefab;
        GameObject unit = Instantiate(prefab, spawnPoint.position, Quaternion.identity);

        Unit unitComponent = unit.GetComponent<Unit>();
        if (unitComponent != null)
        {
            unitComponent.isAI = true;
        }

        return unit;
    }
}
