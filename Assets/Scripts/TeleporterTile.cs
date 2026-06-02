using UnityEngine;

/// <summary>
/// Teleports luggage to linked teleporter.
/// </summary>
public class TeleporterTile : MonoBehaviour
{
    public Vector2Int gridPos;
    public TeleporterTile linkedTeleporter;

    private static readonly Vector2Int[] Directions =
    {
        Vector2Int.up,
        Vector2Int.right,
        Vector2Int.down,
        Vector2Int.left
    };

    private void Start()
    {
        GridManager.Instance.RegisterTeleporter(this);
    }

    public ConveyorTile GetExitConveyor()
    {
        foreach (Vector2Int dir in Directions)
        {
            ConveyorTile conveyor =
                GridManager.Instance.GetTile(gridPos + dir);

            if (conveyor != null)
                return conveyor;
        }

        return null;
    }
}