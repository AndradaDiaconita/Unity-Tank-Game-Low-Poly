using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cannon : MonoBehaviour
{

    public Shake shake; // Reference to the Shake script for screen shake effect
    public GameObject cannonPrefab; // Prefab for the cannon shell


    public float launchAngle = 60.0f; // Launch angle of the cannon
    public float range = 11.0f; // Horizontal range for projectile
    public float cooldownDuration = 3f; // Cooldown time between cannon shots
    public float visualSpeedMultiplier = 1.0f; // Multiplier for visual speed of the projectile


    private float nextFireTime = 0f; // Timer to manage cooldowns




    void Update()
    {
        // Fire cannon when space key is pressed and cooldown is over
        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            FireCannon();
            nextFireTime = Time.time + cooldownDuration; // Set next fire time

            // Notify UI of cannon usage
            WeaponUIManager uiManager = FindObjectOfType<WeaponUIManager>();
            if (uiManager != null)
            {
                uiManager.UseCannon();
            }
        }
    }



    void FireCannon()
    {
        // Calculate initial spawn position for the cannon shell
        Vector3 spawnPosition = transform.position + transform.forward * 1.5f;
        GameObject newCannonShell = Instantiate(cannonPrefab, spawnPosition, Quaternion.identity);
        Rigidbody rb = newCannonShell.GetComponent<Rigidbody>();

        // Calculate and set launch velocity
        Vector3 launchVelocity = LaunchVelocity();
        rb.velocity = launchVelocity * visualSpeedMultiplier;

        // Trigger screen shake effect
        if (shake != null)
        {
            StartCoroutine(shake.Shake1(0.2f, 0.1f));
        }
    }



    Vector3 LaunchVelocity()
    {
        // Convert launch angle to radians
        float radianAngle = Mathf.Deg2Rad * launchAngle;

        // Calculate initial speed for the projectile to reach the specified range
        float gravity = Mathf.Abs(Physics.gravity.y);
        float initialSpeed = Mathf.Sqrt((range * gravity) / Mathf.Sin(2 * radianAngle));

        // Decompose speed into horizontal and vertical components
        float vx = initialSpeed * Mathf.Cos(radianAngle);
        float vy = initialSpeed * Mathf.Sin(radianAngle);

        // Return velocity vector relative to the cannon's forward direction
        Vector3 forward = transform.forward.normalized;
        Vector3 launchVelocity = new Vector3(forward.x * vx, vy, forward.z * vx);

        return launchVelocity;
    }

}
