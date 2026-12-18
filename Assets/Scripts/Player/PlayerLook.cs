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

    [Header("Slide Camera")]
    [SerializeField, Min(0f)] private float slideCameraDrop = 0.6f;
    [SerializeField, Min(0.01f)] private float slideCameraSpeed = 10f;

    private float cameraPitch;
    private CharacterController characterController;
    private PlayerSlide playerSlide;
    private Vector3 cameraStartPosition;
    private float bobTimer;
    private float currentSlideDrop;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        playerSlide = GetComponent<PlayerSlide>();
        if (playerCamera == null || characterController == null)
        {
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

        bool sliding = playerSlide != null && playerSlide.isActiveAndEnabled && playerSlide.IsSliding;
        float targetSlideDrop = sliding ? slideCameraDrop : 0f;
        float previousSlideDrop = currentSlideDrop;
        currentSlideDrop = Mathf.MoveTowards(currentSlideDrop, targetSlideDrop, slideCameraSpeed * Time.deltaTime);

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
            playerCamera.localPosition + Vector3.up * previousSlideDrop,
            targetPosition, bobReturnSpeed * Time.deltaTime) - Vector3.up * currentSlideDrop;
    }

    public void HandleLook(Keyboard keyboard, Mouse mouse)
    {
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Look(mouse);
        }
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

}
