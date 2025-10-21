using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class Sword_AnimationTrigger : MonoBehaviour
{
    private Sword sword;

    private void Awake()
    {
        sword = GetComponentInParent<Sword>();
    }

    private void CurrenStateTrigger()
    {
        sword.CurrentStateAnimationTrigger();
    }

    private void AttackTrigger()
    {
        sword.SwordAttackTrigger();
    }
}
