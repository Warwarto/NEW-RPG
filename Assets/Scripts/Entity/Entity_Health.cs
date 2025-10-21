using System;
using UnityEngine;
using UnityEngine.UI;

public class Entity_Health : MonoBehaviour, IDamgable
{
    public event Action OnTakingDamage;
    public event Action OnHealthUpdate;

    protected Slider healthBar;
    protected Entity entity;
    protected Entity_VFX entityVFX;
    protected Entity_Stats entityStats;
    protected Entity_DropManager dropManager;

    [SerializeField] protected float currentHealth;

    [Header("Health regen")]
    [SerializeField] private float regenInterval = 1;
    [SerializeField] private bool canRengenerateHealth = true;

    public bool isDead { get; private set; }
    public float lastDamageTaken { get; private set; }
    protected bool canTakeDamage = true;

    [Header("On Damge Knockback")]
    [SerializeField] private float knockbackDuration = .2f;
    [SerializeField] private Vector2 onDamageKnockback = new Vector2(1.5f, 2.5f);

    [Header("On Heavy Damage Knockback")]
    [Range(0, 1)]
    [SerializeField] private float heavyDamageThreshold = .3f;
    [SerializeField] private float heavyKnockbackDuration = .5f;
    [SerializeField] private Vector2 onHeavyDamageKnockback = new Vector2(7, 7);


    protected virtual void Awake()
    {
        entity = GetComponent<Entity>();
        entityVFX = GetComponent<Entity_VFX>();
        healthBar = GetComponentInChildren<Slider>();
        entityStats = GetComponent<Entity_Stats>();
        dropManager = GetComponent<Entity_DropManager>();

        SetupHealth();
        EnableHealthBar(PlayerPrefs.GetString("healthBarEnable", "True") == "True");
    }

    protected virtual void Update()
    {

    }

    private void SetupHealth()
    {
        if (entityStats == null) return;

        currentHealth = entityStats.GetMaxHealth();

        OnHealthUpdate += UpdateHealthBar;

        UpdateHealthBar();

        InvokeRepeating(nameof(RegenerateHealth), 0, regenInterval);
    }

    public virtual bool TakeDamage(float physicalDamage, float elementalDamage, ElementType element, Transform damageDealer)
    {
        if (isDead || !canTakeDamage)
            return false;

        if (AttackEvaded())
            return false;

        Entity_Stats attackerStats = damageDealer.GetComponent<Entity_Stats>();
        float armorReduction = attackerStats != null ? attackerStats.GetArmorReduction() : 0;

        float mitigation = entityStats != null ? entityStats.GetArmorMitigation(armorReduction) : 0;
        float finalPhysicalDamage = physicalDamage * (1 - mitigation);

        float resistance = entityStats != null ? entityStats.GetElementalResistance(element) : 0;
        float finalElementalDamage = elementalDamage * (1 - resistance);

        float finalDamage = finalPhysicalDamage + finalElementalDamage;

        TakeKnockback(damageDealer, finalDamage);
        ReduceHealth(finalDamage);
        Debug.Log(finalDamage);

        lastDamageTaken = finalDamage;

        OnTakingDamage?.Invoke();

        return true;
    }

    public void SetCanTakeDamage(bool canTakeDamage) => this.canTakeDamage = canTakeDamage;

    private bool AttackEvaded()
    {
        if (entityStats == null) return false;

        return UnityEngine.Random.Range(0, 100) < entityStats.GetEvasion();
    }

    public void RegenerateHealth()
    {
        if (canRengenerateHealth == false)
            return;

        float regenAmount = entityStats.resource.healthRegen.GetValue();
        IncreaseHealth(regenAmount);
    }

    public virtual void IncreaseHealth(float healAmount,float percent = 0f)
    {
        if (isDead)
            return;

        float newHealth = currentHealth + healAmount;
        float maxHealth = entityStats.GetMaxHealth();

        if (percent != 0f)
            newHealth += entityStats.GetMaxHealth() * percent;

        currentHealth = Mathf.Min(newHealth, maxHealth);

        OnHealthUpdate?.Invoke();
    }

    public virtual void ReduceHealth(float damage, float percent = 0f)
    {
        entityVFX?.PlayeOnDamageVFX();

        if (percent != 0f)
            currentHealth -= entityStats.GetMaxHealth() * percent;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }

        OnHealthUpdate?.Invoke();
    }

    protected virtual void Die()
    {
        isDead = true;
        entity.EntityDeath();
        dropManager?.DropItems(transform);
    }

    public float GetHealthPercent() => currentHealth / entityStats.GetMaxHealth();

    public float GetCurrentHealth() => currentHealth;

    public void SetHealthToPercent(float percent)
    {
        currentHealth = entityStats.GetMaxHealth() * Mathf.Clamp01(percent);
        OnHealthUpdate?.Invoke();
    }

    public void SetHealth(float health)
    {
        currentHealth = health;
        OnHealthUpdate?.Invoke();
    }


    private void UpdateHealthBar()
    {
        if (healthBar == null)
            return;

        healthBar.value = currentHealth / entityStats.GetMaxHealth();
    }

    public void EnableHealthBar(bool enable)
    {
        if (healthBar == null) return;
        healthBar.transform.parent.gameObject.SetActive(enable);
    }

    private void TakeKnockback(Transform damageDealer, float finalDamage)
    {
        float duration = CalculateDuration(finalDamage);
        Vector2 knockback = CalculateKnockback(finalDamage, damageDealer);

        entity?.ReceiveKnockback(knockback, duration);
    }

    private Vector2 CalculateKnockback(float damage, Transform damageDealer)
    {
        int direction = transform.position.x > damageDealer.position.x ? 1 : -1;

        Vector2 knockback = IsHeavyDamage(damage) ? onHeavyDamageKnockback : onDamageKnockback;

        knockback.x = knockback.x * direction;

        return knockback;
    }

    private float CalculateDuration(float damage)
    {
        return IsHeavyDamage(damage) ? heavyKnockbackDuration : knockbackDuration;
    }

    private bool IsHeavyDamage(float damage)
    {
        if (entityStats == null) return false;
        return damage / entityStats.GetMaxHealth() > heavyDamageThreshold;
    }
}



