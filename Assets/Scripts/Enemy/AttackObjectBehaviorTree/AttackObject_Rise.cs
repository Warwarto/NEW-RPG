using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.GraphDesigner.Runtime.Variables;
using UnityEngine;

public class AttackObject_Rise : AttackObjectAction
{
    [SerializeField] private SharedVariable<float> height;
    [SerializeField] private SharedVariable<float> speed;

    private Vector3 endPosition;

    public override void OnStart()
    {
        base.OnStart();
        endPosition = transform.position + new Vector3(0, height.Value, 0);
        ResetHat();
    }

    public override TaskStatus OnUpdate()
    {
        if (Mathf.Abs(transform.position.y - endPosition.y) < 0.01)
            return TaskStatus.Success;

        RiseSlowly();

        return TaskStatus.Running;
    }

    private void ResetHat()
    {
        if (!attackObject.facingRight)
            attackObject.Flip();

        attackObject.transform.rotation = Quaternion.identity;
    }

    private void RiseSlowly()
    {
        attackObject.transform.position = Vector3.MoveTowards(transform.position, endPosition, speed.Value * Time.deltaTime);
    }
}