using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SequenceNode : CompositeNode
{
    public override NodeData CreateNodeData()
    {
        return new SequenceNodeData();
    }

    protected override void OnStart(BehaviourTreeState state)
    {
        var data = state.GetNodeData(this) as SequenceNodeData;
        data.Index = 0;
    }

    protected override void OnStop(BehaviourTreeState state)
    {
        var data = state.GetNodeData(this) as SequenceNodeData;
        data.Index = 0;
    }

    protected override State OnUpdate(BehaviourTreeState state)
    {
        var data = state.GetNodeData(this) as SequenceNodeData;


        for(data.Index = 0; data.Index < Children.Count; ++data.Index)
        {
            var child = Children[data.Index];
            var result = child.Run(state);

            switch(result)
            {
                case State.Success:
                {
                    break;
                }
                case State.Failure:
                {
                    return State.Failure;
                }
                case State.Running:
                {
                    return State.Running;
                }
            }
        }

        return State.Success;
    }
}
