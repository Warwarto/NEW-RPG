public class Enemy_Skeleton : Enemy, ICounterable
{
    public bool CanBeCountered => canBeStunned;

    protected override void Awake()
    {
        base.Awake();

        idleState = new Enemy_IdleState(this, stateMachine, "patrol");
        battleState = new Enemy_BattleState(this, stateMachine, "battle");
        deadState = new Enemy_DeadState(this, stateMachine, "patrol");
    }

    public void HandleCounter()
    {
        stunned = true;
        vfx.EnableAttackAlert(false);
    }
}
