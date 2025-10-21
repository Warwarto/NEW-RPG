using Opsive.BehaviorDesigner.Runtime.Tasks.Actions;
public class AttackObjectAction : ActionNode
{
    protected AttackObject attackObject;

    public override void OnAwake()
    {
        base.OnAwake();
        attackObject = transform.parent.GetComponent<AttackObject>();
    }
}