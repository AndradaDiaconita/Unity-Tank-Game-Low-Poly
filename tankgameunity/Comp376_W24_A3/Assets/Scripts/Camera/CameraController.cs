using UnityEngine;

public class CameraController : MonoBehaviour
{

    private Shake shake; // Reference to the shake effec
    public Transform target; // Target to follow


    

    public float rotationSpeed = 0.5f; // Speed of horizontal rotation
    public float screenEdgeThreshold = 0.1f; // Threshold for mouse to trigger rotation at screen edges
    public float followSmoothSpeed = 0.125f; // Smooth speed for camera movement
    private float angle = 0f; // Angle for camera rotation


    private Vector3 cursorPosition; // Stores cursor world position
    public Vector3 offset = new Vector3(0f, 4.1f, -10.1f); // Offset from the target




    private void Start()
    {
        // Get the Shake component if attached to the camera
        shake = GetComponent<Shake>();
    }


    private void Update()
    {
        // Get normalized mouse x-position (0 to 1 range)
        float normalizedMouseX = Input.mousePosition.x / Screen.width;

        // Determine if mouse is near the left or right edge of the screen
        bool turnLeft = normalizedMouseX < screenEdgeThreshold;
        bool turnRight = normalizedMouseX > 1 - screenEdgeThreshold;

        // If mouse is near an edge, calculate rotation angle
        if (turnLeft || turnRight)
        {
            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = Mathf.Abs(offset.z); 
            cursorPosition = Camera.main.ScreenToWorldPoint(mousePosition);

            Vector3 pointingCursor = cursorPosition - target.position;
            pointingCursor.y = 0f; 
            if (pointingCursor != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(pointingCursor);
                angle = Mathf.LerpAngle(angle, targetRotation.eulerAngles.y, Time.deltaTime * rotationSpeed);
            }
        }
    }

    private void LateUpdate()
    {
        if (target != null)
        {
            // Calculate rotation and desired camera position
            Quaternion rotation = Quaternion.Euler(0f, angle, 0f);
            Vector3 desiredPosition = target.position + rotation * offset;

            
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, followSmoothSpeed);

            // Apply shake offset if shake effect is present
            if (shake != null)
            {
                smoothedPosition += shake.GetShakeOffset();
            }

            
            transform.position = smoothedPosition;

            // Ensure camera looks at the target
            transform.LookAt(target);
        }
    }
}
