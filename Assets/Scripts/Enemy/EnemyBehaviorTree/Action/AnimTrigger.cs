using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.BehaviorDesigner.Runtime.Tasks.Actions;
using Opsive.GraphDesigner.Runtime.Variables;
using UnityEngine;

public class AnimTrigger : ActionNode
{
    public SharedVariable<Animator> anim;
    [SerializeField] private string animTriggerName;

    public override TaskStatus OnUpdate()
    {
        anim.Value.SetTrigger(animTriggerName);
        return TaskStatus.Success;
    }
}