using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FindTargetNode : ActionNode
{
    [SerializeField] private float aggroDistance = 1;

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
        var target = targetingSystem.FindTarget(aggroDistance, position);
        if(target == null)
        {
            return State.Failure;
        }

        state.SetTarget(target);
        return State.Success;
    }
}
