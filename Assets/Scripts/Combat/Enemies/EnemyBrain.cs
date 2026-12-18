using UnityEngine;

// Coordinates the components; the tree chooses which public action to request.
public class EnemyBrain : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 playerAimOffset = new Vector3(0f, 0.5f, 0f);
    [SerializeField] private Transform sightOrigin;
    [SerializeField] private LayerMask sightObstacles = ~0;
    [SerializeField] private EnemyMovement movement;
    [SerializeField] private EnemyAttack attack;
    [SerializeField] private Health health;

    private bool actionRequested;
    private bool attackRequested;
    public Transform Player => player;
    public Vector3 AimPoint => player.position + playerAimOffset;
    public Vector3 SightPosition => sightOrigin != null ? sightOrigin.position : transform.position + Vector3.up;
    public EnemyAttack Attack => attack;

    private void Awake()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        if (movement == null) movement = GetComponent<EnemyMovement>();
        if (attack == null) attack = GetComponent<EnemyAttack>();
        if (health == null) health = GetComponent<Health>();
        if (health != null) health.OnDeath += HandleDeath;
    }

    private void OnDestroy()
    {
        if (health != null) health.OnDeath -= HandleDeath;
    }

    private void OnDisable()
    {
        if (movement != null) movement.Stop();
        if (attack != null) attack.CancelAttack();
    }

    private void HandleDeath()
    {
        gameObject.SetActive(false);
    }

    public bool BeginTreeTick()
    {
        actionRequested = false;
        attackRequested = false;
        if (player != null && player.gameObject.activeInHierarchy && movement != null && attack != null && health != null && !health.IsDead)
            return true;
        if (movement != null) movement.Stop();
        if (attack != null) attack.CancelAttack();
        return false;
    }

    public void EndTreeTick()
    {
        if (!actionRequested) movement.Stop();
        if (!attackRequested) attack.CancelAttack();
    }

    public bool CanAttack()
    {
        bool inRange = attack.IsRanged || Vector3.Distance(SightPosition, AimPoint) <= attack.AttackRange;
        return inRange && HasLineOfSight(SightPosition);
    }

    public bool HasLineOfSight(Vector3 origin)
    {
        Vector3 direction = AimPoint - origin;
        float distance = direction.magnitude;
        if (distance < 0.001f) return true;
        RaycastHit[] hits = Physics.RaycastAll(origin, direction / distance, distance, sightObstacles, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform) || hit.collider.transform.IsChildOf(player)) continue;
            if (hit.collider.GetComponentInParent<EnemyBrain>() != null) continue;
            return false;
        }
        return true;
    }

    public void RequestAttack()
    {
        actionRequested = true;
        attackRequested = true;
        movement.Stop();
        movement.Face(player.position);
        attack.RequestAttack(this);
    }

    public bool RequestPosition()
    {
        bool needsPosition = !CanAttack();
        if (attack.IsRanged)
        {
            Vector3 offset = player.position - transform.position;
            offset.y = 0f;
            needsPosition |= offset.magnitude < attack.MinimumDistance;
        }
        if (!needsPosition) return false;
        actionRequested = true;
        return movement.Reposition(this, attack.IsRanged, attack.PreferredDistance);
    }
}
