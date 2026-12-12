
using System.IO;
using UnityEditor;
using UnityEngine;

public class LevelSaveLoadWindow : EditorWindow
{
    private LevelGrid grid;
    private string levelName = "Level_1";

    [MenuItem("Tools/Level Builder/Save and Load")]
    public static void OpenWindow()
    {
        GetWindow<LevelSaveLoadWindow>("Level Save/Load");
    }

    private void OnGUI()
    {
        GUILayout.Label("Level Save / Load", EditorStyles.boldLabel);

        grid = (LevelGrid)EditorGUILayout.ObjectField(
            "Level Grid",
            grid,
            typeof(LevelGrid),
            true
        );

        levelName = EditorGUILayout.TextField(
            "Level Name",
            levelName
        );

        GUILayout.Space(10);

        if (grid == null)
        {
            EditorGUILayout.HelpBox(
                "Drag your LevelGrid object into the field above.",
                MessageType.Info
            );

            return;
        }

        if (GUILayout.Button("Save Level"))
        {
            SaveLevel();
        }

        if (GUILayout.Button("Load Level"))
        {
            LoadLevel();
        }
    }

    private string GetSavePath()
    {
        string folder = Path.Combine(
            Application.dataPath,
            "Resources/Levels"
        );

        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        return Path.Combine(folder, levelName + ".json");
    }

    private void SaveLevel()
    {
        LevelSaveData saveData = new LevelSaveData();

        saveData.levelName = levelName;

        GridObstacle[] obstacles =
            grid.GetComponentsInChildren<GridObstacle>();

        foreach (GridObstacle obstacle in obstacles)
        {
            string assetPath = AssetDatabase.GetAssetPath(
                  PrefabUtility.GetCorrespondingObjectFromSource(
                   obstacle.gameObject
                   )
                   );

            string prefabPath = "";

            if (assetPath.StartsWith("Assets/Resources/"))
            {
                prefabPath = assetPath.Substring(
                    "Assets/Resources/".Length
                );

                prefabPath = Path.ChangeExtension(
                    prefabPath,
                    null
                );
            }

            if (string.IsNullOrEmpty(prefabPath))
            {
                Debug.LogWarning(
                    obstacle.name + " is not connected to a prefab. Skipping."
                );

                continue;
            }

            PlacedObjectData objectData = new PlacedObjectData();

            objectData.prefabPath = prefabPath;
            objectData.position = obstacle.transform.position;
            objectData.rotation = obstacle.transform.eulerAngles;
            objectData.width = obstacle.width;
            objectData.depth = obstacle.depth;

            saveData.objects.Add(objectData);
        }

        string json = JsonUtility.ToJson(saveData, true);

        File.WriteAllText(GetSavePath(), json);

        AssetDatabase.Refresh();

        Debug.Log("Level saved: " + GetSavePath());
    }

    private void LoadLevel()
    {
        string path = GetSavePath();

        if (!File.Exists(path))
        {
            Debug.LogWarning("Level save file not found: " + path);
            return;
        }

        if (!EditorUtility.DisplayDialog(
            "Load Level",
            "This will remove the current GridObstacle objects and load the saved level.",
            "Load",
            "Cancel"))
        {
            return;
        }

        string json = File.ReadAllText(path);

        LevelSaveData saveData =
            JsonUtility.FromJson<LevelSaveData>(json);

        GridObstacle[] currentObjects =
            grid.GetComponentsInChildren<GridObstacle>();

        foreach (GridObstacle obstacle in currentObjects)
        {
            Undo.DestroyObjectImmediate(obstacle.gameObject);
        }

        foreach (PlacedObjectData objectData in saveData.objects)
        {

            GameObject prefab =
                AssetDatabase.LoadAssetAtPath<GameObject>(
                    "Assets/Resources/" +
                    objectData.prefabPath +
                    ".prefab"
                );


            if (prefab == null)
            {
                Debug.LogWarning(
                    "Could not find prefab: " + objectData.prefabPath
                );

                continue;
            }

            GameObject obj =
                (GameObject)PrefabUtility.InstantiatePrefab(prefab);

            Undo.RegisterCreatedObjectUndo(
                obj,
                "Load Level Object"
            );

            obj.transform.SetParent(grid.transform);

            obj.transform.position = objectData.position;
            obj.transform.eulerAngles = objectData.rotation;

            GridObstacle obstacle =
                obj.GetComponent<GridObstacle>();

            if (obstacle == null)
            {
                obstacle = Undo.AddComponent<GridObstacle>(obj);
            }

            obstacle.grid = grid;
            obstacle.width = objectData.width;
            obstacle.depth = objectData.depth;
        }

        Debug.Log("Level loaded: " + levelName);
    }
}
