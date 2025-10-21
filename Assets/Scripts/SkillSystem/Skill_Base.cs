using System.Collections.Generic;
using UnityEngine;

public class Skill_Base : MonoBehaviour
{
    public Player_SkillManager skillManager { get; private set; }
    public Player player { get; private set; }
    public DamageScaleData damageScaleData { get; private set; }

    [Header("General details")]
    [SerializeField] protected SkillType skillType;
    public List<SkillUpgradeType> upgradeTypes;
    [SerializeField] protected float cooldown;
    private float lastTimeUsed;

    protected virtual void Awake()
    {
        skillManager = GetComponentInParent<Player_SkillManager>();
        player = GetComponentInParent<Player>();
        lastTimeUsed -= cooldown;
        damageScaleData = new DamageScaleData();
    }

    public virtual void TryUseSkill() { }

    public void SetSkillUpgrade(Skill_DataSO skillData)
    {
        UpgradeData upgrade = skillData.upgradeData;
        upgradeTypes.Add(upgrade.upgradeType);
        cooldown = upgrade.cooldown;
        damageScaleData = upgrade.damageScaleData;

        player.ui.inGameUI.GetSkillSlot(skillType).SetupSkillSlot(skillData);

        ResetCooldown();
    }

    public virtual bool CanUseSkill()
    {
        if (upgradeTypes.Count == 0) return false;

        if (OnCoolDown())
        {
            Debug.Log("On cooldown!");
            return false;
        }

        return true;
    }

    public bool Unlocked(SkillUpgradeType upgradeToCheck) => upgradeTypes.Contains(upgradeToCheck);

    protected bool OnCoolDown() => Time.time < lastTimeUsed + cooldown;

    public void SetSkillOnCooldown()
    {
        lastTimeUsed = Time.time;
    }

    public void ReduceCooldownBy(float cooldownReduction) => lastTimeUsed += cooldownReduction;

    public void ResetCooldown()
    {
        lastTimeUsed = Time.time - cooldown;
    }

    public float GetCooldown() => Mathf.Clamp(cooldown - (Time.time - lastTimeUsed), 0, cooldown);
}
