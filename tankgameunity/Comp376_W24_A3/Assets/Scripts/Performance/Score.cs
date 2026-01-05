using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{

    public TMP_Text scoreText; // Reference to the UI text element displaying the score
    private PlayerPerformanceTracker performanceTracker; // Reference to the player performance tracker


    public int score = 0; // The player's score


    private float survivalInterval = 1f; // Interval for awarding survival points
    private float survivalTimer = 0f;  // Timer to track survival time
    private int survivalPoints = 1; // Points awarded for surviving the interval




    void Start()
    {
        // Find the PlayerPerformanceTracker in the scene
        performanceTracker = FindObjectOfType<PlayerPerformanceTracker>();
    }


    void Update()
    {
        // Increment survival timer
        survivalTimer += Time.deltaTime;

        // Award points for surviving the interval
        if (survivalTimer >= survivalInterval)
        {
            AddPoints(survivalPoints);
            survivalTimer = 0f; // Reset timer
        }

        // Update the displayed score
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }



    // Adds points to the player's score
    public void AddPoints(int points)
    {
        score += points;
    }


    // Saves the player's score at the end of the game
    public void SaveScoreAtGameEnd()
    {
        if (performanceTracker != null)
        {
            performanceTracker.AddScore(score);
        }
    }


}
