using UnityEngine;

public class SkillObject_TimeEchoAnimationTrigger : MonoBehaviour
{
    private SkillObject_TimeEcho timeEcho;

    private void Awake()
    {
        timeEcho = GetComponentInParent<SkillObject_TimeEcho>();
    }

    private void AttackTrigger()
    {
        timeEcho.PerformAttack();
    }

    private void TryTerminate(int currenAttackIndex)
    {
        if (currenAttackIndex == timeEcho.maxAttacks)
            timeEcho.HandleDeath();
    }
}
