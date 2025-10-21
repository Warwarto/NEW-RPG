using UnityEngine;

public class BlueWitch_DeadState : Enemy_DeadState
{
    private Collider2D col;

    public BlueWitch_DeadState(Enemy enemy, stateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
        col = enemy.GetComponent<Collider2D>();
    }

    public override void Enter()
    {
        col.enabled = false;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        stateMachine.SwitchOffStateMachine();
    }
}
