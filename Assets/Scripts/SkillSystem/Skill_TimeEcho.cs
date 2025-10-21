using UnityEngine;

public class Skill_TimeEcho : Skill_Base
{
    [SerializeField] private GameObject timeEchoPrefab;
    [SerializeField] private float timeEchoDuration;

    [Header("Attack Upgrades")]
    [SerializeField] private int maxAttacks = 3;
    [SerializeField] private float duplicateChance = .3f;

    [Header("Healwisp Upgrades")]
    [SerializeField] private float damagePercentHealed = .3f;
    [SerializeField] private float cooldownReducedInSeconds;

    public float GetPercentOfDamageHealed()
    {
        if (ShouldBeWisp()) return damagePercentHealed;
        return 0;
    }

    public float GetCooldownReduceInSeconds()
    {
        if (upgradeTypes.Contains(SkillUpgradeType.TimeEcho_cooldownwisp)) return cooldownReducedInSeconds;
        return 0;
    }

    public bool CanRemoveNegativeEffects()
    {
        return upgradeTypes.Contains(SkillUpgradeType.TimeEcho_cleansewisp);
    }

    public bool ShouldBeWisp()
    {
        return upgradeTypes.Contains(SkillUpgradeType.TimeEcho_Healwisp);
    }

    public float GetDuplicateChance()
    {
        if (upgradeTypes.Contains(SkillUpgradeType.TimeEcho_ChanceToDuplicate))
            return duplicateChance;

        return 0;
    }

    public int GetMaxAttacks()
    {
        if (upgradeTypes.Contains(SkillUpgradeType.TimeEcho_MultiAttack))
            return maxAttacks;

        if (upgradeTypes.Contains(SkillUpgradeType.TimeEcho_SingleAttack))
            return 1;

        return 0;
    }

    public float GetEchoDuration()
    {
        return timeEchoDuration;
    }

    public override void TryUseSkill()
    {
        if (!CanUseSkill()) return;

        CreateTimeEcho();
        SetSkillOnCooldown();
    }

    public void CreateTimeEcho(Vector3? targetPosition = null)
    {
        Vector3 position = targetPosition ?? transform.position;

        GameObject timeEcho = Instantiate(timeEchoPrefab, position, Quaternion.identity);
        timeEcho.GetComponent<SkillObject_TimeEcho>().SetupEcho(this);
    }
}
