using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.GraphDesigner.Runtime.Variables;
using UnityEngine;

public class MoveAndRebound : EnemyAction
{
    public SharedVariable<Vector3> direction;
    public SharedVariable<float> speed;
    public SharedVariable<float> duration;
    public SharedVariable<float> height;

    private Vector3 oriPosition;

    public override void OnStart()
    {
        base.OnStart();
        actionTimer = 0;
        oriPosition = enemy.anim.transform.localPosition;
    }

    public override TaskStatus OnUpdate()
    {
        base.OnUpdate();

        if (actionTimer > duration.Value)
            return TaskStatus.Success;
        Vector3 velocity = direction.Value * speed.Value;

        enemy.rb.linearVelocity = new Vector3(velocity.x * enemy.facingDir, velocity.y, velocity.z);
        enemy.anim.transform.localPosition = oriPosition +
            new Vector3(0, Mathf.Lerp(height.Value, 0,
            (1f - (2f * actionTimer / duration.Value)) * (1f - (2f * actionTimer / duration.Value))), 0);

        if (enemy.wallDetected) enemy.Flip();

        return TaskStatus.Running;
    }

    public override void OnEnd()
    {
        base.OnEnd();
        enemy.anim.transform.localPosition = oriPosition;
        enemy.rb.linearVelocity = Vector3.zero;
    }
}