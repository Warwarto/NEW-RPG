using Opsive.BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

public class GroundDetected : EnemyConditional
{
    public override TaskStatus OnUpdate()
    {
        if (IsDetected())
            return TaskStatus.Success;
        else return TaskStatus.Failure;
    }

    private bool IsDetected()
    {
        return Physics2D.Raycast(enemy.groundCheck.position, Vector2.down, enemy.groundCheckDistance, enemy.whatIsGround);
    }
}