using Opsive.BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

public class ZeroXVelocity : EnemyAction
{
    public override TaskStatus OnUpdate()
    {
        base.OnUpdate();
        enemy.Setvelocity(0, enemy.rb.linearVelocity.y);
        return TaskStatus.Success;
    }
}