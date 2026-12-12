
using UnityEngine;

public class LevelGrid : MonoBehaviour
{
    [Header("Grid Settings")]
    public int width = 30;
    public int depth = 30;
    public float cellSize = 1f;

    [Header("Grid Display")]
    public bool showGrid = true;
    public Color gridColor = Color.green;
    public float gridHeight = 0.1f;

    public Vector3 GridToWorld(int x, int z)
    {
        return transform.position + new Vector3(
            x * cellSize + cellSize / 2f,
            gridHeight,
            z * cellSize + cellSize / 2f
        );
    }

    public Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        Vector3 localPosition = worldPosition - transform.position;

        int x = Mathf.FloorToInt(localPosition.x / cellSize);
        int z = Mathf.FloorToInt(localPosition.z / cellSize);

        return new Vector2Int(x, z);
    }

    public bool IsInsideGrid(int x, int z)
    {
        return x >= 0 && x < width &&
               z >= 0 && z < depth;
    }

    public bool IsAreaFree(
        int x,
        int z,
        int obstacleWidth,
        int obstacleDepth,
        GridObstacle ignoreObstacle = null)
    {
        // Check grid boundaries
        if (x < 0 || z < 0 ||
            x + obstacleWidth > width ||
            z + obstacleDepth > depth)
        {
            return false;
        }

        // Check existing obstacles
        GridObstacle[] obstacles =
            GetComponentsInChildren<GridObstacle>();

        foreach (GridObstacle obstacle in obstacles)
        {
            if (obstacle == ignoreObstacle)
                continue;

            Vector2Int otherCell =
                WorldToGrid(obstacle.transform.position);

            int otherWidth = obstacle.width;
            int otherDepth = obstacle.depth;

            // Swap footprint dimensions for 90/270 degree rotation
            int rotation = Mathf.RoundToInt(
                obstacle.transform.eulerAngles.y / 90f
            ) % 4;

            if (rotation == 1 || rotation == 3)
            {
                int temp = otherWidth;
                otherWidth = otherDepth;
                otherDepth = temp;
            }

            bool overlap =
                x < otherCell.x + otherWidth &&
                x + obstacleWidth > otherCell.x &&
                z < otherCell.y + otherDepth &&
                z + obstacleDepth > otherCell.y;

            if (overlap)
                return false;
        }

        return true;
    }

    private void OnDrawGizmos()
    {
        if (!showGrid)
            return;

        Gizmos.color = gridColor;

        for (int x = 0; x <= width; x++)
        {
            Vector3 start = transform.position +
                new Vector3(x * cellSize, gridHeight, 0);

            Vector3 end = transform.position +
                new Vector3(x * cellSize, gridHeight, depth * cellSize);

            Gizmos.DrawLine(start, end);
        }

        for (int z = 0; z <= depth; z++)
        {
            Vector3 start = transform.position +
                new Vector3(0, gridHeight, z * cellSize);

            Vector3 end = transform.position +
                new Vector3(width * cellSize, gridHeight, z * cellSize);

            Gizmos.DrawLine(start, end);
        }
    }
}
