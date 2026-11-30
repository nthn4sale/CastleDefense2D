using System;
using UnityEngine;

/// <summary>Music/SFX volume (0..1), saved between sessions with PlayerPrefs.</summary>
public static class GameSettings
{
    const string MusicKey = "cd_music_volume";
    const string SfxKey = "cd_sfx_volume";

    public static event Action Changed;

    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat(MusicKey, 0.7f);
        set { PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(value)); PlayerPrefs.Save(); Changed?.Invoke(); }
    }

    public static float SfxVolume
    {
        get => PlayerPrefs.GetFloat(SfxKey, 0.8f);
        set { PlayerPrefs.SetFloat(SfxKey, Mathf.Clamp01(value)); PlayerPrefs.Save(); Changed?.Invoke(); }
    }
}
