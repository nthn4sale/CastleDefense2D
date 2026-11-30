using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Pause button + pause menu (Continue, Settings, Restart, Main Menu), result screen and shortcuts.</summary>
public class BattleUI : MonoBehaviour
{
    [Header("Pause")]
    public Button pauseButton;
    public GameObject pausePanel;     // dark background + menu
    public GameObject pauseMenu;      // the box with the 4 buttons
    public Button continueButton;
    public Button settingsButton;
    public Button restartButton;
    public Button mainMenuButton;
    public SettingsPanel settingsPanel;

    [Header("Result")]
    public GameObject resultPanel;
    public Text resultTitle;
    public Button resultRestartButton;
    public Button resultMainMenuButton;

    [Header("Keyboard shortcuts: 1-5 recruit, Q upgrade economy, Esc pause")]
    public RecruitCard[] recruitCards;
    public EconomyUI economy;

    void Start()
    {
        pausePanel.SetActive(false);
        resultPanel.SetActive(false);
        settingsPanel.gameObject.SetActive(false);

        pauseButton.onClick.AddListener(() => { AudioManager.PlayClick(); SetPaused(true); });
        continueButton.onClick.AddListener(() => { AudioManager.PlayClick(); SetPaused(false); });
        settingsButton.onClick.AddListener(() => { AudioManager.PlayClick(); settingsPanel.Open(pauseMenu); });
        restartButton.onClick.AddListener(Restart);
        mainMenuButton.onClick.AddListener(GoToMainMenu);
        resultRestartButton.onClick.AddListener(Restart);
        resultMainMenuButton.onClick.AddListener(GoToMainMenu);

        BattleManager.Instance.BattleEnded += OnBattleEnded;
    }

    void SetPaused(bool paused)
    {
        var bm = BattleManager.Instance;
        if (bm.IsOver) return;
        bm.SetPaused(paused);
        pausePanel.SetActive(paused);
        pauseMenu.SetActive(true);
        settingsPanel.gameObject.SetActive(false);
        pauseButton.gameObject.SetActive(!paused);
    }

    void OnBattleEnded(bool victory)
    {
        pausePanel.SetActive(false);
        pauseButton.gameObject.SetActive(false);
        resultPanel.SetActive(true);
        resultTitle.text = victory ? "VICTORY!" : "DEFEAT";
        resultTitle.color = victory ? new Color(1f, 0.86f, 0.25f) : new Color(1f, 0.4f, 0.35f);
    }

    void Restart()
    {
        AudioManager.PlayClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneNames.Battle);
    }

    void GoToMainMenu()
    {
        AudioManager.PlayClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneNames.MainMenu);
    }

    void Update()
    {
        var bm = BattleManager.Instance;
        if (bm == null || bm.IsOver) return;

        if (EscapePressed())
        {
            if (settingsPanel.gameObject.activeSelf) settingsPanel.Close();
            else SetPaused(!bm.IsPaused);
        }
        if (bm.IsPaused) return;

        if (KeyPressed(KeyIndex.Q) && economy) economy.Upgrade();
        for (int i = 0; i < recruitCards.Length && i < 5; i++)
            if (KeyPressed(KeyIndex.Digit1 + i)) recruitCards[i].Recruit();
    }

    // ---- input that works with the new Input System (Universal 2D default) and the old Input Manager ----
    enum KeyIndex { Q, Digit1, Digit2, Digit3, Digit4, Digit5 }

    static bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        return kb != null && kb.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    static bool KeyPressed(KeyIndex k)
    {
#if ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb == null) return false;
        switch (k)
        {
            case KeyIndex.Q: return kb.qKey.wasPressedThisFrame;
            case KeyIndex.Digit1: return kb.digit1Key.wasPressedThisFrame;
            case KeyIndex.Digit2: return kb.digit2Key.wasPressedThisFrame;
            case KeyIndex.Digit3: return kb.digit3Key.wasPressedThisFrame;
            case KeyIndex.Digit4: return kb.digit4Key.wasPressedThisFrame;
            case KeyIndex.Digit5: return kb.digit5Key.wasPressedThisFrame;
        }
        return false;
#else
        if (k == KeyIndex.Q) return Input.GetKeyDown(KeyCode.Q);
        return Input.GetKeyDown(KeyCode.Alpha1 + (k - KeyIndex.Digit1));
#endif
    }
}
