using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float sprintMultiplier = 1.8f;
    public float rotationSpeed = 10f;

    [Header("Jump")]
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    [Header("Dash")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;

    [Header("References")]
    public Transform cameraTransform;

    [Header("Animation")]
    public Animator animator;

    private CharacterController controller;
    private Vector3 velocity;

    private float dashTimer = 0f;      // time left in the current dash
    private float cooldownTimer = 0f;  // time until the next dash is allowed
    private Vector3 dashDirection;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // SAFETY: stop if there's no camera to define "forward"
        if (cameraTransform == null) return;

        // 0. CHECK GROUND FIRST
        bool grounded = controller.isGrounded;

        // 1. INPUT
        Vector3 input = Vector3.zero;
        if (Keyboard.current.wKey.isPressed) input.z += 1;
        if (Keyboard.current.sKey.isPressed) input.z -= 1;
        if (Keyboard.current.aKey.isPressed) input.x -= 1;
        if (Keyboard.current.dKey.isPressed) input.x += 1;

        // 2. CAMERA-RELATIVE DIRECTION
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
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

        // 4. SPRINT (NEW)
        float currentSpeed = speed;
        if (Keyboard.current.leftShiftKey.isPressed)
            currentSpeed *= sprintMultiplier;

        // 5. DASH (NEW)
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (Keyboard.current.leftCtrlKey.wasPressedThisFrame && cooldownTimer <= 0f)
        {
            // dash where you're moving, or forward if standing still
            dashDirection = (direction != Vector3.zero) ? direction : transform.forward;
            dashTimer = dashDuration;
            cooldownTimer = dashCooldown;
        }

        Vector3 horizontal;
        if (dashTimer > 0f)
        {
            dashTimer -= Time.deltaTime;
            horizontal = dashDirection * dashSpeed;
        }
        else
        {
            horizontal = direction * currentSpeed;
        }

        // 6. GRAVITY + JUMP
        if (grounded && velocity.y < 0)
            velocity.y = -2f;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && grounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;

        // 7. ANIMATION: tell the Animator what's happening
        if (animator != null)
        {
            animator.SetFloat("Speed", horizontal.magnitude, 0.1f, Time.deltaTime);
            animator.SetBool("IsGrounded", grounded);
        }

        // 8. ONE MOVE
        Vector3 move = horizontal;
        move.y = velocity.y;
        controller.Move(move * Time.deltaTime);
    }
}