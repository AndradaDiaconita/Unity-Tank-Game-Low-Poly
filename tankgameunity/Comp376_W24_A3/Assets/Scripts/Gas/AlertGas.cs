using UnityEngine;
using UnityEngine.UI;

public class AlertGas : MonoBehaviour
{

    public Transform playerTransform; // Reference to the player's transform
    public Transform gasTransform; // Reference to the gas transform



    public Image warning; // UI image for warning indicator
    


    public float whereWarning = 40.0f; // Distance at which warning starts
    public float flash = 3.0f; // Speed of the flashing warning effect




    private void Start()
    {
        // Disable UI elements at start
        if (warning != null)
        {
            warning.enabled = false;
        }
        
    }



    private void Update()
    {
        // Calculate the distance between the player and the gas
        float distance = Vector3.Distance(playerTransform.position, gasTransform.position);

        // Display and flash warning if within warning distance
        if (distance <= whereWarning)
        {
            if (warning != null)
            {
                warning.enabled = true;
                float alpha = Mathf.Abs(Mathf.Sin(Time.time * flash)); // Flashing effect
                warning.color = new Color(warning.color.r, warning.color.g, warning.color.b, alpha);
            }
        }

        else
        {
            if (warning != null)
            {
                warning.enabled = false;
            }
        }


    }
}
