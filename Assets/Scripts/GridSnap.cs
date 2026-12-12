using UnityEngine;

public class GridSnap : MonoBehaviour
{
    public LevelGrid grid;

    [ContextMenu("Snap To Grid")]
    public void SnapToGrid()
    {
        if (grid == null)
        {
            Debug.LogWarning("Please assign a LevelGrid first.");
            return;
        }

        Vector2Int cell = grid.WorldToGrid(transform.position);

        Vector3 snappedPosition = grid.GridToWorld(
            cell.x,
            cell.y
        );

        // Snap horizontally while preserving object height
        snappedPosition.y = transform.position.y;

        transform.position = snappedPosition;

        Debug.Log("Object snapped to grid cell: " + cell);
    }
}
