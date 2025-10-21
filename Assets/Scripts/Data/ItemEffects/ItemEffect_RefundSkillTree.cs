using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item effect/Refund all skills", fileName = "Item effect data - Refund all skills")]
public class ItemEffect_RefundSkillTree : ItemEffect_DataSO
{
    public override void ExecuteEffect()
    {
        UI.instance.skillTreeUI.RefundAllSkills();

        Time.timeScale = 1f;

        GameManager.instance.EnterGame();
    }
}
