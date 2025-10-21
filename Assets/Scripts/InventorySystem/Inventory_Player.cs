using System;
using System.Collections.Generic;
using UnityEngine;


public class Inventory_Player : Inventory_Base
{
    public event Action<int> OnQuickSlotUsed;

    [SerializeField] private ItemList_DataSO itemDataBase;

    public List<Inventory_EquipmentSlot> equipList;

    [Header("Quick Item Slots")]
    public Inventory_Item[] quickItems = new Inventory_Item[2];

    protected override void Awake()
    {
        base.Awake();
    }

    public void SetQuickItemInSlot(int passedSlotNumber, Inventory_Item itemToSet)
    {
        int slotNumber = passedSlotNumber - 1;
        quickItems[slotNumber] = itemToSet;
        TriggerUpdateUI();
    }

    public void TryUseQuickItemInSlot(int passedSlotNumber)
    {
        int slotNumber = passedSlotNumber - 1;
        var itemToUse = quickItems[slotNumber];

        if (itemToUse == null) return;

        TryUseItem(itemToUse);

        if (FindItem(itemToUse) == null)
        {
            quickItems[slotNumber] = FindItem(itemToUse.itemData);
        }

        TriggerUpdateUI();
        OnQuickSlotUsed?.Invoke(slotNumber);
    }

    public void TryEquipItem(Inventory_Item item)
    {
        Inventory_Item inventoryItem = FindItem(item.itemData);

        Inventory_EquipmentSlot slot = FindSlotToEquip(item, out List<Inventory_EquipmentSlot> matchingSlots);

        if (slot != null)
        {
            EquipItem(inventoryItem, slot);
            player.sfx.PlaySFX("equip");
            return;
        }

        var slotToReplace = matchingSlots[0];
        var itemToUnequip = slotToReplace.equipedItem;

        UnequipItem(itemToUnequip, slotToReplace != null);
        EquipItem(inventoryItem, slotToReplace);
    }

    private Inventory_EquipmentSlot FindSlotToEquip(Inventory_Item item, out List<Inventory_EquipmentSlot> matchingSlots)
    {
        matchingSlots = equipList.FindAll(slot => slot.slotType == item.itemData.itemType);

        foreach (var slot in matchingSlots)
        {
            if (slot.HasItem() == false)
                return slot;
        }
        return null;
    }

    private void EquipItem(Inventory_Item itemToEquip, Inventory_EquipmentSlot slot)
    {
        float savedHealthPercent = player.health.GetHealthPercent();

        slot.equipedItem = itemToEquip;
        slot.equipedItem.AddModifiers(player.stats);
        slot.equipedItem.AddItemEffect(player);

        player.health.SetHealthToPercent(savedHealthPercent);
        RemoveItem(itemToEquip);
    }

    public void UnequipItem(Inventory_Item itemToUnequip, bool replacingItem = false)
    {
        if (CanAddItem() == false && replacingItem == false) return;

        float savedHealthPercent = player.health.GetHealthPercent();

        var slotToUnequip = equipList.Find(slot => slot.equipedItem == itemToUnequip);
        if (slotToUnequip != null) slotToUnequip.equipedItem = null;

        itemToUnequip.RemoveModifiers(player.stats);
        itemToUnequip.RemoveItemEffect();

        player.health.SetHealthToPercent(savedHealthPercent);
        AddItem(itemToUnequip);
    }

    public override void SaveData(ref GameData data)
    {
        data.inventory.Clear();
        foreach (var item in itemList)
        {
            if (item != null && item.itemData != null)
            {
                string saveID = item.itemData.saveID;

                if (!data.inventory.ContainsKey(saveID))
                    data.inventory[saveID] = 0;

                data.inventory[saveID] += item.stackSize;
            }
        }

        data.equipedItems.Clear();
        foreach (var slot in equipList)
        {
            if (slot.HasItem())
                data.equipedItems[slot.equipedItem.itemData.saveID] = slot.slotType;
        }

        for (int i = 0; i < quickItems.Length; i++)
        {
            if (quickItems[i] == null || quickItems[i].itemData == null) continue;
            data.quickItemSlots[i] = quickItems[i].itemData.saveID;
        }
    }

    public override void LoadData(GameData data)
    {
        foreach (var item in data.inventory)
        {
            string saveID = item.Key;
            int stackSize = item.Value;

            Item_DataSO itemData = itemDataBase.GetItemData(saveID);

            if (itemData == null)
            {
                Debug.LogWarning("Item not found: " + saveID);
                continue;
            }

            for (int i = 0; i < stackSize; i++)
            {
                Inventory_Item itemToLoad = new Inventory_Item(itemData);
                AddItem(itemToLoad);
            }
        }

        foreach (var equip in data.equipedItems)
        {
            string saveID = equip.Key;
            ItemType type = equip.Value;

            Item_DataSO equipData = itemDataBase.GetItemData(saveID);

            if (equipData == null)
            {
                Debug.LogWarning("Equiped item not found: " + equip);
                continue;
            }

            Inventory_Item itemToLoad = new Inventory_Item(equipData);
            EquipItem(itemToLoad, FindSlotToEquip(itemToLoad, out _));
        }

        for (int i = 0; i < quickItems.Length; i++)
        {
            if (string.IsNullOrEmpty(data.quickItemSlots[i])) continue;

            Item_DataSO quickItemData = itemDataBase.GetItemData(data.quickItemSlots[i]);

            if (quickItemData == null)
            {
                Debug.LogWarning("Equiped item not found: " + data.quickItemSlots[i]);
                continue;
            }

            quickItems[i] = FindItem(quickItemData);
        }

        TriggerUpdateUI();
    }
}
