using System;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Skill Data", fileName = "Skill data - ")]
public class Skill_DataSO : ScriptableObject
{
    [Header("Skill description")]
    public Language_DataSO displayName;
    public Language_DataSO description;

    public Sprite icon;

    [Header("Unlock & Upgrade")]
    public bool unlockedByDefault;
    public int cost;
    public SkillType skillType;
    public UpgradeData upgradeData;
}

[Serializable]
public class UpgradeData
{
    public SkillUpgradeType upgradeType;
    public float cooldown = 0;
    public DamageScaleData damageScaleData;
}