using System;
using System.Collections.Generic;
using UnityEngine;


public class Inventory_Base : MonoBehaviour, iSaveable
{
    protected Player player;

    public event Action OnInventoryChange;

    public int maxInventorySize = 10;
    public List<Inventory_Item> itemList = new List<Inventory_Item>();

    protected virtual void Awake()
    {
        player = GetComponent<Player>();
    }

    public void TryUseItem(Inventory_Item itemToUse)
    {
        Inventory_Item consumable = itemList.Find(item => item == itemToUse);

        if (consumable == null)
        {
            player.sfx.PlaySFX("notEnough");
            return;
        }

        if (consumable.ItemEffect.CanBeUsed(player) == false)
        {
            player.sfx.PlaySFX("notEnough");
            return;
        }

        consumable.ItemEffect.ExecuteEffect();

        if (consumable.stackSize > 1)
            consumable.RemoveStack();
        else RemoveItem(consumable);

        player.sfx.PlaySFX("useItem");

        TriggerUpdateUI();
    }

    public bool CanAddItem() => itemList.Count < maxInventorySize;

    public Inventory_Item StackableItem(Inventory_Item itemToAdd)
    {
        return itemList.Find(item => item.itemData == itemToAdd.itemData && item.CanAddStack());
    }

    public void AddItem(Inventory_Item itemToAdd)
    {
        var existingStackable = StackableItem(itemToAdd);

        if (existingStackable != null)
            existingStackable.AddStack();
        else
            itemList.Add(itemToAdd);

        TriggerUpdateUI();
    }

    public void RemoveItem(Inventory_Item itemToRemove)
    {
        if (!itemList.Contains(itemToRemove)) return;

        itemList.Remove(itemToRemove);

        TriggerUpdateUI();
    }

    public Inventory_Item FindItem(Item_DataSO itemData)
    {
        return itemList.Find(item => item.itemData == itemData);
    }

    public Inventory_Item FindItem(Inventory_Item itemToFind)
    {
        return itemList.Find(item => item == itemToFind);
    }

    public void TriggerUpdateUI() => OnInventoryChange?.Invoke();

    public virtual void LoadData(GameData data)
    {

    }

    public virtual void SaveData(ref GameData data)
    {

    }


}
