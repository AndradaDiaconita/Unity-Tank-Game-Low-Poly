using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TakeDmg : MonoBehaviour
{

    public GameObject DiePanel; // UI panel for when the player dies
    public HealthManager healthmanager; // Reference to manage health UI

    public int currentHealth;
    public int maxHealth = 100;


    private bool isDead = false; // Flag to check if the player is dead


    


    void Start()
    {
        // Initialize health values and hide death panel
        currentHealth = maxHealth;
        healthmanager.SetMaxHealth(maxHealth);

        if (DiePanel != null)
        {
            DiePanel.SetActive(false);
        }
    }



    public void TakeDamage(int damage)
    {
        // Reduce health if above zero
        if (currentHealth > 0)
        {
            currentHealth -= damage;
            healthmanager.SetHealth(currentHealth);
        }

        // Handle game over when health reaches zero
        if (currentHealth <= 0 && !isDead)
        {
            currentHealth = 0;
            DieMethod();
        }
    }



    void DieMethod()
    {
        isDead = true;

        // Show death panel
        if (DiePanel != null)
        {
            DiePanel.SetActive(true);
        }
    }


}
