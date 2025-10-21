public class Player_FallState : Player_AiredState
{
    public Player_FallState(Player player, stateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();

        if (player.canJump && input.Player.Jump.WasPressedThisFrame())
            player.stateMachine.ChangeState(player.jumpState);

        if (player.wallDetected)
            stateMachine.ChangeState(player.wallSlideState);

        if (player.groundDetected)
        {
            player.sfx.PlaySFX("player_landing");
            stateMachine.ChangeState(player.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
