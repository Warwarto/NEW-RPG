public class Player_CounterAttackState : PlayerState
{
    private Player_Combat combat;
    private bool counteredSomebody;
    private bool audioPlayed;

    public Player_CounterAttackState(Player player, stateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        combat = player.GetComponent<Player_Combat>();
    }

    public override void Enter()
    {
        base.Enter();
        counteredSomebody = false;

        stateTimer = combat.GetCounterRecoveryDuration();
        audioPlayed = false;

        player.sfx.PlaySFX("player_counterAttack");
    }

    public override void Update()
    {
        base.Update();

        player.Setvelocity(0, rb.linearVelocity.y);

        counteredSomebody ^= combat.CounterAttackPerformed();

        if (triggerCalled)
            stateMachine.ChangeState(player.idleState);

        if (counteredSomebody && !audioPlayed)
        {
            anim.SetTrigger("counterAttackTrigger");
            player.sfx.PlaySFX("player_countered");
            audioPlayed = true;
        }
        else if (stateTimer < 0 && !counteredSomebody)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}
