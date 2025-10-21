using UnityEngine;

public class Player_SwordThrowState : PlayerState
{
    public Player_SwordThrowState(Player player, stateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        skillManager.swordThrow.EnableDots(true);
    }

    public override void Update()
    {
        base.Update();

        Vector2 dirToMouse = DirectionToMouse();

        player.Setvelocity(0, rb.linearVelocity.y);

        player.HandleFlip(dirToMouse.x);

        skillManager.swordThrow.PredictTrajectory(dirToMouse);

        if (input.Player.Attack.WasPressedThisFrame())
        {
            anim.SetTrigger("swordThrowTrigger");

            skillManager.swordThrow.EnableDots(false);

            skillManager.swordThrow.ConfirmTrajectory(dirToMouse);
        }

        if (input.Player.Skill_2.WasReleasedThisFrame() || triggerCalled)
            stateMachine.ChangeState(player.idleState);
    }

    public override void Exit()
    {
        base.Exit();

        skillManager.swordThrow.EnableDots(false);
    }

    private Vector2 DirectionToMouse()
    {
        Vector2 playerPosition = player.transform.position;
        Vector2 worldMousePosition = GetWorldMousePosition();

        Vector2 direction = worldMousePosition - playerPosition;

        return direction.normalized;
    }
}
