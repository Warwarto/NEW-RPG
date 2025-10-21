using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.BehaviorDesigner.Runtime.Tasks.Actions;
using UnityEngine;

public class EnemyAction : ActionNode
{
    protected Enemy enemy;

    protected float actionTimer;

    public override void OnAwake()
    {
        enemy = transform.parent.GetComponent<Enemy>();
    }

    public override void OnStart()
    {
        actionTimer = 0;
    }

    public override TaskStatus OnUpdate()
    {
        actionTimer += Time.deltaTime;
        return TaskStatus.Success;
    }
}