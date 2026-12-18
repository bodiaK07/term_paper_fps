using UnityEngine;

public class EnemyAttackNode : ActionNode
{
    protected override void OnStart(BehaviourTreeState state) { }
    protected override void OnStop(BehaviourTreeState state) { }
    protected override State OnUpdate(BehaviourTreeState state)
    {
        EnemyBrain brain = state.Owner.GetComponent<EnemyBrain>();
        if (brain == null) return State.Failure;
        brain.RequestAttack();
        return State.Running;
    }
}
