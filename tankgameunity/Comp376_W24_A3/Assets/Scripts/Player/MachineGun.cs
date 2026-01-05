using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MachineGun : MonoBehaviour
{

    public GameObject bulletPrefab; // Prefab for the bullets to be fired
    public Slider machinegunHeat; // UI element for showing heat level


    public float fireRate = 0.1f; // Time between each shot
    public float bulletSpeed = 34.0f; // Speed at which bullets travel
    public float range = 30.0f; // Maximum distance bullets travel before falling


    private float currentHeat = 0f; // Current heat level
    public float heatingPerShoot = 2f; // Heat generated per shot
    public float cooldownRate = 5f; // Rate at which the gun cools down
    public float maxHeat = 100f; // Maximum heat level before overheating


    public bool isMaxheated = false; // Flag to track overheating state


    public float nextFireTime = 0f; // Time before next shot can be fired



    void Update()
    {
        // Cool down if not firing
        if (currentHeat > 0 && !Input.GetMouseButton(0))
        {
            currentHeat -= cooldownRate * Time.deltaTime;
            currentHeat = Mathf.Clamp(currentHeat, 0, maxHeat);
        }

        // Update the UI heat bar
        if (machinegunHeat != null)
        {
            machinegunHeat.value = currentHeat / maxHeat;
        }

        // Check for overheating
        if (currentHeat >= maxHeat)
        {
            isMaxheated = true; // Overheated
        }
        else if (currentHeat < maxHeat / 2)
        {
            isMaxheated = false; // Cooled sufficiently to resume
        }


        // Fire bullet if mouse is pressed and gun is not overheated
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime && !isMaxheated)
        {
            FireBullet();
            nextFireTime = Time.time + fireRate;

            // Increase heat when firing
            currentHeat += heatingPerShoot;
            currentHeat = Mathf.Clamp(currentHeat, 0, maxHeat);

            // Notify UI about machine gun usage
            WeaponUIManager uiManager = FindObjectOfType<WeaponUIManager>();
            if (uiManager != null)
            {
                uiManager.UseMachineGun();
            }
        }
    }



    void FireBullet()
    {
        // Create bullet at spawn position
        Vector3 spawnPosition = transform.position + transform.forward * 1.5f;
        GameObject newBullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
        Rigidbody rb = newBullet.GetComponent<Rigidbody>();

        // Apply forward velocity to the bullet
        rb.velocity = transform.forward * bulletSpeed;

        // Start coroutine to check bullet range
        StartCoroutine(CheckBulletRange(newBullet, rb));
    }



    IEnumerator CheckBulletRange(GameObject bullet, Rigidbody rb)
    {
        Vector3 initialPosition = bullet.transform.position;

        while (bullet != null && Vector3.Distance(initialPosition, bullet.transform.position) < range)
        {
            yield return null;
        }

        // Ensure the bullet object is still valid before applying gravity
        if (bullet != null && rb != null)
        {
            rb.useGravity = true;
        }
    }


}
