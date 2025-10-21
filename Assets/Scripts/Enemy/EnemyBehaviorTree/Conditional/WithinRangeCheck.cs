using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.GraphDesigner.Runtime.Variables;
using UnityEngine;

public class WithinRangeCheck : EnemyConditional
{
    public SharedVariable<float> distanceMax;
    public SharedVariable<float> distanceMin;

    public override TaskStatus OnUpdate()
    {
        if (DistanceToTarget() > distanceMin.Value && DistanceToTarget() < distanceMax.Value)
            return TaskStatus.Success;

        return TaskStatus.Failure;
    }

    protected float DistanceToTarget()
    {
        if (enemy.target == null)
            return float.MaxValue;

        return Mathf.Abs(enemy.target.position.x - transform.position.x);
    }
}