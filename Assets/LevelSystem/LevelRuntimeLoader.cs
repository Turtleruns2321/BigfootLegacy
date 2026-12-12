
using UnityEngine;

public class LevelRuntimeLoader : MonoBehaviour
{
    public LevelGrid grid;

    private void Start()
    {
        string selectedLevel = LevelSession.SelectedLevelName;

        LoadLevel(selectedLevel);
    }

    public void LoadLevel(string levelName)
    {
        TextAsset levelFile = Resources.Load<TextAsset>(
            "Levels/" + levelName
        );

        if (levelFile == null)
        {
            Debug.LogError("Level file not found: " + levelName);
            return;
        }

        LevelSaveData saveData =
            JsonUtility.FromJson<LevelSaveData>(
                levelFile.text
            );

        if (saveData == null)
        {
            Debug.LogError("Could not read level data.");
            return;
        }

        if (grid == null)
        {
            Debug.LogError("LevelGrid is not assigned.");
            return;
        }

        GridObstacle[] currentObjects =
            grid.GetComponentsInChildren<GridObstacle>();

        foreach (GridObstacle obstacle in currentObjects)
        {
            Destroy(obstacle.gameObject);
        }

        foreach (PlacedObjectData objectData in saveData.objects)
        {
            GameObject prefab =
                Resources.Load<GameObject>(
                    objectData.prefabPath
                );

            if (prefab == null)
            {
                Debug.LogError(
                    "Prefab not found: " + objectData.prefabPath
                );

                continue;
            }

            GameObject obj = Instantiate(
                prefab,
                objectData.position,
                Quaternion.Euler(objectData.rotation),
                grid.transform
            );

            GridObstacle obstacle =
                obj.GetComponent<GridObstacle>();

            if (obstacle == null)
            {
                obstacle = obj.AddComponent<GridObstacle>();
            }

            obstacle.grid = grid;
            obstacle.width = objectData.width;
            obstacle.depth = objectData.depth;
        }

        Debug.Log("Loaded level: " + levelName);
    }
}
