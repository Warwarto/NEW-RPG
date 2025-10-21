using Opsive.BehaviorDesigner.Runtime.Tasks.Actions;

public class BlueWitchAction : ActionNode
{
    protected Enemy_BlueWitch blueWitch;

    protected float actionTimer;

    public override void OnAwake()
    {
        blueWitch = transform.parent.GetComponent<Enemy_BlueWitch>();
    }
}