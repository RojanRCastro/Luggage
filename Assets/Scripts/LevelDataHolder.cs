using UnityEngine;

/// <summary>
/// Stores editor data so the custom
/// level editor can save and reload levels.
/// </summary>
public class LevelDataHolder : MonoBehaviour
{
    public TileType[] tiles;
    public Direction[] directions;
    public LuggageColor[] goalColors;

    public int width = 5;
    public int height = 10;

}
