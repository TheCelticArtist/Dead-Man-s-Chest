using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Put this on a "Dropdown - TextMeshPro". It fills itself with the monitor's resolutions.
// Unity remembers the chosen resolution by itself between sessions.
// Note: in the Editor the resolution doesn't change, only in the build.
[RequireComponent(typeof(TMP_Dropdown))]
public class ResolutionDropdown : MonoBehaviour
{
    private TMP_Dropdown dropdown;
    private readonly List<Resolution> resolutions = new List<Resolution>();

    void Awake()
    {
        dropdown = GetComponent<TMP_Dropdown>();

        List<string> labels = new List<string>();
        int current = 0;

        foreach (Resolution resolution in Screen.resolutions)
        {
            // The same resolution appears once per refresh rate: keep only the first
            if (resolutions.Exists(r => r.width == resolution.width && r.height == resolution.height))
                continue;

            if (resolution.width == Screen.width && resolution.height == Screen.height)
                current = resolutions.Count;

            resolutions.Add(resolution);
            labels.Add(resolution.width + " x " + resolution.height);
        }

        dropdown.ClearOptions();
        dropdown.AddOptions(labels);
        dropdown.SetValueWithoutNotify(current);
        dropdown.onValueChanged.AddListener(OnDropdownChanged);
    }

    private void OnDropdownChanged(int index)
    {
        Resolution resolution = resolutions[index];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreenMode);
    }
}
