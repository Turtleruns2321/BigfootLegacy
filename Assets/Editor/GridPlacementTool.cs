
using UnityEngine;
using UnityEditor;

public class GridPlacementTool : EditorWindow
{
    public LevelGrid grid;
    public GameObject obstaclePrefab;

    public int obstacleWidth = 1;
    public int obstacleDepth = 1;

    private int rotation = 0;
    private bool eraseMode = false;

    private GameObject previewObject;
    private Vector2Int previewCell;
    private bool previewValid;

    [MenuItem("Tools/Level Builder/Grid Placement Tool")]
    public static void OpenWindow()
    {
        GetWindow<GridPlacementTool>("Grid Placement");
    }

    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
        DestroyPreview();
    }

    private void OnGUI()
    {
        GUILayout.Label("Grid Level Builder", EditorStyles.boldLabel);

        grid = (LevelGrid)EditorGUILayout.ObjectField(
            "Grid", grid, typeof(LevelGrid), true);

        obstaclePrefab = (GameObject)EditorGUILayout.ObjectField(
            "Obstacle Prefab", obstaclePrefab, typeof(GameObject), false);

        obstacleWidth = EditorGUILayout.IntField("Width", obstacleWidth);
        obstacleDepth = EditorGUILayout.IntField("Depth", obstacleDepth);

        if (GUILayout.Button("Rotate 90 Degrees"))
            rotation = (rotation + 90) % 360;

        GUILayout.Label("Rotation: " + rotation);

        eraseMode = GUILayout.Toggle(
            eraseMode,
            "Erase Mode",
            "Button");

        if (eraseMode)
            GUILayout.Label("Click an obstacle to delete it.");
        else
            GUILayout.Label("Click a grid cell to place an obstacle.");

        if (GUI.changed)
        {
            UpdatePreview();
            SceneView.RepaintAll();
        }
    }

    private void UpdatePreview()
    {
        DestroyPreview();

        if (obstaclePrefab == null || eraseMode)
            return;

        previewObject = (GameObject)PrefabUtility.InstantiatePrefab(
            obstaclePrefab);

        previewObject.hideFlags = HideFlags.HideAndDontSave;

        foreach (Collider col in previewObject.GetComponentsInChildren<Collider>())
            col.enabled = false;
    }

    private void DestroyPreview()
    {
        if (previewObject != null)
            DestroyImmediate(previewObject);

        previewObject = null;
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (grid == null)
            return;

        Event e = Event.current;

        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

        Plane groundPlane = new Plane(
            Vector3.up,
            grid.transform.position);

        if (!groundPlane.Raycast(ray, out float distance))
            return;

        Vector3 hitPoint = ray.GetPoint(distance);
        Vector2Int cell = grid.WorldToGrid(hitPoint);

        int w = obstacleWidth;
        int d = obstacleDepth;

        if (rotation == 90 || rotation == 270)
        {
            w = obstacleDepth;
            d = obstacleWidth;
        }

        previewValid = grid.IsAreaFree(cell.x, cell.y, w, d);
        previewCell = cell;

        if (!eraseMode && previewObject != null)
        {
            previewObject.transform.position = grid.GridToWorld(cell.x, cell.y);

            // Preserve the prefab's original orientation
            previewObject.transform.rotation =
                obstaclePrefab.transform.rotation *
                Quaternion.Euler(0, rotation, 0);
        }

        if (e.type == EventType.MouseMove ||
            e.type == EventType.MouseDrag)
        {
            sceneView.Repaint();
        }

        if (e.type != EventType.MouseDown || e.button != 0 || e.alt)
            return;

        if (eraseMode)
        {
            GameObject picked = HandleUtility.PickGameObject(
                e.mousePosition, false);

            if (picked != null)
            {
                GridObstacle obstacle =
                    picked.GetComponentInParent<GridObstacle>();

                if (obstacle != null)
                {
                    Undo.DestroyObjectImmediate(obstacle.gameObject);
                    e.Use();
                }
            }

            return;
        }

        if (obstaclePrefab == null || !previewValid)
        {
            Debug.LogWarning("Invalid placement location.");
            e.Use();
            return;
        }

        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(
            obstaclePrefab);

        Undo.RegisterCreatedObjectUndo(obj, "Place Obstacle");

        obj.transform.position = grid.GridToWorld(cell.x, cell.y);

        obj.transform.rotation =
            obstaclePrefab.transform.rotation *
            Quaternion.Euler(0, rotation, 0);

        GridObstacle placedObstacle = obj.GetComponent<GridObstacle>();

        if (placedObstacle == null)
            placedObstacle = Undo.AddComponent<GridObstacle>(obj);

        placedObstacle.grid = grid;
        placedObstacle.width = obstacleWidth;
        placedObstacle.depth = obstacleDepth;

        obj.transform.SetParent(grid.transform, true);

        e.Use();
    }
}
