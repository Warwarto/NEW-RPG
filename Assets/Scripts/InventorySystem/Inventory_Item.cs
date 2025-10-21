using System;

[Serializable]
public class Inventory_Item
{
    private string itemID;

    public Item_DataSO itemData;
    public int stackSize = 1;

    public ItemModifier[] modifiers { get; private set; }
    public ItemEffect_DataSO ItemEffect;

    public Inventory_Item(Item_DataSO itemData)
    {
        itemID = itemData.itemName + " - " + Guid.NewGuid();

        this.itemData = itemData;

        modifiers = EquipmentData()?.modifiers;
        ItemEffect = itemData.itemEffect;
    }

    public void AddModifiers(Entity_Stats playerStats)
    {
        foreach (var mod in modifiers)
        {
            Stat StatToModify = playerStats.GetStatByType(mod.statType);
            StatToModify.AddModifier(mod.value,itemID);
        }
    }

    public void RemoveModifiers(Entity_Stats playerStats)
    {
        foreach (var mod in modifiers)
        {
            Stat StatToModify = playerStats.GetStatByType(mod.statType);
            StatToModify.RemoveModifier(itemID);
        }
    }

    public void AddItemEffect(Player player)=>ItemEffect?.Subscribe(player);
    public void RemoveItemEffect()=>ItemEffect?.Unsubscribe();

    private Equipment_DataSO EquipmentData()
    {
        if (itemData is Equipment_DataSO equipment)
            return equipment;
        return null;
    }

    public bool CanAddStack() => stackSize < itemData.maxStackSize;

    public void AddStack() => stackSize++;

    public void RemoveStack() => stackSize--;
}
