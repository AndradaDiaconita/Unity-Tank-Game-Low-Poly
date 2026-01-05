using System.Collections.Generic;
using UnityEngine;

public class GameDifficultyManager : MonoBehaviour
{

    private PlayerPerformanceTracker performanceTracker; // Reference to player performance tracker
    public Randomizer randomizer; // Reference to the Randomizer for adjusting spawn behavior



    void Start()
    {
        // Get player performance tracker instance and determine starting difficulty
        performanceTracker = FindObjectOfType<PlayerPerformanceTracker>();
        DifficultyLevel startingDifficulty = performanceTracker.DetermineStartingDifficulty();

        // Adjust game difficulty based on player performance
        AdjustDifficulty(startingDifficulty);
    }


     
    private void AdjustDifficulty(DifficultyLevel level)
    {
        // Set game parameters based on difficulty level
        switch (level)
        {
            case DifficultyLevel.Easy:
                randomizer.spawnInterval = 30f; // Longer spawn interval
                randomizer.initialNumberOfSpawns = 4; // Fewer spawns
                break;

            case DifficultyLevel.Medium:
                randomizer.spawnInterval = 20f; // Medium spawn interval
                randomizer.initialNumberOfSpawns = 8; // Moderate spawns
                break;

            case DifficultyLevel.Hard:
                randomizer.spawnInterval = 10f; // Shorter spawn interval
                randomizer.initialNumberOfSpawns = 12; // Higher number of spawns
                break;
        }
    }

}
