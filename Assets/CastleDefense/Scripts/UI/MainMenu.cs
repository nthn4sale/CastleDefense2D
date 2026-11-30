using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject menuButtons;
    public Button playButton;
    public Button settingsButton;
    public Button quitButton;
    public SettingsPanel settingsPanel;

    void Start()
    {
        Time.timeScale = 1f;
        settingsPanel.gameObject.SetActive(false);
        playButton.onClick.AddListener(() => { AudioManager.PlayClick(); SceneManager.LoadScene(SceneNames.Battle); });
        settingsButton.onClick.AddListener(() => { AudioManager.PlayClick(); settingsPanel.Open(menuButtons); });
        quitButton.onClick.AddListener(Quit);
    }

    void Quit()
    {
        AudioManager.PlayClick();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
