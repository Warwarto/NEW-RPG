using UnityEngine;

public class Entity_Stats : MonoBehaviour
{
    public Stat_SetupSO defaultStatSetup;

    public Stat_ResourceGroup resource;
    public Stat_OffenseGroup offense;
    public Stat_DefenseGroup defense;
    public Stat_MajorGroup major;

    protected virtual void Awake()
    {

    }

    public AttackData GetAttackData(DamageScaleData scaleData)
    {
        return new AttackData(this, scaleData);
    }

    public float GetElementalDamge(out ElementType element, float scaleFactor = 1)
    {
        float bonusElementalDamage = major.intelligence.GetValue();//每点智力提供一点元素伤害

        element = offense.element;

        float baseElementalDamage = 0;
        switch (element)
        {
            case ElementType.Fire:
                baseElementalDamage = offense.fireDamage.GetValue();
                break;
            case ElementType.Ice:
                baseElementalDamage = offense.iceDamage.GetValue();
                break;
            case ElementType.Lightning:
                baseElementalDamage = offense.lightningDamage.GetValue();
                break;
        }

        float finalElementalDamage = baseElementalDamage + bonusElementalDamage;

        return baseElementalDamage * scaleFactor;
    }

    public float GetElementalResistance(ElementType element)
    {
        float bonusResistance = major.intelligence.GetValue() * 1;//每点智力提供一点元素抗性

        float baseResistance = 0;

        switch (element)
        {
            case ElementType.Fire:
                baseResistance = defense.fireRes.GetValue();
                break;
            case ElementType.Ice:
                baseResistance = defense.iceRes.GetValue();
                break;
            case ElementType.Lightning:
                baseResistance = defense.lightningRes.GetValue();
                break;
        }

        float Resistance = baseResistance + bonusResistance;
        float finalResistance = Mathf.Clamp01(Resistance / 100);

        return finalResistance;
    }

    public float GetPhyiscalDamage(out bool isCrit, float scaleFator = 1)
    {
        float baseDamage = GetBaseDamage();
        float critChance = GetCritChance();
        float critPower = GetCritPower();

        isCrit = Random.Range(0, 100) < critChance;
        float finalDamage = isCrit ? baseDamage * critPower : baseDamage;

        return finalDamage * scaleFator;
    }

    public float GetBaseDamage() => offense.physicalDamage.GetValue() + major.strength.GetValue() * 1;
    //每点力量提供1点攻击力
    public float GetCritChance() => offense.critChance.GetValue() + major.agility.GetValue() * .5f;
    //每点灵巧提供0.5%的暴击率
    public float GetCritPower() => offense.critPower.GetValue() + major.strength.GetValue() * 1;
    //每点力量提供1点暴击效果


    public float GetArmorMitigation(float armorReduction)
    {
        float baseArmor = GetBaseArmor();

        float effectiveArmor = baseArmor * Mathf.Clamp(1 - armorReduction, 0, 1);

        float finalMitigation = effectiveArmor / (effectiveArmor + 100);

        return finalMitigation;
    }

    public float GetBaseArmor() => defense.armor.GetValue() + major.vitality.GetValue() * 1;
    //每点活力提供1点防御

    public float GetArmorReduction()
    {
        float armorReduction = offense.armorReduction.GetValue();
        return armorReduction;
    }

    public float GetEvasion()
    {
        float baseEvasion = defense.evasion.GetValue();
        float bonusEvasion = major.agility.GetValue() * 1;//每点灵巧提供1点闪避，暂不使用

        return baseEvasion + bonusEvasion;
    }

    public float GetMaxHealth()
    {
        float baseMaxHealth = resource.maxHealth.GetValue();
        float bonusMaxHealth = major.vitality.GetValue() * 5;//每点活力提供5点生命

        float finalMaxHealth = baseMaxHealth + bonusMaxHealth;

        return finalMaxHealth;
    }

    public Stat GetStatByType(StatType type)
    {
        switch (type)
        {
            case StatType.MaxHealth: return resource.maxHealth;
            case StatType.HealthRegen: return resource.healthRegen;

            case StatType.Strength: return major.strength;
            case StatType.Agility: return major.agility;
            case StatType.Intelligence: return major.intelligence;
            case StatType.Vitality: return major.vitality;

            case StatType.AttackSpeed: return offense.attackSpeed;
            case StatType.PhysicalDamage: return offense.physicalDamage;
            case StatType.CritChance: return offense.critChance;
            case StatType.CritPower: return offense.critPower;
            case StatType.ArmorReduction: return offense.armorReduction;

            case StatType.FireDamage: return offense.fireDamage;
            case StatType.IceDamage: return offense.iceDamage;
            case StatType.LightningDamage: return offense.lightningDamage;

            case StatType.Armor: return defense.armor;
            case StatType.Evasion: return defense.evasion;

            case StatType.IceResistance: return defense.iceRes;
            case StatType.FireResistance: return defense.fireRes;
            case StatType.LightningResistance: return defense.lightningRes;

            default:
                Debug.LogWarning($"StatType{type} not implemented yet.");
                return null;
        }
    }

    [ContextMenu("Update Default Stat Setup")]
    public void ApplyDefaultStatSetup()
    {
        if (defaultStatSetup == null)
        {
            Debug.Log("No default stat setup assigned");
            return;
        }

        resource.maxHealth.SetBaseValue(defaultStatSetup.maxHealth);
        resource.healthRegen.SetBaseValue(defaultStatSetup.healthRegen);

        offense.attackSpeed.SetBaseValue(defaultStatSetup.attackSpeed);
        offense.physicalDamage.SetBaseValue(defaultStatSetup.physicalDamage);
        offense.physicalDamage.SetBaseValue(defaultStatSetup.physicalDamage);
        offense.critPower.SetBaseValue(defaultStatSetup.critPower);
        offense.armorReduction.SetBaseValue(defaultStatSetup.armorReduction);

        offense.iceDamage.SetBaseValue(defaultStatSetup.iceDamage);
        offense.physicalDamage.SetBaseValue(defaultStatSetup.physicalDamage);
        offense.lightningDamage.SetBaseValue(defaultStatSetup.lightningDamage);

        defense.armor.SetBaseValue(defaultStatSetup.armor);
        defense.evasion.SetBaseValue(defaultStatSetup.evasion);

        defense.iceRes.SetBaseValue(defaultStatSetup.iceResistance);
        defense.fireRes.SetBaseValue(defaultStatSetup.fireResistance);
        defense.lightningRes.SetBaseValue(defaultStatSetup.lightningResistance);

        major.strength.SetBaseValue(defaultStatSetup.strength);
        major.agility.SetBaseValue(defaultStatSetup.agility);
        major.intelligence.SetBaseValue(defaultStatSetup.intelligence);
        major.vitality.SetBaseValue(defaultStatSetup.vitality);
    }
}
