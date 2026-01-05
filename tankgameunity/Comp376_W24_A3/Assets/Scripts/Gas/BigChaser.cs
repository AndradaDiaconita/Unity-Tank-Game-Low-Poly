using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BigChaser : MonoBehaviour
{

    public Transform playerTransform; // The target player to chase
    private TakeDmg playerHealth; // Reference to the player's health script


    public float initialSpeed = 1f; // Initial speed of the chaser
    public float speedGrowingRate = 0.1f; // Rate at which speed increases over time
    private float speed; // Tracks the current speed
    public float speedTheMost = 4.0f; // Maximum speed limit


    public float damageRadius = 10.0f; // Radius within which the chaser deals damage
    public float damageInterval = 0.6f; // Time interval between damage ticks
    private float damageTimer = 0f; // Timer to track damage intervals




    void Start()
    {
        // Initialize speed and get reference to the player's health script
        speed = initialSpeed;
        playerHealth = playerTransform.GetComponent<TakeDmg>();
    }



    void Update()
    {
        // Move the chaser towards the player
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;

        // Gradually increase speed up to the maximum speed
        speed = Mathf.Min(speed + speedGrowingRate * Time.deltaTime, speedTheMost);

        // Check if the player is within the damage radius
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        if (distanceToPlayer <= damageRadius)
        {
            // Apply damage if the timer has reached zero
            if (damageTimer <= 0f)
            {
                playerHealth.TakeDamage(1); // Deal 1 point of damage
                damageTimer = damageInterval; // Reset the damage timer
            }
        }


        // Decrease the damage timer
        if (damageTimer > 0f)
        {
            damageTimer -= Time.deltaTime;
        }

    }
}
