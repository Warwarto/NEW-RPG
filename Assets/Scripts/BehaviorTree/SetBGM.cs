using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.BehaviorDesigner.Runtime.Tasks.Actions;
using UnityEngine;

public class SetBGM : ActionNode
{
    [SerializeField]private string bgmName;
    [SerializeField]private bool bgmReset;

    public override TaskStatus OnUpdate()
    {
        if (bgmReset) AudioManager.instance.NextBGM("BGM_mainMenu");
        else AudioManager.instance.NextBGM(bgmName);

        return TaskStatus.Success;
    }
}