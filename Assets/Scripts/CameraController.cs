using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    //// Reference to the player GameObject.
    //public GameObject player;

    //// The distance between the camera and the player.
    //private Vector3 offset;

    //// Start is called before the first frame update.
    //void Start()
    //{
    //    // Calculate the initial offset between the camera's position and the player's position.
    //    offset = transform.position - player.transform.position;
    //}

    //// LateUpdate is called once per frame after all Update functions have been completed.
    //void LateUpdate()
    //{
    //    // Maintain the same offset between the camera and player throughout the game.
    //    transform.position = player.transform.position + offset;
    //}



    public Transform target;

    public Vector3 offset = new Vector3(0f, 4f, -6f);

    public float smoothSpeed = 5f;

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.LookAt(target.position + Vector3.up * 1f);
    }
}


