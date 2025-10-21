using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UI_SkillSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private UI ui;
    private Image skillIcon;
    private RectTransform rect;
    private Button button;

    private Skill_DataSO skillData;

    public SkillType skillType;
    [SerializeField] private Image cooldownImage;
    [SerializeField] private TextMeshProUGUI inputKeyText;
    [SerializeField] private GameObject conflictSlot;

    private string inputKeyName;
    private float cooldown;
    private bool unlocked;

    private void Awake()
    {
        ui = GetComponentInParent<UI>();
        button = GetComponent<Button>();
        skillIcon = GetComponent<Image>();
        rect = GetComponent<RectTransform>();

        unlocked = false;
    }

    private void Start()
    {
        ui.inputKeySet.onKeyChanged += SetSkillQuickSlotText;
    }

    private void OnValidate()
    {
        gameObject.name = "UI_SkillSlot - " + skillType.ToString();
    }

    private void Update()
    {
        if (skillData == null) return;
        SetCooldown();
    }

    public void SetupSkillSlot(Skill_DataSO selectedSkill)
    {
        this.skillData = selectedSkill;

        cooldown = skillData.upgradeData.cooldown;
        unlocked = true;

        Color color = Color.black; color.a = .5f;
        cooldownImage.color = color;

        SetSkillQuickSlotText();
        skillIcon.sprite = selectedSkill.icon;

        if (conflictSlot != null)
            conflictSlot.SetActive(false);
    }

    public void SetSkillQuickSlotText()
    {
        if (unlocked)
            ui.inputKeySet.SetButtonID(GetInputActionByType(skillType), inputKeyText);
    }

    public void SetCooldown()
    {
        float currentCooldown = ui.inGameUI.player.skillManager.GetSkillByType(skillData.skillType).GetCooldown();
        cooldownImage.fillAmount = currentCooldown / cooldown;
    }

    private InputAction GetInputActionByType(SkillType type)
    {
        return type switch
        {
            SkillType.Dash => ui.input.Player.Dash,
            SkillType.TimeEcho => ui.input.Player.Skill_1,
            SkillType.TimeShard => ui.input.Player.Skill_1,
            SkillType.SwordThrow => ui.input.Player.Skill_2,
            SkillType.SwordFlying => ui.input.Player.Skill_3,
            _ => null
        };
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (skillData == null) return;

        ui.skillToolTip.ShowToolTip(true, rect, skillData, null);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.skillToolTip.ShowToolTip(false, null);
    }
}
