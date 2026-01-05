using UnityEngine;

public class MinimapFollow : MonoBehaviour
{

    public Transform playerTransform; // The player or object the minimap camera follows
    public Vector3 offset; // Offset to maintain between the minimap camera and the player



    void LateUpdate()
    {
        // If the player transform is set, update the minimap camera position
        if (playerTransform != null)
        {
            // Calculate the new position based on the player's position and offset
            Vector3 newPosition = playerTransform.position + offset;
            newPosition.y = transform.position.y; // Keep the minimap camera's height constant
            transform.position = newPosition;
        }
    }

}
