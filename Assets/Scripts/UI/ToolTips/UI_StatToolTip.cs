using TMPro;
using UnityEngine;

public class UI_StatToolTip : UI_ToolTip
{
    [SerializeField]StatText_DataSO statText;
    private Player_Stats playerStats;
    private TextMeshProUGUI statToolTipText;

    protected override void Start()
    {
        playerStats = Player.instance.stats;
        statToolTipText = GetComponentInChildren<TextMeshProUGUI>();
    }

    public void ShowToolTip(bool show, RectTransform targetRect, StatType statType)
    {
        base.ShowToolTip(show, targetRect);

        if (statType == StatType.Armor)
        {
            statToolTipText.font = statText.GetStatToolTip(statType).GetTextUsed().fontAsset;
            statToolTipText.text = statText.GetStatToolTip(statType).GetTextUsed().text + playerStats.GetArmorMitigation(0f) + "%";
        }
        else
            statText.GetStatToolTip(statType).SetTextUsed(statToolTipText);     
    }
}
