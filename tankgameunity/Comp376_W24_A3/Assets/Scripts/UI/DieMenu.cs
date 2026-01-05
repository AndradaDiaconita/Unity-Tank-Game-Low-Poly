using UnityEngine;
using UnityEngine.SceneManagement;

public class DieMenu : MonoBehaviour
{

    public GameObject DiePanel; // Reference to the Game Over panel



    private void Start()
    {
        // Ensure the Game Over panel is hidden at the start
        if (DiePanel != null)
        {
            DiePanel.SetActive(false);
        }
    }


    // Display the Game Over panel and pause the game
    public void ShowDiePanel()
    {
        if (DiePanel != null)
        {
            DiePanel.SetActive(true);
            Time.timeScale = 0f; // Pause the game
        }
    }


    // Restart the current game/scene
    public void RestartGame()
    {
        Time.timeScale = 1f; // Resume game time
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reload the current scene
    }


    // Return to the start menu
    public void GoToStartMenu()
    {
        Time.timeScale = 1f; // Resume game time
        SceneManager.LoadScene("StartMenu"); // Load the Start Menu scene
    }

}
