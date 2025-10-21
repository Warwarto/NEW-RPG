using UnityEngine;

public class Sword_SpinState : Sword_IdleState
{
    public Sword_SpinState(Sword sword, stateMachine stateMachine, string animBoolName) : base(sword, stateMachine, animBoolName)
    {
    }

    private float spinDuration;
    private float spinAttackPerSecond;

    private float spinTimer;
    private float spinDamageTimer;

    public override void Enter()
    {
        base.Enter();
        spinDuration = sword.player.skillManager.swordFlying.GetSpinDurantion();
        spinAttackPerSecond = sword.player.skillManager.swordFlying.GetSpinAttacksPerSecond();

        spinTimer = Time.time;
        spinDamageTimer = 0;
    }

    public override void Update()
    {
        base.Update();

        spinDamageTimer -= Time.deltaTime;

        if (spinDamageTimer < 0)
        {
            sword.swordFlying.HandleSpinDamage();
            spinDamageTimer = 1f / spinAttackPerSecond;
        }

        if (spinTimer + spinDuration < Time.time || sword.player.input.Player.CounterAttack.WasPressedThisFrame())
            stateMachine.ChangeState(sword.stayIdleState);
    }
}
