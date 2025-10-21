using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Default Stat Setup", fileName = "Default Stat Setup")]
public class Stat_SetupSO : ScriptableObject
{
    [Header("Resources")]
    public float maxHealth = 100;
    public float healthRegen = 0;

    [Header("offense Phyiscal Damage")]
    public float attackSpeed = 1;
    public float physicalDamage = 10;
    public float critChance;
    public float critPower = 150;
    public float armorReduction = 0;

    [Header("offense Elemental Damage")]
    public float fireDamage = 0;
    public float iceDamage = 0;
    public float lightningDamage = 0;

    [Header("Defense Phyiscal Damage")]
    public float armor = 0;
    public float evasion = 0;

    [Header("Defense Elemental Damage")]
    public float fireResistance = 0;
    public float iceResistance = 0;
    public float lightningResistance = 0;

    [Header("major")]
    public float strength = 0;
    public float agility = 0;
    public float intelligence = 0;
    public float vitality = 0;
}
