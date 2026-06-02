using UnityEngine;

/// <summary>
/// Simple path tile that allows luggage
/// to move between conveyors.
/// </summary>
public class FreePathTile : MonoBehaviour
{
    public Vector2Int gridPos;

    private void Start()
    {
        GridManager.Instance.RegisterFreePath(this);
    }
}