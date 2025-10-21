using Opsive.BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

public class StopStunned : EnemyAction
{
    public override TaskStatus OnUpdate()
    {
        enemy.stunned = false;
        enemy.anim.SetTrigger("stunned");
        return TaskStatus.Success;
    }
}