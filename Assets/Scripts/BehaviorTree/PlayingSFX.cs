using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.GraphDesigner.Runtime.Variables;
using UnityEngine;

public class PlayingSFX : ActionBase
{
    [SerializeField] private string audionName;
    public SharedVariable<float> interval;

    public override void OnStart()
    {
        base.OnStart();
        actionTimer = interval.Value;
    }

    public override TaskStatus OnUpdate()
    {
        base.OnUpdate();

        if (actionTimer > interval.Value)
        {
            sfx.PlaySFX(audionName);
            actionTimer = 0;
        }

        return TaskStatus.Running;
    }

    public override void OnEnd()
    {
        base.OnEnd();
        sfx.PlaySFX("");
    }
}