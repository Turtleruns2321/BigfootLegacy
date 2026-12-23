using UnityEngine;
using UnityEngine.UI;

public class PlayerDetectionLife : MonoBehaviour
{
    [Header("Detection Settings")]
    public int maxMarkers = 3;
    public float detectionCooldown = 2f;

    [Header("UI Markers")]
    public Image[] markers;

    [Header("Player Status")]
    [SerializeField]
    private int remainingMarkers;

    private float nextDetectionTime;
    private bool gameOver;

    public bool IsGameOver => gameOver;

    void Start()
    {
        remainingMarkers = maxMarkers;
        gameOver = false;

        UpdateMarkers();
    }

    public void OnSpotted()
    {
        if (gameOver)
            return;

        if (Time.time < nextDetectionTime)
            return;

        nextDetectionTime =
            Time.time + detectionCooldown;

        remainingMarkers--;

        remainingMarkers =
            Mathf.Max(0, remainingMarkers);

        UpdateMarkers();

        Debug.Log("Bigfoot spotted! Markers remaining: "
            + remainingMarkers);

        if (remainingMarkers <= 0)
        {
            GameOver();
        }
    }

    void UpdateMarkers()
    {
        for (int i = 0; i < markers.Length; i++)
        {
            if (markers[i] != null)
            {
                markers[i].enabled =
                    i < remainingMarkers;
            }
        }
    }

    void GameOver()
    {
        gameOver = true;

        Debug.Log("GAME OVER: Bigfoot has been spotted!");

        Time.timeScale = 0f;
    }
}
