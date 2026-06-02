using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;

public class LevelEditorWindow : EditorWindow
{
    private LevelDataHolder levelData;

    private Vector2 scrollPosition;

    public GameObject conveyorPrefab;
    public GameObject teleporterPrefab;
    public GameObject spawnPrefab;
    public GameObject redGoalPrefab;
    public GameObject yellowGoalPrefab;
    public GameObject purpleGoalPrefab;
    public GameObject freePathPrefab;

    private const int GridWidth = 5;
    private const int GridHeight = 10;
    private const int CellSize = 35;


    private Vector2 levelOrigin = new Vector2(-1.5f, -4f);

    private TileType selectedTool = TileType.Conveyor;

    private TileType[,] grid =
        new TileType[GridWidth, GridHeight];

    [SerializeField]
    private Direction[,] conveyorDirections =
    new Direction[GridWidth, GridHeight];

    [SerializeField]
    private LuggageColor[,] goalColors =
    new LuggageColor[GridWidth, GridHeight];

    private LuggageColor selectedGoalColor =
    LuggageColor.Red;

    [MenuItem("Tools/Conveyor Level Editor")]
    public static void Open()
    {
        GetWindow<LevelEditorWindow>("Level Editor");
    }

    private void OnFocus()
    {
        LoadFromScene();
    }
    private void OnGUI()
    {
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        GUILayout.Space(10);

        Prefab();

        levelOrigin = EditorGUILayout.Vector2Field(
            "Level Origin",
            levelOrigin);

        GUILayout.Space(10);

        GUILayout.Label(
            "Conveyor Level Editor",
            EditorStyles.boldLabel);

        GUILayout.Space(10);

        DrawToolbar();

        EditorGUILayout.LabelField(
             "Current Tool: " + selectedTool);

        if (selectedTool == TileType.Goal)
        {
            EditorGUILayout.Space();

            EditorGUILayout.LabelField(
                "Goal Settings",
                EditorStyles.boldLabel);

            selectedGoalColor =
                (LuggageColor)EditorGUILayout.EnumPopup(
                    "Goal Color",
                    selectedGoalColor);
        }

        GUILayout.Space(10);

        DrawGrid();

        GUILayout.Space(10);

        DrawLegend();

        GUILayout.Space(10);

        if (GUILayout.Button("Clear Grid"))
        {
            ClearGrid();
        }

        if (GUILayout.Button("Generate Level"))
        {
            GenerateLevel();
        }

        EditorGUILayout.EndScrollView();
    }

    private void Prefab()
    {
        EditorGUILayout.Space();

        conveyorPrefab = (GameObject)EditorGUILayout.ObjectField(
            "Conveyor Prefab",
            conveyorPrefab,
            typeof(GameObject),
            false);

        redGoalPrefab = (GameObject)EditorGUILayout.ObjectField(
            "Red Goal Prefab",
            redGoalPrefab,
            typeof(GameObject),
            false);

        yellowGoalPrefab = (GameObject)EditorGUILayout.ObjectField(
            "Yellow Goal Prefab",
            yellowGoalPrefab,
            typeof(GameObject),
            false);

        purpleGoalPrefab = (GameObject)EditorGUILayout.ObjectField(
            "Purple Goal Prefab",
            purpleGoalPrefab,
            typeof(GameObject),
            false);

        teleporterPrefab = (GameObject)EditorGUILayout.ObjectField(
            "Teleporter Prefab",
            teleporterPrefab,
            typeof(GameObject),
            false);

        spawnPrefab = (GameObject)EditorGUILayout.ObjectField(
            "Spawn Prefab",
            spawnPrefab,
            typeof(GameObject),
            false);

        freePathPrefab = (GameObject)EditorGUILayout.ObjectField(
            "Free Path Prefab",
            freePathPrefab,
            typeof(GameObject),
            false);

        EditorGUILayout.Space();
    }
    private void DrawToolbar()
    {
        selectedTool =
            (TileType)GUILayout.Toolbar(
                (int)selectedTool,
                new string[]
                {
                    "Empty",
                    "Conveyor",
                    "Goal",
                    "Teleporter",
                    "Spawn",
                    "Path"
                });
    }

