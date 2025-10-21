using Opsive.BehaviorDesigner.Runtime.Tasks;
using Opsive.GraphDesigner.Runtime.Variables;
using UnityEngine;

public class AttackObject_Aiming : AttackObjectAction
{
    [SerializeField] private SharedVariable<float> aimingTime;
    private float actionTimer;

    public override void OnStart()
    {
        base.OnStart();
        actionTimer = 0;
    }

    public override TaskStatus OnUpdate()
    {
        base.OnUpdate();
        actionTimer += Time.deltaTime;
        if (actionTimer > aimingTime.Value && attackObject.canShoot)
            return TaskStatus.Success;

        Aiming();
        return TaskStatus.Running;
    }

    private void Aiming()
    {
        attackObject.targetDir = attackObject.target.position - transform.position;

        attackObject.FlipByTarget();

        Quaternion rot = Quaternion.FromToRotation(transform.right, attackObject.targetDir);
        attackObject.transform.rotation = rot * attackObject.transform.rotation;
    }
}