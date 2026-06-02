using UnityEngine;

/// <summary>
/// ScriptableObject used to store
/// grid-based level data.
/// </summary>
[CreateAssetMenu(menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    public int width = 10;
    public int height = 10;

    public TileType[] tiles;

}
