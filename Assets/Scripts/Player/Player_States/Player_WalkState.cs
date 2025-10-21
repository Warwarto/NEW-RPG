using UnityEngine;

public class Player_WalkState : Player_GroundedState
{
    public Player_WalkState(Player player, stateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {
    }

    private float timer;

    public override void Enter()
    {
        base.Enter();
        timer = player.moveAudioInterval;
    }

    public override void Update()
    {
        base.Update();

        if (player.moveInput.x == 0 || player.wallDetected)
            stateMachine.ChangeState(player.idleState);

        player.Setvelocity(player.moveInput.x * player.moveSpeed, rb.linearVelocity.y);

        timer += Time.deltaTime;
        if (timer > player.moveAudioInterval)
        {
            player.sfx.PlaySFX("player_walk");
            timer = 0f;
        }
    }
}
