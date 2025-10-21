public class Player_JumpAttackState : PlayerState
{
    public Player_JumpAttackState(Player player, stateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    private bool touchedGround;
    private bool setJumpAttackVelocity;
    public override void Enter()
    {
        base.Enter();
        touchedGround = false;
        setJumpAttackVelocity = false;
    }

    public override void Update()
    {
        base.Update();

        if (setJumpAttackVelocity == false)
        {
            setJumpAttackVelocity = true;
            player.Setvelocity(player.jumpAttackVelocity.x * player.facingDir, player.jumpAttackVelocity.y);
        }

        if (player.groundDetected && touchedGround == false)
        {
            touchedGround = true;
            anim.SetTrigger("jumpAttackTrigger");
            player.Setvelocity(0, rb.linearVelocity.y);
        }

        if (triggerCalled && player.groundDetected)
            stateMachine.ChangeState(player.idleState);
    }
}
