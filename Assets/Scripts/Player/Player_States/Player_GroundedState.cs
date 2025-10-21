public class Player_GroundedState : PlayerState
{
    public Player_GroundedState(Player player, stateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();

        if (!player.canDashInAir) player.SetCanDashInAir(true);

        if (input.Player.Jump.WasPressedThisFrame())
            stateMachine.ChangeState(player.jumpState);

        if (rb.linearVelocity.y < 0 && player.groundDetected == false)
            stateMachine.ChangeState(player.fallState);

        if (player.skillManager.swordFlying.currentSword == null)
        {
            if (input.Player.Attack.WasPressedThisFrame())
                stateMachine.ChangeState(player.basicAttackState);

            if (input.Player.CounterAttack.WasPressedThisFrame())
                stateMachine.ChangeState(player.counterAttackState);

            if (input.Player.Skill_2.WasPressedThisFrame() && skillManager.swordThrow.CanUseSkill())
                stateMachine.ChangeState(player.swordThrowState);
        }
    }

    public override void Exit()
    {
        base.Exit();

        player.ResetJumpDelay();
    }
}


