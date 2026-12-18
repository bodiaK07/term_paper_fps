using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IsCloseToDestinationNode : ActionNode
{
    [SerializeField] float allowedDistance = float.Epsilon;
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
        var destination = movementSystem.GetDestinationPosition();
        var distance = Vector3.Distance(position, destination);

        if(distance > allowedDistance)
            return State.Failure;
        else
            return State.Success;
    }
}
