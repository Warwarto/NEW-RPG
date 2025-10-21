using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.BehaviorDesigner.Runtime.Tasks.Conditionals;
using UnityEngine;

public class EnemyConditional : ConditionalNode
{
    protected Enemy enemy;
    protected float conditionalTimer;

    public override void OnAwake()
    {
        enemy = transform.parent.GetComponent<Enemy>();

        conditionalTimer = 0;
    }

    public override TaskStatus OnUpdate()
    {
        base.OnUpdate();
        conditionalTimer += Time.deltaTime;
        return TaskStatus.Success;
    }
}