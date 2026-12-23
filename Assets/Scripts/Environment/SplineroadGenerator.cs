
using UnityEngine;
using UnityEngine.Splines;

[ExecuteAlways]
[RequireComponent(typeof(SplineContainer))]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class SplineRoadGenerator : MonoBehaviour
{
    [Header("Road Settings")]
    [Min(0.1f)]
    public float roadWidth = 2f;

    [Range(2, 200)]
    public int resolution = 50;

    public float heightOffset = 0.02f;

    private SplineContainer splineContainer;
    private MeshFilter meshFilter;
    private Mesh roadMesh;

    private void OnEnable()
    {
        splineContainer = GetComponent<SplineContainer>();
        meshFilter = GetComponent<MeshFilter>();

        Spline.Changed += OnSplineChanged;

        GenerateRoad();
    }

    private void OnDisable()
    {
        Spline.Changed -= OnSplineChanged;

        if (roadMesh != null)
        {
            if (Application.isPlaying)
                Destroy(roadMesh);
            else
                DestroyImmediate(roadMesh);
        }
    }

    private void OnValidate()
    {
        splineContainer = GetComponent<SplineContainer>();
        meshFilter = GetComponent<MeshFilter>();

        GenerateRoad();
    }

    private void OnSplineChanged(
        Spline spline,
        int knotIndex,
        SplineModification modification)
    {
        if (splineContainer != null &&
            spline == splineContainer.Spline)
        {
            GenerateRoad();
        }
    }

    [ContextMenu("Generate Road")]
    public void GenerateRoad()
    {
        if (splineContainer == null || meshFilter == null)
            return;

        Spline spline = splineContainer.Spline;

        if (spline.Count < 2)
        {
            if (roadMesh != null)
                roadMesh.Clear();

            return;
        }

        Vector3[] vertices =
            new Vector3[(resolution + 1) * 2];

        Vector2[] uvs =
            new Vector2[vertices.Length];

        int[] triangles =
            new int[resolution * 6];

        for (int i = 0; i <= resolution; i++)
        {
            float t = (float)i / resolution;

            Vector3 position =
                (Vector3)spline.EvaluatePosition(t);

            Vector3 tangent =
                (Vector3)spline.EvaluateTangent(t);

            tangent.y = 0f;

            Vector3 right = Vector3.Cross(
                Vector3.up,
                tangent.normalized
            );

            position.y += heightOffset;

            int index = i * 2;

            vertices[index] =
                position - right * roadWidth / 2f;

            vertices[index + 1] =
                position + right * roadWidth / 2f;

            uvs[index] = new Vector2(0f, t);
            uvs[index + 1] = new Vector2(1f, t);

            if (i < resolution)
            {
                int tri = i * 6;

                triangles[tri] = index;
                triangles[tri + 1] = index + 2;
                triangles[tri + 2] = index + 1;

                triangles[tri + 3] = index + 1;
                triangles[tri + 4] = index + 2;
                triangles[tri + 5] = index + 3;
            }
        }

        if (roadMesh == null)
        {
            roadMesh = new Mesh();
            roadMesh.name = "Generated Dirt Road";
        }

        roadMesh.Clear();
        roadMesh.vertices = vertices;
        roadMesh.triangles = triangles;
        roadMesh.uv = uvs;

        roadMesh.RecalculateNormals();
        roadMesh.RecalculateBounds();

        meshFilter.sharedMesh = roadMesh;
    }
}
