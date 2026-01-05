using UnityEngine;

public class CannonEnemy : MonoBehaviour
{

    private int currentDamageBoost = 0; // Tracks any applied damage boosts
    public int baseDamage = 3; // Base damage dealt by the enemy cannon



    public bool IsBoosted { get; set; } = false; // Flag to indicate if the cannon is boosted
    public int TotalDamage => baseDamage + currentDamageBoost; // Total damage calculation



    private void OnCollisionEnter(Collision collision)
    {
        // Check if the colliding object has a TakeDmg component (e.g., the player)
        TakeDmg playerHealth = collision.gameObject.GetComponent<TakeDmg>();
        if (playerHealth != null)
        {
            // Deal damage to the player
            playerHealth.TakeDamage(TotalDamage);
        }

        // Destroy this object if it collides with the player
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }

        // Destroy this object if it collides with the ground
        if (collision.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }

    // Method to apply a damage boost
    public void ApplyDamageBoost(int amount)
    {
        currentDamageBoost += amount;
    }
}
