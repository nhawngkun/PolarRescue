using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[ExecuteInEditMode]
public class IceGridManager_PolarRescue : MonoBehaviour
{
    public static IceGridManager_PolarRescue Instance { get; private set; }

    [Header("=== CẤU HÌNH GRID ===")]
    [Range(2, 20)] public int width = 5;
    [Range(2, 20)] public int height = 5;
    public float cellSize = 1f;

    [Header("=== PREFABS ===")]
    public GameObject tilePrefab;
    public GameObject wallPrefab;

    [Header("=== DATA MAP ===")]
    [SerializeField] private List<Vector2Int> floorTilesList = new List<Vector2Int>();
    [SerializeField] private List<CellWalls> cellWallsList = new List<CellWalls>();

    [Header("=== HIỂN THỊ ===")]
    public bool showGrid = true;
    public Color gridColor = Color.cyan;

    // Data Structures
    private HashSet<Vector2Int> floorTiles = new HashSet<Vector2Int>();
    private Dictionary<Vector2Int, CellWalls> cellWalls = new Dictionary<Vector2Int, CellWalls>();

    // Maps tra cứu nhanh
    private Dictionary<Vector2Int, IceGoal_PolarRescue> goalMap = new Dictionary<Vector2Int, IceGoal_PolarRescue>();
    private Dictionary<Vector2Int, IceSpringItem_PolarRescue> springMap = new Dictionary<Vector2Int, IceSpringItem_PolarRescue>();

    private List<IcePlayerController_PolarRescue> players = new List<IcePlayerController_PolarRescue>();
    private List<IceGoal_PolarRescue> goals = new List<IceGoal_PolarRescue>();
    private int activePlayerIndex = 0;
    private Transform floorHolder;
    private Transform wallHolder;

    [System.Serializable]
    public class CellWalls { public Vector2Int cell; public bool topWall, bottomWall, leftWall, rightWall; }

    void Awake()
    {
        Instance = this;
        SyncListToDict();
    }

    void Start()
    {
        if (Application.isPlaying) RefreshGameElements();
    }

    void Update()
    {
        if (Application.isPlaying && Input.GetKeyDown(KeyCode.B)) SwitchPlayer();
    }

    public void RefreshGameElements()
    {
        // 1. Tìm Players
        players = FindObjectsOfType<IcePlayerController_PolarRescue>().OrderBy(p => p.name).ToList();
        if (players.Count > 0)
        {
            activePlayerIndex = 0;
            UpdateActivePlayerState();
        }

        // 2. Map Goal
        goals = FindObjectsOfType<IceGoal_PolarRescue>().ToList();
        goalMap.Clear();
        foreach (var g in goals)
        {
            Vector2Int pos = WorldToGrid(g.transform.position);
            if (!goalMap.ContainsKey(pos)) goalMap.Add(pos, g);
        }

        // 3. Map Spring
        springMap.Clear();
        var springs = FindObjectsOfType<IceSpringItem_PolarRescue>();
        foreach (var s in springs)
        {
            Vector2Int pos = WorldToGrid(s.transform.position);
            s.transform.position = GridToWorld(pos);
            if (!springMap.ContainsKey(pos)) springMap.Add(pos, s);
        }
    }

    public void RegisterSpring(IceSpringItem_PolarRescue item)
    {
        Vector2Int pos = WorldToGrid(item.transform.position);
        if (!springMap.ContainsKey(pos)) springMap.Add(pos, item);
    }

    public IceSpringItem_PolarRescue GetSpringAt(Vector2Int pos)
    {
        if (springMap.ContainsKey(pos) && springMap[pos].gameObject.activeSelf) return springMap[pos];
        return null;
    }

    // === LOGIC CHUYỂN LƯỢT ===
    public void SwitchPlayer()
    {
        if (players.Count == 0) return;

        int checkIndex = activePlayerIndex;
        bool foundValidPlayer = false;

        for (int i = 0; i < players.Count; i++)
        {
            checkIndex = (checkIndex + 1) % players.Count;
            IcePlayerController_PolarRescue p = players[checkIndex];

            if (p.gameObject.activeSelf && !p.hasExitedSafely)
            {
                activePlayerIndex = checkIndex;
                foundValidPlayer = true;
                break;
            }
        }

        if (foundValidPlayer)
        {
            UpdateActivePlayerState();
        }
        else
        {
            if (activePlayerIndex < players.Count) players[activePlayerIndex].SetControlActive(false);
        }
    }

