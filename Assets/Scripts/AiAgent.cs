using UnityEngine;

public class AiAgent : MonoBehaviour
{
    [SerializeField] private BehaviourTree behaviourTree;
    [SerializeField] private AiMovementAgent aiMovementAgent;
    [SerializeField] private TargetingSystem targetingSystem;

    public AiMovementAgent AiMovementAgent => aiMovementAgent;
    public TargetingSystem TargetingSystem => targetingSystem;

    private BehaviourTreeState behaviourTreeState = null;
    private EnemyBrain enemyBrain;

    private void Start()
    {
        enemyBrain = GetComponent<EnemyBrain>();
        if(behaviourTree != null)
        {
            behaviourTreeState = new BehaviourTreeState(behaviourTree);
            behaviourTreeState.Owner = this;
        }
    }

    void Update()
    {
        if(behaviourTree != null && behaviourTreeState != null)
        {
            if (enemyBrain != null && !enemyBrain.BeginTreeTick()) return;
            behaviourTree.Run(behaviourTreeState);
            if (enemyBrain != null) enemyBrain.EndTreeTick();
        }
    }
}
