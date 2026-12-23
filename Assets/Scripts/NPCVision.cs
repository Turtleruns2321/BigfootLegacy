
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class NPCVision : MonoBehaviour
{
    [Header("Vision Settings")]
    public float viewDistance = 5f;

    [Range(1f, 180f)]
    public float viewAngle = 45f;

    [Range(3, 120)]
    public int segments = 50;

    public float groundOffset = 0.03f;

    [Header("Detection Settings")]
    public MainPlayerMovement player;
    public LayerMask obstacleMask;
    public float eyeHeight = 0.5f;
    public float playerTargetHeight = 0.5f;

    [Header("Vision Colors")]
    public Color normalColor =
        new Color(1f, 0.86f, 0f, 0.3f);

    public Color detectedColor =
        new Color(1f, 0f, 0f, 0.4f);

    [Header("Detection Status")]
    [SerializeField]
    private bool playerDetected;

    public bool PlayerDetected => playerDetected;

    private Mesh visionMesh;
    private Material visionMaterial;

    private PlayerDetectionLife playerLife;
    private bool wasPlayerDetected;

    void Start()
    {
        visionMesh = new Mesh();
        visionMesh.name = "NPC Vision Cone";

        GetComponent<MeshFilter>().mesh = visionMesh;

        visionMaterial =
            GetComponent<MeshRenderer>().material;

        if (player == null)
        {
            player = FindAnyObjectByType<MainPlayerMovement>();
        }

        if (player != null)
        {
            playerLife = player.GetComponent<PlayerDetectionLife>();
        }

        GenerateVisionCone();
    }

    void Update()
    {
        DetectPlayer();

        // Remove one marker when Bigfoot is newly spotted.
        if (playerDetected && !wasPlayerDetected)
        {
            if (playerLife != null)
            {
                playerLife.OnSpotted();
            }
        }

        // Remember the current detection state.
        wasPlayerDetected = playerDetected;

        // Update the vision cone color.
        visionMaterial.SetColor(
            "_BaseColor",
            playerDetected ? detectedColor : normalColor
        );
    }

    void DetectPlayer()
    {
        playerDetected = false;

        // Do not detect a missing or hidden player
        if (player == null || player.IsHidden)
            return;

        Vector3 directionToPlayer =
            player.transform.position -
            transform.parent.position;

        // Check horizontal distance
        directionToPlayer.y = 0f;

        if (directionToPlayer.magnitude > viewDistance)
            return;

        // Check vision angle
        float angle = Vector3.Angle(
            transform.forward,
            directionToPlayer
        );

        if (angle > viewAngle / 2f)
            return;

        // Check for obstacles
        Vector3 eyePosition =
            transform.parent.position +
            Vector3.up * eyeHeight;

        Vector3 targetPosition =
            player.transform.position +
            Vector3.up * playerTargetHeight;

        if (Physics.Linecast(
            eyePosition,
            targetPosition,
            obstacleMask,
            QueryTriggerInteraction.Ignore))
        {
            return;
        }

        playerDetected = true;
    }

    void GenerateVisionCone()
    {
        Vector3[] vertices =
            new Vector3[segments + 2];

        int[] triangles =
            new int[segments * 3];

        Vector3 origin = transform.parent.position
            + Vector3.up * groundOffset;

        vertices[0] =
            transform.InverseTransformPoint(origin);

        float angleStep = viewAngle / segments;
        float startAngle = -viewAngle / 2f;

        for (int i = 0; i <= segments; i++)
        {
            float angle = startAngle + angleStep * i;

            Vector3 direction =
                Quaternion.AngleAxis(angle, Vector3.up)
                * transform.forward;

            Vector3 worldPoint =
                origin + direction * viewDistance;

            vertices[i + 1] =
                transform.InverseTransformPoint(worldPoint);
        }

        for (int i = 0; i < segments; i++)
        {
            int index = i * 3;

            triangles[index] = 0;
            triangles[index + 1] = i + 1;
            triangles[index + 2] = i + 2;
        }

        visionMesh.Clear();
        visionMesh.vertices = vertices;
        visionMesh.triangles = triangles;

        visionMesh.RecalculateNormals();
        visionMesh.RecalculateBounds();
    }

    void OnDestroy()
    {
        if (visionMesh != null)
            Destroy(visionMesh);

        if (visionMaterial != null)
            Destroy(visionMaterial);
    }
}
