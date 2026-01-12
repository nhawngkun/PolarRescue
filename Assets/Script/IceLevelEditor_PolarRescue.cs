using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteInEditMode]
public class IceLevelEditor_PolarRescue : MonoBehaviour
{
    [Header("=== EDIT MODE ===")]
    public EditMode currentMode = EditMode.Floor;

    [Header("=== WALL MODE ===")]
    public WallAxis wallAxis = WallAxis.Vertical;

    public bool enableEditing = true;

    private IceGridManager_PolarRescue gridManager;
    private Vector2Int hoveredCell = new Vector2Int(-999, -999);
    private Vector3 lastHitPoint;

    public enum EditMode { Floor, Wall, Erase }
    public enum WallAxis { Horizontal, Vertical }

#if UNITY_EDITOR
    void OnEnable() { gridManager = GetComponent<IceGridManager_PolarRescue>(); SceneView.duringSceneGui += OnSceneGUI; }
    void OnDisable() { SceneView.duringSceneGui -= OnSceneGUI; }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (gridManager == null || !enableEditing) return;

        Event e = Event.current;
        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
        Plane plane = new Plane(Vector3.up, gridManager.transform.position);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 worldPos = ray.GetPoint(distance);
            lastHitPoint = worldPos;
            hoveredCell = gridManager.WorldToGrid(worldPos);

            if (e.type == EventType.MouseDown && e.button == 0 && e.shift)
            {
                HandleMouseClick();
                e.Use();
            }
        }
        sceneView.Repaint();
    }

    private void HandleMouseClick()
    {
        if (!gridManager.IsInBounds(hoveredCell)) return;

        switch (currentMode)
        {
            case EditMode.Floor:
                if (gridManager.HasFloor(hoveredCell)) gridManager.RemoveFloorTile(hoveredCell);
                else gridManager.AddFloorTile(hoveredCell);
                EditorUtility.SetDirty(gridManager);
                break;

            case EditMode.Wall:
                HandleSmartWallPlacement();
                EditorUtility.SetDirty(gridManager);
                break;

            case EditMode.Erase:
                gridManager.RemoveFloorTile(hoveredCell);
                gridManager.ClearWallsAt(hoveredCell);
                EditorUtility.SetDirty(gridManager);
                break;
        }
    }

    private void HandleSmartWallPlacement()
    {
        Vector3 center = gridManager.GridToWorld(hoveredCell);
        Vector3 diff = lastHitPoint - center;
        if (wallAxis == WallAxis.Horizontal)
        {
            if (diff.z > 0) gridManager.ToggleTopWall(hoveredCell);
            else gridManager.ToggleBottomWall(hoveredCell);
        }
        else
        {
            if (diff.x > 0) gridManager.ToggleRightWall(hoveredCell);
            else gridManager.ToggleLeftWall(hoveredCell);
        }
    }

    public void ClearMap()
    {
        if (gridManager == null) gridManager = GetComponent<IceGridManager_PolarRescue>();
        Undo.RecordObject(gridManager, "Clear Map");
        gridManager.ClearMap();
        Debug.Log("🗑️ Đã xóa Map!");
    }
#endif

    private void OnDrawGizmos()
    {
        if (gridManager == null || !enableEditing) return;
        if (hoveredCell.x != -999 && gridManager.IsInBounds(hoveredCell))
        {
            Gizmos.color = Color.yellow;
            Vector3 center = gridManager.GridToWorld(hoveredCell);
            if (currentMode == EditMode.Wall)
            {
                float half = gridManager.cellSize / 2f;
                Vector3 diff = lastHitPoint - center;
                Vector3 pos = center;
                if (wallAxis == WallAxis.Horizontal)
                {
                    pos += new Vector3(0, 0.3f, (diff.z > 0) ? half : -half);
                    Gizmos.DrawCube(pos, new Vector3(gridManager.cellSize, 0.6f, 0.15f));
                }
                else
                {
                    pos += new Vector3((diff.x > 0) ? half : -half, 0.3f, 0);
                    Gizmos.DrawCube(pos, new Vector3(0.15f, 0.6f, gridManager.cellSize));
                }
            }
            else Gizmos.DrawWireCube(center, new Vector3(gridManager.cellSize, 0.1f, gridManager.cellSize));
        }
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(IceLevelEditor_PolarRescue))]
public class IceLevelEditorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        IceLevelEditor_PolarRescue script = (IceLevelEditor_PolarRescue)target;
        GUILayout.Space(20);
        GUI.backgroundColor = new Color(1f, 0.5f, 0.5f);
        if (GUILayout.Button("🗑️ DELETE MAP", GUILayout.Height(40)))
        {
            if (EditorUtility.DisplayDialog("Xóa Map?", "Xóa toàn bộ Sàn và Tường?", "Xóa", "Hủy")) script.ClearMap();
        }
        GUI.backgroundColor = Color.white;
    }
}
#endif