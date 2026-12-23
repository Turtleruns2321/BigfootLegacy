
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AngelAI : MonoBehaviour
{
    [Header("Patrol Settings")]
    public float patrolRadius = 10f;
    public float waitTime = 3f;

    private NavMeshAgent agent;
    private Animator animator;

    private Vector3 patrolCenter;
    private float waitTimer;
    private bool isWaiting;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        patrolCenter = transform.position;

        if (animator != null)
        {
            animator.applyRootMotion = false;
        }

        ChooseNewDestination();
    }

    void Update()
    {
        if (!agent.isOnNavMesh)
            return;

        bool isWalking =
            agent.velocity.sqrMagnitude > 0.01f;

        if (animator != null)
        {
            animator.SetBool("IsWalking", isWalking);
        }

        if (agent.pathPending)
            return;

        if (isWaiting)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTime)
            {
                ChooseNewDestination();
            }

            return;
        }

        if (!agent.hasPath ||
            agent.pathStatus != NavMeshPathStatus.PathComplete ||
            agent.remainingDistance <= agent.stoppingDistance)
        {
            isWaiting = true;
            waitTimer = 0f;
            agent.ResetPath();
        }
    }

    void ChooseNewDestination()
    {
        if (!agent.isOnNavMesh)
            return;

        NavMeshPath path = new NavMeshPath();

        for (int i = 0; i < 20; i++)
        {
            Vector2 randomPoint =
                Random.insideUnitCircle * patrolRadius;

            Vector3 randomPosition = patrolCenter +
                new Vector3(randomPoint.x, 0f, randomPoint.y);

            if (NavMesh.SamplePosition(
                randomPosition,
                out NavMeshHit hit,
                1f,
                agent.areaMask))
            {
                if (Vector3.Distance(
                    transform.position, hit.position) < 1f)
                {
                    continue;
                }

                if (agent.CalculatePath(hit.position, path) &&
                    path.status == NavMeshPathStatus.PathComplete)
                {
                    if (agent.SetPath(path))
                    {
                        isWaiting = false;
                        waitTimer = 0f;
                        return;
                    }
                }
            }
        }

        // No reachable destination found. Wait and retry.
        isWaiting = true;
        waitTimer = 0f;
    }
}
