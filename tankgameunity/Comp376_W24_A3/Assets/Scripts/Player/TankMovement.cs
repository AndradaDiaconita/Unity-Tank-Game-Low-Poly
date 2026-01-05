using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankMovement : MonoBehaviour
{
    public Transform turretTransform; // Reference to the turret for rotational control
    private Rigidbody rb; // Rigidbody component for physics interactions

    private float moveAmount; // Input for moving forward/backward
    private float rotationAmount; // Input for rotating
    private float strafeAmount; // Input for strafing left/right

    public float movingSpeed = 5.0f; // Base movement speed
    public float turningSpeed = 120.0f; // Base rotation speed
    public float strafingSpeed = 4.0f; // Base strafing speed

    private bool isIncreasingSpeed = false; // Flag to determine if speeding up
    private bool isDecreasingSpeed = false; // Flag to determine if slowing down

    public float speedingMulti = 2.2f; // Speed multiplier when speeding up
    public float slowingMulti = 0.5f; // Speed multiplier when slowing down






    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ; // Prevent unwanted rotation
    }

    void Update()
    {
        // Get movement and rotation input
        moveAmount = Input.GetAxis("Vertical");
        rotationAmount = Input.GetAxis("Horizontal");
        strafeAmount = 0f;

        // Handle strafing input
        if (Input.GetKey(KeyCode.Q))
        {
            strafeAmount = -1f;
        }
        else if (Input.GetKey(KeyCode.E))
        {
            strafeAmount = 1f;
        }

        // Check for speed modifiers
        isIncreasingSpeed = Input.GetKey(KeyCode.LeftShift);
        isDecreasingSpeed = Input.GetKey(KeyCode.LeftControl);
    }

    void FixedUpdate()
    {
        // Adjust speed based on speed modifiers
        float adjustedmovingSpeed = movingSpeed;
        float adjustedstrafingSpeed = strafingSpeed;

        if (isIncreasingSpeed)
        {
            adjustedmovingSpeed *= speedingMulti;
            adjustedstrafingSpeed *= speedingMulti;
        }
        else if (isDecreasingSpeed)
        {
            adjustedmovingSpeed *= slowingMulti;
            adjustedstrafingSpeed *= slowingMulti;
        }

        // Handle movement, rotation, and strafing
        MovingTankObj(moveAmount, adjustedmovingSpeed);
        RotatingTank(rotationAmount);
        StrafingTank(strafeAmount, adjustedstrafingSpeed);

        // Ensure the tank stays on the plane (reset Y position and velocity)
        KeepTankOnPlane();
    }

    void StrafingTank(float input, float speed)
    {
        // Strafe the tank left/right
        Vector3 strafingDirection = transform.right * input * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + strafingDirection);
    }

    void MovingTankObj(float input, float speed)
    {
        // Move the tank forward/backward
        Vector3 movingDirection = transform.forward * input * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movingDirection);

        // Gradually slow down if no input is provided
        if (input == 0f)
        {
            rb.velocity = Vector3.Lerp(rb.velocity, Vector3.zero, 0.1f);
        }
    }

    void RotatingTank(float input)
    {
        // Rotate the tank based on input
        float rotation = input * turningSpeed * Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0.0f, rotation, 0.0f);
        rb.MoveRotation(rb.rotation * turnRotation);
    }


    void LateUpdate()
    {
        // Keep turret's rotation fixed horizontally
        if (turretTransform != null)
        {
            turretTransform.rotation = Quaternion.Euler(0f, turretTransform.eulerAngles.y, 0f);
        }
    }

    private void KeepTankOnPlane()
    {
        // Ensure the tank stays on the plane by fixing its Y position and resetting Y velocity
        Vector3 position = rb.position;
        position.y = 0f; // Set Y position to zero (or ground level)
        rb.position = position;

        // Reset Y velocity to prevent it from "flying"
        Vector3 velocity = rb.velocity;
        velocity.y = 0f;
        rb.velocity = velocity;
    }
}
