using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TowerBehavior : MonoBehaviour
{
    public float timeBetweenBoosts = 1.0f; // Interval at which the tower applies damage boosts
    public float effectRadius = 16.0f; // Radius of the tower's boost effect
    public float damageBoost = 2.0f; // Damage multiplier for boosting nearby entities

    private float currentHealth;
    public float maxHealth = 150f; // Maximum health of the tower
    public Slider healthManager; // UI slider for displaying health

    private float followingBoost = 0f; // Timer for applying boosts



    void Start()
    {
        // Initialize tower's health
        currentHealth = maxHealth;

        // Set up the health UI slider
        if (healthManager != null)
        {
            healthManager.maxValue = maxHealth;
            healthManager.value = currentHealth;
        }
    }

    void Update()
    {
        // Apply damage boost periodically
        if (Time.time >= followingBoost)
        {
            ApplyDamageBoost();
            followingBoost = Time.time + timeBetweenBoosts;
        }

        // Destroy tower if health reaches zero
        if (currentHealth <= 0)
        {
            DestroyTower();
        }
    }

    void ApplyDamageBoost()
    {
        // Find all colliders within the effect radius
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, effectRadius);
        foreach (Collider col in hitColliders)
        {
            // Boost damage for nearby Tank Traps
            TankTrap tankTrap = col.GetComponent<TankTrap>();
            if (tankTrap != null && !tankTrap.IsBoosted)
            {
                tankTrap.ApplyDamageBoost((int)(tankTrap.baseDamage * (damageBoost - 1)));
                tankTrap.IsBoosted = true;
            }

            // Boost damage for nearby Cannon Enemies
            CannonEnemy cannonEnemy = col.GetComponent<CannonEnemy>();
            if (cannonEnemy != null && !cannonEnemy.IsBoosted)
            {
                cannonEnemy.ApplyDamageBoost((int)(cannonEnemy.baseDamage * (damageBoost - 1)));
                cannonEnemy.IsBoosted = true;
            }

            // Boost damage for nearby Mortars
            Mortar mortar = col.GetComponent<Mortar>();
            if (mortar != null && !mortar.IsBoosted)
            {
                mortar.ApplyDamageBoost((int)(mortar.baseDamage * (damageBoost - 1)));
                mortar.IsBoosted = true;
            }
        }
    }

    // Reduce tower's health when taking damage
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        // Update the health UI slider
        if (healthManager != null)
        {
            healthManager.value = currentHealth;
        }
    }

    void DestroyTower()
    {
        // Award points when the tower is destroyed
        Score score = FindObjectOfType<Score>();
        if (score != null)
        {
            score.AddPoints(5);
        }

        
        Destroy(gameObject);
    }

    // Visualize the effect radius in the Scene view
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, effectRadius);
    }
}
