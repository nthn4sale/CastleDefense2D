using UnityEngine;

/// <summary>
/// One per scene. Plays the scene's music and sound effects using the volumes
/// from GameSettings. Every clip is optional: drag your audio files into the
/// slots in the Inspector when you have them.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioClip music;
    public AudioClip clickSfx;
    public AudioClip spawnSfx;
    public AudioClip hitSfx;
    public AudioClip upgradeSfx;
    public AudioClip victorySfx;
    public AudioClip defeatSfx;

    AudioSource musicSource, sfxSource;
    float lastHitTime;

    void Awake()
    {
        Instance = this;
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        ApplyVolume();
        GameSettings.Changed += ApplyVolume;
        if (music != null) { musicSource.clip = music; musicSource.Play(); }
    }

    void OnDestroy()
    {
        GameSettings.Changed -= ApplyVolume;
        if (Instance == this) Instance = null;
    }

    void ApplyVolume() => musicSource.volume = GameSettings.MusicVolume;

    void Play(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip, GameSettings.SfxVolume);
    }

    public static void PlayClick() { if (Instance) Instance.Play(Instance.clickSfx); }
    public static void PlaySpawn() { if (Instance) Instance.Play(Instance.spawnSfx); }
    public static void PlayUpgrade() { if (Instance) Instance.Play(Instance.upgradeSfx); }
    public static void PlayVictory() { if (Instance) Instance.Play(Instance.victorySfx); }
    public static void PlayDefeat() { if (Instance) Instance.Play(Instance.defeatSfx); }

    public static void PlayHit()
    {
        // limit so a big fight doesn't play 30 hits in one frame
        if (!Instance || Time.unscaledTime - Instance.lastHitTime < 0.06f) return;
        Instance.lastHitTime = Time.unscaledTime;
        Instance.Play(Instance.hitSfx);
    }
}
