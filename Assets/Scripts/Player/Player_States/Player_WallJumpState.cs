public class Player_WallJumpState : PlayerState
{
    public Player_WallJumpState(Player player, stateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        stateTimer = player.wallJumpTimer;

        player.Setvelocity(player.wallJumpForce.x * (-player.facingDir), player.wallJumpForce.y);

        player.sfx.PlaySFX("player_jump");
    }

    public override void Update()
    {
        base.Update();

        if (player.wallDetected)
            stateMachine.ChangeState(player.wallSlideState);

        if (rb.linearVelocity.y < 0 || stateTimer < 0)
            stateMachine.ChangeState(player.airedState);
    }
}
