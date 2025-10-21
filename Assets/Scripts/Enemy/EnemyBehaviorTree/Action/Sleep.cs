using Opsive.BehaviorDesigner.Runtime.Tasks;

public class Sleep : EnemyAction
{
    public override TaskStatus OnUpdate()
    {
        return TaskStatus.Success;
    }
}