using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetPatrolDestinationNode : ActionNode
{
    [SerializeField] private float distance = 1;
    [SerializeField] private float maxError = 1;

    protected override void OnStart(BehaviourTreeState state)
    {

    }

    protected override void OnStop(BehaviourTreeState state)
    {

    }
    protected override State OnUpdate(BehaviourTreeState state)
    {
        var movementSystem = state.Owner.AiMovementAgent;
        if(movementSystem == null)
        {
            return State.Failure;
        }

        var position = state.LastKnownPosition;
        var direction = Random.insideUnitCircle;
        var destination = position + new Vector3(direction.x, 0, direction.y) * distance;

        if(movementSystem.SetDestination(destination, maxError))
        {
            return State.Success;
        }

        return State.Failure;
    }
}
