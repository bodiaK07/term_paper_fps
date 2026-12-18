using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSlide : MonoBehaviour
{
    [Header("Slide")]
    [SerializeField, Min(0.01f)] private float minimumStartSpeed = 1f;
    [SerializeField, Min(0f)] private float slideSpeed = 17.5f;
    [SerializeField, Min(0f)] private float excessSpeedFriction = 10f;
    [SerializeField, Min(0f)] private float sidewaysSpeed = 3.5f;

    private Vector3 slideDirection;
    private float currentSpeed;
    public bool IsSliding { get; private set; }

    public bool UpdateSlide(Keyboard keyboard, bool grounded, Vector2 input,
        Vector3 actualVelocity, Vector3 movementVelocity, Vector3 right, float deltaTime,
        out Vector3 slideVelocity)
    {
        slideVelocity = Vector3.zero;
        bool held = keyboard != null && Cursor.lockState == CursorLockMode.Locked &&
            keyboard.leftCtrlKey.isPressed;
        if (!held || !grounded)
        {
            IsSliding = false;
            return false;
        }

        if (!IsSliding)
        {
            Vector3 actualHorizontal = Vector3.ProjectOnPlane(actualVelocity, Vector3.up);
            if (input.sqrMagnitude == 0f || actualHorizontal.magnitude < minimumStartSpeed)
                return false;

            Vector3 incoming = Vector3.ProjectOnPlane(movementVelocity, Vector3.up);
            if (incoming.sqrMagnitude < 0.0001f) incoming = actualHorizontal;
            slideDirection = incoming.normalized;
            currentSpeed = Mathf.Max(slideSpeed, incoming.magnitude);
            IsSliding = true;
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, slideSpeed, excessSpeedFriction * deltaTime);
        }

        slideVelocity = slideDirection * currentSpeed + right * (input.x * sidewaysSpeed);
        return true;
    }

    public void CancelSlide()
    {
        IsSliding = false;
    }
}
