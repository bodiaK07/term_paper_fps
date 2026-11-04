using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private float jumpHeight = 1.5f;

    public bool ShouldJump(Keyboard keyboard, bool isGrounded)
    {
        return keyboard != null && Cursor.lockState == CursorLockMode.Locked && keyboard.spaceKey.wasPressedThisFrame && isGrounded;
    }

    public float GetJumpVelocity(float gravity)
    {
        return Mathf.Sqrt(jumpHeight * -2f * gravity);
    }
}
