using Opsive.BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

public class Retreat : EnemyAction
{
    public override TaskStatus OnUpdate()
    {
        base.OnUpdate();

        enemy.rb.linearVelocity = new Vector2(-DirectionToPlayer() * enemy.retreatVelocity.x, enemy.retreatVelocity.y);

        return TaskStatus.Success;
    }

    private int DirectionToPlayer()
    {
        if (enemy.target == null)
            return 0;
        return enemy.target.position.x > enemy.transform.position.x ? 1 : -1;
    }
}