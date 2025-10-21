using Opsive.BehaviorDesigner.Runtime.Tasks;

public class Battling : EnemyConditional
{
    public override TaskStatus OnUpdate()
    {
        if (enemy.target != null)
        {
            if (enemy.stateMachine.currentState != enemy.battleState)
                enemy.stateMachine.ChangeState(enemy.battleState);
            return TaskStatus.Success;
        }
        else
        {
            if(enemy.stateMachine.currentState == enemy.battleState)
                enemy.stateMachine.ChangeState(enemy.idleState);
            return TaskStatus.Failure;
        }
    }
}