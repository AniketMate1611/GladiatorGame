using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform player;      // Reference to the player
    public Vector3 offset;        // Offset position of the camera from the player
    public float sensitivity = 3f; // Mouse sensitivity for rotating the camera
    public float smoothSpeed = 0.1f; // Smoothness of camera movement
    public float minYAngle = -30f;  // Minimum vertical angle
    public float maxYAngle = 60f;   // Maximum vertical angle

    private float currentX = 0f;    // Current horizontal rotation
    private float currentY = 0f;    // Current vertical rotation
    private Vector3 currentVelocity; // Used for smoothing

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Lock the cursor in the game window
        Cursor.visible = false;                  // Hide the cursor
    }

    void LateUpdate()
    {
        //HandleCameraRotation();
        FollowPlayer();
    }

    //void HandleCameraRotation()
    //{
    //    // Get mouse input
    //    currentX += Input.GetAxis("Mouse X") * sensitivity;
    //    currentY -= Input.GetAxis("Mouse Y") * sensitivity;

    //    // Clamp vertical rotation to prevent flipping
    //    currentY = Mathf.Clamp(currentY, minYAngle, maxYAngle);
    //}

    void FollowPlayer()
    {
        // Calculate the desired position of the camera
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 desiredPosition = player.position + rotation * offset;

        // Smoothly move the camera to the desired position
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref currentVelocity, smoothSpeed);

        // Make the camera look at the player
        transform.LookAt(player.position + Vector3.up * 1.5f); // Adjust height for better focus
    }
}