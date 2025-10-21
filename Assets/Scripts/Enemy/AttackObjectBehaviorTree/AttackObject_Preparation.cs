using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.GraphDesigner.Runtime.Variables;
using UnityEngine;

public class AttackObject_Preparation : AttackObjectAction
{
    public SharedVariable<float> shootVelocity;

    private bool outGround;
    private Vector3 targetPosition;

    public override void OnStart()
    {
        base.OnStart();
        outGround = false;
        targetPosition = transform.position - attackObject.targetDir.normalized * 2;
    }

    public override TaskStatus OnUpdate()
    {
        if (!outGround)
        {
            outGround = LeaveGround();
            return TaskStatus.Running;
        }

        return TaskStatus.Success;
    }

    private bool LeaveGround()
    {
        attackObject.transform.position = Vector3.MoveTowards(transform.position, targetPosition, shootVelocity.Value * .5f * Time.deltaTime);

        if (Mathf.Abs(transform.position.x - targetPosition.x) < 0.1)
            return true;

        return false;
    }

}