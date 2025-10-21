public class Sword_IdleState : SwordState
{
    public Sword_IdleState(Sword sword, stateMachine stateMachine, string animBoolName) : base(sword, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();
        if (sword.player.input.Player.CounterAttack.WasPressedThisFrame()
         && sword.swordFlying.swordFlyingManager.Unlocked(SkillUpgradeType.SwordFlying_Spin))
            stateMachine.ChangeState(sword.spinState);
    }
}
