using UnityEngine;

public class UI : MonoBehaviour
{
    public static UI instance;

    #region UI Components
    [SerializeField] private GameObject[] uiElements;

    public PlayerInputSet input;
    public PlayerInputKeySet inputKeySet { get; private set; }

    public UI_SkillToolTip skillToolTip { get; private set; }
    public UI_ItemToolTip itemToolTip { get; private set; }
    public UI_StatToolTip statToolTip { get; private set; }

    public UI_SkillTree skillTreeUI { get; private set; }
    public UI_Inventory inventoryUI { get; private set; }
    public UI_Options optionsUI { get; private set; }
    public UI_InGame inGameUI { get; private set; }
    public UI_FadeScreen fadeScreenUI { get; private set; }

    public CheckPointsManager checkPointsManager { get; private set; }
    #endregion

    private bool skillTreeEnabled;
    private bool inventoryEnabled;
    private bool optionsEnabled;

    private void Awake()
    {
        if (instance == null) instance = this;

        inputKeySet = GetComponentInChildren<PlayerInputKeySet>(true);

        skillToolTip = GetComponentInChildren<UI_SkillToolTip>(true);
        itemToolTip = GetComponentInChildren<UI_ItemToolTip>(true);
        statToolTip = GetComponentInChildren<UI_StatToolTip>(true);

        skillTreeUI = GetComponentInChildren<UI_SkillTree>(true);
        inventoryUI = GetComponentInChildren<UI_Inventory>(true);
        optionsUI = GetComponentInChildren<UI_Options>(true);
        inGameUI = GetComponentInChildren<UI_InGame>(true);
        fadeScreenUI = GetComponentInChildren<UI_FadeScreen>(true);

        checkPointsManager = GetComponentInChildren<CheckPointsManager>(true);

        skillTreeEnabled = skillTreeUI.gameObject.activeSelf;
        inventoryEnabled = inventoryUI.gameObject.activeSelf;
        optionsEnabled = optionsUI.gameObject.activeSelf;
    }

    private void Start()
    {
        skillTreeUI.UnlockDefaultSkills();
    }

    public void SetupControlsUI(PlayerInputSet inputSet)
    {
        input = inputSet;

        input.UI.SkillTreeUI.performed += ctx => skillTreeEnabled = ToggleUI(skillTreeEnabled, skillTreeUI.gameObject);
        input.UI.InventoryUI.performed += ctx => inventoryEnabled = ToggleUI(inventoryEnabled, inventoryUI.gameObject);
        input.UI.OptionUI.performed += ctx =>
        {
            foreach (var element in uiElements)
            {
                if (element.gameObject.activeSelf)
                {
                    SetAlluiElements(false);
                    SetPlayerControls(true);
                    Time.timeScale = 1f;
                    return;
                }
            }
            optionsEnabled = ToggleUI(optionsEnabled, optionsUI.gameObject);
        };
    }

    private void SetAlluiElements(bool isOn)
    {
        foreach (var element in uiElements)
            element.gameObject.SetActive(isOn);

        HideAllToolTips();

        skillTreeEnabled = inventoryEnabled = optionsEnabled = isOn;
    }

    private void SetPlayerControls(bool enable)
    {
        if (enable) input.Player.Enable();
        else input.Player.Disable();
    }

    private bool ToggleUI(bool uiEnabled, GameObject UIgameObject)
    {
        bool enable = uiEnabled;

        SetPlayerControls(enable);

        if (enable) Time.timeScale = 1f;
        else Time.timeScale = 0f;

        SetAlluiElements(false);

        UIgameObject.SetActive(!enable);

        HideAllToolTips();

        return !enable;
    }

    private void HideAllToolTips()
    {
        skillToolTip.ShowToolTip(false, null);
        statToolTip.ShowToolTip(false, null);
        itemToolTip.ShowToolTip(false, null);
    }

}
