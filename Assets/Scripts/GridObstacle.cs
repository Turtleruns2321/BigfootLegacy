using UnityEngine;


public class GridObstacle : MonoBehaviour
{
    [Header("Grid Settings")]
    public LevelGrid grid;

    public int width = 1;
    public int depth = 1;

    [ContextMenu("Snap And Validate")]
    public void SnapAndValidate()
    {
        if (grid == null)
        {
            Debug.LogWarning("Assign a LevelGrid first.");
            return;
        }

        Vector2Int cell = grid.WorldToGrid(transform.position);

        int rotation = Mathf.RoundToInt(
            transform.eulerAngles.y / 90f
        ) % 4;

        int rotatedWidth = width;
        int rotatedDepth = depth;

        if (rotation == 1 || rotation == 3)
        {
            rotatedWidth = depth;
            rotatedDepth = width;
        }

        if (!grid.IsAreaFree(
            cell.x,
            cell.y,
            rotatedWidth,
            rotatedDepth,
            this))
        {
            Debug.LogWarning(
                "Obstacle cannot be placed here. " +
                "It is outside the grid or overlaps another obstacle."
            );

            return;
        }

        Vector3 snappedPosition =
            grid.GridToWorld(cell.x, cell.y);

        // Preserve model height
        snappedPosition.y = transform.position.y;

        transform.position = snappedPosition;

        Debug.Log("Obstacle snapped successfully.");
    }
}


