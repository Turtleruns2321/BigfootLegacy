
using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    private bool levelCompleted = false;

    private void OnTriggerEnter(Collider other)
    {
        if (levelCompleted)
            return;

        if (other.CompareTag("Player"))
        {
            levelCompleted = true;

            Debug.Log("LEVEL COMPLETED!");

            // Add your win screen or level progression here
        }
    }
}
