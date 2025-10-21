using System.Text;
using TMPro;
using UnityEngine;

public class UI_ItemToolTip : UI_ToolTip
{
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemType;
    [SerializeField] private TextMeshProUGUI itemInfo;

    [SerializeField] private StatText_DataSO statText;
    [SerializeField] private ItemTypeText_DataSO itemTypeText;
    [SerializeField] private Language_DataSO materialDes;
    [SerializeField] private Language_DataSO uniqueEffectDes;


    public void ShowToolTip(bool show, RectTransform targetRect, Inventory_Item itemToShow)
    {
        base.ShowToolTip(show, targetRect);

        itemToShow.itemData.itemName.SetTextUsed(itemName);
        itemTypeText.GetItemTypeText(itemToShow.itemData.itemType).SetTextUsed(itemType);  
        SetItemInfo(itemToShow);
    }

    public void SetItemInfo(Inventory_Item item)
    {
        if (item.itemData.itemType == ItemType.Material)
        {
            materialDes.SetTextUsed(itemInfo);
            return;
        }

        if (item.itemData.itemType == ItemType.Consumable)
        {
            item.itemData.itemEffect.description.SetTextUsed(itemInfo);
            return;
        }
        
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("");

        foreach (var mod in item.modifiers)
        {
            string modType = statText.GetStatTextByType(mod.statType).GetTextUsed().text;
            string modValue = statText.IsPercentageStat(mod.statType) ? mod.value.ToString() + "%" : mod.value.ToString();
            sb.AppendLine(" + " + modValue + " " + modType);
        }

        if (item.ItemEffect != null)
        {
            sb.AppendLine("");
            sb.AppendLine(uniqueEffectDes.GetTextUsed().text);
            sb.AppendLine(item.ItemEffect.description.GetTextUsed().text);
        }

        itemInfo.font = uniqueEffectDes.GetTextUsed().fontAsset;
        itemInfo.text = sb.ToString();

        return;
    }
}

