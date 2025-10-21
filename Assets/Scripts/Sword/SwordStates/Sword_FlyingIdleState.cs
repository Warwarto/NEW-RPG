using UnityEditor;
using UnityEngine;

public class Sword_FlyingIdleState : Sword_IdleState
{
    public Sword_FlyingIdleState(Sword sword, stateMachine stateMachine, string animBoolName) : base(sword, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        sword.trail.enabled = true;
    }

    public override void Update()
    {
        base.Update();

        if (sword.swordFlying.swordFlyingManager.GetDistanceBetweenMouseAndSword() < 2)
            stateMachine.ChangeState(sword.stayIdleState);

        if (rb.linearVelocity.magnitude > speedLevel[0] && !sword.swordFlying.shouldComeback)
            stateMachine.ChangeState(sword.pierceState);
    }

    public override void Exit()
    {
        base.Exit();

        sword.trail.enabled = false;
    }
}
