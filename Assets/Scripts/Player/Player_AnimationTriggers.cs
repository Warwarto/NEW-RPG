using UnityEngine;

public class Player_AnimationTriggers : Entity_AnimationTriggers
{
    private Player_Combat combat;
    private Animator anim;

    protected override void Awake()
    {
        base.Awake();
        combat = GetComponentInParent<Player_Combat>();
        anim = GetComponent<Animator>();
    }

    protected override void AttackTrigger()
    {
        if (anim.GetBool("jumpAttack"))
            combat.PerformAttack(out _);

        else combat.PerformAttack(out _);
    }

    private void ThrowSword() => Player.instance.skillManager.swordThrow.ThrowSword();
}
