using System.Collections.Generic;
using UnityEngine;


public enum DifficultyLevel
{
    Easy,
    Medium,
    Hard
}


public class PlayerPerformanceTracker : MonoBehaviour
{

    private const int MaxHistoryCount = 5; // Maximum number of recent scores to track
    private List<int> recentHighScores = new List<int>(); // List to store recent high scores



    void Start()
    {
        LoadPlayerData(); // Load saved scores on start
        DontDestroyOnLoad(this.gameObject); // Persist this object between scenes
    }



    public void AddScore(int score)
    {
        // Add the new score and maintain the max history count
        if (recentHighScores.Count >= MaxHistoryCount)
        {
            recentHighScores.RemoveAt(0); // Remove oldest score if at capacity
        }
        recentHighScores.Add(score);

        SavePlayerData(); // Save updated scores
    }



    private void LoadPlayerData()
    {
        recentHighScores.Clear(); // Clear the list before loading
        for (int i = 0; i < MaxHistoryCount; i++)
        {
            if (PlayerPrefs.HasKey($"Score{i}"))
            {
                recentHighScores.Add(PlayerPrefs.GetInt($"Score{i}")); // Load saved scores
            }
        }
    }


    private void SavePlayerData()
    {
        for (int i = 0; i < recentHighScores.Count; i++)
        {
            PlayerPrefs.SetInt($"Score{i}", recentHighScores[i]); // Save each score
        }
        PlayerPrefs.Save(); // Commit changes to persistent storage
    }



    public DifficultyLevel DetermineStartingDifficulty()
    {
        if (recentHighScores.Count == 0) return DifficultyLevel.Easy; // Default difficulty if no scores

        // Calculate average score from recent scores
        int averageScore = 0;
        int scoreSum = 0;
        for (int i = 0; i < recentHighScores.Count; i++)
        {
            scoreSum += recentHighScores[i];
        }
        averageScore = scoreSum / recentHighScores.Count;

        // Determine difficulty based on average score
        if (averageScore >= 300)
        {
            return DifficultyLevel.Hard;
        }
        else if (averageScore >= 150)
        {
            return DifficultyLevel.Medium;
        }
        else
        {
            return DifficultyLevel.Easy;
        }
    }

}
