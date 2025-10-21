public class Skeleton_Combat : Entity_Combat
{
    public override void PerformAttack(out bool targetGotHit)
    {
        sfx.PlaySFX("skeleton_attack");

        base.PerformAttack(out targetGotHit);
    }
}
