using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{

    // Method to start the game by loading the "Assignment3" scene
    public void StartGame()
    {
        SceneManager.LoadScene("Assignment3");
    }


    // Method to quit the game application
    public void QuitGame()
    {
#if UNITY_EDITOR
        // Stop playing the game in the Unity Editor
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // Quit the application
        Application.Quit();
#endif
    }

}
