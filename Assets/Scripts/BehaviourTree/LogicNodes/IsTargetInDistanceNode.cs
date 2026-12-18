using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IsTargetInDistanceNode : ActionNode
{
    [SerializeField] private float distance = 1;

    protected override void OnStart(BehaviourTreeState state)
    {

    }

    protected override void OnStop(BehaviourTreeState state)
    {

    }
    protected override State OnUpdate(BehaviourTreeState state)
    {
        var targetingSystem = state.Owner.TargetingSystem;
        if(targetingSystem == null)
        {
            return State.Failure;
        }

        var position = state.LastKnownPosition;

        var target = state.GetTarget();
        if(target == null)
        {
            return State.Failure;
        }

        if(targetingSystem.IsInDistance(distance, position, target))
        {
            return State.Success;
        }

        return State.Failure;
    }
}
