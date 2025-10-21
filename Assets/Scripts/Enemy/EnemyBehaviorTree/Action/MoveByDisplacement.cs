using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.GraphDesigner.Runtime.Variables;
using UnityEngine;

public class MoveByDisplacement : EnemyAction
{
    public SharedVariable<Vector3> displacement;
    public SharedVariable<float> speed;

    private Vector3 startPosition;
    private Vector3 endPosition;

    public override void OnStart()
    {
        startPosition = transform.position;
        endPosition = transform.position + new Vector3(enemy.facingDir * displacement.Value.x, displacement.Value.y, displacement.Value.z);
    }

    public override TaskStatus OnUpdate()
    {
        if (Mathf.Abs(transform.position.x - endPosition.x) < 0.01)
            return TaskStatus.Success;

        enemy.transform.position = Vector3.MoveTowards(transform.position, endPosition, speed.Value * Time.deltaTime);
        return TaskStatus.Running;
    }
}