using UnityEngine;
using UnityEngine.UI;

/// <summary>SFX % and Music % sliders. Used by both the main menu and the pause menu.</summary>
public class SettingsPanel : MonoBehaviour
{
    public Slider musicSlider;
    public Slider sfxSlider;
    public Text musicValue;
    public Text sfxValue;
    public Button backButton;

    GameObject returnTo;

    void Awake()
    {
        musicSlider.onValueChanged.AddListener(v => { GameSettings.MusicVolume = v / 100f; Refresh(); });
        sfxSlider.onValueChanged.AddListener(v => { GameSettings.SfxVolume = v / 100f; Refresh(); });
        backButton.onClick.AddListener(Close);
    }

    /// <summary>Shows the panel and hides <paramref name="from"/> until Back is pressed.</summary>
    public void Open(GameObject from)
    {
        returnTo = from;
        if (returnTo) returnTo.SetActive(false);
        gameObject.SetActive(true);
        musicSlider.SetValueWithoutNotify(Mathf.Round(GameSettings.MusicVolume * 100f));
        sfxSlider.SetValueWithoutNotify(Mathf.Round(GameSettings.SfxVolume * 100f));
        Refresh();
    }

    public void Close()
    {
        AudioManager.PlayClick();
        gameObject.SetActive(false);
        if (returnTo) returnTo.SetActive(true);
    }

    void Refresh()
    {
        musicValue.text = $"{Mathf.RoundToInt(musicSlider.value)}%";
        sfxValue.text = $"{Mathf.RoundToInt(sfxSlider.value)}%";
    }
}
