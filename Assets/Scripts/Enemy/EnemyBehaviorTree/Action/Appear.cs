using Opsive.BehaviorDesigner.Runtime.Tasks;

public class Appear : EnemyAction
{
    public override TaskStatus OnUpdate()
    {
        enemy.anim.SetTrigger("appear");
        return TaskStatus.Success;
    }
}