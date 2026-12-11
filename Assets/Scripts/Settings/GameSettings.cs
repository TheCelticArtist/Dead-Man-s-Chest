using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Every setting of the options menu
public enum Setting
{
    // Audio
    MasterVolume,
    MusicVolume,
    EffectsVolume,

    // Controls
    MouseSensitivity,

    // Screen
    FullScreen,
    VSync,
    FieldOfView,

    // Retro effect
    RetroEnabled,
    PixelSize,
    ColorLevels,
    Dithering,
    Scanlines,
    Noise,
    ColorBleed,
    Wobble,

    // Retro effect on the 3D models (Retro Lit materials).
    // New settings always go at the END of this list: the menu rows store their setting by position.
    VertexJitter,
    AffineTextures,

    // Screen brightness (gamma): 1 = normal, more = brighter
    Gamma,

    // Volume of the captain's voice and the whispers (Voices group of the MainMixer)
    VoiceVolume
}

// All the game settings, saved in PlayerPrefs. Toggles are stored as 0 (off) or 1 (on).
// The default values come from the GameSettingsDefaults asset in Assets/Resources (editable in the Inspector).
public static class GameSettings
{
    // Min and max of every setting (the sliders take them from here),
    // plus a default used only if the GameSettingsDefaults asset is missing
    private static readonly Dictionary<Setting, (float fallbackDefault, float min, float max)> table =
        new Dictionary<Setting, (float fallbackDefault, float min, float max)>
        {
            { Setting.MasterVolume,     (1f,    0f,   1f) },
            { Setting.MusicVolume,      (0.8f,  0f,   1f) },
            { Setting.EffectsVolume,    (1f,    0f,   1f) },

            { Setting.MouseSensitivity, (1f,    0.1f, 3f) },

            { Setting.FullScreen,       (1f,    0f,   1f) },
            { Setting.VSync,            (1f,    0f,   1f) },
            { Setting.FieldOfView,      (60f,   50f,  100f) },

            { Setting.RetroEnabled,     (1f,    0f,   1f) },
            { Setting.PixelSize,        (4f,    1f,   8f) },
            { Setting.ColorLevels,      (32f,   2f,   64f) },
            { Setting.Dithering,        (1f,    0f,   1f) },
            { Setting.Scanlines,        (0.15f, 0f,   1f) },
            { Setting.Noise,            (0.08f, 0f,   1f) },
            { Setting.ColorBleed,       (0.15f, 0f,   1f) },
            { Setting.Wobble,           (0.05f, 0f,   1f) },
            { Setting.VertexJitter,     (1f,    0f,   1f) },
            { Setting.AffineTextures,   (1f,    0f,   1f) },
            { Setting.Gamma,            (1f,    0.5f, 2f) },
            { Setting.VoiceVolume,      (1f,    0f,   1f) },
        };

    private const string BindingsKey = "settings_bindings";
    private const string DefaultsAssetName = "GameSettingsDefaults";

    private static readonly Dictionary<Setting, float> values = new Dictionary<Setting, float>();
    private static InputActionAsset bindingsAsset;
    private static GameSettingsDefaults defaults;
    private static bool defaultsLoaded;

    // Called every time a setting changes (SettingsApplier and the menu rows listen to it)
    public static event Action Changed;

    public static float Get(Setting setting)
    {
        if (!values.TryGetValue(setting, out float value))
        {
            value = PlayerPrefs.GetFloat(Key(setting), DefaultValue(setting));
            values[setting] = value;
        }

        return value;
    }

    public static bool GetBool(Setting setting)
    {
        return Get(setting) > 0.5f;
    }

    public static float Min(Setting setting)
    {
        return table[setting].min;
    }

    public static float Max(Setting setting)
    {
        return table[setting].max;
    }

    // Default value, read from the GameSettingsDefaults asset
    public static float DefaultValue(Setting setting)
    {
        if (!defaultsLoaded)
        {
            defaults = Resources.Load<GameSettingsDefaults>(DefaultsAssetName);
            defaultsLoaded = true;

            if (defaults == null)
                Debug.LogWarning("GameSettings: no " + DefaultsAssetName + " asset in Assets/Resources, using the values written in the code");
        }

        return defaults != null ? defaults.Get(setting) : table[setting].fallbackDefault;
    }

    public static void Set(Setting setting, float value)
    {
        value = Mathf.Clamp(value, Min(setting), Max(setting));
        values[setting] = value;
        PlayerPrefs.SetFloat(Key(setting), value);

        Changed?.Invoke();
    }

    public static void SetBool(Setting setting, bool value)
    {
        Set(setting, value ? 1f : 0f);
    }

    // Puts every setting and every key back to its default
    public static void ResetToDefaults()
    {
        foreach (Setting setting in table.Keys)
        {
            values[setting] = DefaultValue(setting);
            PlayerPrefs.SetFloat(Key(setting), values[setting]);
        }

        if (bindingsAsset != null)
            bindingsAsset.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey(BindingsKey);

        Changed?.Invoke();
    }

    // Writes everything to disk (PlayerPrefs also does it by itself when the game closes)
    public static void Save()
    {
        PlayerPrefs.Save();
    }

    // Sends the retro effect values and the gamma to the shaders (Retro Effect filter and Retro Lit materials).
    // getValue gives the value of each setting.
    public static void SendRetroToShader(Func<Setting, float> getValue)
    {
        Shader.SetGlobalFloat("_RetroEnabled", getValue(Setting.RetroEnabled) > 0.5f ? 1f : 0f);
        Shader.SetGlobalFloat("_RetroPixelSize", getValue(Setting.PixelSize));
        Shader.SetGlobalFloat("_RetroColorLevels", getValue(Setting.ColorLevels));
        Shader.SetGlobalFloat("_RetroDithering", getValue(Setting.Dithering));
        Shader.SetGlobalFloat("_RetroScanlines", getValue(Setting.Scanlines));
        Shader.SetGlobalFloat("_RetroNoise", getValue(Setting.Noise));
        Shader.SetGlobalFloat("_RetroColorBleed", getValue(Setting.ColorBleed));
        Shader.SetGlobalFloat("_RetroWobble", getValue(Setting.Wobble));
        Shader.SetGlobalFloat("_RetroVertexSnap", getValue(Setting.VertexJitter));
        Shader.SetGlobalFloat("_RetroAffine", getValue(Setting.AffineTextures));

        // Gamma works even when the retro effect is off
        Shader.SetGlobalFloat("_RetroGamma", getValue(Setting.Gamma));
    }

    // Loads the keys changed by the player (called by SettingsApplier)
    public static void LoadBindings(InputActionAsset asset)
    {
        bindingsAsset = asset;
        string json = PlayerPrefs.GetString(BindingsKey, "");

        if (asset != null && json != "")
            asset.LoadBindingOverridesFromJson(json);
    }

    // Saves the keys changed by the player (called by RebindButton)
    public static void SaveBindings()
    {
        if (bindingsAsset != null)
            PlayerPrefs.SetString(BindingsKey, bindingsAsset.SaveBindingOverridesAsJson());

        Changed?.Invoke();
    }

    private static string Key(Setting setting)
    {
        return "settings_" + setting;
    }
}
