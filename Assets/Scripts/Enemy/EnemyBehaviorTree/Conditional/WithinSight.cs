using Opsive.BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

public class WithinSight : EnemyConditional
{
    private float raycastInterval = 10;

    public override TaskStatus OnUpdate()
    {
        base.OnUpdate();

        Transform target;

        bool findTarget = (target = PlayerDetected().transform);

        if (findTarget)
        {
            enemy.target = target;
            return TaskStatus.Success;
        }
        else return TaskStatus.Failure;
    }

    private RaycastHit2D PlayerDetected()
    {
        Vector3 down = Vector3.down;
        float sightAngle = enemy.sightAngleMin;

        while (sightAngle <= enemy.sightAngleMax)
        {
            Vector3 raycastTarget = Quaternion.AngleAxis(transform.right.x * sightAngle, Vector3.forward) * down;

            RaycastHit2D hit = Physics2D.Raycast(transform.position, (Vector2)raycastTarget,
                enemy.sightRange, enemy.whatIsPlayer | enemy.whatIsGround);
            sightAngle += raycastInterval;

            if (hit.collider != null && hit.collider.gameObject.layer == LayerMask.NameToLayer("Player"))
                return hit;
        }
        return default;
    }
}