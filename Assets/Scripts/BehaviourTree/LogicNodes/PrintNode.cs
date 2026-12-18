using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrintNode : ActionNode
{
    public bool IsError = false;
    public string Message = "";

    protected override void OnStart(BehaviourTreeState state)
    {

    }

    protected override void OnStop(BehaviourTreeState state)
    {

    }
    protected override State OnUpdate(BehaviourTreeState state)
    {
        return State.Success;
    }
}
