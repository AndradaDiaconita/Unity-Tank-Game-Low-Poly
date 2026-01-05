using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spin : MonoBehaviour
{
    public float speed = 10.0f; // Speed at which the object rotates to face the target direction



    void Update()
    {

        
        Ray theRay = Camera.main.ScreenPointToRay(Input.mousePosition);

        // Define a horizontal plane at y = 0 (ground level)
        Plane thePlane = new Plane(Vector3.up, Vector3.zero);
        float theRayLength;

        // Check if the theRay intersects with the plane
        if (thePlane.Raycast(theRay, out theRayLength))
        {
            
            Vector3 pointToLook = theRay.GetPoint(theRayLength);

            // Calculate the direction vector
            Vector3 directionToLook = pointToLook - transform.position;
            directionToLook.y = 0f;

            // Calculate the target rotation 
            Quaternion targetRotation = Quaternion.LookRotation(directionToLook);

            
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, speed * Time.deltaTime);
        }
    }
}
