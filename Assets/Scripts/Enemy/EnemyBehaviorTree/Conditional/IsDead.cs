using Opsive.BehaviorDesigner.Runtime.Tasks;

public class IsDead : EnemyConditional
{
    public override TaskStatus OnUpdate()
    {
        if (enemy.health.isDead)
            return TaskStatus.Success;
        return TaskStatus.Failure;
    }
}