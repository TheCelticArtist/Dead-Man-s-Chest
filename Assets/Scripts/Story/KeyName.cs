using UnityEngine.InputSystem;

// Returns the key bound to an action (e.g. "E"), for the texts shown on screen.
public static class KeyName
{
    public static string Of(InputActionReference action, string bindingGroup)
    {
        // DontIncludeInteractions: shows "E" instead of "Hold E"
        string key = action.action.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions, bindingGroup);

        // If that control scheme doesn't exist in your Input Actions, show all the bindings instead
        if (key == "")
            key = action.action.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);

        return key;
    }
}
