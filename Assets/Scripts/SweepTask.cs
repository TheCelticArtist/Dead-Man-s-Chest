using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Sweep task: tells the player to pick up the broom, then to sweep all the DirtSpots
// that are children of this GameObject. When they're all clean, the task is complete.
public class SweepTask : Task
{
    [SerializeField] private Broom broom;
    [SerializeField] private TMP_Text taskText;

    [Header("Key shown in the messages")]
    [SerializeField] private InputActionReference interactAction;
    [Tooltip("Control scheme whose key is shown (e.g. Keyboard&Mouse or Gamepad)")]
    [SerializeField] private string bindingGroup = "Keyboard&Mouse";

    [Header("Messages: {key} = interact key, {count} = dirt left")]
    [SerializeField] private string pickUpMessage = "Press {key} to pick up the broom";
    [SerializeField] private string sweepMessage = "Look at the dirt and press {key} to sweep ({count} left)";

    public bool IsActive { get; private set; }

    private bool hasBroom;
    private int dirtLeft;

    public override void Begin()
    {
        IsActive = true;
        dirtLeft = GetComponentsInChildren<DirtSpot>().Length;
        ShowMessage(pickUpMessage);
    }

    // Called by the Broom when the player picks it up
    public void BroomTaken()
    {
        hasBroom = true;
        ShowMessage(sweepMessage);
    }

    // Called by a DirtSpot when the player sweeps it.
    // Returns true only if the player has the broom and isn't already mid-swing.
    public bool TrySweep()
    {
        if (!hasBroom)
            return false;

        return broom.Swing();
    }

    // Called by a DirtSpot when it's completely clean
    public void DirtCleaned()
    {
        dirtLeft--;

        if (dirtLeft > 0)
        {
            ShowMessage(sweepMessage);
            return;
        }

        IsActive = false;
        hasBroom = false;
        taskText.text = "";

        // Uncomment to make the broom disappear when the task is done
        // broom.gameObject.SetActive(false);

        Complete();
    }

    private void ShowMessage(string message)
    {
        taskText.text = message.Replace("{key}", GetKeyName()).Replace("{count}", dirtLeft.ToString());
    }

    // Returns the key bound to the interact action, e.g. "E"
    private string GetKeyName()
    {
        // DontIncludeInteractions: shows "E" instead of "Hold E"
        string key = interactAction.action.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions, bindingGroup);

        // If that control scheme doesn't exist in your Input Actions, show all the bindings instead
        if (key == "")
            key = interactAction.action.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);

        return key;
    }
}