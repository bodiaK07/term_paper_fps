using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [Header("Parent")]
    [SerializeField] private Transform playerCamera;

    [Header("Mouse Look")]
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float lookLimit = 85f;

    [Header("Camera Bob")]
    [SerializeField] private float bobFrequency = 10f;
    [SerializeField] private float bobHeight = 0.04f;
    [SerializeField] private float bobReturnSpeed = 8f;

    private float cameraPitch;
    private CharacterController characterController;
    private Vector3 cameraStartPosition;
    private float bobTimer;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        if (playerCamera == null || characterController == null)
        {
            Debug.LogWarning("No camera", this);
            return;
        }

        cameraStartPosition = playerCamera.localPosition;
    }

    private void LateUpdate()
    {
        if (playerCamera == null || characterController == null) return;

        Vector3 horizontalVelocity = characterController.velocity;
        horizontalVelocity.y = 0f;
        Vector3 targetPosition = cameraStartPosition;

        if (characterController.isGrounded && horizontalVelocity.sqrMagnitude > 0.01f)
        {
            bobTimer += Time.deltaTime * bobFrequency;
            targetPosition.y += Mathf.Sin(bobTimer) * bobHeight;
        }
        else
        {
            bobTimer = 0f;
        }

        playerCamera.localPosition = Vector3.Lerp(
            playerCamera.localPosition, targetPosition, bobReturnSpeed * Time.deltaTime);
    }

    public void HandleLook(Keyboard keyboard, Mouse mouse)
    {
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
    }

    private void Look(Mouse mouse)
    {
        if (mouse == null || playerCamera == null)
        {
            Debug.LogWarning("no mouse or camera");
            return;
        }

        Vector2 mouseDelta = mouse.delta.ReadValue() * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseDelta.x);
        cameraPitch = Mathf.Clamp(cameraPitch - mouseDelta.y, -lookLimit, lookLimit);
        playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
