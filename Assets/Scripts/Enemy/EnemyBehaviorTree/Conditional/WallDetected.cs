using Opsive.BehaviorDesigner.Runtime.Tasks;
using UnityEngine;
public class WallDetected : EnemyConditional
{
    public override TaskStatus OnUpdate()
    {
        if (IsDetected())
            return TaskStatus.Success;
        else return TaskStatus.Failure;
    }

    private bool IsDetected()
    {
        return Physics2D.Raycast(enemy.primaryWallCheck.position, Vector2.right * enemy.facingDir, enemy.wallCheckDistance, enemy.whatIsGround);
    }
}