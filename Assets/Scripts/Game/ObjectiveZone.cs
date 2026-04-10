using UnityEngine;

/// <summary>
/// Objective zone that can be captured
/// </summary>
public class ObjectiveZone : MonoBehaviour
{
    [Header("Zone Settings")]
    public string zoneName;
    public float captureTime = 10f; // Seconds to capture
    public float radius = 3f;

    [Header("Capture Progress")]
    private float captureProgress = 0f;
    public float CaptureProgress { get { return captureProgress; } }
    private Team currentOwner = Team.Defense; // Start with defense owning the zone

    [Header("Visuals")]
    public GameObject captureBar;
    private SpriteRenderer renderer;

    public Team CurrentOwner { get { return currentOwner; } }

    protected virtual void Awake()
    {
        renderer = GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            UpdateVisuals();
        }
    }

    private void Update()
    {
        CheckUnitsInZone();
    }

    private void CheckUnitsInZone()
    {
        float nearestAssaultDist = Mathf.Infinity;
        float nearestDefenseDist = Mathf.Infinity;

        // Find nearest unit from each team
        foreach (Unit unit in FindObjectsOfType<Unit>())
        {
            float dist = Vector2.Distance(transform.position, unit.transform.position);
            if (dist < radius)
            {
                if (unit.Team == Team.Assault)
                {
                    if (dist < nearestAssaultDist)
                        nearestAssaultDist = dist;
                }
                else if (unit.Team == Team.Defense)
                {
                    if (dist < nearestDefenseDist)
                        nearestDefenseDist = dist;
                }
            }
        }

        // Capture logic
        if (currentOwner == Team.Defense && nearestAssaultDist < radius)
        {
            // Assault is near, progress toward capturing
            captureProgress += Time.deltaTime / captureTime;
            if (captureProgress >= 1f)
            {
                currentOwner = Team.Assault;
                captureProgress = 1f;
                AudioSystem.Instance.PlaySound(AudioSystem.CAPTURE);
                ObjectiveManager.Instance.OnZoneCaptured(this);
            }
        }
        else if (currentOwner == Team.Assault && nearestDefenseDist < radius)
        {
            // Defense is near, progress toward reclaiming
            captureProgress -= Time.deltaTime / captureTime;
            if (captureProgress <= 0f)
            {
                currentOwner = Team.Defense;
                captureProgress = 0f;
            }
        }

        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (renderer != null)
        {
            Color color = currentOwner == Team.Assault ? new Color(1f, 0.4f, 0.4f, 0.5f) : new Color(0.4f, 0.4f, 1f, 0.5f);
            renderer.color = color;
        }

        // Update capture bar
        if (captureBar != null)
        {
            RectTransform rect = captureBar.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.localScale = new Vector3(captureProgress, 1f, 1f);
            }
        }
    }

    public void Reset()
    {
        captureProgress = 0f;
        currentOwner = Team.Defense;
        UpdateVisuals();
    }
}
