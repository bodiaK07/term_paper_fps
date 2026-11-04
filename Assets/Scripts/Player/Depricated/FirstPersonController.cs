using UnityEngine;
using UnityEngine.InputSystem;

// Add this script to the player capsule and assign its child camera in the Inspector.
[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerCamera;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float groundAcceleration = 25f;
    [SerializeField] private float groundDeceleration = 20f;
    [SerializeField] private float airAcceleration = 5f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -20f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 18f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;

    [Header("Mouse Look")]
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float lookLimit = 85f;

    private CharacterController characterController;
    private Vector3 horizontalVelocity;
    private float verticalVelocity;
    private float cameraPitch;
    private float dashTimeRemaining;
    private float nextDashTime;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Start()
    {
        LockCursor();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (mouse != null && mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
        {
            LockCursor();
        }

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Look(mouse);
        }

        Move(keyboard);
    }

    private void Look(Mouse mouse)
    {
        if (mouse == null || playerCamera == null)
        {
            return;
        } 

        Vector2 mouseDelta = mouse.delta.ReadValue() * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseDelta.x);
        cameraPitch = Mathf.Clamp(cameraPitch - mouseDelta.y, -lookLimit, lookLimit);
        playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    private void Move(Keyboard keyboard)
    {
        Vector2 input = Vector2.zero;
        if (keyboard != null && Cursor.lockState == CursorLockMode.Locked)
        {
            if (keyboard.wKey.isPressed) input.y += 1f;
            if (keyboard.sKey.isPressed) input.y -= 1f;
            if (keyboard.dKey.isPressed) input.x += 1f;
            if (keyboard.aKey.isPressed) input.x -= 1f;
        }
        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 desiredVelocity = (transform.right * input.x + transform.forward * input.y) * moveSpeed;
        bool jumping = keyboard != null && Cursor.lockState == CursorLockMode.Locked && keyboard.spaceKey.wasPressedThisFrame && characterController.isGrounded;

        if (keyboard != null && Cursor.lockState == CursorLockMode.Locked && keyboard.leftShiftKey.wasPressedThisFrame && Time.time >= nextDashTime && dashTimeRemaining <= 0f)
        {
            // Dash in the input direction, or forward if no direction is held.
            Vector3 dashDirection = input.sqrMagnitude > 0f ? desiredVelocity.normalized : transform.forward;
            horizontalVelocity = dashDirection * dashSpeed;
            dashTimeRemaining = dashDuration;
            nextDashTime = Time.time + dashDuration + dashCooldown;
        }

        bool dashing = dashTimeRemaining > 0f;
        if (!dashing && characterController.isGrounded && !jumping)
        {
            float acceleration = input.sqrMagnitude > 0f ? groundAcceleration : groundDeceleration;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, desiredVelocity, acceleration * Time.deltaTime);
        }
        else if (!dashing && input.sqrMagnitude > 0f)
        {
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, desiredVelocity, airAcceleration * Time.deltaTime);
        }

        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (jumping)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        characterController.Move(velocity * Time.deltaTime);

        if (dashing)
        {
            dashTimeRemaining -= Time.deltaTime;
            if (dashTimeRemaining <= 0f)
            {
                // Return to normal movement speed after the burst.
                horizontalVelocity = Vector3.ClampMagnitude(horizontalVelocity, moveSpeed);
            }
        }
    }

    private static void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
