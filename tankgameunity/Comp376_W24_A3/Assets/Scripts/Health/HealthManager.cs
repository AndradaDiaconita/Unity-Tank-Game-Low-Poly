using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{

    private Coroutine flashCoroutine; // Coroutine reference for flashing health bar


    public Image healthBehind; // Health bar fill image
    public Slider slider; // Health bar slider UI





    public void SetHealth(int health)
    {
        // Update the slider value
        slider.value = health;

        // Start flashing the health bar if health is below threshold
        if (health < 40)
        {
            if (flashCoroutine == null)
            {
                flashCoroutine = StartCoroutine(FlashHealthBar());
            }
        }

        else
        {
            // Stop flashing if health is above threshold
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
                flashCoroutine = null;
                healthBehind.enabled = true; // Ensure the fill image is visible
            }
        }
    }



    public void SetMaxHealth(int health)
    {
        // Set maximum value and initial health for the slider
        slider.maxValue = health;
        slider.value = health;
    }





    private IEnumerator FlashHealthBar()
    {
        // Flash the health bar on and off
        while (true)
        {
            healthBehind.enabled = !healthBehind.enabled; // Toggle visibility
            yield return new WaitForSeconds(0.04f); // Delay for flashing effect
        }
    }


}
