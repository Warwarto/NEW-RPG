using Opsive.BehaviorDesigner.Runtime.Tasks;

public class BlueWitch_HatShoot : BlueWitchAction
{
    public override TaskStatus OnUpdate()
    {
        base.OnUpdate();
        blueWitch.HatShoot();
        return TaskStatus.Success;
    }
}