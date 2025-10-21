using Opsive.BehaviorDesigner.Runtime.Tasks;


public class Move : EnemyAction
{
    public override TaskStatus OnUpdate()
    {
        enemy.Setvelocity(enemy.moveSpeed * enemy.facingDir, enemy.rb.linearVelocity.y);

        if (enemy.wallDetected || !enemy.groundDetected)
        {
            enemy.Flip();
            return TaskStatus.Success;
        }

        return TaskStatus.Running;
    }
}