using Opsive.BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

public class BlueWitch_HatDisappear :BlueWitchAction
{
    public override TaskStatus OnUpdate()
    {
        base.OnUpdate();

        blueWitch.HatDisappear();

        return TaskStatus.Success;
    }
}