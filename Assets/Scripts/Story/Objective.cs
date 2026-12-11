using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// The objective text on screen (e.g. "Press E to pick up the broom").
// Put it on a TextMeshPro text of the game Canvas. Any script can call Objective.Show("...")
// and Objective.Hide(). {key} in the text becomes the interact key.
[RequireComponent(typeof(TextMeshProUGUI))]
public class Objective : MonoBehaviour
{
    [SerializeField] private InputActionReference interactAction;
    [Tooltip("Control scheme whose key is shown (e.g. Keyboard&Mouse or Gamepad)")]
    [SerializeField] private string bindingGroup = "Keyboard&Mouse";

    private static Objective instance;

    private TMP_Text text;
    private string message = "";

    void Awake()
    {
        instance = this;
        text = GetComponent<TMP_Text>();
        text.text = "";
    }

    void OnEnable()
    {
        // The key can be changed from the options: rewrite the text when that happens
        GameSettings.Changed += Refresh;
    }

    void OnDisable()
    {
        GameSettings.Changed -= Refresh;
    }

    public static void Show(string newMessage)
    {
        if (instance == null)
            return;

        instance.message = newMessage;
        instance.Refresh();
    }

    public static void Hide()
    {
        Show("");
    }

    private void Refresh()
    {
        text.text = message.Replace("{key}", KeyName.Of(interactAction, bindingGroup));
    }
}
