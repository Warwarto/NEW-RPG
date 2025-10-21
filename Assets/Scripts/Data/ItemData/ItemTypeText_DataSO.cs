using UnityEngine;

[CreateAssetMenu(menuName = "Language/Item Type Text", fileName = "Item Type Text")]
public class ItemTypeText_DataSO : ScriptableObject
{
    [SerializeField] private Language_DataSO Material;
    [SerializeField] private Language_DataSO Weapon;
    [SerializeField] private Language_DataSO Armor;
    [SerializeField] private Language_DataSO Trinket;
    [SerializeField] private Language_DataSO Consumable;

    public Language_DataSO GetItemTypeText(ItemType type)
    {
        return type switch
        {
            ItemType.Material => Material,
            ItemType.Weapon => Weapon,
            ItemType.Armor => Armor,
            ItemType.Trinket => Trinket,
            ItemType.Consumable => Consumable,
            _ => null
        };
    }
}