    private void UpdateActivePlayerState()
    {
        for (int i = 0; i < players.Count; i++)
        {
            bool isSelected = (i == activePlayerIndex);
            if (players[i].hasExitedSafely)
                players[i].SetControlActive(false);
            else
                players[i].SetControlActive(isSelected);
        }
    }

    // === HELPERS & CHECK WIN ===
    public bool IsGoalAt(Vector2Int pos) => goalMap.ContainsKey(pos);
    public IceGoal_PolarRescue GetGoalAt(Vector2Int pos) => goalMap.ContainsKey(pos) ? goalMap[pos] : null;

    // === ✅ CẬP NHẬT: THÔNG BÁO WIN CHO LEVEL MANAGER ===
    public void CheckWinCondition()
    {
        if (players.Count == 0) return;

        int[] goalCount = new int[4];
        foreach (var g in goals)
        {
            goalCount[(int)g.goalType]++;
        }

        bool allRequiredPlayersFinished = true;
        int requiredPlayersCount = 0;

        foreach (var p in players)
        {
            if (p.playerType == PlayerType.Type4)
            {
                requiredPlayersCount++;
                if (!p.hasExitedSafely) allRequiredPlayersFinished = false;
                continue;
            }

            if (!p.gameObject.activeSelf) continue;

            int typeIndex = (int)p.playerType;
            if (goalCount[typeIndex] > 0)
            {
                requiredPlayersCount++;
                IceGoal_PolarRescue currentGoal = GetGoalAt(p.gridPos);

                if (currentGoal == null || currentGoal.goalType != p.playerType)
                {
                    allRequiredPlayersFinished = false;
                }
                else
                {
                    goalCount[typeIndex]--;
                }
            }
        }

        if (requiredPlayersCount > 0 && allRequiredPlayersFinished)
        {
            Debug.Log("<color=green>🏆 VICTORY! TẤT CẢ ĐÃ HOÀN THÀNH!</color>");
            SoundManager_PolarRescue.Instance.PlayVFXSound(0);



            // ✅ THÔNG BÁO CHO LEVEL MANAGER
            if (LevelManager_PolarRescue.Instance != null)
            {
                LevelManager_PolarRescue.Instance.OnLevelWin();
            }
        }
    }

    // === ✅ MỚI: HÀM GỌI KHI PLAYER DIE ===
    public void OnPlayerDied()
    {
        Debug.Log("<color=red>💀 Player died! Game will reset...</color>");

        if (LevelManager_PolarRescue.Instance != null)
        {
            LevelManager_PolarRescue.Instance.OnPlayerDied();
        }
    }

    // === MAP GENERATION (GIỮ NGUYÊN) ===
    private void SyncListToDict()
    {
        floorTiles = new HashSet<Vector2Int>(floorTilesList);
        cellWalls.Clear();
        foreach (var w in cellWallsList) if (!cellWalls.ContainsKey(w.cell)) cellWalls.Add(w.cell, w);
    }
    private void SyncDictToList()
    {
        floorTilesList = new List<Vector2Int>(floorTiles);
        cellWallsList = new List<CellWalls>(cellWalls.Values);
    }
    public bool HasFloor(Vector2Int pos) => floorTiles.Contains(pos);
    public bool IsInBounds(Vector2Int pos) => pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height;
    public void AddFloorTile(Vector2Int pos) { if (!floorTiles.Contains(pos)) { floorTiles.Add(pos); SyncDictToList(); GenerateVisuals(); } }
    public void RemoveFloorTile(Vector2Int pos) { if (floorTiles.Contains(pos)) { floorTiles.Remove(pos); SyncDictToList(); GenerateVisuals(); } }
    public void ClearWallsAt(Vector2Int pos) { if (cellWalls.ContainsKey(pos)) { cellWalls.Remove(pos); SyncDictToList(); GenerateVisuals(); } }
    public void ClearMap() { floorTiles.Clear(); cellWalls.Clear(); SyncDictToList(); GenerateVisuals(); }
    private CellWalls GetOrCreateWalls(Vector2Int pos) { if (!cellWalls.ContainsKey(pos)) cellWalls.Add(pos, new CellWalls { cell = pos }); return cellWalls[pos]; }
    public void ToggleTopWall(Vector2Int pos) { var w = GetOrCreateWalls(pos); w.topWall = !w.topWall; SyncDictToList(); GenerateVisuals(); }
    public void ToggleBottomWall(Vector2Int pos) { var w = GetOrCreateWalls(pos); w.bottomWall = !w.bottomWall; SyncDictToList(); GenerateVisuals(); }
    public void ToggleLeftWall(Vector2Int pos) { var w = GetOrCreateWalls(pos); w.leftWall = !w.leftWall; SyncDictToList(); GenerateVisuals(); }
    public void ToggleRightWall(Vector2Int pos) { var w = GetOrCreateWalls(pos); w.rightWall = !w.rightWall; SyncDictToList(); GenerateVisuals(); }

