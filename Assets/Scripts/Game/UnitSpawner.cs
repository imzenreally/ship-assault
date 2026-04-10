using UnityEngine;

/// <summary>
/// UnitSpawner handles creating units at start positions
/// </summary>
public class UnitSpawner : MonoBehaviour
{
    [Header("Spawn Points")]
    public Transform assaultSpawnPoint;
    public Transform defenseSpawnPoint;

    [Header("Unit Prefabs")]
    public GameObject assaultUnitPrefab;
    public GameObject defenseUnitPrefab;

    [Header("Loadout Data")]
    public UnitData assaultUnitData;
    public UnitData defenseUnitData;

    public WeaponData[] availableWeapons;

    private void Start()
    {
        SpawnUnits();
    }

    public void SpawnUnits()
    {
        // Spawn 5 assault units
        for (int i = 0; i < 5; i++)
        {
            SpawnUnit(assaultUnitPrefab, assaultUnitData, Team.Assault, assaultSpawnPoint);
        }

        // Spawn 5 defense units
        for (int i = 0; i < 5; i++)
        {
            SpawnUnit(defenseUnitPrefab, defenseUnitData, Team.Defense, defenseSpawnPoint);
        }
    }

    private GameObject SpawnUnit(GameObject prefab, UnitData unitData, Team team, Transform spawnPoint)
    {
        GameObject unit = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        Unit unitComponent = unit.GetComponent<Unit>();

        if (unitComponent != null)
        {
            // Get a random weapon for this unit
            WeaponData weapon = availableWeapons[Random.Range(0, availableWeapons.Length)];
            unitComponent.Initialize(team, weapon, unitData);
            unitComponent.isAI = true;

            // Add shooter component if it exists
            Shooter shooter = unit.GetComponent<Shooter>();
            if (shooter != null)
            {
                Unit unitRef = unit.GetComponent<Unit>();
                if (unitRef != null)
                {
                    unitRef.SetShooter(shooter);
                    unitRef.CreateWeapon();
                }
            }
        }

        return unit;
    }
}
