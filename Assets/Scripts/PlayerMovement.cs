using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float rotationSpeed = 10f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;
    public Transform cameraTransform;   // NEW: which camera defines "forward"

    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // NEW: if no camera assigned, use the Main Camera automatically
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // SAFETY: stop if there's no camera to define "forward"
        if (cameraTransform == null) return;

        // 0. CHECK GROUND FIRST
        bool grounded = controller.isGrounded;

        // 1. INPUT (raw keys: x = left/right, z = forward/back)
        Vector3 input = Vector3.zero;
        if (Keyboard.current.wKey.isPressed) input.z += 1;
        if (Keyboard.current.sKey.isPressed) input.z -= 1;
        if (Keyboard.current.aKey.isPressed) input.x -= 1;
        if (Keyboard.current.dKey.isPressed) input.x += 1;

        // 2. NEW: CONVERT INPUT TO CAMERA-RELATIVE DIRECTION
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;               // flatten: ignore camera tilt
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 direction = (camForward * input.z + camRight * input.x).normalized;

        // 3. FACE DIRECTION
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // 4. GRAVITY + JUMP
        if (grounded && velocity.y < 0)
            velocity.y = -2f;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && grounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;

        // 5. ONE MOVE
        Vector3 move = direction * speed;
        move.y = velocity.y;
        controller.Move(move * Time.deltaTime);
    }
}