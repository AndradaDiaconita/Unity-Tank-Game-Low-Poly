using UnityEngine;

public class SaveScoreAtGameEnd : MonoBehaviour
{
    private Score scoreScript; // Reference to the Score script

    void Start()
    {
        // Find and store reference to the Score script in the scene
        scoreScript = FindObjectOfType<Score>();
    }

    // Called when the game is over
    public void OnGameOver()
    {
        // Save the player's score if the Score script is available
        if (scoreScript != null)
        {
            scoreScript.SaveScoreAtGameEnd();
        }
    }
}
