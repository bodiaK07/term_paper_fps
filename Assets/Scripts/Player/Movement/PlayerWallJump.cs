using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWallJump : MonoBehaviour
{
    [Header("Wall Jump")]
    [SerializeField] private float wallCheckDistance = 0.3f;
    [SerializeField] private float upwardSpeed = 12f;
    [SerializeField] private float pushAwaySpeed = 12f;
    [SerializeField] private int maxWallJumps = 3;
    [SerializeField] private float timeBetweenWallJumps = 0.2f;
    [SerializeField] private LayerMask wallLayers = ~0;

    private int wallJumpsRemaining;
    private float nextWallJumpTime;

    private void Awake()
    {
        wallJumpsRemaining = maxWallJumps;
    }

    public bool TryWallJump(Keyboard keyboard, CharacterController controller, bool grounded, out Vector3 jumpVelocity)
    {
        jumpVelocity = Vector3.zero;

        if (grounded)
        {
            wallJumpsRemaining = maxWallJumps;
            return false;
        }

        if (keyboard == null || Cursor.lockState != CursorLockMode.Locked ||
            !keyboard.spaceKey.wasPressedThisFrame || wallJumpsRemaining <= 0 || Time.time < nextWallJumpTime)
        {
            return false;
        }

        if (!TryFindWall(controller, out Vector3 wallNormal)) return false;

        jumpVelocity = wallNormal * pushAwaySpeed + Vector3.up * upwardSpeed;
        wallJumpsRemaining--;
        nextWallJumpTime = Time.time + timeBetweenWallJumps;
        return true;
    }

    private bool TryFindWall(CharacterController controller, out Vector3 wallNormal)
    {
        wallNormal = Vector3.zero;
        Vector3 origin = controller.bounds.center;
        float radius = Mathf.Max(controller.bounds.extents.x, controller.bounds.extents.z);
        float closestDistance = float.PositiveInfinity;
        Vector3[] directions = {
            Vector3.forward, Vector3.back, Vector3.left, Vector3.right,
            new Vector3(1f, 0f, 1f).normalized, new Vector3(-1f, 0f, 1f).normalized,
            new Vector3(1f, 0f, -1f).normalized, new Vector3(-1f, 0f, -1f).normalized
        };

        foreach (Vector3 direction in directions)
        {
            RaycastHit[] hits = Physics.RaycastAll(origin, direction, radius + wallCheckDistance,
                wallLayers, QueryTriggerInteraction.Ignore);
            foreach (RaycastHit hit in hits)
            {
                if (hit.collider.transform.IsChildOf(controller.transform) || Mathf.Abs(hit.normal.y) > 0.25f)
                    continue;

                if (hit.distance < closestDistance)
                {
                    closestDistance = hit.distance;
                    wallNormal = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;
                }
            }
        }

        return wallNormal.sqrMagnitude > 0f;
    }
}
