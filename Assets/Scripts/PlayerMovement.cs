using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float turnSpeed = 120f; // Degrees per second to turn left/right
    private Vector3 moveDir;
    private Rigidbody rb;
    private float moveInput;
    private float turnInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        float x = 0f, z = 0f;
        if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) x -= 1f;
        if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) x += 1f;

        //if (viewMode == ViewMode.TopDown)
        //{
        if (kb.upArrowKey.isPressed || kb.wKey.isPressed) z += 1f;
        if (kb.downArrowKey.isPressed || kb.sKey.isPressed) z -= 1f;
        //}
        moveDir = new Vector3(x, 0f, z).normalized;
        //if (Keyboard.current == null) return;

        //moveInput = 0f;
        //turnInput = 0f;

        //// Forward (W / Up Arrow) and Reverse (S / Down Arrow)
        //if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveInput += 1f;
        //if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveInput -= 1f;

        //// Turn Left (A / Left Arrow) and Turn Right (D / Right Arrow)
        //if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveInput -= 1f;
        //if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveInput += 1f;
        ////if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) turnInput -= 1f;
        ////if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) turnInput += 1f;
    }

    void FixedUpdate()
    {
        Vector3 v = moveDir * moveSpeed;
        v.y = rb.linearVelocity.y;


        rb.linearVelocity = v;

        //if (rb != null)
        //{
        //    // 1. Rotate the player left or right
        //    Quaternion turnRotation = Quaternion.Euler(0f, turnInput * turnSpeed * Time.fixedDeltaTime, 0f);
        //    rb.MoveRotation(rb.rotation * turnRotation);

        //    // 2. Move forward or backward relative to where the player is facing
        //    Vector3 movement = transform.forward * moveInput * moveSpeed * Time.fixedDeltaTime;
        //    rb.MovePosition(rb.position + movement);
        //}
        //else
        //{
        //    transform.Rotate(0f, turnInput * turnSpeed * Time.deltaTime, 0f);
        //    transform.Translate(Vector3.forward * moveInput * moveSpeed * Time.deltaTime);
        //}
    }
}



