using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetCurrentPositionNode : ActionNode
{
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

        var position = movementSystem.GetCurrentPosition();
        state.LastKnownPosition = position;
        return State.Success;
    }
}
