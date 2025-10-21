using UnityEngine;

public class Skeleton_SFX : Entity_SFX
{
    [SerializeField] private float walk;
    [SerializeField] private float battleWalk;

    protected override void Awake()
    {
        base.Awake();

        tree.SetVariableValue("sfx_walk_interval", walk);
        tree.SetVariableValue("sfx_battleWalk_interval", battleWalk);
    }
}
