using UnityEngine;

public class Player_Health : Entity_Health, iSaveable
{
    [SerializeField] private float invincibilityTime = 1f;
    private float timer;

    protected override void Awake()
    {
        base.Awake();
        timer = 1;
    }

    protected override void Update()
    {
        base.Update();
        timer += Time.deltaTime;
    }

    public override void ReduceHealth(float damage, float percent = 0)
    {
        base.ReduceHealth(damage, percent);
        entity.sfx.PlaySFX("player_damage");
    }

    public override bool TakeDamage(float physicalDamage, float elementalDamage, ElementType element, Transform damageDealer)
    {
        if (timer < invincibilityTime)
            return false;
        timer = 0;
        return base.TakeDamage(physicalDamage, elementalDamage, element, damageDealer);
    }

    public void SaveData(ref GameData data)
    {
        if (data.playerHealth != 0f)
            data.playerHealth = GetCurrentHealth();
    }

    public void LoadData(GameData data)
    {
        SetHealth(data.playerHealth);
    }
}
