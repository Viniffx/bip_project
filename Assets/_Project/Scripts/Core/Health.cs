using UnityEngine;
using UnityEngine.Events;
using System;

[System.Serializable]
public class HealthChangedEvent : UnityEvent<int, int>
{
}

public class Health : MonoBehaviour
{
    [Header("Vida")]
    public int maxHealth = 100;
    public float damageMultiplier = 1f;
    public bool invulnerable;

    public int Current { get; private set; }

    public HealthChangedEvent OnChanged = new HealthChangedEvent();
    public UnityEvent OnDeath = new UnityEvent();

    private void Awake()
    {
        maxHealth = Mathf.Max(0, maxHealth);
        Current = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (invulnerable || Current <= 0 || amount <= 0)
            return;

        amount = Mathf.RoundToInt(amount * damageMultiplier);
        if (amount <= 0)
            return;

        Current = Mathf.Max(0, Current - amount);
        OnChanged.Invoke(Current, maxHealth);

        if (Current == 0)
            OnDeath.Invoke();
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || Current >= maxHealth)
            return;

        Current = (int)Math.Min((long)maxHealth, (long)Current + amount);
        OnChanged.Invoke(Current, maxHealth);
    }
}
