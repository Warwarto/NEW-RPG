using Opsive.BehaviorDesigner.Runtime.Tasks;

using UnityEngine;
public class StartStunned : EnemyAction
{
    public override TaskStatus OnUpdate()
    {
        enemy.anim.SetTrigger("stunned");
        enemy.canBeStunned = false;
        return TaskStatus.Success;
    }
}