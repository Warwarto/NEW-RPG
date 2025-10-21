using UnityEngine;

public class Skill_SwordFlying : Skill_Base
{
    public GameObject sword;
    [SerializeField] private float swordAppearPosition = 1;
    public SkillObject_SwordFlying currentSword { get; private set; }
    public Vector2 mousePosition{ get; private set; }

    [Header("Speed Upgrades")]
    [SerializeField] private float[] powerLevel = new float[3];
    public float originalForce = 100;
    public float resistance = 10;

    [Header("Attack Upgrades")]
    [SerializeField] private float spinDuration = 3;
    [SerializeField] private float spinAttacksPerSecond = 3;


    public override void TryUseSkill()
    {
        if (!CanUseSkill()) return;

        GameObject newsword = Instantiate(sword, GetSwordAppearPosition(), Quaternion.identity);

        currentSword = newsword.GetComponent<SkillObject_SwordFlying>();

        currentSword.SetupFlyingSword(this);
    }

    public override bool CanUseSkill()
    {
        if (currentSword != null)
        {
            currentSword.GetSwordBackToPlayer();
            return false;
        }

        return base.CanUseSkill();
    }

    public float GetDistanceBetweenMouseAndSword() => GetSwordToMouseDir().magnitude;

    public Vector2 GetSwordToMouseDir() => mousePosition - currentSword.GetSwordPosition();

    public void GetMousePosition(Vector2 mousePositionInScreen) => mousePosition = mousePositionInScreen;

    public float GetPower()
    {
        if (Unlocked(SkillUpgradeType.SwordFlying_Pierce))
            return powerLevel[2];
        else if (Unlocked(SkillUpgradeType.SwordFlying_SpeedUp))
            return powerLevel[1];
        else if (Unlocked(SkillUpgradeType.SwordFlying))
            return powerLevel[0];

        return 0;
    }

    public float[] GetSpeedLevel()
    {
        int length = powerLevel.Length;
        float[] speedLevel = new float[length];

        for (int i = 0; i < length; i++)
        {
            speedLevel[i] = powerLevel[i] / resistance * .8f;
        }

        return speedLevel;
    }

    private Vector3 GetSwordAppearPosition()
    {
        Vector3 position = player.transform.position;

        position.x += player.facingDir == 1 ? swordAppearPosition : -swordAppearPosition;

        return position;
    }

    public float GetSpinDurantion() => spinDuration;

    public float GetSpinAttacksPerSecond() => spinAttacksPerSecond;
}
