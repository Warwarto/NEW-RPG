public class Sword_StayIdleState : Sword_IdleState
{
    public Sword_StayIdleState(Sword sword, stateMachine stateMachine, string animBoolName) : base(sword, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        if (sword.player.input.Player.Attack.WasPressedThisFrame()
         && sword.swordFlying.swordFlyingManager.Unlocked(SkillUpgradeType.SwordFlying_Attack))
            stateMachine.ChangeState(sword.attackState);

        if (sword.swordFlying.swordFlyingManager.GetDistanceBetweenMouseAndSword() > 3)
            stateMachine.ChangeState(sword.flyingIdleState);
    }
}
