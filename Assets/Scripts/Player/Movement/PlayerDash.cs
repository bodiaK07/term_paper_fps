using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDash : MonoBehaviour
{
    [Header("Dash")]
    [SerializeField] private float dashSpeed = 35f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;

    private float dashTimeRemaining;
    private float nextDashTime;

    public bool IsDashing => dashTimeRemaining > 0f;

    public void CancelDash()
    {
        dashTimeRemaining = 0f;
    }

    public void TryStartDash(Keyboard keyboard, Vector2 input, Vector3 targetVelocity, Vector3 forward, ref Vector3 horizontalVelocity)
    {
        if (keyboard != null && Cursor.lockState == CursorLockMode.Locked && keyboard.leftShiftKey.wasPressedThisFrame && Time.time >= nextDashTime && dashTimeRemaining <= 0f)
        {
            Vector3 dashDirection = input.sqrMagnitude > 0f ? targetVelocity.normalized : forward;
            horizontalVelocity = dashDirection * dashSpeed;
            dashTimeRemaining = dashDuration;
            nextDashTime = Time.time + dashDuration + dashCooldown;
        }
    }

    public void UpdateDash(bool dashing, float moveSpeed, ref Vector3 horizontalVelocity)
    {
        if (dashing)
        {
            dashTimeRemaining -= Time.deltaTime;
            if (dashTimeRemaining <= 0f)
            {
                horizontalVelocity = Vector3.ClampMagnitude(horizontalVelocity, moveSpeed);
            }
        }
    }
}
