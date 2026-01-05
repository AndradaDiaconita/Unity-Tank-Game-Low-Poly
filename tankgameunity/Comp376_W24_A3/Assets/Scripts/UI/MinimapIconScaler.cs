using UnityEngine;

public class MinimapIconScaler : MonoBehaviour
{

    public Transform target; // The object that the minimap icon represents
    public Vector3 iconScale = new Vector3(2f, 2f, 2f); // Desired scale of the minimap icon



    private void Start()
    {
        // Set the initial scale of the minimap icon
        transform.localScale = iconScale;
    }


    private void Update()
    {
        // Update the position of the minimap icon to follow the target
        if (target != null)
        {
            transform.position = target.position;
        }
    }


}
