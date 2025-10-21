using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_InGame : MonoBehaviour
{
    public Player player { get; private set; }
    private UI_SkillSlot[] skillSlots;
    private Inventory_Player inventory;

    [Header("Health Bar")]
    [SerializeField] private RectTransform healthRect;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Qucik Item Slots")]
    [SerializeField] private Transform quickItemOptionsParent;
    private UI_QuickItemSlotOption[] quickItemOptions;
    private UI_QuickItemSlot[] quickItemSlots;

    [Header("Health Bar Boss")]
    public Slider healthBoss;
    [SerializeField] private TextMeshProUGUI bossName;
    private Vector3 oriBarPosition;

    private void Start()
    {
        player = FindFirstObjectByType<Player>();
        player.health.OnHealthUpdate += UpdateHealthBar;

        quickItemSlots = GetComponentsInChildren<UI_QuickItemSlot>();

        inventory = player.inventory;
        inventory.OnInventoryChange += UpdateQuickSlotsUI;
        inventory.OnQuickSlotUsed += PlayQuickSlotFeedback;

        oriBarPosition = healthBoss.transform.position;
        SetBossHealthBar(false);
    }

    public void PlayQuickSlotFeedback(int slotNumber) => quickItemSlots[slotNumber].SimulateButtonFeedback();

    public void UpdateQuickSlotsUI()
    {
        Inventory_Item[] quickItems = inventory.quickItems;

        for (int i = 0; i < quickItemSlots.Length; i++)
            quickItemSlots[i].UpdateSlot(quickItems[i]);
    }

    public void OpenQuickItemOptions(UI_QuickItemSlot quickItemSlot, RectTransform targetRect)
    {
        if (quickItemOptions == null)
            quickItemOptions = quickItemOptionsParent.GetComponentsInChildren<UI_QuickItemSlotOption>(true);

        List<Inventory_Item> consumables = inventory.itemList.FindAll(item => item.itemData.itemType == ItemType.Consumable);

        for (int i = 0; i < quickItemOptions.Length; i++)
        {
            if (i < consumables.Count)
            {
                quickItemOptions[i].gameObject.SetActive(true);
                quickItemOptions[i].SetupOption(quickItemSlot, consumables[i]);
            }
            else
                quickItemOptions[i].gameObject.SetActive(false);
        }

        quickItemOptionsParent.position = targetRect.position;
    }

    public void HideQuickItemOptions() => quickItemOptionsParent.position = new Vector3(0, 999);

    public UI_SkillSlot GetSkillSlot(SkillType skillType)
    {
        if (skillSlots == null) skillSlots = GetComponentsInChildren<UI_SkillSlot>(true);

        foreach (var slot in skillSlots)
        {
            if (slot.skillType == skillType)
            {
                slot.gameObject.SetActive(true);
                return slot;
            }
        }

        return null;
    }

    private void UpdateHealthBar()
    {
        float currentHealth = Mathf.RoundToInt(player.health.GetCurrentHealth());
        float maxHealth = player.stats.GetMaxHealth();

        healthRect.sizeDelta = new Vector2(maxHealth * 2, healthRect.sizeDelta.y);

        healthText.text = currentHealth + "/" + maxHealth;
        healthSlider.value = player.health.GetHealthPercent();
    }

    public void SetBossHealthBar(bool enable)
    {
        if (enable)
            healthBoss.transform.position = oriBarPosition;
        else
            healthBoss.transform.position = new Vector3(9999, 9999);
    }

    public void UpdateHealthBar_Boss(float healthPercent, string name)
    {
        if (healthBoss.enabled == false) return;
        bossName.text = name;
        healthBoss.value = healthPercent;
    }
}
