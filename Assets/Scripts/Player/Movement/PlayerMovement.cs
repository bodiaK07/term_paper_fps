using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerJump), typeof(PlayerDash), typeof(PlayerLook))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private float groundAcceleration = 40f;
    [SerializeField] private float groundDeceleration = 70f;
    [SerializeField] private float airAcceleration = 5f;
    [SerializeField] private float gravity = -20f;

    private CharacterController characterController;
    private PlayerJump playerJump;
    private PlayerDash playerDash;
    private PlayerLook playerLook;
    private Vector3 horizontalVelocity;
    private float verticalVelocity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        playerJump = GetComponent<PlayerJump>();
        playerDash = GetComponent<PlayerDash>();
        playerLook = GetComponent<PlayerLook>();
    }

    private void Start()
    {
        playerLook.LockCursor();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        playerLook.HandleLook(keyboard, mouse);
        Move(keyboard);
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

        Vector3 targetVelocity = (transform.right * input.x + transform.forward * input.y) * moveSpeed;
        bool jumping = playerJump.ShouldJump(keyboard, characterController.isGrounded);

        playerDash.TryStartDash(keyboard, input, targetVelocity, transform.forward, ref horizontalVelocity);
        bool dashing = playerDash.IsDashing;
        if (!dashing && characterController.isGrounded && !jumping)
        {
            float acceleration = input.sqrMagnitude > 0f ? groundAcceleration : groundDeceleration;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, acceleration * Time.deltaTime);
        }
        else if (!dashing && input.sqrMagnitude > 0f)
        {
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, airAcceleration * Time.deltaTime);
        }

        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (jumping)
        {
            verticalVelocity = playerJump.GetJumpVelocity(gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        characterController.Move(velocity * Time.deltaTime);

        playerDash.UpdateDash(dashing, moveSpeed, ref horizontalVelocity);
    }
}
