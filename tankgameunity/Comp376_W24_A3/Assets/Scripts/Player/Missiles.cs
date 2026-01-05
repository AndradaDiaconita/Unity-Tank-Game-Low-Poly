using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Missiles : MonoBehaviour
{


    public Shake shake; // Reference to the Shake script for screen shaking
    public GameObject missilePrefab; // Prefab of the missile to be fired


    public float launchAngle = 25.0f; // Angle at which missiles are launched
    public float range = 18.0f; // Range the missiles travel


    public float cooldownDuration = 2f; // Cooldown time between missile bursts
    public float visualSpeedMultiplier = 1.0f; // Multiplier for missile visual speed


    public int missilesPerBurst = 4; // Number of missiles fired per burst
    public float burstInterval = 0.1f; // Time interval between each missile in a burst


    private bool isFiring = false; // Flag to track if a burst is in progress
    private float nextFireTime = 0f; // Time when the next burst can be fired



    void Update()
    {
        // Check for mouse button press to fire and ensure cooldown has passed
        if (Input.GetMouseButton(1) && Time.time >= nextFireTime && !isFiring)
        {
            StartCoroutine(FireMissileBurst()); // Start missile burst
            nextFireTime = Time.time + cooldownDuration; // Set next allowed fire time

            // Notify UI about missile usage
            WeaponUIManager uiManager = FindObjectOfType<WeaponUIManager>();
            if (uiManager != null)
            {
                uiManager.UseMissile();
            }
        }
    }



    IEnumerator FireMissileBurst()
    {
        isFiring = true;

        // Trigger screen shake effect when firing
        if (shake != null)
        {
            shake.StopShake(); // Reset any ongoing shake
            StartCoroutine(shake.Shake1(0.1f, 0.1f)); // Start new shake
        }

        // Fire missiles one by one with a delay
        for (int i = 0; i < missilesPerBurst; i++)
        {
            FireSingleMissile();
            yield return new WaitForSeconds(burstInterval); // Wait before firing next
        }

        isFiring = false;
    }



    void FireSingleMissile()
    {
        // Determine the spawn position for the missile
        Vector3 spawnPosition = transform.position + transform.forward * 1.5f;
        GameObject newMissile = Instantiate(missilePrefab, spawnPosition, Quaternion.identity);
        Rigidbody rb = newMissile.GetComponent<Rigidbody>();

        // Calculate and apply launch velocity
        Vector3 launchVelocity = LaunchVelocity();
        rb.velocity = launchVelocity * visualSpeedMultiplier;

        // Optional additional screen shake when firing a missile
        if (shake != null)
        {
            StartCoroutine(shake.Shake1(0.5f, 0.1f));
        }
    }






    Vector3 LaunchVelocity()
    {
        // Convert launch angle to radians for calculations
        float radianAngle = Mathf.Deg2Rad * launchAngle;

        // Calculate initial speed required to reach the desired range
        float gravity = Mathf.Abs(Physics.gravity.y);
        float initialSpeed = Mathf.Sqrt((range * gravity) / Mathf.Sin(2 * radianAngle));

        // Calculate horizontal (vx) and vertical (vy) velocity components
        float vx = initialSpeed * Mathf.Cos(radianAngle);
        float vy = initialSpeed * Mathf.Sin(radianAngle);

        // Create a velocity vector relative to the forward direction of the object
        Vector3 forward = transform.forward.normalized;
        Vector3 launchVelocity = new Vector3(forward.x * vx, vy, forward.z * vx);

        return launchVelocity;
    }


}
