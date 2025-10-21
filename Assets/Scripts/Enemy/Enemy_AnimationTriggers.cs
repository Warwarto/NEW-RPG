using UnityEngine;

public class Enemy_AnimationTriggers : Entity_AnimationTriggers
{
    private Enemy enemy;
    protected Enemy_VFX vfx;
    protected Entity_Combat combat;

    protected override void Awake()
    {
        base.Awake();
        enemy = GetComponentInParent<Enemy>();
        vfx = GetComponentInParent<Enemy_VFX>();
        combat = GetComponentInParent<Entity_Combat>();
    }

    protected override void AttackTrigger()
    {
        combat.PerformAttack(out _);
    }

    private void EnableCounterWindow()
    {
        enemy.EnableCounterWindow(true);
        vfx.EnableAttackAlert(true);
    }

    private void DisableCounterWindow()
    {
        enemy.EnableCounterWindow(false);
        vfx.EnableAttackAlert(false);
    }
}