    public bool HasWallBetween(Vector2Int fromPos, Vector2Int toPos)
    {
        Vector2Int dir = toPos - fromPos;
        CellWalls fromW = cellWalls.ContainsKey(fromPos) ? cellWalls[fromPos] : new CellWalls();
        CellWalls toW = cellWalls.ContainsKey(toPos) ? cellWalls[toPos] : new CellWalls();
        if (dir.x > 0) return fromW.rightWall || toW.leftWall;
        if (dir.x < 0) return fromW.leftWall || toW.rightWall;
        if (dir.y > 0) return fromW.topWall || toW.bottomWall;
        if (dir.y < 0) return fromW.bottomWall || toW.topWall;
        return false;
    }
    public Vector3 GridToWorld(Vector2Int gridPos) => transform.position + new Vector3(gridPos.x * cellSize, 0, gridPos.y * cellSize);
    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        Vector3 local = worldPos - transform.position;
        return new Vector2Int(Mathf.RoundToInt(local.x / cellSize), Mathf.RoundToInt(local.z / cellSize));
    }
    public void GenerateVisuals()
    {
        if (floorHolder) DestroyImmediate(floorHolder.gameObject);
        if (wallHolder) DestroyImmediate(wallHolder.gameObject);
        floorHolder = new GameObject("FloorHolder").transform; floorHolder.SetParent(transform); floorHolder.localPosition = Vector3.zero;
        wallHolder = new GameObject("WallHolder").transform; wallHolder.SetParent(transform); wallHolder.localPosition = Vector3.zero;
        foreach (var pos in floorTiles) if (tilePrefab) { var obj = Instantiate(tilePrefab, GridToWorld(pos), Quaternion.identity, floorHolder); obj.transform.localScale = new Vector3(cellSize, 1, cellSize); }
        foreach (var kvp in cellWalls)
        {
            CellWalls w = kvp.Value;
            Vector3 c = GridToWorld(w.cell); float h = cellSize / 2f;
            if (w.topWall) SpawnWall(c + new Vector3(0, 0, h), 0);
            if (w.bottomWall) SpawnWall(c + new Vector3(0, 0, -h), 0);
            if (w.leftWall) SpawnWall(c + new Vector3(-h, 0, 0), 90);
            if (w.rightWall) SpawnWall(c + new Vector3(h, 0, 0), 90);
        }
    }
    void SpawnWall(Vector3 pos, float yRot) { if (wallPrefab) Instantiate(wallPrefab, pos, Quaternion.Euler(0, yRot, 0), wallHolder); }
    private void OnDrawGizmos()
    {
        if (!showGrid) return;
        Gizmos.color = gridColor;
        for (int x = 0; x < width; x++) for (int y = 0; y < height; y++) Gizmos.DrawWireCube(GridToWorld(new Vector2Int(x, y)), new Vector3(cellSize, 0.1f, cellSize));
        Gizmos.color = Color.white;
        Vector3 center = transform.position + new Vector3((width - 1) * cellSize / 2f, 0, (height - 1) * cellSize / 2f);
        Gizmos.DrawWireCube(center, new Vector3(width * cellSize, 0.1f, height * cellSize));
    }
}