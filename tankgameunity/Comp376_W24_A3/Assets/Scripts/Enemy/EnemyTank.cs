using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyTank : MonoBehaviour
{

    public Transform playerTransform; // Reference to the player's Transform
    public GameObject cannonBulletPrefab; // The projectile the tank will shoot
    public Transform firePoint; // Point from which the cannon fires


    public float rotationSpeed = 2.1f; // Speed at which the tank rotates to face the player
    public float launchSpeed = 18.0f; // Speed of the projectile when fired
    public float intervalRate = 3.1f; // Time interval between shots
    public float detectionRange = 36.0f; // Range within which the tank detects the player


    public float maxHealth = 100f; // Maximum health of the enemy tank
    private float health;
    public Slider healthManager; // UI element to display health


    private float nextFireTime = 0f; // Timer to control firing rate






    void Start()
    {
        // Initialize health
        health = maxHealth;

        // Set up the health bar
        if (healthManager != null)
        {
            healthManager.maxValue = maxHealth;
            healthManager.value = health;
        }





        // Find the player in the scene
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }



    void Update()
    {
        if (playerTransform == null) return;

        // Calculate the distance to the player
        float distance = Vector3.Distance(transform.position, playerTransform.position);



        // Check if the player is within detection range
        if (distance <= detectionRange)
        {
            // Rotate the tank to face the player
            Vector3 where = (playerTransform.position - transform.position).normalized;
            Quaternion whereRotation = Quaternion.LookRotation(new Vector3(where.x, 0, where.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, whereRotation, Time.deltaTime * rotationSpeed);

            // Fire at the player if it's time to shoot
            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + intervalRate; // Reset the fire timer
            }
        }

        // Check if the tank's health reaches zero
        if (health <= 0)
        {
            DestroyTank();
        }
    }



    void Shoot()
    {
        // Instantiate and shoot a cannonball
        GameObject cannonBullet = Instantiate(cannonBulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = cannonBullet.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.velocity = firePoint.forward * launchSpeed;
        }
    }



    public void TakeDamage(float damage)
    {
        // Reduce health and update the health bar
        health -= damage;
        if (healthManager != null)
        {
            healthManager.value = health;
        }
    }



    // Handle tank destruction
    void DestroyTank()
    {
        // Award points to the player for destroying the tank
        Score score = FindObjectOfType<Score>();
        if (score != null)
        {
            score.AddPoints(20);
        }
        Destroy(gameObject);
    }
}
