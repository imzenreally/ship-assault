using UnityEngine;

/// <summary>
/// Manager for all objectives in the game
/// </summary>
public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance { get; private set; }

    [Header("Zones")]
    public ObjectiveZone bridgeZone;
    public ObjectiveZone engineZone;

    [Header("Game Status")]
    private bool gameEnded = false;
    private int assaultUnitsRemaining = 5;
    private int defenseUnitsRemaining = 5;

    [Header("Win UI")]
    public GameObject winPanel;
    public GameObject losePanel;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateUnitCounts();
    }

    public void OnZoneCaptured(ObjectiveZone zone)
    {
        Debug.Log($"{zone.zoneName} captured by {zone.CurrentOwner}!");

        if (zone.zoneName == "Bridge" && zone.CurrentOwner == Team.Assault)
        {
            CheckWinCondition();
        }
        else if (zone.zoneName == "Engine Room" && zone.CurrentOwner == Team.Assault)
        {
            CheckWinCondition();
        }
    }

    public void OnUnitKilled(Team team)
    {
        if (gameEnded) return;

        if (team == Team.Assault)
        {
            assaultUnitsRemaining--;
        }
        else
        {
            defenseUnitsRemaining--;
        }

        CheckWinCondition();
    }

    private void CheckWinCondition()
    {
        if (gameEnded) return;

        // Assault wins if they control both zones
        if (bridgeZone.CurrentOwner == Team.Assault && engineZone.CurrentOwner == Team.Assault)
        {
            EndGame(true);
            return;
        }

        // Defense wins if they kill all assault units
        if (assaultUnitsRemaining <= 0)
        {
            EndGame(false);
            return;
        }

        // Assault wins if they kill all defense units
        if (defenseUnitsRemaining <= 0)
        {
            EndGame(true);
            return;
        }
    }

    private void EndGame(bool assaultWins)
    {
        gameEnded = true;

        if (assaultWins)
        {
            AudioSystem.Instance.PlaySound(AudioSystem.WIN);
            if (winPanel != null)
            {
                winPanel.SetActive(true);
            }
        }
        else
        {
            AudioSystem.Instance.PlaySound(AudioSystem.LOSE);
            if (losePanel != null)
            {
                losePanel.SetActive(true);
            }
        }

        Debug.Log($"Game Over! Assault Wins: {assaultWins}");
    }

    private void UpdateUnitCounts()
    {
        assaultUnitsRemaining = 0;
        defenseUnitsRemaining = 0;

        foreach (Unit unit in FindObjectsOfType<Unit>())
        {
            if (unit.Team == Team.Assault)
                assaultUnitsRemaining++;
            else
                defenseUnitsRemaining++;
        }
    }

    public void ResetGame()
    {
        gameEnded = false;
        assaultUnitsRemaining = 5;
        defenseUnitsRemaining = 5;

        if (bridgeZone != null) bridgeZone.Reset();
        if (engineZone != null) engineZone.Reset();

        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
    }
}
