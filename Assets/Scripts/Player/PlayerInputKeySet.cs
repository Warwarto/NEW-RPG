using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputActionRebindingExtensions;

public class PlayerInputKeySet : MonoBehaviour
{
    private PlayerInputSet input;
    private Coroutine keyIDInitializeCo;

    public event Action onKeyChanged;

    [SerializeField] private TextMeshProUGUI Up;
    [SerializeField] private TextMeshProUGUI Down;
    [SerializeField] private TextMeshProUGUI Left;
    [SerializeField] private TextMeshProUGUI Right;
    [SerializeField] private TextMeshProUGUI Jump;
    [SerializeField] private TextMeshProUGUI Dash;
    [SerializeField] private TextMeshProUGUI Attack;
    [SerializeField] private TextMeshProUGUI CounterAttack;
    [SerializeField] private TextMeshProUGUI Skill_1;
    [SerializeField] private TextMeshProUGUI Skill_2;
    [SerializeField] private TextMeshProUGUI Skill_3;
    [SerializeField] private TextMeshProUGUI QuickItemSlot_1;
    //[SerializeField] private TextMeshProUGUI QuickItemSlot_2;

    private void Start()
    {
        input = Player.instance.input;

        if (!String.IsNullOrEmpty(PlayerPrefs.GetString("inputRebinds")))
        {
            string rebinds = PlayerPrefs.GetString("inputRebinds");
            input.LoadBindingOverridesFromJson(rebinds);
        }

        SetKeyID();
    }

    public void ResetAllRebinding()
    {
        input.RemoveAllBindingOverrides();
        if (!String.IsNullOrEmpty(PlayerPrefs.GetString("inputRebinds")))
            PlayerPrefs.DeleteKey("inputRebinds");

        onKeyChanged?.Invoke();
        SetKeyID();
    }

    private void SetKeyID()
    {
        if (Up == null) return;
        SetValueID(input.Player.Movement, "Up", Up);
        SetValueID(input.Player.Movement, "Down", Down);
        SetValueID(input.Player.Movement, "Left", Left);
        SetValueID(input.Player.Movement, "Right", Right);
        SetButtonID(input.Player.Jump, Jump);
        SetButtonID(input.Player.Dash, Dash);
        SetButtonID(input.Player.Attack, Attack);
        SetButtonID(input.Player.CounterAttack, CounterAttack);
        SetButtonID(input.Player.Skill_1, Skill_1);
        SetButtonID(input.Player.Skill_2, Skill_2);
        SetButtonID(input.Player.Skill_3, Skill_3);
        SetButtonID(input.Player.QuickItemSlot_1, QuickItemSlot_1);
    }

    public void SetValueID(InputAction action, string name, TextMeshProUGUI key)
    {
        int b = action.ChangeCompositeBinding("2D Vector").NextPartBinding(name).bindingIndex;

        var t = action.GetBindingDisplayString(b);
        key.text = InputControlPath.ToHumanReadableString(t, InputControlPath.HumanReadableStringOptions.OmitDevice);
    }
    public void SetButtonID(InputAction action, TextMeshProUGUI key)
    {
        var t = action.bindings[0].effectivePath;
        key.text = InputControlPath.ToHumanReadableString(t, InputControlPath.HumanReadableStringOptions.OmitDevice);
    }
    public void SetValueID(InputAction action, string name, TextMeshPro key)
    {
        int b = action.ChangeCompositeBinding("2D Vector").NextPartBinding(name).bindingIndex;

        var t = action.GetBindingDisplayString(b);
        key.text = InputControlPath.ToHumanReadableString(t, InputControlPath.HumanReadableStringOptions.OmitDevice);
    }
    public void SetButtonID(InputAction action, TextMeshPro key)
    {
        var t = action.bindings[0].effectivePath;
        key.text = InputControlPath.ToHumanReadableString(t, InputControlPath.HumanReadableStringOptions.OmitDevice);
    }

    #region
    public void RebindingUp() => RebindingValueInput(input.Player.Movement, "Up", Up);
    public void RebindingDown() => RebindingValueInput(input.Player.Movement, "Down", Down);
    public void RebindingLeft() => RebindingValueInput(input.Player.Movement, "Left", Left);
    public void RebindingRight() => RebindingValueInput(input.Player.Movement, "Right", Right);
    public void RebindingJump() => RebindingButtonInput(input.Player.Jump, Jump);
    public void RebindingDash() => RebindingButtonInput(input.Player.Dash, Dash);
    public void RebindingAttack() => RebindingButtonInput(input.Player.Attack, Attack);
    public void RebindingCounterAttack() => RebindingButtonInput(input.Player.CounterAttack, CounterAttack);
    public void RebindingSkill_1() => RebindingButtonInput(input.Player.Skill_1, Skill_1);
    public void RebindingSkill_2() => RebindingButtonInput(input.Player.Skill_2, Skill_2);
    public void RebindingSkill_3() => RebindingButtonInput(input.Player.Skill_3, Skill_3);
    public void RebindingQuickItemSlot_1() => RebindingButtonInput(input.Player.QuickItemSlot_1, QuickItemSlot_1);
    //public void RebindingQuickItemSlot_2() => RebindingButtonInput(input.Player.QuickItemSlot_2, QuickItemSlot_2);
    #endregion

    private void RebindingValueInput(InputAction action, string name, TextMeshProUGUI key)
    {
        input.UI.Disable();

        key.text = "...";

        int b = action.ChangeCompositeBinding("2D Vector").NextPartBinding(name).bindingIndex;

        action.PerformInteractiveRebinding(b).
        WithControlsExcluding("<Mouse>/position").
        WithCancelingThrough("<Keyboard>/escape").
        OnComplete(operation =>
        {
            string rebinds = input.SaveBindingOverridesAsJson();
            PlayerPrefs.SetString("inputRebinds", rebinds);

            var t = action.GetBindingDisplayString(b);
            key.text = InputControlPath.ToHumanReadableString(t, InputControlPath.HumanReadableStringOptions.OmitDevice);
            onKeyChanged?.Invoke();

            operation.Dispose();

            input.UI.Enable();
        }).
        OnCancel(operation =>
        {
            var t = action.GetBindingDisplayString(b);
            key.text = InputControlPath.ToHumanReadableString(t, InputControlPath.HumanReadableStringOptions.OmitDevice);

            operation.Dispose();

            input.UI.Enable();
        })
         .Start();
    }

    private void RebindingButtonInput(InputAction action, TextMeshProUGUI key)
    {
        input.UI.Disable();

        key.text = "...";

        action.PerformInteractiveRebinding(0).
        WithControlsExcluding("<Mouse>/position").
        WithCancelingThrough("<Keyboard>/escape").
        OnComplete(operation =>
        {
            string rebinds = input.SaveBindingOverridesAsJson();
            PlayerPrefs.SetString("inputRebinds", rebinds);

            var t = action.bindings[0].effectivePath;
            key.text = InputControlPath.ToHumanReadableString(t, InputControlPath.HumanReadableStringOptions.OmitDevice);
            onKeyChanged?.Invoke();

            operation.Dispose();

            input.UI.Enable();
        }).
        OnCancel(operation =>
        {
            var t = action.bindings[0].effectivePath;
            key.text = InputControlPath.ToHumanReadableString(t, InputControlPath.HumanReadableStringOptions.OmitDevice);

            operation.Dispose();

            input.UI.Enable();
        })
         .Start();
    }
}
