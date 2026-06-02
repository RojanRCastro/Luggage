using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stores and provides access
/// to all grid objects.
/// </summary>
public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    private readonly Dictionary<Vector2Int, ConveyorTile> conveyors =
        new();

    private readonly Dictionary<Vector2Int, GoalTile> goals =
        new();

    private readonly Dictionary<Vector2Int, TeleporterTile> teleporters =
        new();

    private readonly Dictionary<Vector2Int, FreePathTile> freePaths =
        new();

    private void Awake()
    {
        Instance = this;

        RegisterConveyors();
        RegisterGoals();
        RegisterFreePaths();
    }

    private void RegisterConveyors()
    {
        foreach (ConveyorTile conveyor in FindObjectsByType<ConveyorTile>())
        {
            if (conveyors.ContainsKey(conveyor.gridPos))
            {
                Debug.LogError(
                    $"Duplicate Conveyor Position: {conveyor.gridPos}");
            }

            conveyors[conveyor.gridPos] = conveyor;
        }
    }

    private void RegisterGoals()
    {
        foreach (GoalTile goal in FindObjectsByType<GoalTile>())
        {
            goals[goal.gridPos] = goal;
        }
    }

    private void RegisterFreePaths()
    {
        foreach (FreePathTile path in FindObjectsByType<FreePathTile>())
        {
            freePaths[path.gridPos] = path;
        }
    }

    public ConveyorTile GetTile(Vector2Int pos)
    {
        conveyors.TryGetValue(pos, out ConveyorTile tile);
        return tile;
    }

    public GoalTile GetGoal(Vector2Int pos)
    {
        goals.TryGetValue(pos, out GoalTile goal);
        return goal;
    }

    public TeleporterTile GetTeleporter(Vector2Int pos)
    {
        teleporters.TryGetValue(pos, out TeleporterTile teleporter);
        return teleporter;
    }

    public FreePathTile GetFreePath(Vector2Int pos)
    {
        freePaths.TryGetValue(pos, out FreePathTile path);
        return path;
    }

    public void RegisterTeleporter(TeleporterTile teleporter)
    {
        teleporters[teleporter.gridPos] = teleporter;
    }

    public void RegisterFreePath(FreePathTile path)
    {
        freePaths[path.gridPos] = path;
    }
}