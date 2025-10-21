using UnityEngine;

public class SwordState : EntityState
{
    protected Sword sword;

    public SwordState(Sword sword, stateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.sword = sword;
        anim = sword.anim;
        rb = sword.rb;
    }


    protected float pierceDamageDuration = 0;
    protected float[] speedLevel;

    public override void Enter()
    {
        base.Enter();
        stats = sword.swordFlying.player.stats;

        for (int i = 0; i < sword.trails.Length; i++) 
            sword.trails[i].enabled = false;

        speedLevel = sword.swordFlying.swordFlyingManager.GetSpeedLevel();
    }

    public override void Update()
    {
        base.Update();

        pierceDamageDuration -= Time.deltaTime;
    }
}
