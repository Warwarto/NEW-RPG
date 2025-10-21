using Opsive.BehaviorDesigner.Runtime.Tasks;

public class Idle : EnemyAction
{
    public override TaskStatus OnUpdate()
    {
        base.OnUpdate();

        if (actionTimer > enemy.idleTime)
            return TaskStatus.Failure;
        
        return TaskStatus.Running;
    }
}