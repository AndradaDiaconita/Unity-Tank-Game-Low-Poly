using UnityEngine;

public class PlayerWeaponController : MonoBehaviour
{
    public WeaponHighlightController weaponHighlightController; // Reference to the WeaponHighlightController script

    void Update()
    {
        // Check for specific input keys/buttons and highlight corresponding weapons
        if (Input.GetKey(KeyCode.Space))
        {
            
            weaponHighlightController.HighlightWeapon(0);
        }
        else if (Input.GetMouseButton(1))
        {
            
            weaponHighlightController.HighlightWeapon(1);
        }
        else if (Input.GetMouseButton(0))
        {
            
            weaponHighlightController.HighlightWeapon(2);
        }
    }
}
