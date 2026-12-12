using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;

    public float CurrentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => CurrentHealth <= 0f;

    public event Action OnDeath;

    private void Awake()
    {
        if (maxHealth <= 0f)
        {
            Debug.LogWarning("Max health must be more than zero", this);
            maxHealth = 1f;
        }

        CurrentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (damage <= 0f)
        {
            Debug.LogWarning("Damage must be greater than zero.", this);
            return;
        }

        if (IsDead)
        {
            return;
        }

        CurrentHealth = Mathf.Max(CurrentHealth - damage, 0f);

        if (IsDead)
        {
            OnDeath?.Invoke();
        }
    }
}
