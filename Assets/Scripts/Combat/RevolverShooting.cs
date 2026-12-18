using UnityEngine;
using UnityEngine.InputSystem;

public class RevolverShooting : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;

    [Header("Primary Fire")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private float timeBetweenShots = 0.3f;
    [SerializeField] private LayerMask hitLayers = ~0;

    private CharacterController playerController;
    private RevolverShotEffects shotEffects;
    private float nextShotTime;
    private bool cursorWasLocked;

    private void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = GetComponentInParent<Camera>();
        }

        if (playerCamera == null)
        {
            enabled = false;
            return;
        }

        shotEffects = GetComponent<RevolverShotEffects>();
        if (shotEffects == null)
        {
            shotEffects = gameObject.AddComponent<RevolverShotEffects>();
        }

        playerController = playerCamera.GetComponentInParent<CharacterController>();
    }

    private void LateUpdate()
    {
        Mouse mouse = Mouse.current;
        bool cursorIsLocked = Cursor.lockState == CursorLockMode.Locked;

        // The click used to lock the cursor should not also fire the gun.
        if (cursorWasLocked && cursorIsLocked && mouse != null && mouse.leftButton.wasPressedThisFrame && Time.time >= nextShotTime)
        {
            Shoot();
            nextShotTime = Time.time + timeBetweenShots;
        }

        cursorWasLocked = cursorIsLocked;
    }

    private void Shoot()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit[] hits = Physics.RaycastAll(ray, Mathf.Infinity, hitLayers, QueryTriggerInteraction.Ignore);

        // RaycastAll is not sorted, so find the closest hit that isn't the player.
        RaycastHit closestHit = default;
        bool foundHit = false;
        foreach (RaycastHit hit in hits)
        {
            if (playerController != null && hit.collider.transform.IsChildOf(playerController.transform))
            {
                continue;
            }

            if (!foundHit || hit.distance < closestHit.distance)
            {
                closestHit = hit;
                foundHit = true;
            }
        }

        Vector3 shotEnd = foundHit ? closestHit.point : ray.GetPoint(100f);
        Vector3 shotStart = shotEffects.GetShotStart(playerCamera);

        // A nearby obstacle can block the muzzle even if the camera can see past it.
        Collider[] overlapping = Physics.OverlapSphere(shotStart, 0.001f, hitLayers, QueryTriggerInteraction.Ignore);
        foreach (Collider obstacle in overlapping)
        {
            if (IsPlayerCollider(obstacle)) continue;
            if ((obstacle.ClosestPoint(shotStart) - shotStart).sqrMagnitude > 0.00000001f) continue;

            shotEffects.PlayShot(shotStart, shotStart);
            DamageTarget(obstacle);
            return;
        }

        Vector3 shotPath = shotEnd - shotStart;
        RaycastHit[] obstacles = Physics.RaycastAll(shotStart, shotPath.normalized, shotPath.magnitude,
            hitLayers, QueryTriggerInteraction.Ignore);
        RaycastHit closestObstacle = default;
        bool blocked = false;
        foreach (RaycastHit obstacle in obstacles)
        {
            if (IsPlayerCollider(obstacle.collider)) continue;
            if (!blocked || obstacle.distance < closestObstacle.distance)
            {
                closestObstacle = obstacle;
                blocked = true;
            }
        }

        if (blocked)
        {
            shotEnd = closestObstacle.point;
        }

        Debug.DrawLine(shotStart, shotEnd, Color.red, 1f);
        shotEffects.PlayShot(shotStart, shotEnd);

        if (blocked)
        {
            DamageTarget(closestObstacle.collider);
            return;
        }

        if (!foundHit)
        {
            return;
        }

        DamageTarget(closestHit.collider);
    }

    private bool IsPlayerCollider(Collider collider)
    {
        return playerController != null && collider.transform.IsChildOf(playerController.transform);
    }

    private void DamageTarget(Collider target)
    {
        Health targetHealth = target.GetComponentInParent<Health>();
        if (targetHealth != null)
        {
            targetHealth.TakeDamage(damage);
        }
    }
}
