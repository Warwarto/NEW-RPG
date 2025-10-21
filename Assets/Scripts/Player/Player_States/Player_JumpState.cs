using UnityEngine;

public class Player_JumpState : Player_AiredState
{
    public Player_JumpState(Player player, stateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    private bool canRise;

    public override void Enter()
    {
        base.Enter();

        canRise = true;

        player.Setvelocity(rb.linearVelocity.x, player.jumpForce);

        player.sfx.PlaySFX("player_jump");
    }

    public override void Update()
    {
        base.Update();

        if (input.Player.Jump.WasReleasedThisFrame())
        {
            canRise = false;
        }

        if (canRise == false && rb.linearVelocity.y > 0)
        {
            player.rb.AddForce(Vector2.down * player.jumpResForce);
        }
    }
}

