using Unity.VisualScripting;
using UnityEngine;

public class Player_WallSlideState : PlayerState
{
    public Player_WallSlideState(Player player, stateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        player.SetCanDashInAir(true);

        HandleWallSlideSpeed();

        if (input.Player.Jump.WasPressedThisFrame())
            stateMachine.ChangeState(player.wallJumpState);

        if(player.wallDetected == false)
            stateMachine.ChangeState(player.fallState);

        if (player.groundDetected)
        {
            stateMachine.ChangeState(player.idleState);
            if(player.facingDir != player.moveInput.x)
                player.Flip();
        }

    }

    private void HandleWallSlideSpeed()
    {
        if (player.moveInput.y < 0)
            player.Setvelocity(player.moveInput.x, rb.linearVelocity.y);
        else
            player.Setvelocity(player.moveInput.x, rb.linearVelocity.y * player.wallSlideMultiplier);
    }
}
