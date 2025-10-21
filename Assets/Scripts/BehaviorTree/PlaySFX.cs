using Opsive.BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

public class PlaySFX : ActionBase
{
    [SerializeField] private string audionName;

    public override TaskStatus OnUpdate()
    {
        sfx.PlaySFX(audionName);

        return TaskStatus.Success;
    }
}