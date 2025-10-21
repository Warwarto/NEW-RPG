using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_StatSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private RectTransform rect;
    private UI ui;
    private Player_Stats playerStats;

    [SerializeField] private StatText_DataSO statText;
    [SerializeField] private StatType statSlotType;
    [SerializeField] private TextMeshProUGUI statName;
    [SerializeField] private TextMeshProUGUI statValue;

    private void OnValidate()
    {
        gameObject.name = "UI_Stat - " + statText.GetStatTextByType(statSlotType).GetTextUsed(true).text;
        statText.GetStatTextByType(statSlotType).SetTextUsed(statName);
    }

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        ui = GetComponentInParent<UI>();
        playerStats = FindFirstObjectByType<Player_Stats>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ui.statToolTip.ShowToolTip(true, rect, statSlotType);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.statToolTip.ShowToolTip(false, null);
    }

    public void UpdateStatValue()
    {
        Stat statToUpdate = playerStats.GetStatByType(statSlotType);

        if (statToUpdate == null)
        {
            Debug.Log($"You do not have {statSlotType} implemented on the player!");
            return;
        }

        float value = 0;

        switch (statSlotType)
        {
            //Major stats
            case StatType.Strength:
                value = playerStats.major.strength.GetValue(); break;
            case StatType.Agility:
                value = playerStats.major.agility.GetValue(); break;
            case StatType.Intelligence:
                value = playerStats.major.intelligence.GetValue(); break;
            case StatType.Vitality:
                value = playerStats.major.vitality.GetValue(); break;

            //Offense stats
            case StatType.PhysicalDamage:
                value = playerStats.GetBaseDamage(); break;
            case StatType.CritChance:
                value = playerStats.GetCritChance(); break;
            case StatType.CritPower:
                value = playerStats.GetCritPower(); break;
            case StatType.ArmorReduction:
                value = playerStats.GetArmorReduction() * 100; break;
            case StatType.AttackSpeed:
                value = playerStats.offense.attackSpeed.GetValue() * 100; break;

            //Defense stats
            case StatType.MaxHealth:
                value = playerStats.GetMaxHealth(); break;
            case StatType.HealthRegen:
                value = playerStats.resource.healthRegen.GetValue(); break;
            case StatType.Evasion:
                value = playerStats.GetEvasion(); break;
            case StatType.Armor:
                value = playerStats.GetBaseArmor(); break;

            // Elemental damage stats
            case StatType.IceDamage:
                value = playerStats.offense.iceDamage.GetValue();
                break;
            case StatType.FireDamage:
                value = playerStats.offense.fireDamage.GetValue();
                break;
            case StatType.LightningDamage:
                value = playerStats.offense.lightningDamage.GetValue();
                break;

            // Elemental resistance stats
            case StatType.IceResistance:
                value = playerStats.GetElementalResistance(ElementType.Ice) * 100;
                break;
            case StatType.FireResistance:
                value = playerStats.GetElementalResistance(ElementType.Fire) * 100;
                break;
            case StatType.LightningResistance:
                value = playerStats.GetElementalResistance(ElementType.Lightning) * 100;
                break;
        }

        statValue.text = statText.IsPercentageStat(statSlotType) ? value + "%" : value.ToString();
    }

}
