using UnityEngine;

public class WeaponSway : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private CharacterController playerController;

    [Header("Weapon Movement")]
    [SerializeField] private float swayDistance = 0.02f;
    [SerializeField] private float swayFrequency = 8f;
    [SerializeField, Min(0.01f)] private float referenceSpeed = 20f;
    [SerializeField] private float returnSpeed = 8f;

    private Vector3 startingPosition;
    private float swayTimer;

    private void Awake()
    {
        startingPosition = transform.localPosition;

        if (playerController == null)
        {
            playerController = GetComponentInParent<CharacterController>();
        }

        if (playerController == null)
        {
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        Vector3 horizontalVelocity = playerController.velocity;
        horizontalVelocity.y = 0f;
        Vector3 targetPosition = startingPosition;

        if (playerController.isGrounded && horizontalVelocity.sqrMagnitude > 0.01f)
        {
            // The rhythm matches swayFrequency at referenceSpeed and scales with actual speed.
            float speedMultiplier = horizontalVelocity.magnitude / Mathf.Max(referenceSpeed, 0.01f);
            swayTimer += Time.deltaTime * swayFrequency * speedMultiplier * 2f / Mathf.PI;
            float sway = Mathf.PingPong(swayTimer + 1f, 2f) - 1f;
            targetPosition.x += sway * swayDistance;
            transform.localPosition = targetPosition;
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, returnSpeed * Time.deltaTime);
            // Resume from the current offset if movement starts again mid-return.
            swayTimer = swayDistance > 0f
                ? Mathf.Clamp((transform.localPosition.x - startingPosition.x) / swayDistance, -1f, 1f)
                : 0f;
        }
    }
}
