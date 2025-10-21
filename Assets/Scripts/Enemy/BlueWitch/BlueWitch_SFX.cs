using UnityEngine;

public class BlueWitch_SFX : Entity_SFX
{
    [Header("SFX Interval")]
    [SerializeField] private float hatFly;

    protected override void Awake()
    {
        base.Awake();

        tree.SetVariableValue("sfx_hatFly_interval", hatFly);
    }
}
