using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchNode : CompositeNode
{
    protected override void OnStart(BehaviourTreeState state)
    {
    }

    protected override void OnStop(BehaviourTreeState state)
    {
    }

    protected override State OnUpdate(BehaviourTreeState state)
    {
        foreach (var child in Children)
        {
            if (child == null)
            {
                continue;
            }

            var result = child.Run(state);

            switch (result)
            {
                case State.Success:
                {
                    return State.Success;
                }
                case State.Running:
                {
                    return State.Running;
                }
                case State.Failure:
                {
                    break;
                }
            }
        }

        return State.Failure;
    }
}
