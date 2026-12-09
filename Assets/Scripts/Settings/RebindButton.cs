using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Put this on a Button. Click it, then press a key: that key becomes the new binding.
// Esc cancels. The new keys are saved by GameSettings.
[RequireComponent(typeof(Button))]
public class RebindButton : MonoBehaviour
{
    private static bool anyRebinding;
    private static int lastRebindEndFrame = -1;

    // True while waiting for a new key, and in the frame it ends
    // (so the Esc that cancels the new key doesn't also close the menu)
    public static bool IsBusy => anyRebinding || Time.frameCount == lastRebindEndFrame;

    [SerializeField] private InputActionReference action;
    [Tooltip("Empty for normal actions (Interact). For Move write up, down, left or right")]
    [SerializeField] private string compositePart = "";
    [Tooltip("Control scheme of the key to change")]
    [SerializeField] private string bindingGroup = "Keyboard&Mouse";
    [Tooltip("Text that shows the current key (usually the button's own text)")]
    [SerializeField] private TMP_Text keyText;

    private int bindingIndex = -1;
    private bool isRebinding;

    void Awake()
    {
        bindingIndex = FindBindingIndex();
        GetComponent<Button>().onClick.AddListener(StartRebind);
    }

    void OnEnable()
    {
        GameSettings.Changed += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        GameSettings.Changed -= Refresh;
    }

    private void StartRebind()
    {
        if (bindingIndex < 0 || isRebinding)
            return;

        isRebinding = true;
        anyRebinding = true;
        keyText.text = "...";

        // While we wait for the new key, the arrows and Enter must not move around the menu
        if (EventSystem.current != null)
            EventSystem.current.sendNavigationEvents = false;

        // The action must be off while we listen for the new key
        action.action.Disable();

        action.action.PerformInteractiveRebinding(bindingIndex)
            .WithControlsExcluding("<Mouse>/position")
            .WithControlsExcluding("<Mouse>/delta")
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(FinishRebind)
            .OnCancel(FinishRebind)
            .Start();
    }

    private void FinishRebind(InputActionRebindingExtensions.RebindingOperation operation)
    {
        operation.Dispose();
        action.action.Enable();
        isRebinding = false;
        anyRebinding = false;
        lastRebindEndFrame = Time.frameCount;

        if (EventSystem.current != null)
            EventSystem.current.sendNavigationEvents = true;

        GameSettings.SaveBindings();
        Refresh();
    }

    private void Refresh()
    {
        if (bindingIndex >= 0 && !isRebinding)
            keyText.text = action.action.GetBindingDisplayString(bindingIndex, InputBinding.DisplayStringOptions.DontIncludeInteractions);
    }

    // Finds the binding of the chosen control scheme (and composite part, for Move)
    private int FindBindingIndex()
    {
        var bindings = action.action.bindings;

        for (int i = 0; i < bindings.Count; i++)
        {
            InputBinding binding = bindings[i];

            bool rightGroup = binding.groups != null && binding.groups.Contains(bindingGroup);
            bool rightPart = compositePart == ""
                ? !binding.isPartOfComposite
                : binding.isPartOfComposite && string.Equals(binding.name, compositePart, StringComparison.OrdinalIgnoreCase);

            if (rightGroup && rightPart)
                return i;
        }

        Debug.LogWarning("RebindButton: no " + bindingGroup + " binding found for " + action.action.name + " " + compositePart, this);
        return -1;
    }
}
