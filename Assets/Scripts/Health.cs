using System;
using UnityEngine;

/// <summary>Reusable health component. OnDeath fires exactly once until ResetHealth.</summary>
public class Health : MonoBehaviour
{
    [Min(1)] public int maxHealth = 100;
    public int currentHealth;

    public bool IsDead { get; private set; }
    public event Action<int, int> OnHealthChanged;
    public event Action OnDeath;

    private void Awake()
    {
        ResetHealth();
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || IsDead) return;
        int previous = currentHealth;
        currentHealth = Mathf.Max(0, currentHealth - amount);
        if (currentHealth != previous) OnHealthChanged?.Invoke(currentHealth, maxHealth);
        if (currentHealth == 0)
        {
            IsDead = true;
            OnDeath?.Invoke();
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead) return;
        int previous = currentHealth;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        if (currentHealth != previous) OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void ResetHealth()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = maxHealth;
        IsDead = false;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
}
