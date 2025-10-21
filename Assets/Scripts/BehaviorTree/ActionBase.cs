using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.BehaviorDesigner.Runtime.Tasks.Actions;
using UnityEngine;

public class ActionBase : ActionNode
{
    protected Entity_SFX sfx;

    protected float actionTimer;

    public override void OnAwake()
    {
        base.OnAwake();

        sfx = transform.parent.GetComponent<Entity_SFX>();
    }

    public override void OnStart()
    {
        base.OnStart();
        actionTimer = 0;
    }

    public override TaskStatus OnUpdate()
    {
        actionTimer += Time.deltaTime;

        return TaskStatus.Success;
    }
}