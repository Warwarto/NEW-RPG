using UnityEngine;

public class Player_WeaknessState : PlayerState
{
    public Player_WeaknessState(Player player, stateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.input.Player.Disable();
    }

    public override void Update()
    {
        base.Update();

        if (triggerCalled) 
            stateMachine.ChangeState(player.idleState);
    }

    public override void Exit()
    {
        base.Exit();

        player.input.Player.Enable();
    }
}
