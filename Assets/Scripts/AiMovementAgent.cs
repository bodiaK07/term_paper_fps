using UnityEngine;
using UnityEngine.AI;

public class AiMovementAgent : MonoBehaviour
{
    [SerializeField] private NavMeshAgent navMeshAgent;

    private void Start()
    {
        SetDestination(GetCurrentPosition(), 10);
    }

    public Vector3 GetCurrentPosition()
    {
        var position = transform.position;
        position.y = 0;
        return position;
    }

    public Vector3 GetDestinationPosition()
    {
        var destination = navMeshAgent.destination;
        destination.y = 0;
        return destination;
    }

    public bool SetDestination(Vector3 position, float error)
    {
        position.y = 0;

        if(NavMesh.SamplePosition(position, out var info, error, NavMesh.AllAreas))
        {
            navMeshAgent.destination = info.position;
            return true;
        }

        return false;
    }
}
