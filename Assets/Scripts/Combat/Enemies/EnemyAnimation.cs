using UnityEngine;
using UnityEngine.AI;

// Add this component to the enemy root and assign the Animator on its model.
public class EnemyAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private EnemyAttack attack;

    private bool hasSpeed;
    private bool hasAttack;

    private void Awake()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (attack == null) attack = GetComponent<EnemyAttack>();

        if (animator == null || agent == null || attack == null)
        {
            enabled = false;
            return;
        }

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.name == "Speed" && parameter.type == AnimatorControllerParameterType.Float) hasSpeed = true;
            if (parameter.name == "Attack" && parameter.type == AnimatorControllerParameterType.Trigger) hasAttack = true;
        }

    }

    private void OnEnable()
    {
        if (attack != null) attack.AttackStarted += PlayAttack;
    }

    private void OnDisable()
    {
        if (attack != null) attack.AttackStarted -= PlayAttack;
    }

    private void Update()
    {
        if (hasSpeed && agent.enabled && agent.isOnNavMesh)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
        }
    }

    private void PlayAttack()
    {
        if (hasAttack) animator.SetTrigger("Attack");
    }
}
