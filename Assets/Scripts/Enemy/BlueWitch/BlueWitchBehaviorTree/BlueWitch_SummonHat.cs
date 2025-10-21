using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.GraphDesigner.Runtime.Variables;
using UnityEngine;

public class BlueWitch_SummonHat : BlueWitchAction
{
    public SharedVariable<Transform> appear;

    public override TaskStatus OnUpdate()
    {
        blueWitch.SummonHat(appear.Value.position);

        return TaskStatus.Success;
    }
}