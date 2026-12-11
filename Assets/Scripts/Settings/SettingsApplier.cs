using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

// Put one in EVERY scene (menu and game). It applies the saved settings when the scene starts
// and every time a setting changes. Mouse sensitivity and FOV are applied by FirstPersonController.
public class SettingsApplier : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private InputActionAsset inputActions;

    // Names of the exposed parameters in the Audio Mixer
    private const string MasterParameter = "MasterVolume";
    private const string MusicParameter = "MusicVolume";
    private const string EffectsParameter = "EffectsVolume";
    private const string VoiceParameter = "VoiceVolume";

    // Start, not Awake: AudioMixer.SetFloat doesn't work in Awake
    void Start()
    {
        GameSettings.LoadBindings(inputActions);
        Apply();
        GameSettings.Changed += Apply;
    }

    void OnDestroy()
    {
        GameSettings.Changed -= Apply;
    }

    private void Apply()
    {
        // Audio
        SetVolume(MasterParameter, Setting.MasterVolume);
        SetVolume(MusicParameter, Setting.MusicVolume);
        SetVolume(EffectsParameter, Setting.EffectsVolume);
        SetVolume(VoiceParameter, Setting.VoiceVolume);

        // Screen (resolution is applied by ResolutionDropdown)
        bool fullScreen = GameSettings.GetBool(Setting.FullScreen);
        if (Screen.fullScreen != fullScreen)
            Screen.fullScreen = fullScreen;

        QualitySettings.vSyncCount = GameSettings.GetBool(Setting.VSync) ? 1 : 0;

        // Retro effect: the player's values go to the "Retro Effect" shader
        GameSettings.SendRetroToShader(GameSettings.Get);
    }

    private void SetVolume(string parameter, Setting setting)
    {
        if (mixer == null)
            return;

        // Slider 0..1 -> decibels (0 = silence at -80 dB, 1 = full volume at 0 dB)
        float volume = Mathf.Max(GameSettings.Get(setting), 0.0001f);
        mixer.SetFloat(parameter, Mathf.Log10(volume) * 20f);
    }
}
