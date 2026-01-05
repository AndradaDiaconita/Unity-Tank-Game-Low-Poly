using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{

    public GameObject pauseMenuPanel; // UI panel for pause menu
    public GameObject crosshair; // Crosshair UI element
    public Shake shake; // Reference to shake effect for stopping if paused


    private bool isPaused = false; // Keeps track of whether the game is paused



    void Update()
    {
        // Toggle pause state when the Escape key is pressed
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }


    public void TogglePause()
    {
        // Resume or pause the game based on current state
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }


    public void PauseGame()
    {
        // Stop any shake effects if present
        if (shake != null)
        {
            shake.StopShake();
        }
        // Hide crosshair and show pause menu panel
        crosshair.SetActive(false);
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f; // Pause game time
        isPaused = true;
    }


    public void ResumeGame()
    {
        // Hide pause menu and show crosshair
        pauseMenuPanel.SetActive(false);
        crosshair.SetActive(true);
        Time.timeScale = 1f; // Resume game time
        isPaused = false;
    }


    public void RestartGame()
    {
        Time.timeScale = 1f; // Ensure game time resumes
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reload the current scene
    }


    public void GoToStartMenu()
    {
        Time.timeScale = 1f; // Ensure game time resumes
        SceneManager.LoadScene("StartMenu"); // Load the main menu scene
    }


    public bool IsPaused()
    {
        return isPaused;
    }

}
