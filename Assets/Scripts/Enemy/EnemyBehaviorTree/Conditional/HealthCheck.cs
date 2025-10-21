using Opsive.BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

public class HealthCheck : EnemyConditional
{
    [Range(0, 1)]
    [SerializeField] private float healthPercent;

    public override TaskStatus OnUpdate()
    {
        if (enemy.health.GetHealthPercent() < healthPercent)
            return TaskStatus.Success;

        return TaskStatus.Failure;
    }
}