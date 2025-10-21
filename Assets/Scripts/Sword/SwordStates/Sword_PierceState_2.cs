using UnityEngine;

public class Sword_PierceState_2 : Sword_PierceState
{
    public Sword_PierceState_2(Sword sword, stateMachine stateMachine, string animBoolName) : base(sword, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        sword.trails[2].enabled = true;
    }

    public override void Exit()
    {
        base.Exit();

        sword.trails[2].enabled = false;
    }
}
