public class Sword_PierceState_3 : Sword_PierceState
{
    public Sword_PierceState_3(Sword sword, stateMachine stateMachine, string animBoolName) : base(sword, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        sword.trails[3].enabled = true;
    }

    public override void Exit()
    {
        base.Exit();

        sword.trails[3].enabled = false;
    }
}
