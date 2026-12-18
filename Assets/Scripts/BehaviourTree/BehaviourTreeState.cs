using System.Collections.Generic;
using System;
using UnityEngine;


public class BehaviourTreeState
{
    private Dictionary<string, NodeData> data = new Dictionary<string, NodeData>();

    public AiAgent Owner;
    public Vector3 LastKnownPosition;

    private Target target;

    public void SetTarget(Target t)
    {
        if(t != null && !t.IsActive())
        {
            t = null;
        }

        target = t;
    }

    public Target GetTarget()
    {
        if(target != null && !target.IsActive())
        {
            target = null;
        }

        return target;
    }

    public BehaviourTreeState(BehaviourTree behaviourTree)
    {
        foreach(var node in behaviourTree.Nodes)
        {
            data.Add(node.GenUniqueId, node.CreateNodeData());
        }
    }

    public NodeData GetNodeData(Node node)
    {
        if(data.TryGetValue(node.GenUniqueId, out var d))
        {
            return d;
        }

        return null;
    }
}