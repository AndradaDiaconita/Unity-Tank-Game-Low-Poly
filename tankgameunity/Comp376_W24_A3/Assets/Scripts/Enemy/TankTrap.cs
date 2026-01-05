using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankTrap : MonoBehaviour
{
    private int initialDamageBoost = 0; // Tracks additional damage boost applied
    public float damageCooldown = 1.0f; // Cooldown time before damage can be dealt again
    public int baseDamage = 10; // Base amount of damage dealt to the player



    private bool giveDamage = true; // Flag to determine if damage can be dealt
    public bool IsBoosted { get; set; } = false; // Indicates if the trap is boosted




    private void OnCollisionEnter(Collision collision)
    {
        // Check if the trap can deal damage
        if (giveDamage)
        {
            // Attempt to find the player's health component
            TakeDmg playerHealth = collision.gameObject.GetComponent<TakeDmg>();

            if (playerHealth != null)
            {
                // Calculate total damage and apply it to the player
                int totalDamage = baseDamage + initialDamageBoost;
                playerHealth.TakeDamage(totalDamage);

                // Start cooldown before next possible damage
                StartCoroutine(DamageCooldownRoutine());
            }
        }
    }

    private IEnumerator DamageCooldownRoutine()
    {
        giveDamage = false; // Temporarily prevent damage
        yield return new WaitForSeconds(damageCooldown); 
        giveDamage = true; // Allow damage again
    }







    // Method to apply a damage boost
    public void ApplyDamageBoost(int amount)
    {
        initialDamageBoost += amount;
    }
}
