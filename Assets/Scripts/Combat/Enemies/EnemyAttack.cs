using System;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public enum AttackType { Melee, Ranged }
    [SerializeField] private AttackType attackType;
    [SerializeField, InspectorName("Melee Attack Range")] private float attackRange = 20f;
    [SerializeField] private float preferredDistance = 12f;
    [SerializeField] private float minimumDistance = 6f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float windUp = 0.4f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private GameObject windUpIndicator;
    [SerializeField] private Transform projectileSpawn;
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private float projectileSpeed = 18f;
    private float nextAttackTime;
    private float windUpEnds;
    private bool windingUp;

    public event Action AttackStarted;

    public bool IsRanged => attackType == AttackType.Ranged;
    public float AttackRange => attackRange;
    public float PreferredDistance => preferredDistance;
    public float MinimumDistance => minimumDistance;

    private void Awake()
    {
        if (!IsRanged && windUpIndicator != null) windUpIndicator.SetActive(false);
    }

    public void RequestAttack(EnemyBrain brain)
    {
        if (!windingUp)
        {
            if (Time.time < nextAttackTime) return;
            if (IsRanged && projectilePrefab == null)
            {
                nextAttackTime = Time.time + Mathf.Max(attackCooldown, 1f);
                return;
            }
            windingUp = true;
            AttackStarted?.Invoke();
            if (IsRanged && windUpIndicator != null) windUpIndicator.SetActive(true);
            windUpEnds = Time.time + windUp;
        }
        if (Time.time < windUpEnds) return;
        windingUp = false;
        if (windUpIndicator != null) windUpIndicator.SetActive(false);
        nextAttackTime = Time.time + attackCooldown;
        Health playerHealth = brain.Player.GetComponentInParent<Health>();
        if (playerHealth == null)
        {
            return;
        }
        if (IsRanged)
        {
            Vector3 origin = projectileSpawn != null ? projectileSpawn.position : brain.SightPosition;
            EnemyProjectile projectile = Instantiate(projectilePrefab, origin, Quaternion.identity);
            projectile.Launch(brain.AimPoint - origin, projectileSpeed, damage, playerHealth, brain.transform);
        }
        else playerHealth.TakeDamage(damage);
    }

    public void CancelAttack()
    {
        windingUp = false;
        if (windUpIndicator != null) windUpIndicator.SetActive(false);
    }
}
