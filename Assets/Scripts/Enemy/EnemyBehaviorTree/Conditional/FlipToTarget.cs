using Opsive.BehaviorDesigner.Runtime.Tasks;

public class FlipToTarget : EnemyAction
{
    public override TaskStatus OnUpdate()
    {
        if (DirectionToTarget() != enemy.facingDir)
            enemy.Flip();

        return TaskStatus.Success;
    }

    private int DirectionToTarget()
    {
        if (enemy.target == null)
            return 0;
        return enemy.target.position.x > enemy.transform.position.x ? 1 : -1;
    }

}