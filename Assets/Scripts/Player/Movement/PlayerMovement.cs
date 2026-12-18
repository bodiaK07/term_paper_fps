using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerJump), typeof(PlayerDash), typeof(PlayerLook))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private float airAcceleration = 5f;
    [SerializeField] private float gravity = -20f;

    private CharacterController characterController;
    private PlayerJump playerJump;
    private PlayerDash playerDash;
    private PlayerLook playerLook;
    private PlayerWallJump playerWallJump;
    private PlayerSlide playerSlide;
    private Vector3 horizontalVelocity;
    private float verticalVelocity;
    private float pendingLaunchVelocity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        playerJump = GetComponent<PlayerJump>();
        playerDash = GetComponent<PlayerDash>();
        playerLook = GetComponent<PlayerLook>();
        playerWallJump = GetComponent<PlayerWallJump>();
        playerSlide = GetComponent<PlayerSlide>();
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
        bool launchQueued = pendingLaunchVelocity > 0f;
        bool grounded = characterController.isGrounded && !launchQueued;
        bool jumping = playerJump.ShouldJump(keyboard, grounded);
        Vector3 wallJumpVelocity = Vector3.zero;
        bool wallJumping = playerWallJump != null && playerWallJump.isActiveAndEnabled &&
            !launchQueued && !playerDash.IsDashing &&
            playerWallJump.TryWallJump(keyboard, characterController, grounded, out wallJumpVelocity);

        Vector3 slideVelocity = Vector3.zero;
        bool sliding = playerSlide != null && playerSlide.isActiveAndEnabled &&
            playerSlide.UpdateSlide(keyboard, grounded, input, characterController.velocity,
                horizontalVelocity, transform.right, Time.deltaTime, out slideVelocity);

        if (launchQueued)
        {
            playerDash.CancelDash();
            if (playerSlide != null) playerSlide.CancelSlide();
        }
        else if (sliding && !playerDash.IsDashing)
        {
            playerDash.TryStartDash(keyboard, input, targetVelocity, transform.forward, ref horizontalVelocity);
        }
        else if (sliding)
        {
            playerDash.CancelDash();
        }
        else
        {
            playerDash.TryStartDash(keyboard, input, targetVelocity, transform.forward, ref horizontalVelocity);
        }
        bool dashing = playerDash.IsDashing;
        if (dashing && sliding)
        {
            playerSlide.CancelSlide();
            sliding = false;
        }
        if (launchQueued)
        {
            horizontalVelocity = Vector3.zero;
        }
        else if (wallJumping)
        {
            horizontalVelocity = new Vector3(wallJumpVelocity.x, 0f, wallJumpVelocity.z);
        }
        else if (sliding)
        {
            horizontalVelocity = slideVelocity;
            if (jumping) playerSlide.CancelSlide();
        }
        else if (!dashing && grounded)
        {
            // Ground input changes direction immediately; air movement keeps momentum.
            horizontalVelocity = targetVelocity;
        }
        else if (!dashing && input.sqrMagnitude > 0f)
        {
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, airAcceleration * Time.deltaTime);
        }

        if (grounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (launchQueued)
        {
            verticalVelocity = pendingLaunchVelocity;
            pendingLaunchVelocity = 0f;
        }
        else if (wallJumping)
        {
            verticalVelocity = wallJumpVelocity.y;
        }
        else if (jumping)
        {
            verticalVelocity = playerJump.GetJumpVelocity(gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        characterController.Move(velocity * Time.deltaTime);

        playerDash.UpdateDash(dashing, moveSpeed, ref horizontalVelocity);
    }

    public void LaunchUp(float height)
    {
        if (height <= 0f || gravity >= 0f)
        {
            return;
        }

        pendingLaunchVelocity = Mathf.Max(pendingLaunchVelocity, Mathf.Sqrt(height * -2f * gravity));
    }
}
