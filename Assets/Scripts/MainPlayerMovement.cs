
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(CharacterController))]
public class MainPlayerMovement : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float rotationSpeed = 10f;
    public float gravity = -9.81f;

    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;

    private bool isHiding;
    private bool isPerformingAction;

    // Hiding system
    private bool movementReleased;

    private HashSet<Collider> hidingZones =
        new HashSet<Collider>();

    // Accessible by NPCs later
    public bool IsHidden => isHiding;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        HandleActions();
        HandleMovement();
    }

    void HandleActions()
    {
        AnimatorStateInfo state =
            animator.GetCurrentAnimatorStateInfo(0);

        if (isPerformingAction)
        {
            if (state.IsName("Idle_9") &&
                !animator.IsInTransition(0))
            {
                isPerformingAction = false;
            }
            else
            {
                return;
            }
        }

        // Prevent special actions while hiding
        if (isHiding)
            return;

        // Only perform special actions from idle
        if (!state.IsName("Idle_9") ||
            animator.IsInTransition(0))
            return;

        // Victory dance
        if (Input.GetKeyDown(KeyCode.F))
        {
            animator.SetTrigger("Dance");
            isPerformingAction = true;
        }

        // Wave
        else if (Input.GetKeyDown(KeyCode.E))
        {
            animator.SetTrigger("Wave");
            isPerformingAction = true;
        }
    }

    void HandleMovement()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move = new Vector3(x, 0f, z);
        move = Vector3.ClampMagnitude(move, 1f);

        bool movementRequested = move.magnitude > 0.1f;

        // Handle automatic hiding
        if (isHiding)
        {
            // Wait until the player releases movement
            if (!movementRequested)
            {
                movementReleased = true;
            }

            // A new movement input exits hiding
            if (movementReleased && movementRequested)
            {
                StopHiding();
            }
            else
            {
                move = Vector3.zero;
            }
        }

        // Prevent movement during special actions
        if (isPerformingAction)
        {
            move = Vector3.zero;
        }

        bool moving = move.magnitude > 0.1f;

        animator.SetBool("IsWalking", moving);

        // Rotate toward movement direction
        if (moving)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(move);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Keep Bigfoot grounded
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move(
            (move * moveSpeed + velocity) * Time.deltaTime
        );
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("HidingZone"))
            return;

        bool enteringNewArea = hidingZones.Count == 0;

        hidingZones.Add(other);

        if (enteringNewArea)
        {
            StartHiding();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("HidingZone"))
            return;

        hidingZones.Remove(other);

        if (hidingZones.Count == 0)
        {
            StopHiding();
        }
    }

    void StartHiding()
    {
        isHiding = true;
        movementReleased = false;

        animator.SetBool("IsWalking", false);
        animator.SetBool("IsHiding", true);

        Debug.Log("Bigfoot is hiding!");
    }

    void StopHiding()
    {
        isHiding = false;
        movementReleased = false;

        animator.SetBool("IsHiding", false);

        Debug.Log("Bigfoot stopped hiding!");
    }
}
