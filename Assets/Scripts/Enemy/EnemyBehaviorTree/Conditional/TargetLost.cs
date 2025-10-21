using Opsive.BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

public class TargetLost : EnemyConditional
{
    public override TaskStatus OnUpdate()
    {
        if (enemy.target == null)
            return TaskStatus.Failure;

        float distance2 = GetSqrVector3(transform.position - enemy.target.position);
        if (distance2 > enemy.targetLostDistance * enemy.targetLostDistance)
        {
            enemy.target = null;
            return TaskStatus.Success;
        }

        return TaskStatus.Failure;
    }

    private float GetSqrVector3(Vector3 vector)
    {
        float x = vector.x * vector.x;
        float y = vector.y * vector.y;
        float z = vector.z * vector.z;
        return x + y + z;
    }
}