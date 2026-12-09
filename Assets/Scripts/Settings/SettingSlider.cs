using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Put this on a Slider and choose which setting it controls.
// Min and max are taken from GameSettings, the value is saved by itself.
[RequireComponent(typeof(Slider))]
public class SettingSlider : MonoBehaviour
{
    [SerializeField] private Setting setting;
    [Tooltip("Optional text that shows the current value")]
    [SerializeField] private TMP_Text valueText;

    private Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
        slider.minValue = GameSettings.Min(setting);
        slider.maxValue = GameSettings.Max(setting);
        slider.onValueChanged.AddListener(OnSliderChanged);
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

    private void OnSliderChanged(float value)
    {
        GameSettings.Set(setting, value);
    }

    private void Refresh()
    {
        float value = GameSettings.Get(setting);
        slider.SetValueWithoutNotify(value);

        if (valueText != null)
            valueText.text = Format(value);
    }

    private string Format(float value)
    {
        if (slider.wholeNumbers)
            return Mathf.RoundToInt(value).ToString();      // e.g. "3"

        if (slider.maxValue <= 1f)
            return Mathf.RoundToInt(value * 100f) + "%";    // e.g. "80%"

        return value.ToString("0.0");                       // e.g. "1.5"
    }
}
