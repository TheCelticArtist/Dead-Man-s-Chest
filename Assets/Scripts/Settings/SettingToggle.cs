using UnityEngine;
using UnityEngine.UI;

// Put this on a Toggle and choose which setting it controls (Full Screen, VSync, Retro Enabled).
[RequireComponent(typeof(Toggle))]
public class SettingToggle : MonoBehaviour
{
    [SerializeField] private Setting setting;

    private Toggle toggle;

    void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(OnToggleChanged);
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

    private void OnToggleChanged(bool value)
    {
        GameSettings.SetBool(setting, value);
    }

    private void Refresh()
    {
        toggle.SetIsOnWithoutNotify(GameSettings.GetBool(setting));
    }
}
