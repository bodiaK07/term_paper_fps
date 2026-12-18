using UnityEngine;

public class EnemyPositionNode : ActionNode
{
    protected override void OnStart(BehaviourTreeState state) { }
    protected override void OnStop(BehaviourTreeState state) { }
    protected override State OnUpdate(BehaviourTreeState state)
    {
        EnemyBrain brain = state.Owner.GetComponent<EnemyBrain>();
        if (brain == null || !brain.RequestPosition()) return State.Failure;
        return State.Running;
    }
}
