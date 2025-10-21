using Opsive.BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using UnityEngine;

public class IsStunned : EnemyConditional
{
    public override TaskStatus OnUpdate()
    {
        if (enemy.stunned)
            return TaskStatus.Success;
        
        return TaskStatus.Failure;
    }

}