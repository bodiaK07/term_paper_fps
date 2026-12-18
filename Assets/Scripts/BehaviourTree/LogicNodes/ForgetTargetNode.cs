using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ForgetTargetNode : ActionNode
{
    protected override void OnStart(BehaviourTreeState state)
    {

    }

    protected override void OnStop(BehaviourTreeState state)
    {

    }
    protected override State OnUpdate(BehaviourTreeState state)
    {
        state.SetTarget(null);
        return State.Success;
    }
}
