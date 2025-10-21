using Opsive.BehaviorDesigner.Runtime.Tasks;

public class MoveTowardsTarget : EnemyAction
{
    public override TaskStatus OnUpdate()
    {
        base.OnUpdate();
        enemy.Setvelocity(enemy.battleMoveSpeed * DirectionToTarget(), enemy.rb.linearVelocity.y);
        return TaskStatus.Running;
    }

    private int DirectionToTarget()
    {
        if (enemy.target == null)
            return 0;
        return enemy.target.position.x > enemy.transform.position.x ? 1 : -1;
    }

}