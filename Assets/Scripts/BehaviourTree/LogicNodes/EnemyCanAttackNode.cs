using UnityEngine;

public class EnemyCanAttackNode : ActionNode
{
    protected override void OnStart(BehaviourTreeState state) { }
    protected override void OnStop(BehaviourTreeState state) { }
    protected override State OnUpdate(BehaviourTreeState state)
    {
        EnemyBrain brain = state.Owner.GetComponent<EnemyBrain>();
        return brain != null && brain.CanAttack() ? State.Success : State.Failure;
    }
}
