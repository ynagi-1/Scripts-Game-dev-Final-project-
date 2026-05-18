using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class WinScreenController : MonoBehaviour
{
    [Header("UI Refs")]
    public TMP_Text scoreText;
    public TMP_Text highScoreText;
    public Button playAgainButton;
    public Button nextLevelButton;
    public Button mainMenuButton;

    [Header("Player Display")]
    public Animator playerAnimator;
    public string idleStateName = "Player_Idle_Down";

    [Header("Scenes")]
    public string nextLevelScene     = "Level_02_Night";
    public string mainMenuScene      = "MainMenu";
    public string defaultReplayScene = "Level_01_Street";

    void Start()
    {
        if (playerAnimator && playerAnimator.runtimeAnimatorController != null)
            playerAnimator.Play(idleStateName);

        string last = GameManager.LastCompletedLevel;
        bool fromLevel1 = last == "Level_01_Street";
        if (nextLevelButton) nextLevelButton.gameObject.SetActive(fromLevel1);

        int score = 0;
        int high  = PlayerPrefs.GetInt("HighScore", 0);
        if (ScoreManager.Instance != null)
        {
            score = ScoreManager.Instance.currentScore;
            high  = ScoreManager.Instance.GetHighScore();
        }
        if (scoreText)     scoreText.text     = $"SCORE: {score}";
        if (highScoreText) highScoreText.text = $"HIGH SCORE: {high}";

        if (playAgainButton) playAgainButton.onClick.AddListener(OnPlayAgain);
        if (nextLevelButton) nextLevelButton.onClick.AddListener(OnNextLevel);
        if (mainMenuButton)  mainMenuButton.onClick.AddListener(OnMainMenu);
    }

    public void OnPlayAgain()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUIClick();
        string replay = string.IsNullOrEmpty(GameManager.LastCompletedLevel)
            ? defaultReplayScene
            : GameManager.LastCompletedLevel;
        SceneManager.LoadScene(replay);
    }

    public void OnNextLevel()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUIClick();
        SceneManager.LoadScene(nextLevelScene);
    }

    public void OnMainMenu()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUIClick();
        SceneManager.LoadScene(mainMenuScene);
    }
}