using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetTargetAsDestinationNode : ActionNode
{
    [SerializeField] private float maxError = 1;
    [SerializeField] private float StopAt = 1;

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

        var target = state.GetTarget();
        if(target == null)
        {
            return State.Failure;
        }

        var targetPosition = target.GetPosition();
        var positon = state.LastKnownPosition;
        var dir = (positon - targetPosition).normalized;
        targetPosition = targetPosition + dir * StopAt;

        if(movementSystem.SetDestination(targetPosition, maxError))
        {
            return State.Success;
        }

        return State.Failure;
    }
}
