using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [Header("UI Refs")]
    public GameObject pausePanel;
    public Button resumeButton;
    public Button settingsButton;
    public Button mainMenuButton;

    [Header("Config")]
    public KeyCode pauseKey = KeyCode.Escape;

    private bool isPaused = false;
    private bool inSettingsOverlay = false;
    private Canvas myCanvas;

    void Awake() { myCanvas = GetComponent<Canvas>(); }

    void OnEnable()  { SceneManager.sceneUnloaded += OnSceneUnloaded; }
    void OnDisable() { SceneManager.sceneUnloaded -= OnSceneUnloaded; }

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (resumeButton)   resumeButton.onClick.AddListener(Resume);
        if (settingsButton) settingsButton.onClick.AddListener(GoSettings);
        if (mainMenuButton) mainMenuButton.onClick.AddListener(GoMainMenu);
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (inSettingsOverlay) return;
        if (Input.GetKeyDown(pauseKey))
        {
            if (isPaused) Resume(); else Pause();
        }
    }

    public void Pause()
    {
        isPaused = true;
        if (pausePanel) pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUIClick();
        isPaused = false;
        if (pausePanel) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void GoSettings()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUIClick();
        inSettingsOverlay = true;
        if (myCanvas) myCanvas.enabled = false;

        SettingsManager.LoadedAdditively = true;
        SettingsManager.PreviousScene = SceneManager.GetActiveScene().name;

        SceneManager.LoadScene("Settings", LoadSceneMode.Additive);
    }

    public void GoMainMenu()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUIClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void OnSceneUnloaded(Scene scene)
    {
        if (scene.name == "Settings" && inSettingsOverlay)
        {
            inSettingsOverlay = false;
            if (myCanvas) myCanvas.enabled = true;
        }
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}