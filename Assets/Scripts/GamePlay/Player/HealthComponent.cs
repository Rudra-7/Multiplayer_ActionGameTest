using System;
using Fusion;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class HealthComponent : NetworkBehaviour, IHealth
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    public Image healthBar;
    
    [Header("Respawn Settings")]
    [SerializeField] public float respawnDelay = 3f;

    [Networked] public float CurrentHealth { get; set; }
    [Networked] private TickTimer RespawnTimer { get; set; }
    [Networked] public NetworkBool IsDead { get; set; }
    //public bool IsDead { get; private set; }

    public event Action<float, float> OnHealthChanged;
    public event Action OnDied;
    public event Action OnRespawn;

     private float lastVisibleHealth;
      public float MaxHealth => maxHealth;

      public override void Spawned()
    {
        OnHealthChanged += UpdateHeathBar;
        // Server initializes health to max on spawn
        if (HasStateAuthority)
        {
            CurrentHealth = maxHealth;
            IsDead = false;
        }
        
        // Initialize for all clients
        lastVisibleHealth = maxHealth;
        
        
    }

    public override void FixedUpdateNetwork()
    {
        // Server checks respawn timer
        if (HasStateAuthority && RespawnTimer.Expired(Runner))
        {
            Respawn();
        }
    }

    public override void Render()
    {
        base.Render();
        if (lastVisibleHealth != CurrentHealth)
        {
            lastVisibleHealth = CurrentHealth;
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }
        
    }
    void OnDisable()
    {
        OnHealthChanged -= UpdateHeathBar;
    }
    public void RequestTakeDamage(float amount, PlayerRef attacker = default)
    {
        if (amount <= 0 || IsDead) return;

        if (HasStateAuthority)
        {
            ApplyDamage(amount);
        }
        else
        {
            RPC_Damage(amount);
        }
    }
    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_Damage(float amount)
    {
        ApplyDamage(amount);
    }
    private void ApplyDamage(float amount)
    {
        if (!HasStateAuthority || IsDead) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);

        if (CurrentHealth <= 0)
        {
            IsDead = true;
            RPC_Death();
            RespawnTimer = TickTimer.CreateFromSeconds(Runner, respawnDelay);
        }
    }

    public void RequestHeal(float amount)
    {
        if (amount <= 0) return;

        if (HasStateAuthority)
        {
            ApplyHeal(amount);
        }
        else
        {
            RPC_Heal(amount);
        }
    }
    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_Heal(float amount)
    {
        ApplyHeal(amount);
    }
    private void ApplyHeal(float amount)
    {
        if (!HasStateAuthority) return;
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
    }

    private void Respawn()
    {
        if (!HasStateAuthority) return;

        CurrentHealth = maxHealth;
        IsDead = false;
        RespawnTimer = TickTimer.None;

        RPC_Respawn();
    }
    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_Respawn()
    {
        OnRespawn?.Invoke();
        
        var controller = GetComponent<CharacterController>();
        if (controller) controller.enabled = true;
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_Death()
    {
        OnDied?.Invoke();
        
        var controller = GetComponent<CharacterController>();
        if (controller) controller.enabled = false;
    }

    public void UpdateHeathBar(float currentHealth, float maxHealth)
    {
        healthBar.fillAmount = currentHealth / maxHealth;
    }


}

public interface IHealth
{
    NetworkBool IsDead { get; }
    float MaxHealth { get; }
    void RequestHeal(float amount);
    void RequestTakeDamage(float amount, PlayerRef attacker);
}
