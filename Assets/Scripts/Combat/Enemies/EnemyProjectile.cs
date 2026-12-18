using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private float radius = 0.1f;
    [SerializeField] private LayerMask collisionLayers = ~0;
    private Vector3 direction;
    private float speed;
    private float damage;
    private Health playerHealth;
    private Transform owner;
    private bool launched;

    public void Launch(Vector3 towardPlayer, float projectileSpeed, float hitDamage, Health player, Transform shooter)
    {
        if (towardPlayer.sqrMagnitude < 0.0001f) { Destroy(gameObject); return; }
        direction = towardPlayer.normalized;
        speed = projectileSpeed;
        damage = hitDamage;
        playerHealth = player;
        owner = shooter;
        launched = true;
        transform.rotation = Quaternion.LookRotation(direction);
        // A distant target must not be out of range just because the projectile expires.
        float travelTime = towardPlayer.magnitude / Mathf.Max(projectileSpeed, 0.01f);
        Destroy(gameObject, Mathf.Max(lifetime, travelTime + 1f));
    }

    private void Update()
    {
        if (!launched) return;
        float distance = speed * Time.deltaTime;
        RaycastHit[] hits = Physics.SphereCastAll(transform.position, radius, direction, distance, collisionLayers, QueryTriggerInteraction.Ignore);
        RaycastHit closest = default;
        bool found = false;
        foreach (RaycastHit hit in hits)
        {
            if (owner != null && hit.collider.transform.IsChildOf(owner)) continue;
            if (hit.collider.GetComponentInParent<EnemyBrain>() != null) continue;
            if (!found || hit.distance < closest.distance) { closest = hit; found = true; }
        }
        if (found)
        {
            if (playerHealth != null && closest.collider.GetComponentInParent<Health>() == playerHealth)
                playerHealth.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }
        transform.position += direction * distance;
    }
}
