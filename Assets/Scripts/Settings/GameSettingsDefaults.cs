using UnityEngine;

// Default values of the options, editable from the Inspector.
// The asset must be in Assets/Resources and be called exactly "GameSettingsDefaults".
// While you move the Retro Effect values here, the effect updates live in the Game view.
[CreateAssetMenu(fileName = "GameSettingsDefaults", menuName = "Dead Man's Chest/Game Settings Defaults")]
public class GameSettingsDefaults : ScriptableObject
{
    // The ranges below must match the min and max in GameSettings.cs

    [Header("Audio")]
    [Range(0f, 1f)] public float masterVolume = 1f;
    [Range(0f, 1f)] public float musicVolume = 0.8f;
    [Range(0f, 1f)] public float effectsVolume = 1f;
    [Tooltip("Dialogue: the captain's voice and the whispers")]
    [Range(0f, 1f)] public float voiceVolume = 1f;

    [Header("Controls")]
    [Range(0.1f, 3f)] public float mouseSensitivity = 1f;

    [Header("Screen")]
    public bool fullScreen = true;
    public bool vSync = true;
    [Range(50f, 100f)] public float fieldOfView = 60f;
    [Tooltip("Screen brightness: 1 = normal, more = brighter dark tones, less = darker")]
    [Range(0.5f, 2f)] public float gamma = 1f;

    [Header("Retro Effect")]
    public bool retroEnabled = true;

    [Header("Retro Effect - PSX")]
    [Tooltip("Size of a big pixel in screen pixels (1 = no pixelation, 4-5 = about 240 lines at 1080p)")]
    [Range(1f, 8f)] public float pixelSize = 4f;
    [Tooltip("Shades per color channel (32 = PS1 colors)")]
    [Range(2f, 64f)] public float colorLevels = 32f;
    [Range(0f, 1f)] public float dithering = 1f;
    [Tooltip("Vertices that snap to the pixel grid (Retro Lit materials)")]
    [Range(0f, 1f)] public float vertexJitter = 1f;
    [Tooltip("Textures that warp like on the PS1 (Retro Lit materials)")]
    [Range(0f, 1f)] public float affineTextures = 1f;

    [Header("Retro Effect - VHS")]
    [Range(0f, 1f)] public float scanlines = 0.15f;
    [Range(0f, 1f)] public float noise = 0.08f;
    [Range(0f, 1f)] public float colorBleed = 0.15f;
    [Range(0f, 1f)] public float wobble = 0.05f;

    // Default value of a setting (toggles: 1 = on, 0 = off)
    public float Get(Setting setting)
    {
        switch (setting)
        {
            case Setting.MasterVolume:     return masterVolume;
            case Setting.MusicVolume:      return musicVolume;
            case Setting.EffectsVolume:    return effectsVolume;
            case Setting.MouseSensitivity: return mouseSensitivity;
            case Setting.FullScreen:       return fullScreen ? 1f : 0f;
            case Setting.VSync:            return vSync ? 1f : 0f;
            case Setting.FieldOfView:      return fieldOfView;
            case Setting.RetroEnabled:     return retroEnabled ? 1f : 0f;
            case Setting.PixelSize:        return pixelSize;
            case Setting.ColorLevels:      return colorLevels;
            case Setting.Dithering:        return dithering;
            case Setting.Scanlines:        return scanlines;
            case Setting.Noise:            return noise;
            case Setting.ColorBleed:       return colorBleed;
            case Setting.Wobble:           return wobble;
            case Setting.VertexJitter:     return vertexJitter;
            case Setting.AffineTextures:   return affineTextures;
            case Setting.Gamma:            return gamma;
            case Setting.VoiceVolume:      return voiceVolume;
            default:                       return 0f;
        }
    }

#if UNITY_EDITOR
    // Called by Unity every time you change a value in the Inspector:
    // sends the Retro Effect values (and the gamma) to the shader so you see them right away
    void OnValidate()
    {
        GameSettings.SendRetroToShader(Get);
        UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
    }
#endif
}
