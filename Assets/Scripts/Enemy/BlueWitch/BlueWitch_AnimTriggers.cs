public class BlueWitch_AnimTriggers : Enemy_AnimationTriggers
{
    private BlueWitch_SFX sfx;

    protected override void Awake()
    {
        base.Awake();
        sfx = GetComponentInParent<BlueWitch_SFX>();
    }

    private void SFX_Attack() => sfx.PlaySFX("blueWitch_attack");
}
