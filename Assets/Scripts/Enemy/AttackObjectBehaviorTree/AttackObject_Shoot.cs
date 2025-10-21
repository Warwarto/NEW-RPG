using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.GraphDesigner.Runtime.Variables;
using UnityEngine;

public class AttackObject_Shoot : AttackObjectAction
{
    public SharedVariable<float> shootVelocity;
    private bool shoot;

    public override void OnStart()
    {
        base.OnStart();
        shoot = false;
    }

    public override TaskStatus OnUpdate()
    {
        base.OnUpdate();
        if (attackObject.touchedGround == false)
        {
            if (!shoot)
                shoot = Shoot(attackObject.targetDir);
            return TaskStatus.Running;
        }

        return TaskStatus.Success;
    }

    private bool Shoot(Vector3 targetDir)
    {
        attackObject.rb.linearVelocity = shootVelocity.Value * targetDir;
        return true;
    }
}