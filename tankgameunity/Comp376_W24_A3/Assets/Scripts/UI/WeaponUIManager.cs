using UnityEngine;
using TMPro;

public class WeaponUIManager : MonoBehaviour
{


    private MachineGun machineGun; // Reference to the MachineGun script


    public TMP_Text machineGunStatusText; // UI text for Machine Gun status
    public TMP_Text cannonStatusText; // UI text for Cannon status
    public TMP_Text missileStatusText; // UI text for Missile status

    public float machineGunCooldown = 5.0f; // Cooldown duration for Machine Gun
    public float cannonCooldown = 3f; // Cooldown duration for Cannon
    public float missileCooldown = 2.0f; // Cooldown duration for Missile


    private float machineGunNextReadyTime = 0f; // Time when Machine Gun will be ready
    private float cannonNextReadyTime = 0f; // Time when Cannon will be ready
    private float missileNextReadyTime = 0f; // Time when Missile will be ready



    void Start()
    {
        // Initialize weapon UI texts to indicate readiness
        UpdateWeaponStatusUI("Cannon Ready", cannonStatusText);
        UpdateWeaponStatusUI("Missile Ready", missileStatusText);
        UpdateWeaponStatusUI("Machine Gun Ready", machineGunStatusText);

        // Find and assign MachineGun script reference
        machineGun = FindObjectOfType<MachineGun>();
    }


    void Update()
    {
        // Update the cooldown status for Cannon and Missile
        UpdateWeaponStatus(cannonStatusText, ref cannonNextReadyTime, "Cannon Ready", "Cannon Cooling Down", cannonCooldown);
        UpdateWeaponStatus(missileStatusText, ref missileNextReadyTime, "Missile Ready", "Missile Cooling Down", missileCooldown);

        // Update Machine Gun status based on overheating and cooldown state
        if (machineGun != null)
        {
            if (machineGun.isMaxheated)
            {
                machineGunStatusText.text = "Machine Gun Overheated";
            }
            else if (Time.time < machineGun.nextFireTime)
            {
                machineGunStatusText.text = "Machine Gun Cooling Down";
            }
            else
            {
                machineGunStatusText.text = "Machine Gun Ready";
            }
        }
    }


    // Called when Cannon is used to set cooldown timer and update UI
    public void UseCannon()
    {
        cannonNextReadyTime = Time.time + cannonCooldown;
        cannonStatusText.text = "Cannon Cooling Down";
        cannonStatusText.gameObject.SetActive(true);
    }


    // Called when Missile is used to set cooldown timer and update UI
    public void UseMissile()
    {
        missileNextReadyTime = Time.time + missileCooldown;
        missileStatusText.text = "Missile Cooling Down";
        missileStatusText.gameObject.SetActive(true);
    }


    // Called when Machine Gun is used to set cooldown timer and update UI
    public void UseMachineGun()
    {
        machineGunNextReadyTime = Time.time + machineGunCooldown;
        machineGunStatusText.text = "Machine Gun Cooling Down";
        machineGunStatusText.gameObject.SetActive(true);
    }


    // Update weapon status UI based on cooldown timing
    private void UpdateWeaponStatus(TMP_Text statusText, ref float nextReadyTime, string readyText, string cooldownText, float cooldown)
    {
        if (Time.time >= nextReadyTime)
        {
            statusText.text = readyText;
            statusText.gameObject.SetActive(true);
        }
        else
        {
            statusText.text = $"{cooldownText} ({Mathf.Ceil(nextReadyTime - Time.time)}s)";
        }
    }


    // Set the initial status message for a weapon
    private void UpdateWeaponStatusUI(string message, TMP_Text statusText)
    {
        if (statusText != null)
        {
            statusText.gameObject.SetActive(true);
            statusText.text = message;
        }
    }

}
