using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Main game manager that coordinates game flow
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    public enum GameState
    {
        Menu,
        Loading,
        Playing,
        GameOver
    }

    public GameState currentState = GameState.Menu;

    [Header("Setup")]
    public Transform assaultSpawnPoint;
    public Transform defenseSpawnPoint;
    public GameObject assaultUnitPrefab;
    public GameObject defenseUnitPrefab;

    [Header("Loadouts - Assault")]
    public string[] assaultLoadouts = new string[5];

    [Header("Loadouts - Defense")]
    public string[] defenseLoadouts = new string[5];

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    private void Start()
    {
        // Set default loadouts if empty
        if (assaultLoadouts.Length == 0)
        {
            SetDefaultAssaultLoadouts();
        }
        if (defenseLoadouts.Length == 0)
        {
            SetDefaultDefenseLoadouts();
        }
    }

    private void SetDefaultAssaultLoadouts()
    {
        assaultLoadouts = new string[] { "M14", "M500", "M9", "Water Cannon", "M14" };
    }

    private void SetDefaultDefenseLoadouts()
    {
        defenseLoadouts = new string[] { "M14", "M9", "Water Cannon", "M500", "M9" };
    }

    public void StartGame()
    {
        currentState = GameState.Playing;
        StartCoroutine(SpawnUnits());
    }

    private IEnumerator SpawnUnits()
    {
        yield return null;

        // Spawn assault units
        for (int i = 0; i < 5; i++)
        {
            WeaponData weapon = GetWeaponConfig(assaultLoadouts[i]);
            SpawnSingleUnit(assaultUnitPrefab, Team.Assault, weapon, assaultSpawnPoint);
            yield return new WaitForSeconds(0.1f);
        }

        // Spawn defense units
        for (int i = 0; i < 5; i++)
        {
            WeaponData weapon = GetWeaponConfig(defenseLoadouts[i]);
            SpawnSingleUnit(defenseUnitPrefab, Team.Defense, weapon, defenseSpawnPoint);
            yield return new WaitForSeconds(0.1f);
        }

        currentState = GameState.Playing;
    }

    private void SpawnSingleUnit(GameObject prefab, Team team, WeaponData weaponData, Transform spawnPoint)
    {
        GameObject unit = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        Unit unitComponent = unit.GetComponent<Unit>();

        if (unitComponent != null)
        {
            UnitData unitData = new UnitData
            {
                unitName = team == Team.Assault ? "AssaultUnit" : "DefenseUnit",
                teamColor = team == Team.Assault ? new Color(1f, 0.4f, 0.4f) : new Color(0.4f, 0.4f, 1f),
                maxHealth = 100f,
                moveSpeed = team == Team.Assault ? 5f : 4.5f,
                radius = 0.5f
            };

            unitComponent.Initialize(team, weaponData, unitData);
            unitComponent.isAI = true;

            // Setup shooter and weapon
            Shooter shooter = unit.GetComponent<Shooter>();
            if (shooter != null && unitComponent != null)
            {
                unitComponent.SetShooter(shooter);
                unitComponent.CreateWeapon();
            }
        }
    }

    private WeaponData GetWeaponConfig(string weaponName)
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

    public void EndGame(bool assaultWins)
    {
        currentState = GameState.GameOver;
        Debug.Log($"Game Over! Assault Wins: {assaultWins}");

        if (assaultWins)
        {
            AudioSystem.Instance.PlaySound(AudioSystem.WIN);
        }
        else
        {
            AudioSystem.Instance.PlaySound(AudioSystem.LOSE);
        }
    }

    public void ResetGame()
    {
        currentState = GameState.Menu;

        // Remove all units
        foreach (Unit unit in FindObjectsOfType<Unit>())
        {
            Destroy(unit.gameObject);
        }

        // Reset objectives
        ObjectiveManager objManager = FindObjectOfType<ObjectiveManager>();
        if (objManager != null)
        {
            objManager.ResetGame();
        }

        Debug.Log("Game reset!");
    }
}
