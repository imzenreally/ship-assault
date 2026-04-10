using UnityEngine;

/// <summary>
/// Data class for unit stats
/// </summary>
[System.Serializable]
public class UnitData
{
    public string unitName;
    public Color teamColor;
    public float maxHealth = 100f;
    public float moveSpeed = 5f;
    public float radius = 0.5f;
    public GameObject visualPrefab;
}
