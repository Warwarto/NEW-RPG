using UnityEngine;

[CreateAssetMenu(menuName = "Language/Stat Text Data", fileName = "Stat Text")]
public class StatText_DataSO : ScriptableObject
{
    [SerializeField] private Language_DataSO MaxHealth;
    [SerializeField] private Language_DataSO HealthRegeneration;

    [SerializeField] private Language_DataSO Strength;
    [SerializeField] private Language_DataSO Agility;
    [SerializeField] private Language_DataSO Intelligence;
    [SerializeField] private Language_DataSO Vitality;

    [SerializeField] private Language_DataSO AttackSpeed;
    [SerializeField] private Language_DataSO PhysicalDamage;
    [SerializeField] private Language_DataSO CriticalChance;
    [SerializeField] private Language_DataSO CriticalPower;
    [SerializeField] private Language_DataSO ArmorReduction;

    [SerializeField] private Language_DataSO FireDamage;
    [SerializeField] private Language_DataSO IceDamage;
    [SerializeField] private Language_DataSO LightningDamage;

    [SerializeField] private Language_DataSO Armor;
    [SerializeField] private Language_DataSO Evasion;

    [SerializeField] private Language_DataSO IceResistance;
    [SerializeField] private Language_DataSO FireResistance;
    [SerializeField] private Language_DataSO LightningResistance;

    [SerializeField] private Language_DataSO MaxHealthDes;
    [SerializeField] private Language_DataSO HealthRegenerationDes;

    [SerializeField] private Language_DataSO StrengthDes;
    [SerializeField] private Language_DataSO AgilityDes;
    [SerializeField] private Language_DataSO IntelligenceDes;
    [SerializeField] private Language_DataSO VitalityDes;

    [SerializeField] private Language_DataSO AttackSpeedDes;
    [SerializeField] private Language_DataSO PhysicalDamageDes;
    [SerializeField] private Language_DataSO CriticalChanceDes;
    [SerializeField] private Language_DataSO CriticalPowerDes;
    [SerializeField] private Language_DataSO ArmorReductionDes;

    [SerializeField] private Language_DataSO FireDamageDes;
    [SerializeField] private Language_DataSO IceDamageDes;
    [SerializeField] private Language_DataSO LightningDamageDes;

    [SerializeField] private Language_DataSO ArmorDes;
    [SerializeField] private Language_DataSO EvasionDes;

    [SerializeField] private Language_DataSO IceResistanceDes;
    [SerializeField] private Language_DataSO FireResistanceDes;
    [SerializeField] private Language_DataSO LightningResistanceDes;

    public Language_DataSO GetStatTextByType(StatType type)
    {
        switch (type)
        {
            case StatType.MaxHealth: return MaxHealth;
            case StatType.HealthRegen: return HealthRegeneration;

            case StatType.Strength: return Strength;
            case StatType.Agility: return Agility;
            case StatType.Intelligence: return Intelligence;
            case StatType.Vitality: return Vitality;

            case StatType.AttackSpeed: return AttackSpeed;
            case StatType.PhysicalDamage: return PhysicalDamage;
            case StatType.CritChance: return CriticalChance;
            case StatType.CritPower: return CriticalPower;
            case StatType.ArmorReduction: return ArmorReduction;

            case StatType.FireDamage: return FireDamage;
            case StatType.IceDamage: return IceDamage;
            case StatType.LightningDamage: return LightningDamage;

            case StatType.Armor: return Armor;
            case StatType.Evasion: return Evasion;

            case StatType.IceResistance: return IceResistance;
            case StatType.FireResistance: return FireResistance;
            case StatType.LightningResistance: return LightningResistance;
            default: return null;
        }
    }

    public Language_DataSO GetStatToolTip(StatType type)
    {
        switch (type)
        {
            case StatType.MaxHealth: return MaxHealthDes;
            case StatType.HealthRegen: return HealthRegenerationDes;

            case StatType.Strength: return StrengthDes;
            case StatType.Agility: return AgilityDes;
            case StatType.Intelligence: return IntelligenceDes;
            case StatType.Vitality: return VitalityDes;

            case StatType.AttackSpeed: return AttackSpeedDes;
            case StatType.PhysicalDamage: return PhysicalDamageDes;
            case StatType.CritChance: return CriticalChanceDes;
            case StatType.CritPower: return CriticalPowerDes;
            case StatType.ArmorReduction: return ArmorReductionDes;

            case StatType.FireDamage: return FireDamageDes;
            case StatType.IceDamage: return IceDamageDes;
            case StatType.LightningDamage: return LightningDamageDes;

            case StatType.Armor: return ArmorDes;
            case StatType.Evasion: return EvasionDes;

            case StatType.IceResistance: return IceResistanceDes;
            case StatType.FireResistance: return FireResistanceDes;
            case StatType.LightningResistance: return LightningResistanceDes;
            default: return null;
        }
    }


    public bool IsPercentageStat(StatType type)
    {
        switch (type)
        {
            case StatType.CritChance:
            case StatType.CritPower:
            case StatType.ArmorReduction:
            case StatType.IceResistance:
            case StatType.FireResistance:
            case StatType.LightningResistance:
            case StatType.AttackSpeed:
            case StatType.Evasion:
                return true;
            default:
                return false;
        }
    }
}