    private void DrawGrid()
    {
        for (int y = GridHeight - 1; y >= 0; y--)
        {
            EditorGUILayout.BeginHorizontal();

            for (int x = 0; x < GridWidth; x++)
            {
                GUI.backgroundColor =
                    GetTileColor(x, y);

                string label = "";

                if (grid[x, y] == TileType.Conveyor)
                {
                    switch (conveyorDirections[x, y])
                    {
                        case Direction.Up:
                            label = "↑";
                            break;

                        case Direction.Right:
                            label = "→";
                            break;

                        case Direction.Down:
                            label = "↓";
                            break;

                        case Direction.Left:
                            label = "←";
                            break;
                    }
                }

                if (GUILayout.Button(
                    label,
                    GUILayout.Width(CellSize),
                    GUILayout.Height(CellSize)))
                {
                    HandleCellClick(x, y);
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        GUI.backgroundColor = Color.white;
    }

    private void HandleCellClick(int x, int y)
    {
        if (selectedTool == TileType.Goal)
        {
            grid[x, y] = TileType.Goal;

            goalColors[x, y] =
                selectedGoalColor;

            SaveToScene();

            Repaint();

            return;
        }

        if (selectedTool == TileType.Conveyor)
        {
            if (grid[x, y] != TileType.Conveyor)
            {
                grid[x, y] = TileType.Conveyor;
                conveyorDirections[x, y] = Direction.Right;
            }
            else
            {
                conveyorDirections[x, y] =
                    (Direction)(((int)conveyorDirections[x, y] + 1) % 4);
            }
        }
        else
        {
            if (grid[x, y] == selectedTool)
            {
                grid[x, y] = TileType.Empty;
            }
            else
            {
                grid[x, y] = selectedTool;
            }
        }

        SaveToScene();

        Repaint();
    }

    private Color GetTileColor(int x, int y)
    {
        TileType tile = grid[x, y];

        if (tile == TileType.Goal)
        {
            switch (goalColors[x, y])
            {
                case LuggageColor.Red:
                    return Color.red;

                case LuggageColor.Yellow:
                    return Color.yellow;

                case LuggageColor.Purple:
                    return new Color(0.6f, 0f, 1f);
            }
        }

        switch (tile)
        {
            case TileType.Conveyor:
                return Color.cyan;

            case TileType.Teleporter:
                return Color.magenta;

            case TileType.Spawn:
                return Color.antiqueWhite;

            case TileType.FreePath:
                return Color.white;

            default:
                return Color.gray;
        }
    }

    private void DrawLegend()
    {
        GUILayout.Label("Legend");

        GUILayout.Label("Gray = Empty");
        GUILayout.Label("Cyan = Conveyor");
        GUILayout.Label("Yellow = Yellow Box");
        GUILayout.Label("Red = Red Box");
        GUILayout.Label("Purple = Purple Box");
        GUILayout.Label("Magenta = Teleporter");
        GUILayout.Label("White = Spawn");
    }

    private void GenerateLevel()
    {
        GameObject levelRoot =
            GameObject.Find("GeneratedLevel");

        if (levelRoot != null)
        {
            DestroyImmediate(levelRoot);
        }

        levelRoot = new GameObject("GeneratedLevel");

        for (int y = 0; y < GridHeight; y++)
        {
            for (int x = 0; x < GridWidth; x++)
            {
                GameObject prefabToSpawn = null;

                switch (grid[x, y])
                {
                    case TileType.Conveyor:
                        prefabToSpawn = conveyorPrefab;
                        break;

                    case TileType.Goal:

                        switch (goalColors[x, y])
                        {
                            case LuggageColor.Red:
                                prefabToSpawn = redGoalPrefab;
                                break;

                            case LuggageColor.Yellow:
                                prefabToSpawn = yellowGoalPrefab;
                                break;

                            case LuggageColor.Purple:
                                prefabToSpawn = purpleGoalPrefab;
                                break;
                        }

                        break;

                    case TileType.Teleporter:
                        prefabToSpawn = teleporterPrefab;
                        break;

                    case TileType.Spawn:
                        prefabToSpawn = spawnPrefab;
                        break;

                    case TileType.FreePath:
                        prefabToSpawn = freePathPrefab;
                        break;
                }

                if (prefabToSpawn == null)
                    continue;

                GameObject obj =
                    (GameObject)PrefabUtility.InstantiatePrefab(
                        prefabToSpawn);

                obj.transform.position =
                    new Vector3(
                    levelOrigin.x + x * 0.75f,
                    levelOrigin.y + y * 0.75f,
                    0);

                obj.transform.SetParent(
                    levelRoot.transform);

                ConveyorTile conveyor =
                    obj.GetComponent<ConveyorTile>();

                if (conveyor != null)
                {
                    conveyor.gridPos =
                        new Vector2Int(x, y);

                    conveyor.direction =
                        conveyorDirections[x, y];

                    conveyor.ApplyRotation();
                }

                GoalTile goal =
                    obj.GetComponent<GoalTile>();

                if (goal != null)
                {
                    goal.gridPos =
                        new Vector2Int(x, y);
                }

                TeleporterTile teleporter =
                    obj.GetComponent<TeleporterTile>();

                if (teleporter != null)
                {
                    teleporter.gridPos =
                        new Vector2Int(x, y);
                }

                FreePathTile path =
                    obj.GetComponent<FreePathTile>();

                if (path != null)
                {
                    path.gridPos = new Vector2Int(x, y);

                    Debug.Log("Level Generated!");
                }

            }
        }
        TeleporterTile[] teleporters =
            levelRoot.GetComponentsInChildren<TeleporterTile>();

        if (teleporters.Length >= 2)
        {
            teleporters[0].linkedTeleporter = teleporters[1];
            teleporters[1].linkedTeleporter = teleporters[0];
        }

        Debug.Log("Level Generated!");
    }

    private void ClearGrid()
    {
        for (int x = 0; x < GridWidth; x++)
        {
            for (int y = 0; y < GridHeight; y++)
            {
                grid[x, y] = TileType.Empty;
            }
        }

        SaveToScene();

        Repaint();
    }
    private void GetLevelData()
    {
        if (levelData == null)
        {
            levelData =
                FindAnyObjectByType<LevelDataHolder>();

            if (levelData == null)
            {
                GameObject go =
                    GameObject.Find("LevelData");

                if (go == null)
                {
                    go = new GameObject("LevelData");
                }

                levelData =
                    go.GetComponent<LevelDataHolder>();

                if (levelData == null)
                {
                    levelData =
                        go.AddComponent<LevelDataHolder>();
                }
            }
        }
    }

    private void SaveToScene()
    {
        GetLevelData();

        int size = GridWidth * GridHeight;

        levelData.tiles = new TileType[size];
        levelData.directions = new Direction[size];
        levelData.goalColors = new LuggageColor[size];

        for (int y = 0; y < GridHeight; y++)
        {
            for (int x = 0; x < GridWidth; x++)
            {
                int index = y * GridWidth + x;

                levelData.tiles[index] =
                    grid[x, y];

                levelData.directions[index] =
                    conveyorDirections[x, y];

                levelData.goalColors[index] =
                    goalColors[x, y];
            }
        }

#if UNITY_EDITOR
        EditorUtility.SetDirty(levelData);
        EditorSceneManager.MarkSceneDirty(
            levelData.gameObject.scene);
        EditorSceneManager.SaveOpenScenes();
#endif
    }

    private void OnEnable()
    {
        try
        {
            LoadFromScene();
        }
        catch
        {
            Debug.Log("No saved level data found.");
        }
    }

    private void LoadFromScene()
    {
        GetLevelData();

        if (levelData.tiles == null)
            return;

        for (int y = 0; y < GridHeight; y++)
        {
            for (int x = 0; x < GridWidth; x++)
            {
                int index = y * GridWidth + x;

                if (index >= levelData.tiles.Length)
                    continue;

                grid[x, y] =
                    levelData.tiles[index];

                conveyorDirections[x, y] =
                    levelData.directions[index];

                goalColors[x, y] =
                    levelData.goalColors[index];

            }
        }
    }


}