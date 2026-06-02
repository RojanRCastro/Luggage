using UnityEngine;

public enum Direction
{
    Up,
    Right,
    Down,
    Left
}

/// <summary>
/// Conveyor tile that controls luggage direction.
/// Clicking rotates the conveyor.
/// </summary>
public class ConveyorTile : MonoBehaviour
{
    public Direction direction;
    public Vector2Int gridPos;

    private void OnMouseDown()
    {
        RotateConveyor();
    }

    private void OnValidate()
    {
        ApplyRotation();
    }

    private void RotateConveyor()
    {
        direction = (Direction)(((int)direction + 1) % 4);
        ApplyRotation();
    }

    public void ApplyRotation()
    {
        float rotation = direction switch
        {
            Direction.Right => 0f,
            Direction.Down => -90f,
            Direction.Left => 180f,
            Direction.Up => 90f,
            _ => 0f
        };

        transform.rotation =
            Quaternion.Euler(0f, 0f, rotation);
    }

    public Vector2Int GetDirectionVector()
    {
        return direction switch
        {
            Direction.Up => Vector2Int.up,
            Direction.Right => Vector2Int.right,
            Direction.Down => Vector2Int.down,
            Direction.Left => Vector2Int.left,
            _ => Vector2Int.zero
        };
    }

    public ConveyorTile GetNextTile()
    {
        return GridManager.Instance.GetTile(
            gridPos + GetDirectionVector());
    }
}