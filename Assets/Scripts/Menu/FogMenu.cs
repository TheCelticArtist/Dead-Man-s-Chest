using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Main menu in the fog: one ship for each button of the main panel (ShipLantern).
// The further the last saved game got, the redder the lanterns, the more ships are wrecks,
// the thicker the fog and the clearer the whisper.
public class FogMenu : MonoBehaviour
{
    [Tooltip("The main panel of the menu (Canvas/MainPanel)")]
    [SerializeField] private GameObject mainPanel;
    [Tooltip("The 6 buttons with ShipLantern, in the order of the arrows (New Game first)")]
    [SerializeField] private ShipLantern[] lanterns;

    [Header("Progress")]
    [Tooltip("To test the look in Play: -1 = use the real save, 0..1 = pretend to be at that point of the game")]
    [SerializeField, Range(-1f, 1f)] private float previewProgress = -1f;

    [Header("Lanterns")]
    [SerializeField] private Color startLanternColor = new Color(1f, 0.75f, 0.4f);
    [SerializeField] private Color endLanternColor = new Color(0.8f, 0.05f, 0.05f);

    [Header("Fog (Lighting window: Fog on, Mode Exponential)")]
    [SerializeField] private float startFogDensity = 0.02f;
    [SerializeField] private float endFogDensity = 0.05f;

    [Header("Whisper")]
    [SerializeField] private AudioSource whisper;
    [SerializeField, Range(0f, 1f)] private float startWhisperVolume = 0f;
    [SerializeField, Range(0f, 1f)] private float endWhisperVolume = 0.8f;
    [Tooltip("Optional: the whisper is muffled at the start and clear at the end")]
    [SerializeField] private AudioLowPassFilter whisperFilter;
    [SerializeField] private float startWhisperCutoff = 600f;
    [SerializeField] private float endWhisperCutoff = 8000f;

    private float realProgress;
    private float appliedProgress = -2f;
    private readonly List<Selectable> usable = new List<Selectable>();

    void OnEnable()
    {
        // Read now, and again if a save gets deleted from the menu
        ReadProgress();
        SaveSystem.Changed += ReadProgress;
    }

    void OnDisable()
    {
        SaveSystem.Changed -= ReadProgress;
    }

    private void ReadProgress()
    {
        realProgress = SaveSystem.Progress;
    }

    void Update()
    {
        float progress = previewProgress >= 0f ? previewProgress : realProgress;

        if (progress != appliedProgress)
        {
            ApplyProgress(progress);
            appliedProgress = progress;
        }

        foreach (ShipLantern lantern in lanterns)
            lantern.Tick();

        if (mainPanel.activeInHierarchy)
            UpdateNavigation();
    }

    private void ApplyProgress(float progress)
    {
        Color lanternColor = Color.Lerp(startLanternColor, endLanternColor, progress);

        foreach (ShipLantern lantern in lanterns)
            lantern.SetProgress(progress, lanternColor);

        RenderSettings.fog = true;
        RenderSettings.fogDensity = Mathf.Lerp(startFogDensity, endFogDensity, progress);

        if (whisper != null)
            whisper.volume = Mathf.Lerp(startWhisperVolume, endWhisperVolume, progress);

        if (whisperFilter != null)
            whisperFilter.cutoffFrequency = Mathf.Lerp(startWhisperCutoff, endWhisperCutoff, progress);
    }

    // Arrows: up/left = previous ship, down/right = next ship.
    // Only the buttons that can be used, going round from the last to the first.
    private void UpdateNavigation()
    {
        usable.Clear();

        foreach (ShipLantern lantern in lanterns)
        {
            Selectable selectable = lantern.GetComponent<Selectable>();

            if (selectable.IsInteractable())
                usable.Add(selectable);
            else
                selectable.navigation = new Navigation { mode = Navigation.Mode.None };
        }

        for (int i = 0; i < usable.Count; i++)
        {
            Selectable previous = usable[(i - 1 + usable.Count) % usable.Count];
            Selectable next = usable[(i + 1) % usable.Count];

            usable[i].navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnUp = previous,
                selectOnLeft = previous,
                selectOnDown = next,
                selectOnRight = next
            };
        }
    }
}
