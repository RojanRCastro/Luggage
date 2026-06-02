using UnityEngine;

/// <summary>
/// Destination tile for luggage.
/// Color must match the luggage.
/// </summary>
public class GoalTile : MonoBehaviour
{
    public Vector2Int gridPos;
    public LuggageColor goalColor;
}