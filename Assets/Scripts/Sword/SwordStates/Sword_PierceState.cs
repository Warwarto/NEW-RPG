using UnityEngine;

public class Sword_PierceState : SwordState
{
    public Sword_PierceState(Sword sword, stateMachine stateMachine, string animBoolName) : base(sword, stateMachine, animBoolName)
    {
    }

   

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();              

        if (pierceDamageDuration < 0)
        {
            sword.swordFlying.HandlePierceDamage();

            if(rb.linearVelocity.magnitude > speedLevel[2])
                sword.swordFlying.HandlePierceDamage();

            pierceDamageDuration = .3f;
        }

        if (sword.swordFlying.shouldComeback)
            stateMachine.ChangeState(sword.flyingIdleState);

        if (rb.linearVelocity.magnitude < speedLevel[0])
            stateMachine.ChangeState(sword.flyingIdleState);
        else if (rb.linearVelocity.magnitude < speedLevel[1])
            stateMachine.ChangeState(sword.pierceState_1);
        else if (rb.linearVelocity.magnitude < speedLevel[2])
            stateMachine.ChangeState(sword.pierceState_2);
        else stateMachine.ChangeState(sword.pierceState_3);
    }
}
