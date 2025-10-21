using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

public class UI_SkillToolTip : UI_ToolTip
{
    private UI ui;
    private UI_SkillTree skillTree;

    [SerializeField] private TextMeshProUGUI skillName;
    [SerializeField] private TextMeshProUGUI skillDescription;
    [SerializeField] private TextMeshProUGUI skillCooldown;
    [SerializeField] private TextMeshProUGUI skillRequirements;

    [Space]
    [SerializeField] private string metConditionHex;
    [SerializeField] private string notMetConditionHex;
    [SerializeField] private string importantInfoHex;
    [SerializeField] private Color exampleColor;

    [SerializeField] private Language_DataSO lockedSkillText;
    [SerializeField] private Language_DataSO requirments_Tip;
    [SerializeField] private Language_DataSO skillPoints_Tip;
    [SerializeField] private Language_DataSO locksOut_Tip;

    private Coroutine textEffectCo;

    protected override void Awake()
    {
        base.Awake();

        ui = GetComponentInParent<UI>();
        skillTree = ui.GetComponentInChildren<UI_SkillTree>(true);
    }

    public override void ShowToolTip(bool show, RectTransform targetRect)
    {
        base.ShowToolTip(show, targetRect);
    }

    public void ShowToolTip(bool show, RectTransform targetRect, Skill_DataSO skillData, UI_TreeNode node)
    {
        base.ShowToolTip(show, targetRect);

        if (show == false)
            return;

        skillData.displayName.SetTextUsed(skillName);
        skillData.description.SetTextUsed(skillDescription);

        skillCooldown.text = "CD: " + skillData.upgradeData.cooldown + " s.";

        if (node == null)
        {
            skillRequirements.text = "";
            return;
        }

        if (node.isLocked)
            lockedSkillText.SetTextUsed(skillRequirements, importantInfoHex);
        else
        {
            skillRequirements.font = lockedSkillText.GetTextUsed().fontAsset;
            skillRequirements.text = GetRequirements(node.skillData.cost, node);
        }
    }

    public void LockedSkillEffect()
    {
        StopLockedSkillEffect();
        textEffectCo = StartCoroutine(TextBlinkEffectCo(skillRequirements, .25f, 3));
    }

    public void StopLockedSkillEffect()
    {
        if (textEffectCo != null)
            StopCoroutine(textEffectCo);
    }

    private IEnumerator TextBlinkEffectCo(TextMeshProUGUI text, float blinkInterval, int blinkCount)
    {
        for (int i = 0; i < blinkCount; i++)
        {
            lockedSkillText.SetTextUsed(text, notMetConditionHex);
            yield return new WaitForSecondsRealtime(blinkInterval);

            lockedSkillText.SetTextUsed(text, importantInfoHex);
            yield return new WaitForSecondsRealtime(blinkInterval);
        }
    }

    private string GetRequirements(int skillCost, UI_TreeNode nodeToGet)
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine(requirments_Tip.GetTextUsed().text);

        string costColor = skillTree.EnoughSkillPoints(skillCost) ? metConditionHex : notMetConditionHex;
        string costText = $"- {skillCost} " + skillPoints_Tip.GetTextUsed().text;
        string finalCostText = GetColoredText(costColor, costText);

        sb.AppendLine(finalCostText);

        foreach (var node in nodeToGet.neededNodes)
        {
            if (node == null) continue;

            string nodeColor = node.isUnlocked ? metConditionHex : notMetConditionHex;
            string nodeText = $"- {node.skillData.displayName.GetTextUsed().text}";
            string finalNodeText = GetColoredText(nodeColor, nodeText);

            sb.AppendLine(finalNodeText);
        }

        if (nodeToGet.conflictNodes.Length <= 0)
            return sb.ToString();

        sb.AppendLine();

        sb.AppendLine(GetColoredText(importantInfoHex, locksOut_Tip.GetTextUsed().text));

        foreach (var node in nodeToGet.conflictNodes)
        {
            if (node == null) continue;

            string nodeText = $"- {node.skillData.displayName.GetTextUsed().text}";
            string finalNodeText = GetColoredText(importantInfoHex, nodeText);
            sb.AppendLine(finalNodeText);
        }

        return sb.ToString();
    }
}
