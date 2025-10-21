public class Player_AiredState : PlayerState
{
    public Player_AiredState(Player player, stateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        if (rb.linearVelocity.y < 0 && stateMachine.currentState != player.dashState)
            stateMachine.ChangeState(player.fallState);

        if (player.moveInput.x != 0)
            player.Setvelocity(player.moveInput.x * player.moveSpeed * player.inAirMoveMultiplier, rb.linearVelocity.y);

        if (input.Player.Attack.WasPressedThisFrame())
            stateMachine.ChangeState(player.jumpAttackState);

        if (player.groundDetected && rb.linearVelocity.y == 0)
            stateMachine.ChangeState(player.idleState);
    }
}
