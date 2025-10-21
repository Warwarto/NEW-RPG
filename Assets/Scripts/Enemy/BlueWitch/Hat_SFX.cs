using UnityEngine;

public class Hat_SFX : Entity_SFX
{
    [Header("SFX Interval")]
    [SerializeField] private float aiming;

    protected override void Awake()
    {
        base.Awake();
        tree.SetVariableValue("sfx_aiming_interval", aiming);
    }
}
