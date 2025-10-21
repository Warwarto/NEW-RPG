using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.BehaviorDesigner.Runtime.Tasks.Actions;
using UnityEngine;

public class HealthBarEnable : ActionNode
{
    [SerializeField] private bool enable;

    public override TaskStatus OnUpdate()
    {
        UI.instance.inGameUI.SetBossHealthBar(enable);
        return TaskStatus.Success;
    }
}