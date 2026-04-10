using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HUD for displaying game information
/// </summary>
public class GameHUD : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject assaultTeamPanel;
    public GameObject defenseTeamPanel;
    public GameObject objectiveMarkers;

    [Header("Status Text")]
    public Text assaultCountText;
    public Text defenseCountText;
    public Text objectiveStatusText;

    private ObjectiveManager objectiveManager;

    private void Start()
    {
        objectiveManager = ObjectiveManager.Instance;
    }

    private void Update()
    {
        UpdateUnitCounts();
        UpdateObjectiveStatus();
    }

    private void UpdateUnitCounts()
    {
        int assaultCount = 0;
        int defenseCount = 0;

        foreach (Unit unit in FindObjectsOfType<Unit>())
        {
            if (unit.Team == Team.Assault)
                assaultCount++;
            else
                defenseCount++;
        }

        if (assaultCountText != null)
        {
            assaultCountText.text = $"Assault: {assaultCount}";
        }

        if (defenseCountText != null)
        {
            defenseCountText.text = $"Defense: {defenseCount}";
        }
    }

    private void UpdateObjectiveStatus()
    {
        if (objectiveManager == null || objectiveStatusText == null) return;

        ObjectiveZone bridge = objectiveManager.bridgeZone;
        ObjectiveZone engine = objectiveManager.engineZone;

        if (bridge != null && engine != null)
        {
            string status = $"Bridge: {bridge.CurrentOwner}\nEngine: {engine.CurrentOwner}";
            objectiveStatusText.text = status;
        }
    }

    public void ShowWinMessage(bool assaultWins)
    {
        if (assaultWins)
        {
            objectiveStatusText.text = "ASSAULT VICTORY!\nBridge and Engine captured!";
        }
        else
        {
            objectiveStatusText.text = "DEFENSE VICTORY!\nAll boarders eliminated!";
        }
    }
}
