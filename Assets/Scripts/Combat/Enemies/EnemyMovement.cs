using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private float positionSearchRadius = 8f;
    [SerializeField] private float pathRefreshInterval = 0.4f;
    [SerializeField] private float sightHeight = 1f;
    private float nextSearchTime;

    private void Awake()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
    }

    public void Stop()
    {
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }

    public void Face(Vector3 point)
    {
        Vector3 direction = point - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(direction);
    }

    public bool Reposition(EnemyBrain brain, bool ranged, float preferredDistance)
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh) return false;
        if (Time.time < nextSearchTime) return agent.hasPath && !agent.isStopped;
        nextSearchTime = Time.time + pathRefreshInterval;

        if (!ranged)
        {
            if (NavMesh.SamplePosition(brain.Player.position, out NavMeshHit target, 2f, agent.areaMask))
            {
                NavMeshPath path = new NavMeshPath();
                if (agent.CalculatePath(target.position, path) && path.status == NavMeshPathStatus.PathComplete)
                {
                    agent.isStopped = false;
                    agent.SetPath(path);
                    return true;
                }
            }
            Stop();
            return false;
        }

        // Prefer a reachable firing position; otherwise move closer if sight is blocked.
        Vector3 best = transform.position;
        float bestScore = float.PositiveInfinity;
        bool found = false;
        Vector3 currentOffset = transform.position - brain.Player.position;
        currentOffset.y = 0f;
        bool hasSight = brain.HasLineOfSight(brain.SightPosition);
        bool retreating = currentOffset.magnitude < brain.Attack.MinimumDistance && hasSight;
        float currentDistance = currentOffset.magnitude;
        NavMeshPath candidatePath = new NavMeshPath();
        // Include the agent's height above the NavMesh when testing sight from a candidate.
        float candidateSightHeight = agent.baseOffset + sightHeight;
        for (int ring = 1; ring <= 4; ring++)
        {
            float radius = positionSearchRadius * ring / 4f;
            for (int i = 0; i < 16; i++)
            {
                float angle = i * Mathf.PI * 2f / 16f;
                Vector3 candidate = agent.nextPosition + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
                if (!NavMesh.SamplePosition(candidate, out NavMeshHit sample, 1.5f, agent.areaMask)) continue;
                Vector3 travel = sample.position - agent.nextPosition;
                travel.y = 0f;
                if (travel.sqrMagnitude < 0.25f) continue;
                if (!agent.CalculatePath(sample.position, candidatePath) || candidatePath.status != NavMeshPathStatus.PathComplete) continue;

                Vector3 difference = sample.position - brain.Player.position;
                difference.y = 0f;
                float distance = difference.magnitude;
                if (retreating && distance <= currentDistance + 0.1f) continue;

                bool candidateHasSight = brain.HasLineOfSight(sample.position + Vector3.up * candidateSightHeight);
                // If no firing spot is visible yet, make progress toward the player instead of giving up.
                if (!candidateHasSight && (hasSight || distance >= currentDistance - 0.1f)) continue;

                float score = Mathf.Abs(distance - preferredDistance) + Vector3.Distance(agent.nextPosition, sample.position) * 0.05f;
                if (!candidateHasSight) score += 1000f;
                if (score < bestScore) { bestScore = score; best = sample.position; found = true; }
            }
        }
        if (found)
        {
            agent.isStopped = false;
            return agent.SetDestination(best);
        }
        Stop();
        return false;
    }
}
