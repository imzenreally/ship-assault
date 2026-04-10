using UnityEngine;

/// <summary>
/// Game Manager for starting and managing the game
/// </summary>
public class StartGameManager : MonoBehaviour
{
    public static StartGameManager Instance { get; private set; }

    [Header("Game Setup")]
    public Transform assaultSpawnPoint;
    public Transform defenseSpawnPoint;
    public GameObject assaultUnitPrefab;
    public GameObject defenseUnitPrefab;

    [Header("Loadouts")]
    public WeaponData defaultAssaultLoadout;
    public WeaponData defaultDefenseLoadout;

    [Header("Scenes")]
    public string gameSceneName = "Game";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void SetLoadouts(WeaponData assault, WeaponData defense)
    {
        defaultAssaultLoadout = assault;
        defaultDefenseLoadout = defense;
    }

    public void StartGame()
    {
        // Initialize unit data
        UnitData assaultData = new UnitData
        {
            unitName = "AssaultUnit",
            teamColor = Color.red,
            maxHealth = 100f,
            moveSpeed = 5f,
            radius = 0.5f
        };

        UnitData defenseData = new UnitData
        {
            unitName = "DefenseUnit",
            teamColor = Color.blue,
            maxHealth = 100f,
            moveSpeed = 4.5f,
            radius = 0.5f
        };

        // Spawn units
        SpawnUnits(assaultData, defenseData);

        Debug.Log("Game started!");
    }

    private void SpawnUnits(UnitData assaultData, UnitData defenseData)
    {
        // Spawn assault units
        for (int i = 0; i < 5; i++)
        {
            GameObject unit = Instantiate(assaultUnitPrefab, assaultSpawnPoint.position, Quaternion.identity);
            Unit unitComp = unit.GetComponent<Unit>();

            if (unitComp != null)
            {
                unitComp.Initialize(Team.Assault, defaultAssaultLoadout, assaultData);
                unitComp.isAI = true;
            }

            // Setup shooter
            Shooter shooter = unit.GetComponent<Shooter>();
            if (shooter != null && unitComp != null)
            {
                unitComp.SetShooter(shooter);
                unitComp.CreateWeapon();
            }
        }

        // Spawn defense units
        for (int i = 0; i < 5; i++)
        {
            GameObject unit = Instantiate(defenseUnitPrefab, defenseSpawnPoint.position, Quaternion.identity);
            Unit unitComp = unit.GetComponent<Unit>();

            if (unitComp != null)
            {
                unitComp.Initialize(Team.Defense, defaultDefenseLoadout, defenseData);
                unitComp.isAI = true;
            }

            // Setup shooter
            Shooter shooter = unit.GetComponent<Shooter>();
            if (shooter != null && unitComp != null)
            {
                unitComp.SetShooter(shooter);
                unitComp.CreateWeapon();
            }
        }
    }
}
