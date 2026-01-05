using UnityEngine;
using TMPro;

public class TimeElapsed : MonoBehaviour
{

    public TMP_Text timeElapsedText; // UI Text to display elapsed time

    private float elapsedTime = 0f; // Tracks the elapsed time



    void Update()
    {
        // Increment elapsed time by the time since last frame
        elapsedTime += Time.deltaTime;

        // Convert elapsed time to minutes and seconds format
        int minutes = Mathf.FloorToInt(elapsedTime / 60F);
        int seconds = Mathf.FloorToInt(elapsedTime % 60F);

        // Update the UI text to display the formatted time
        timeElapsedText.text = $"Time Elapsed: {minutes:00}:{seconds:00}";
    }

}
