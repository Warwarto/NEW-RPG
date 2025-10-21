using UnityEngine;

public class Enemy_VFX : Entity_VFX
{
    [Header("Counter Attack Window")]
    [SerializeField] private GameObject attackAlert;

    [Header("Skill VFX")]
    public GameObject cloudVfx;

    public override void Awake()
    {
        base.Awake();
        EnableAttackAlert(false);
    }

    public void EnableAttackAlert(bool enable)
    {
        if (attackAlert == null)
            return;
        attackAlert.SetActive(enable);     
    }
}
